using Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using Entities;
using AutoMapper;
using DTOs;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        IOrderService _orderService;
        ILogger<OrdersController> _logger;
        IMapper _mapper;
        public OrdersController(IOrderService orderService, ILogger<OrdersController> logger,IMapper mapper)
        {
            _orderService = orderService;
            _logger = logger;
            _mapper = mapper;
        }
        // GET: api/<OrdersController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<OrdersController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<OrdersController>
        [HttpPost]
        public async Task<ActionResult<Order>> Post([FromBody] OrderRequestDTO orderRequestDTO)
        {
            Order order = _mapper.Map<OrderRequestDTO, Order>(orderRequestDTO);
            Order newOrder = await _orderService.AddOrder(order);
            if (newOrder == null)
                return BadRequest();
            OrderResponseDTO orderResponseDTO = _mapper.Map<Order, OrderResponseDTO>(order);
            _logger.LogInformation($"Added order number: {order.Id}, by user number: {order.UserId} ");
            return CreatedAtAction(nameof(Get), new { id = orderResponseDTO.Id }, orderResponseDTO);

        }

        // PUT api/<OrdersController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<OrdersController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
