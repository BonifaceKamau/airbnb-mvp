using Airbnb.Application.Interfaces;
using Airbnb.Contracts.Models;
using Airbnb.Domain.Repositories;

namespace Airbnb.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IBookingRepository _bookingRepository;

        public PaymentService(IPaymentRepository paymentRepository, IBookingRepository bookingRepository)
        {
            _paymentRepository = paymentRepository;
            _bookingRepository = bookingRepository;
        }

        public Task<PaymentResponse> ProcessPaymentAsync(ProcessPaymentRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<PaymentResponse> GetPaymentByIdAsync(int paymentId)
        {
            throw new NotImplementedException();
        }

        public Task<List<PaymentResponse>> GetUserPaymentsAsync(string userId)
        {
            throw new NotImplementedException();
        }

        public Task<PaymentResponse> RefundPaymentAsync(int paymentId, decimal amount)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ValidatePaymentAsync(int bookingId)
        {
            throw new NotImplementedException();
        }
    }
}