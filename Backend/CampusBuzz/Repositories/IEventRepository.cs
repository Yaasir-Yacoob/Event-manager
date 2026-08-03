using CampusBuzz.Models;

namespace CampusBuzz.Repositories
{
    public interface IEventRepository
    {  // Kind of like the menu for the restaurant, it lists all the operations that can be performed on the events data.
       // It doesn't say how to do it, just what can be done.
        Task<IEnumerable<Event>> GetAllEvents();
        Task<Event> GetEventById(int id);
        Task <Event> AddEvent(Event newEvent);
        Task<Event> UpdateEvent(Event newEvent);
        Task<bool> DeleteEvent(int id);

    }
}
