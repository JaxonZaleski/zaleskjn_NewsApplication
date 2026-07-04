using NewsApplication.Models;
using NewsApplication.Services;
using System.Diagnostics;

namespace NewsApplication.Pages;


public partial class NewsHomePage : ContentPage
{
    public List<Article> ArticleList = new List<Article>();
    public List<Category> CategoryList = new List<Category>()
    { 
        new Category(){Name = "World", ImageUrl = "world.png"},
        new Category(){Name = "Nation", ImageUrl = "nation.png"},
        new Category(){Name = "Business", ImageUrl = "business.png"},
        new Category(){Name = "Technology", ImageUrl = "technology.png"},
        new Category(){Name = "Entertainment", ImageUrl = "entertainment.png"},
        new Category(){Name = "Sports", ImageUrl = "sports.png"},
        new Category(){Name = "Science", ImageUrl = "science.png"},
        new Category(){Name = "Health", ImageUrl = "health.png"},
    };
    public NewsHomePage()
    {
        InitializeComponent();
        ArticleList = new List<Article>();
        CvCategories.ItemsSource = CategoryList;

        GetBreakingNews("World");
    }
    private async Task GetBreakingNews(string category)
    {
        var apiService = new ApiService();
        var newsResult = await apiService.GetNews(category.ToLower());

        ArticleList.Clear();
        foreach (var item in newsResult.Articles)
        {
            ArticleList.Add(item);
        }
        CvNews.ItemsSource = null;
        CvNews.ItemsSource = ArticleList;
    }

    async void ChangePreviews(object sender, SelectionChangedEventArgs e)
    {
        var selectedCategory = e.CurrentSelection.FirstOrDefault() as Category;

        if (selectedCategory == null) return;

        await GetBreakingNews(selectedCategory.Name);
        ((CollectionView)sender).SelectedItem = null;
    }

    async void ToDetailsPage(object sender, SelectionChangedEventArgs e)
    {
        var selectedArticle = e.CurrentSelection.FirstOrDefault() as Article;

        if (selectedArticle == null) return;
        string title = selectedArticle.Title;

        await Navigation.PushAsync(new NewsDetailsPage(title, ArticleList));
        ((CollectionView)sender).SelectedItem = null;
    }
}