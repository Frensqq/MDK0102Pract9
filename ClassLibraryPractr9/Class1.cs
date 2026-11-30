namespace ClassLibraryPractr9
{
    
        public enum OrderStatus
        {
            New,
            InTransit,
            Delivered,
            Canceled
        }

        // перечисление типов курьеров
        public enum TransportType
        {
            Foot,
            Bike,
            Car
        }

    public class Order
    {
        public string Id { get; set; }
        public double WeightKg { get; set; }
        public double DistanceKm { get; set; }
        public bool IsFragile { get; set; }
        public bool IsExpress { get; set; }
        public OrderStatus Status { get; set; }

        public Order(string id, double weightKg, double distanceKm, bool isFragile = false, bool isExpress = false)
        {
            Id = id;
            WeightKg = weightKg;
            DistanceKm = distanceKm;
            IsFragile = isFragile;
            IsExpress = isExpress;
            Status = OrderStatus.New; // по умолчанию новый
        }
    }


    public class Courier
    {
        public string Name { get; set; }
        public double MaxWeightKg { get; set; }
        public TransportType Transport { get; set; }
        public double Rating { get; set; }

        public Courier(string name, double maxWeightKg, TransportType transport, double rating)
        {
            Name = name;
            MaxWeightKg = maxWeightKg;
            Transport = transport;
            Rating = rating;
        }
    }

    public class LogisticsService
    {
        // Метод 1: Расчет стоимости заказа
        public double CalculateDeliveryCost(Order order)
        {
            // Базовая ставка
            double cost = 200 + order.DistanceKm * 30;

            // наценка за вес
            if (order.WeightKg > 20)
            {
                cost += 1000;
            }
            else if (order.WeightKg >= 5)
            {
                cost += 300;
            }

            // хрупкость + расстояние
            if (order.IsFragile)
            {
                if (order.DistanceKm > 10)
                    cost += 500;
                else
                    cost += 200;
            }

            // срочность + тяжелый вес
            if (order.IsExpress)
            {
                if (order.WeightKg > 20)
                    cost *= 1.8;
                else
                    cost *= 1.5;
            }

            // скидка для легких обычных посылок
            if (!order.IsExpress && !order.IsFragile && order.WeightKg < 2)
            {
                cost *= 0.85; // Скидка 15%
            }

            return Math.Round(cost, 2);
        }

        // Метод 2: Может ли курьер взять заказ
        public bool CanAssignOrder(Courier courier, Order order)
        {
            // Если статус заказа не New или  вес заказа превышает допустимый
            if (order.Status != OrderStatus.New || order.WeightKg > courier.MaxWeightKg)
            {
                return false;
            }

            // Проверка условий различных видов курьеров
            switch (courier.Transport)
            {
                case TransportType.Foot:
                    // Пеший не берет дальше 3 км или хрупкое
                    if (order.DistanceKm > 3 || order.IsFragile)
                        return false;
                    break;

                case TransportType.Bike:
                    // Вело берет хрупкое только при рейтинге >= 4.5 и дистанции <= 15 км
                    if (order.IsFragile && (courier.Rating < 4.5 || order.DistanceKm > 15))
                        return false;
                    break;

                case TransportType.Car:
                    // Авто берет всё, что прошло проверку по весу
                    return true;
            }

            return true;
        }

        // Метод 3: Поиск оптимального курьера
        public Courier? FindBestCourier(Order order, List<Courier> couriers)
        {
            Courier? bestCourier = null;

            foreach (Courier courier in couriers)
            {
                // Пропуск курьеров, которые не смогут взять заказ
                if (!CanAssignOrder(courier, order))
                    continue;

                // Запоминаем первого подходящего курьера
                if (bestCourier == null)
                {
                    bestCourier = courier;
                    continue;
                }

                // Сравниваем по рейтингу, а при равенстве — по меньшей грузоподъемности
                if (courier.Rating > bestCourier.Rating)
                {
                    bestCourier = courier;
                }
                else if (courier.Rating == bestCourier.Rating && courier.MaxWeightKg < bestCourier.MaxWeightKg)
                {
                    bestCourier = courier;
                }
            }

            return bestCourier;
        }
    }

}
