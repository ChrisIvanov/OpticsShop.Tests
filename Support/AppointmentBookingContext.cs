namespace OpticsShop.Tests.Support
{
    namespace OpticsShop.Tests.Support
    {
        public class AppointmentBookingContext
        {
            public bool IsAuthenticated { get; set; }
            public DateOnly Today { get; set; }
            public bool BookingSucceeded { get; set; }
            public string ErrorMessage { get; set; } = string.Empty;
        }
    }
}
