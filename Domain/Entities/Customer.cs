namespace LojaAPI.Domain.Entities;

using LojaAPI.Domain.ValueObjects;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public Address Address { get; set; }

    public Customer() { } // necessário para o ModelBinder do ASP.NET
}