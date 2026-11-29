using DataDictionary.Parser.Exceptions;      
using DataDictionary.Parser.Parsing.Errors;  

namespace DataDictionary.Tests
{
    // VPI-2: saglasnost ogranicenja i domena. LIKE je dozvoljen samo nad String domenom.
    // Gramatika dopusta LIKE uz bilo koje polje; nesaglasnost sa domenom je semanticka
    // (ConstraintDomainCompatibilityCheck), pa parsiranje prolazi, a greska dolazi iz semantike.
    public class ConstraintDomainCompatibilityTests
    {
        // Ispravan baseline: polje "Шифра" (String) nosi LIKE ogranicenje; drugi clan je Logical.
        private const string LikeOnStringDd = """
            DATA DICTIONARY
            id: 96
            name: "Тест – LIKE и домен"
            author: "КЈ"
            version: "1"
            date of creation: 28.08.2026.
            {
                STRUCTURES
                id: 1
                name: "Производ"
                type: dataStore
                <
                    id: 2
                    name: "Шифра"
                    &
                        domain: String
                        constraint: LIKE "%A%"
                    &

                    id: 3
                    name: "Активан"
                    &
                        domain: Logical
                    &
                >
            }
            """;

        // --- POZITIVAN: LIKE nad String domenom prolazi semantiku bez greske ---
        [Fact]
        public void LikeOnStringDomainIsValid()
        {
            var model = Pipeline.ParseOk(LikeOnStringDd);
            var errors = Pipeline.Analyze(model);

            Assert.True(errors.Count == 0,
                "Neocekivane greske: " + string.Join("; ", errors.Select(e => e.Message)));
        }

        // --- NEGATIVAN: isti LIKE nad numerickim (Integer) domenom -> semanticka greska (ne puca parsiranje) ---
        [Fact]
        public void LikeOnNumericDomainIsSemanticError()
        {
            // jedino "domain: String" u fajlu je na polju "Шифра" -> tacno jedna mutacija
            var dd = LikeOnStringDd.Replace("domain: String", "domain: Integer");

            var model = Pipeline.ParseOk(dd);   // parsira se OK (LIKE je gramaticki dozvoljen)
            var errors = Pipeline.Analyze(model);

            Assert.Contains(errors.OfType<SemanticError>(),
                e => e.Rule == SemanticRule.InvalidType && (e.Message?.Contains("LIKE") ?? false));
        }
    }
}
