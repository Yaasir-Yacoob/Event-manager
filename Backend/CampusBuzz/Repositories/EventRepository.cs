using Microsoft.EntityFrameworkCore;
using CampusBuzz.Models;
using CampusBuzz.Data;

namespace CampusBuzz.Repositories
{
    public class EventRepository : IEventRepository
    {
        private readonly ApplicationDbContext _context; //Database tool
        public EventRepository( ApplicationDbContext context) ///.Net gives the tool to worker.
        {
            _context = context;// gives tool to worker
        }

        public async Task<IEnumerable<Event>> GetAllEvents()
        {
            return await _context.Events.ToListAsync();
        }

        public async Task<Event> GetEventById(int id)
        {
            return await _context.Events.FindAsync(id);
        }

        public async Task<Event> AddEvent(Event newEvent)
        {
            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
            return newEvent;
        }

        public async Task<Event> UpdateEvent(Event updatedEvent)
        {
            var existingEvent = await _context.Events.FindAsync(updatedEvent.ID);
            if (existingEvent == null)
            {
                return null;
            }
            existingEvent.EventTitle = updatedEvent.EventTitle;
            existingEvent.EventLocation = updatedEvent.EventLocation;
            existingEvent.EventPrice = updatedEvent.EventPrice;
            await _context.SaveChangesAsync();
            return existingEvent;
        }

        public async Task<bool> DeleteEvent(int id)
        {
            var existingEvent = await _context.Events.FindAsync(id);
            if (existingEvent == null)
            {
                return false;
            }
            _context.Events.Remove(existingEvent);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
