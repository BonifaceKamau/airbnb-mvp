using Airbnb.Application.Interfaces;
using Airbnb.Contracts.Models;
using Airbnb.Domain.Repositories;

namespace Airbnb.Application.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly IPropertyRepository _propertyRepository;

        public PropertyService(IPropertyRepository propertyRepository)
        {
            _propertyRepository = propertyRepository;
        }

        public Task<PropertyResponse> CreatePropertyAsync(CreatePropertyRequest request, string ownerId)
        {
            throw new NotImplementedException();
        }

        public Task<PropertyResponse> UpdatePropertyAsync(int propertyId, UpdatePropertyRequest request, string ownerId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeletePropertyAsync(int propertyId, string ownerId)
        {
            throw new NotImplementedException();
        }

        public Task<PropertyResponse?> GetPropertyByIdAsync(int propertyId)
        {
            throw new NotImplementedException();
        }

        public Task<PropertyListResponse> ListPropertiesAsync(PropertySearchRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<List<PropertyResponse>> GetPropertiesByOwnerAsync(string ownerId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> IsPropertyAvailableAsync(int propertyId, DateTime startDate, DateTime endDate)
        {
            throw new NotImplementedException();
        }
    }
}