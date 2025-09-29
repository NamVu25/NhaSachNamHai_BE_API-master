using NhaSachNamHai_BE_API.Models.Dtos;

namespace NhaSachNamHai_BE_API.Services.CommonInterface
{
    public interface IGetByNameService
    {
        Task<ServiceResult> GetByNameAsync(string name, int? pageNumber = null, int? pageSize = null);
    }
}
