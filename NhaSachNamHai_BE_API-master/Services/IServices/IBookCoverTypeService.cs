using NhaSachNamHai_BE_API.Helper;
using NhaSachNamHai_BE_API.Models.Dtos;
using NhaSachNamHai_BE_API.Models.Entities;

namespace NhaSachNamHai_BE_API.Services.IServices
{
    public interface IBookCoverTypeService
    {
        Task<ServiceResult> AddAsync(BookCoverTypeDto model);

        Task<ServiceResult> DeleteAsync(int id);
        Task<ServiceResult> GetAllAsync();
        Task<ServiceResult> GetByIdAsync(int id);
        Task<ServiceResult> UpdateAsync(BookCoverTypeDto model);
    }
}
