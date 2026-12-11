using InternalOrderManagement.Models;

namespace InternalOrderManagement.Data;

public static class DbInitializer
{
    public static void Seed(ApplicationDbContext context)
    {
        if (!context.Departments.Any())
        {
            context.Departments.AddRange(
                new Department { Name = "Fertigung" },
                new Department { Name = "Einkauf" },
                new Department { Name = "IT" },
                new Department { Name = "Vertrieb" }
            );
            context.SaveChanges();
        }

        // 2) Status
        if (!context.OrderStatuses.Any())
        {
            context.OrderStatuses.AddRange(
                new OrderStatus { StatusName = "Neu" },
                new OrderStatus { StatusName = "In Bearbeitung" },
                new OrderStatus { StatusName = "Bestellt" },
                new OrderStatus { StatusName = "Erledigt" }
            );
            context.SaveChanges();
        }

        // 3) Beispiel-Aufträge
        if (!context.Orders.Any())
        {
            var dep = context.Departments.First();
            var statusNeu = context.OrderStatuses.First(s => s.StatusName == "Neu");

            var orders = new List<Order>
            {
                new Order
                {
                    DepartmentId = dep.Id,
                    ContactPerson = "Max Mustermann",
                    ItemName = "Beispielartikel",
                    Quantity = 5,
                    RequestedDeliveryDate = DateTime.Today.AddDays(3),
                    StatusId = statusNeu.Id,
                    Notes = "Seed-Daten"
                }
            };

            context.Orders.AddRange(orders);
            context.SaveChanges();

            foreach (var o in orders)
            {
                o.OrderNumber = $"{DateTime.Now.Year}-{o.Id:D4}";
            }
            context.SaveChanges();
        }
    }
}
