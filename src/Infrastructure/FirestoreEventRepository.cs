using Domain;
using Google.Cloud.Firestore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infrastructure.Firestore
{
    public class FirestoreEventRepository : IEventRepository
    {
        private readonly FirestoreDb _db;

        public FirestoreEventRepository(IConfiguration configuration)
        {
            var projectId = configuration["Firestore:ProjectId"];
            var jsonPath = configuration["Firestore:JsonPath"];
            Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", jsonPath);
            _db = FirestoreDb.Create(projectId);
        }

        public async Task<IEnumerable<Event>> GetAllAsync()
        {
            var events = new List<Event>();
            QuerySnapshot snapshot = await _db.Collection("local_events").GetSnapshotAsync();

            foreach (DocumentSnapshot docSnap in snapshot.Documents)
            {
                var dict = docSnap.ToDictionary();
                var ev = new Event
                {
                    Id = docSnap.Id,
                    Categoria = dict.GetValueOrDefault("categoria", "N/A").ToString(),
                    Titolo = dict.GetValueOrDefault("titolo", "N/A").ToString(),
                    Citta = dict.GetValueOrDefault("citta", "N/A").ToString(),
                    Indirizzo = dict.GetValueOrDefault("indirizzo", "N/A").ToString(),
                    Luogo = dict.GetValueOrDefault("luogo", "N/A").ToString(),
                    // Conversione data e orario semplificata!
                    Data = DateTime.TryParse(dict.GetValueOrDefault("data", null)?.ToString(), out var dt) ? dt : (DateTime?)null,
                    LinkImg = dict.GetValueOrDefault("link_img", null)?.ToString(),
                    LinkTitolo = dict.GetValueOrDefault("link_titolo", null)?.ToString(),
                    Orario = dict.GetValueOrDefault("orario", null)?.ToString()
                };
                events.Add(ev);
            }
            return events;
        }

        public async Task UpdateAsync(Event ev)
        {
            var docRef = _db.Collection("local_events").Document(ev.Id);
            await docRef.UpdateAsync(new Dictionary<string, object>
            {
                { "citta", ev.Citta },
                { "indirizzo", ev.Indirizzo },
                { "luogo", ev.Luogo }
                // aggiorna solo i campi che hai modificato!
            });
        }
    }
}
