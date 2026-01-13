using HatDinhDuong.API.Models;

namespace HatDinhDuong.API.Services
{
    public interface ICategoryServices
    {
        Task<IEnumerable<categories>> GetAllAsync();
        Task<categories?> GetByIdAsync(int id);
        Task<categories> CreateAsync(categories model);
        Task<bool> UpdateAsync(int id, categories model);
        Task<bool> SoftDeleteAsync(int id, string? deletedBy = null);
    }
}
