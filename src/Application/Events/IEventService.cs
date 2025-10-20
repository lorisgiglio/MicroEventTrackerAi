using System.Threading.Tasks;

namespace Application.Events
{
    public interface IEventService
    {
        Task CompleteEmptyFieldsAsync();
    }
}
