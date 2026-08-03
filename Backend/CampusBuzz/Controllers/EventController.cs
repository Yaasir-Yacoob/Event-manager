using Microsoft.AspNetCore.Mvc;
using CampusBuzz.Models;
using CampusBuzz.Repositories;

namespace CampusBuzz.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EventController : ControllerBase
    {
        private readonly IEventRepository _repository;
        public EventController(IEventRepository repository)
        {
            _repository = repository;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Event>>> GetAllEvents()
        {
            return Ok(await _repository.GetAllEvents());
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Event>> GetEventById(int id)
        {

            var eventItem = await _repository.GetEventById(id);
            return eventItem == null ? NotFound() : Ok(eventItem);
        }
        [HttpPost]
        public async Task<ActionResult<Event>> AddEvent(Event newEvent)
        {
            var createdEvent = await _repository.AddEvent(newEvent);
            return CreatedAtAction(nameof(GetEventById), new { id = createdEvent.ID }, createdEvent);
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<Event>> UpdateEvent(int id, Event updatedEvent)
        {
            if (id != updatedEvent.ID)
            {
                return BadRequest();
            }
            var eventItem = await _repository.UpdateEvent(updatedEvent);
            return eventItem == null ? NotFound() : Ok(eventItem);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteEvent(int id)
        {
           return await _repository.DeleteEvent(id) ? NoContent() : NotFound();
        }
    }
}
