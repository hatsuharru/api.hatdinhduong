using HatDinhDuong.API.Models;

namespace HatDinhDuong.API.Services
{
    public interface IProductServices
    {
        Task<ServiceResult<IEnumerable<products>>> GetAllAsync();
        Task<ServiceResult<products?>> GetByIdAsync(int id);
        Task<ServiceResult<products>> CreateAsync(products model);
        Task<ServiceResult<bool>> UpdateAsync(int id, products model);
        Task<ServiceResult<bool>> SoftDeleteAsync(int id, string? deletedBy = null);
    }
}