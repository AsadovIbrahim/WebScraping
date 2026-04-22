using WebScrapingPractic.Models;

namespace WebScrapingPractic.Repositories
{
    public interface INewsRepository
    {
        Task InsertNews(IEnumerable<News> news);
        Task<ICollection<News>> GetAllNews();
    }
}
