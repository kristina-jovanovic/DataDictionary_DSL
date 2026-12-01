using DataDictionary.Parser.Exceptions;      
using DataDictionary.Parser.Parsing.Errors;  

namespace DataDictionary.Tests
{
    // Dopunski negativni testovi za pravila integriteta koja ranije nisu imala
    // namenski test: VPI-1 (ConstraintTypeCheck) i VPI-3 (ValueConsistencyCheck).

    // VPI-1: logicka funkcija / semanticki domen ne sme imati aritmeticko ogranicenje
    // kao definiciju. Gramatika dopusta bilo koje ogranicenje; nedozvoljen tip je semanticki.
    public class ConstraintTypeTests
    {
        // Semanticki domen "ДЛоше" ima aritmeticko ogranicenje kao definiciju (nad postojecim poljem,
        // da se ne uvede dodatna greska razresavanja reference) -> VPI-1.
        private const string ArithmeticOnSemanticDomainDd = """
            DATA DICTIONARY
            id: 1
            name: "Тест – ВПИ-1"
            author: "КЈ"
            version: "1"
            date of creation: 01.12.2026.
            {
                SEMANTIC DOMAIN
                id: 1
                name: "ДЛоше"
                base: Integer
                constraint: = "Цена" * "Цена"

                STRUCTURES
                id: 1
                name: "Корен"
                type: dataStore
                <
                    id: 2
                    name: "Цена"
                    &
                        domain: Integer
                    &

                    id: 3
                    name: "Назив"
                    &
                        domain: String
                    &
                >
            }
            """;

        [Fact]
        public void ArithmeticConstraintOnSemanticDomainIsSemanticError()
        {
            var model = Pipeline.ParseOk(ArithmeticOnSemanticDomainDd);   // parsira se OK (permisivno)
            var errors = Pipeline.Analyze(model);

            Assert.Contains(errors.OfType<SemanticError>(),
                e => e.Rule == SemanticRule.InvalidConstraint);
        }
    }

    // VPI-3: nabrojive vrednosti domena (i podrazumevana vrednost polja) moraju da
    // odgovaraju baznom tipu domena. Gramatika dopusta bilo koju vrednost; nesaglasnost je semanticka.
    public class ValueConsistencyTests
    {
        // Nabrojivi domen "ДСтатус" ima bazni tip Integer, a vrednosti su tekstualne -> VPI-3.
        private const string EnumValueTypeMismatchDd = """
            DATA DICTIONARY
            id: 1
            name: "Тест – ВПИ-3"
            author: "КЈ"
            version: "1"
            date of creation: 01.12.2026.
            {
                SEMANTIC DOMAIN
                id: 1
                name: "ДСтатус"
                base: Integer
                values: ( "активан" "неактиван" )

                STRUCTURES
                id: 1
                name: "Корен"
                type: dataStore
                <
                    id: 2
                    name: "Статус"
                    &
                        domain: "ДСтатус"
                    &

                    id: 3
                    name: "Назив"
                    &
                        domain: String
                    &
                >
            }
            """;

        [Fact]
        public void EnumeratedValueOfWrongTypeIsSemanticError()
        {
            var model = Pipeline.ParseOk(EnumValueTypeMismatchDd);   // parsira se OK (permisivno)
            var errors = Pipeline.Analyze(model);

            Assert.Contains(errors.OfType<SemanticError>(),
                e => e.Rule == SemanticRule.InvalidType
                     && (e.Message?.Contains("Enumerated domain") ?? false));
        }
    }
}
