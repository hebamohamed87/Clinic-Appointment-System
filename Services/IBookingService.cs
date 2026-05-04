using SmartBookingSystem.DTos;

namespace SmartBookingSystem.Services
{
    public interface IBookingService
    {
        Task<object>createbooking(BookingDTo dTo);
        List<SoltDto>GetAvailableSlots(int doctorid,DateTime date);
    }
}
