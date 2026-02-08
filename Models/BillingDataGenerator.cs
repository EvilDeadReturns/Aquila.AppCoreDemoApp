using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoApp.Models
{
    public static class BillingDataGenerator
    {
        public static async Task<List<BillingItem>> GenerateAsync()
        {
            await Task.Delay(1500); // simulate API

            return Enumerable.Range(1, 15000)
                .Select(i => new BillingItem
                {
                    Name = $"Product {i}",
                    Amount = i
                })
                .ToList();
        }
    }

}
