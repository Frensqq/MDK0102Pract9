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
        [InlineData(0, "")] //цикл не выполняется
        [InlineData(1, "")] //Будет проверен курьер (подходит или нет)
        [InlineData(3, "Курьер 3")] //Проверено на первый подходящий курьер, равный рейтинг и меньшая грузоподъёмность
        [InlineData(5, "Курьер 5")] //Проверка на что если рейтинг выше, а также невыполнение условий сравнения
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

            var testCouriers = couriers.GetRange(0, iterations); //определяет кол-во итераций тоесть сколько курьеров будет взято из листа для теста от 0-го до iterations

            var actual = service.FindBestCourier(order, testCouriers);

            Assert.Equal(expectedName, actual?.Name ?? "");
        }

    }
}