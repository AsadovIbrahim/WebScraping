using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using WebScrapingPractic.Models;

namespace WebScrapingPractic.Services
{
    public class ScrapeService
    {
        public async Task<ICollection<News>> ScrapeNews()
        {
            var options = new ChromeOptions();
            options.AddArgument("--start-maximized");

            var driver = new ChromeDriver(options);

            try
            {
                driver.Navigate().GoToUrl("https://birbank.az/news");

                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

                // xəbərlər yüklənənə qədər gözlə
                wait.Until(d => d.FindElements(By.CssSelector("ul[class*='news-list'] li")).Count > 0);

                var items = driver.FindElements(By.CssSelector("ul[class*='news-list'] li"));

                var list = new List<News>();

                foreach (var item in items)
                {
                    try
                    {
                        var linkElement = item.FindElement(By.TagName("a"));

                        var title = item.FindElement(By.CssSelector("p")).Text;
                        var dateText = item.FindElement(By.CssSelector("span")).Text;

                        // şəkil (2 img var, birincini götür)
                        var image = item.FindElements(By.TagName("img"))[0].GetAttribute("src");

                        var link = linkElement.GetAttribute("href");

                        list.Add(new News
                        {
                            Title = title,
                            Date = DateTime.Parse(dateText),
                            ImageUrl = image,
                            Link = link,
                            CreatedAt = DateTime.Now
                        });
                    }
                    catch
                    {
                        // hansısa element tapılmasa skip
                    }
                }

                return list;
            }
            finally
            {
                driver.Quit();
            }
            
        }
    }
}