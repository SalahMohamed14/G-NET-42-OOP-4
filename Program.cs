namespace G_NET_42_OOP_4
{
    internal class Program
    {
        #region Part01
            #region Q1: Static Binding vs Dynamic Binding

            // Static Binding (Early Binding):
            // - Happens at Compile Time
            // - The method to be called is decided before execution
            // - Used with: static, private, sealed methods
            // - Faster performance

            // Dynamic Binding (Late Binding):
            // - Happens at Run Time
            // - The method call is resolved based on the actual object type
            // - Used with: virtual and override
            // - Enables polymorphism

            #endregion


            #region Q2: Method Overloading vs Method Overriding

            // Method Overloading:
            // - Same method name, different parameters (type/number)
            // - Happens in the same class
            // - Compile Time
            // - Example: SetPrice(decimal price) and SetPrice(decimal base, decimal multiplier)

            // Method Overriding:
            // - Redefining a method from base class in derived class
            // - Same name and same signature
            // - Happens between parent and child classes
            // - Run Time (Dynamic Binding)

            #endregion


            #region Q3: Keywords used in Method Overriding

            // virtual:
            // - Allows a method to be overridden in a derived class

            // override:
            // - Provides a new implementation for a virtual method in the child class

            // abstract:
            // - Declares a method without implementation
            // - Must be overridden in derived classes

            // sealed:
            // - Prevents further overriding of a method

            #endregion
        #endregion
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema();
            cinema.Open();

            StandardTicket s = new StandardTicket
            {
                TicketId = 1,
                MovieName = "Avengers",
                SeatNumber = 10
            };

            VIPTicket v = new VIPTicket
            {
                TicketId = 2,
                MovieName = "Batman",
                LoungeAccess = true,
                ServiceFee = 50
            };

            IMAXTicket i = new IMAXTicket
            {
                TicketId = 3,
                MovieName = "Avatar",
                Is3D = true
            };

            // Test Overloading
            s.SetPrice(100);
            v.SetPrice(100, 1.5m);
            i.SetPrice(200);

            cinema.AddTicket(s);
            cinema.AddTicket(v);
            cinema.AddTicket(i);

            cinema.PrintAllTickets();

            Cinema.ProcessTicket(v);

            cinema.Close();
        }
    }
}
