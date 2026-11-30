using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryPractr9;

namespace TestForClassLibrary
{
    public class LoopTesting
    {
        [Theory]
        [InlineData(0, "")]             //Цикл не выполняется
        [InlineData(2, "Курьер 2")]     //Курьер не подходит bestCourier == null courier.Rating == bestCourier.Rating courier.MaxWeightKg < bestCourier.MaxWeightKg
        [InlineData(5, "Курьер 5")]     //courier.Rating > bestCourier.Rating else if при равном рейтинге и неподходящем сравнении грузоподъёмности 
        public void FindBestCourier_LoopTesting(int iterations, string expectedName)
        {
            var service = new LogisticsService();
            var order = new Order("Order1", 5, 10);

            var couriers = new List<Courier>
            {
                new("Курьер 1", 3, TransportType.Car, 4.0),
                new("Курьер 2", 10, TransportType.Car, 4.0),
                new("Курьер 3", 5, TransportType.Car, 4.0),
                new("Курьер 4", 10, TransportType.Car, 4.0),
                new("Курьер 5", 15, TransportType.Car, 4.5)
             };

            var testCouriers = couriers.GetRange(0, iterations);

            var actual = service.FindBestCourier(order, testCouriers);

            Assert.Equal(expectedName, actual?.Name ?? "");
        }

    }
}