using Domain;
using System.Threading.Tasks;

namespace Application.Events
{
    public interface IGeminiApiService
    {
        Task<string> GuessCityAsync(Event ev);
        // Puoi aggiungere altri campi analoghi se vuoi inferire altro
    }
}
