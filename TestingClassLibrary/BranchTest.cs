using ClassLibraryPractr9;

namespace TestForClassLibrary
{
    public class BranchTest
    {
        
        [Theory]
        [InlineData(21.0, 11.0, true, true, 3654.0)]
        [InlineData(5.0, 9.0, true, true, 1455.0)]   
        [InlineData(1.0, 10.0, false, false, 425.0)] 

        public void CalculateDeliveryCost_AllBranches(
            double weight,
            double distance,
            bool isFragile,
            bool isExpress,
            double expected)
        {
            var library = new LogisticsService();

            var order = new Order(
                "0",
                weight,
                distance,
                isFragile,
                isExpress
            );

            double result = library.CalculateDeliveryCost(order);

            Assert.Equal(expected, result);
        }
    }
}
