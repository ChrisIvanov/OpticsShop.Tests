using NUnit.Framework;
using OpticsShop.Tests.Support;
using OpticsShop.Tests.Support.OpticsShop.Tests.Support;
using TechTalk.SpecFlow;

namespace OpticsShop.Tests.Steps
{
    [Binding]
    public class AppointmentBookingSteps
    {
        private readonly AppointmentBookingContext _context;

        public AppointmentBookingSteps()
        {
            _context = new AppointmentBookingContext();
        }

        [Given("the user is authenticated")]
        public void GivenTheUserIsAuthenticated()
        {
            _context.IsAuthenticated = true;
        }

        [Given("the user is not authenticated")]
        public void GivenTheUserIsNotAuthenticated()
        {
            _context.IsAuthenticated = false;
        }

        [Given(@"today's date is (.*)")]
        public void GivenTodaysDateIs(string today)
        {
            _context.Today = DateOnly.Parse(today);
        }

        [When(@"the user books an appointment for (.*) at (.*)")]
        public void WhenTheUserBooksAnAppointmentForAt(string date, string time)
        {
            _context.BookingSucceeded = false;
            _context.ErrorMessage = string.Empty;

            if (!_context.IsAuthenticated)
            {
                _context.ErrorMessage = "User must be authenticated";
                return;
            }

            DateOnly appointmentDate = DateOnly.Parse(date);
            TimeOnly appointmentTime = TimeOnly.Parse(time);

            if (appointmentDate < _context.Today)
            {
                _context.ErrorMessage = "Appointment date cannot be in the past";
                return;
            }

            if (appointmentDate.DayOfWeek == DayOfWeek.Saturday ||
                appointmentDate.DayOfWeek == DayOfWeek.Sunday)
            {
                _context.ErrorMessage = "Appointments cannot be booked on weekends";
                return;
            }

            if (appointmentTime < new TimeOnly(10, 0) ||
                appointmentTime > new TimeOnly(14, 0))
            {
                _context.ErrorMessage = "Appointment time is outside working hours";
                return;
            }

            _context.BookingSucceeded = true;
        }

        [Then("the appointment booking should be successful")]
        public void ThenTheAppointmentBookingShouldBeSuccessful()
        {
            Assert.That(_context.BookingSucceeded, Is.True);
            Assert.That(_context.ErrorMessage, Is.Empty);
        }

        [Then(@"the appointment booking should fail with message ""(.*)""")]
        public void ThenTheAppointmentBookingShouldFailWithMessage(string expectedMessage)
        {
            Assert.That(_context.BookingSucceeded, Is.False);
            Assert.That(_context.ErrorMessage, Is.EqualTo(expectedMessage));
        }
    }
}