using HatDinhDuong.API.Models;

namespace HatDinhDuong.API.Services
{
    public interface IProductServices
    {
        Task<IEnumerable<products>> GetAllAsync();
        Task<products?> GetByIdAsync(int id);
        Task<products> CreateAsync(products model);
        Task<bool> UpdateAsync(int id, products model);
        Task<bool> SoftDeleteAsync(int id, string? deletedBy = null);
    }
}
