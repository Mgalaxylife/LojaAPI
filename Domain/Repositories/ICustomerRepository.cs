using LojaAPI.Domain.Entities;

namespace LojaAPI.Domain.Repositories;

public interface ICustomerRepository
{
    Customer Add(Customer customer);
    Customer? GetById(int id);
    IEnumerable<Customer> GetAll();
    void Update(Customer customer);
    void Delete(int id);
}