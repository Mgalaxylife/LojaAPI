using LojaAPI.Domain.Entities;
using LojaAPI.Domain.Repositories;

namespace LojaAPI.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly List<Customer> _customers = new();
    private int _idCounter = 1;

    public IEnumerable<Customer> GetAll() => _customers;

    public Customer? GetById(int id) => _customers.FirstOrDefault(c => c.Id == id);

    public Customer Add(Customer customer)
    {
        customer.Id = _idCounter++;
        _customers.Add(customer);
        return customer;
    }

    public void Update(Customer customer)
    {
        var existing = GetById(customer.Id);
        if (existing == null) return;

        existing.Name = customer.Name;
        existing.Email = customer.Email;
        existing.Address = customer.Address;
    }

    public void Delete(int id)
    {
        var existing = GetById(id);
        if (existing != null)
            _customers.Remove(existing);
    }
}