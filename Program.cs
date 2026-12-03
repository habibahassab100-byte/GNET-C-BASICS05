namespace GNET_C_BASICS05
{
    #region Question 1 
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
    }

    public class Customer
    {
        public string Name;
    } 
    #endregion

    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 1

            DeliveryAddress address1 = new DeliveryAddress();
            address1.City = "Cairo";

            DeliveryAddress address2 = address1;

            address2.City = "Alexandria";

            Console.WriteLine(address1.City);
            Console.WriteLine(address2.City);

            Customer customer1 = new Customer();
            customer1.Name = "Habiba";

            Customer customer2 = customer1;

            customer2.Name = "Sara";

            Console.WriteLine(customer1.Name);
            #endregion


        }
    }
}
