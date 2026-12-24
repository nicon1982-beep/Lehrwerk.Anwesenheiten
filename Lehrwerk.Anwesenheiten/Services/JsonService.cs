using Lehrwerk.Anwesenheiten.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;

namespace Lehrwerk.Anwesenheiten.Services
{
    public class JsonService
    {
        private readonly string _dateiPfad = "daten.json";

        public List<Teilnehmer> LadeTeilnehmer()
        {
            if (!File.Exists(_dateiPfad))
            {
                return new List<Teilnehmer>();
            }

            string json = File.ReadAllText(_dateiPfad);

            return JsonConvert.DeserializeObject<List<Teilnehmer>>(json)
                   ?? new List<Teilnehmer>();
        }

        public void SpeichereTeilnehmer(List<Teilnehmer> teilnehmer)
        {
            string json = JsonConvert.SerializeObject(
                teilnehmer,
                Formatting.Indented);

            File.WriteAllText(_dateiPfad, json);
        }
    }
}