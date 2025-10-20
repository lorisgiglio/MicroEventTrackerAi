using System.Collections.Generic;
using System.Threading.Tasks;

namespace Domain
{
    public interface IEventRepository
    {
        Task<IEnumerable<Event>> GetAllAsync();
        Task UpdateAsync(Event ev);
    }
}
