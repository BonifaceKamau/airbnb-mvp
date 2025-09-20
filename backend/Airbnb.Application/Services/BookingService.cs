using Airbnb.Application.Interfaces;
using Airbnb.Contracts.Models;
using Airbnb.Domain.Repositories;

namespace Airbnb.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly IPropertyRepository _propertyRepository;

        public BookingService(IBookingRepository bookingRepository, IPropertyRepository propertyRepository)
        {
            _bookingRepository = bookingRepository;
            _propertyRepository = propertyRepository;
        }

        public Task<BookingResponse> CreateBookingAsync(CreateBookingRequest request, string userId)
        {
            throw new NotImplementedException();
        }

        public Task<BookingResponse> GetBookingByIdAsync(int bookingId)
        {
            throw new NotImplementedException();
        }

        public Task<List<BookingResponse>> GetUserBookingsAsync(string userId)
        {
            throw new NotImplementedException();
        }

        public Task<List<BookingResponse>> GetOwnerBookingsAsync(string ownerId)
        {
            throw new NotImplementedException();
        }

        public Task<BookingResponse> UpdateBookingAsync(int bookingId, UpdateBookingRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<bool> CancelBookingAsync(int bookingId)
        {
            throw new NotImplementedException();
        }

        public Task<decimal> CalculateTotalPriceAsync(int propertyId, DateTime startDate, DateTime endDate)
        {
            throw new NotImplementedException();
        }

        public Task<bool> IsPropertyAvailableAsync(int propertyId, DateTime startDate, DateTime endDate)
        {
            throw new NotImplementedException();
        }
    }
}