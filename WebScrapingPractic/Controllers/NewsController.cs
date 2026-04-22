using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebScrapingPractic.Models;
using WebScrapingPractic.Repositories;
using WebScrapingPractic.Services;

namespace WebScrapingPractic.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewsController : ControllerBase
    {
        protected readonly INewsRepository _newsRepository;
        protected readonly ScrapeService _scrapeService;

        public NewsController(INewsRepository newsRepository, ScrapeService scrapeService)
        {
            _newsRepository = newsRepository;
            _scrapeService = scrapeService;
        }

        [HttpPost("scrape")]
        public async Task<IActionResult> Scrape()
        {
            var news = await _scrapeService.ScrapeNews();
            await _newsRepository.InsertNews(news);
            return Ok(news);
        }
        [HttpGet("getallnews")]
        public async Task<IActionResult> GetAllNews()
        {
            var news = await _newsRepository.GetAllNews();
            return Ok(news);


        }
    }
}
