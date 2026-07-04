using NewsApplication.Models;
using System.Diagnostics;

namespace NewsApplication.Pages;

public partial class NewsDetailsPage : ContentPage
{
	public List<Article> ArticleList;
	string SelectedTitle = "";
	public NewsDetailsPage(string selectedTitle, List<Article> articleList)
	{
		InitializeComponent();

		SelectedTitle = selectedTitle;
		ArticleList = articleList;
		ShowArticle();
	}

	public void ShowArticle()
	{
        if (ArticleList == null) return;
		var article = ArticleList.FirstOrDefault(a => a.Title == SelectedTitle);

		ImgArticle.Source = article.Image;
		LblTitle.Text = article.Title;
		LblContent.Text = article.Content;
		LblUrl.Text = article.Url;
    }
}