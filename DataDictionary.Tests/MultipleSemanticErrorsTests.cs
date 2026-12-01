using DataDictionary.Parser.Exceptions;
using DataDictionary.Parser.Parsing.Errors;

namespace DataDictionary.Tests
{
    // Jedan ulaz sa vise razlicitih semantickih gresaka istovremeno.
    // Tvrdnja: semanticki analizator ih u jednom prolazu sve prijavi
    // (ne staje na prvoj), sto potkrepljuje glavnu tvrdnju rada o
    // sakupljanju svih gresaka u jednom prolazu.
    public class MultipleSemanticErrorsTests
    {
        // Cetiri namerno unete greske, svaka drugog razreda:
        //  - dva polja dele id 2            -> СПИ-10 (jedinstvenost)   / DuplicateId
        //  - LIKE nad Integer poljem        -> ВПИ-2  (tipska)          / InvalidType
        //  - BETWEEN(10, 5) donja > gornja  -> ВПИ-6  (opseg)           / WrongBounds
        //  - SUM("Количина"), polje ne postoji -> СПИ-11 (referencijalna) / UndefinedReference
        private const string MultiErrorDd = """
            DATA DICTIONARY
            id: 1
            name: "Тест – више семантичких грешака"
            author: "КЈ"
            version: "1"
            date of creation: 01.12.2026.
            {
                STRUCTURES
                id: 1
                name: "Коренска структура"
                type: dataStore
                <
                    id: 2
                    name: "Шифра"
                    &
                        domain: Integer
                        constraint: LIKE "%5%"
                    &

                    id: 2
                    name: "Оцена"
                    &
                        domain: Integer
                        constraint: BETWEEN(10, 5)
                    &

                    id: 4
                    name: "Збир"
                    &
                        domain: Integer
                        constraint: = SUM("Количина")
                    &
                >
            }
            """;

        [Fact]
        public void AllInjectedErrorsAreReportedInOnePass()
        {
            var model = Pipeline.ParseOk(MultiErrorDd);   // parsira se OK (permisivno)
            var errors = Pipeline.Analyze(model).OfType<SemanticError>().ToList();

            // Sve cetiri greske moraju biti prisutne u jednom prolazu analize.
            Assert.Contains(errors, e => e.Rule == SemanticRule.DuplicateId);        // СПИ-10
            Assert.Contains(errors, e => e.Rule == SemanticRule.InvalidType);        // ВПИ-2
            Assert.Contains(errors, e => e.Rule == SemanticRule.WrongBounds);        // ВПИ-6
            Assert.Contains(errors, e => e.Rule == SemanticRule.UndefinedReference); // СПИ-11

            // Analiza ne staje na prvoj gresci: prijavljene su najmanje cetiri.
            Assert.True(errors.Count >= 4,
                "Ocekivane najmanje 4 semanticke greske, prijavljeno: " + errors.Count);
        }
    }
}
