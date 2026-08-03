using CampusBuzz.Controllers;
using CampusBuzz.Models;
using CampusBuzz.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampusBuzzAPI.Tests.Controller
{
    public class EventTests
    {
        private List<Event> GetTestEvents()
        {
            var events = new List<Event> {
              new Event { ID = 1, EventTitle = "First Event", EventLocation = "Campus", EventPrice = 10.0m },
              new Event { ID = 2, EventTitle = "Second Event", EventLocation = "Hall A", EventPrice = 20.0m },
              new Event { ID = 3, EventTitle = "Third Event", EventLocation = "Sports Field", EventPrice = 0.0m}
            };
            return events;
        }
        public async Task GetAllEvents_ReturnsOkWithData()
        {

            var mockRepo = new Mock<IEventRepository>();
            mockRepo.Setup(repo => repo.GetAllEvents()).ReturnsAsync(GetTestEvents());
            var controller = new EventController(mockRepo.Object);


            var result = await controller.GetAllEvents();

            //  Verify HTTP 200 OK Response
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Equal(200, okResult.StatusCode);

           // Verify Objects are NOT NULL
            var model = Assert.IsAssignableFrom<IEnumerable<Event>>(okResult.Value);
            Assert.NotNull(model);
            
        }

        [Fact]
        public async Task GetEventById_ReturnsOkWithObject()
        {
     
            var mockRepo = new Mock<IEventRepository>();
            var testEvent = new Event { ID = 1, EventTitle = "Tech Talk" };
            mockRepo.Setup(repo => repo.GetEventById(1)).ReturnsAsync(testEvent);
            var controller = new EventController(mockRepo.Object);

     
            var result = await controller.GetEventById(1);

            //Verify HTTP 200 OK
            var okResult = Assert.IsType<OkObjectResult>(result.Result);

            //Verify Object is NOT NULL
            var returnedEvent = Assert.IsType<Event>(okResult.Value);
            Assert.NotNull(returnedEvent);
            Assert.Equal("Tech Talk", returnedEvent.EventTitle);
        }
    }
}

