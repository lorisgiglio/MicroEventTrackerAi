using Domain;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Events
{
    public class CompleteEmptyFieldsHandler : IEventService
    {
        private readonly IEventRepository _repository;
        private readonly IGeminiApiService _gemini;

        public CompleteEmptyFieldsHandler(IEventRepository repository, IGeminiApiService gemini)
        {
            _repository = repository;
            _gemini = gemini;
        }

        public async Task CompleteEmptyFieldsAsync()
        {
            var events = await _repository.GetAllAsync();

            foreach (var ev in events)
            {
                var needsUpdate = false;
                if (string.IsNullOrWhiteSpace(ev.Citta) || ev.Citta == "N/A")
                {
                    ev.Citta = await _gemini.GuessCityAsync(ev);
                    needsUpdate = true;
                }
                // Ripeti per altri campi: Indirizzo, Luogo, ecc.

                if (needsUpdate)
                    await _repository.UpdateAsync(ev);
            }
        }
    }
}
