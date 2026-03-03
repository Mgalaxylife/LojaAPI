using LojaAPI.Domain.Entities;
using LojaAPI.Domain.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LojaAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomerController : ControllerBase
{
    private readonly ICustomerRepository _repo;

    public CustomerController(ICustomerRepository repo)
    {
        _repo = repo;
    }

    // GET /api/customer
    [HttpGet]
    public IActionResult GetAll()
    {
        var customers = _repo.GetAll();
        if (!customers.Any())
        {
            return Ok(new
            {
                message = "Nenhum cliente cadastrado."
            });
        }

        return Ok(customers);
    }

    // GET /api/customer/{id}
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var customer = _repo.GetById(id);
        if (customer == null)
        {
            var problem = new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.5",
                Title = "Cliente não encontrado",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Cliente com ID {id} não existe na base.",
                Instance = HttpContext.Request.Path
            };
            return NotFound(problem);
        }

        return Ok(customer);
    }

    // POST /api/customer
    [HttpPost]
    public IActionResult Create(Customer customer)
    {
        _repo.Add(customer);
        return CreatedAtAction(
            nameof(GetById),
            new { id = customer.Id },
            new
            {
                message = "Cliente criado com sucesso!",
                customer
            });
    }

    // PUT /api/customer/{id} – Atualizar cliente
    [HttpPut("{id}")]
    public IActionResult Update(int id, Customer updatedCustomer)
    {
        var existing = _repo.GetById(id);
        if (existing == null)
        {
            return NotFound(new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.5",
                Title = "Cliente não encontrado",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Não foi possível atualizar. Cliente com ID {id} não existe.",
                Instance = HttpContext.Request.Path
            });
        }

        updatedCustomer.Id = id;
        _repo.Update(updatedCustomer);

        return Ok(new
        {
            message = $"Cliente com ID {id} atualizado com sucesso.",
            updatedCustomer
        });
    }

    // DELETE /api/customer/{id} – Excluir cliente
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var existing = _repo.GetById(id);
        if (existing == null)
        {
            return NotFound(new ProblemDetails
            {
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.5",
                Title = "Cliente não encontrado",
                Status = StatusCodes.Status404NotFound,
                Detail = $"Não foi possível excluir. Cliente com ID {id} não existe.",
                Instance = HttpContext.Request.Path
            });
        }

        _repo.Delete(id);
        return Ok(new
        {
            message = $"Cliente com ID {id} removido com sucesso."
        });
    }
}