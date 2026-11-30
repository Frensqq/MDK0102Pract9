using ClassLibraryPractr9;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace TestForClassLibrary
{
    public class CoverageTest
    {
        
        [Theory]
        //Первые два теста не относятся к конструкции switch case 
        // Данные тесты проверяют что будет если в целом выполнение не дойдет до switch, 
        //Также это единтвенный вариант проверить возможно ли получить false при поиске курьера на автомобиле
        [InlineData(TransportType.Car, OrderStatus.Delivered, 5, 10, 3, false, 5.0, false)]
        [InlineData(TransportType.Car, OrderStatus.New, 11, 10, 3, false, 5.0, false)]

        // Foot условие order.DistanceKm > 3 || order.IsFragile 
        // A   B    a + b
        // F   F      F     пара1 пара 2
        // T   F      T     пара1       
        // F   T      T           пара 2
        // T   T      T
        // Итого 3 теста для Foot

        [InlineData(TransportType.Foot, OrderStatus.New, 5, 10, 3, false, 5.0, true)]       // не больше 3 и не хрупкий (F F)
        [InlineData(TransportType.Foot, OrderStatus.New, 5, 10, 4, false, 5.0, false)]      // больше 3 и не хрупкий (T F)
        [InlineData(TransportType.Foot, OrderStatus.New, 5, 10, 3, true, 5.0, false)]       // не больше 3 и хрупкий (F T)

        // Bike условие order.IsFragile && (courier.Rating < 4.5 || order.DistanceKm > 15)
        // A   B   С   a ^ (b + c)
        // F   F   F       F
        // F   F   T       F     пара 1
        // F   T   F       F    
        // F   T   T       F   
        // T   F   F       F     пара 3 пара 2
        // T   F   T       T     пара 1 пара 3
        // T   T   F       T     пара 2
        // T   T   T       T     
        // Итого 4 теста для Bike

        [InlineData(TransportType.Bike, OrderStatus.New, 5, 10, 16, false, 4.6, true)]    // не хрупкий рейтинг >= 4.5 расстояние > 15 (F  F  T)
        [InlineData(TransportType.Bike, OrderStatus.New, 5, 10, 14, true, 4.6, true)]     // хрупкий рейтинг >= 4.5 расстояние <= 15 (T  F  F)
        [InlineData(TransportType.Bike, OrderStatus.New, 5, 10, 16, true, 4.6, false)]    // хрупкий рейтинг >= 4.5 расстояние > 15 (T  F  T)
        [InlineData(TransportType.Bike, OrderStatus.New, 5, 10, 14, true, 4.4, false)]    // хрупкий рейтинг < 4.5 расстояние <= 15 (T  T  F)

        //Car берет любые заказы, тоесть проходит если условие (order.Status != OrderStatus.New || order.WeightKg > courier.MaxWeightKg) то возвращается true
        // данное условие проверено в первых двух тестах, поэтому для Car достаточно одного теста, который проверяет что заказ назначается
        [InlineData(TransportType.Car, OrderStatus.New, 5, 10, 100, true, 1.0, true)]

        public void CanAssignOrder_Test(
            TransportType transport,
            OrderStatus status,
            double weight,
            double maxWeight,
            double distance,
            bool isFragile,
            double rating,
            bool expected
            )
        {
            var courier = new Courier("Courier", maxWeight, transport, rating);
            var order = new Order("id", weight, distance, isFragile);
            order.Status = status;

            var service = new LogisticsService();

            bool result = service.CanAssignOrder(courier, order);

            Assert.Equal(expected, result);
        }
    }
}


