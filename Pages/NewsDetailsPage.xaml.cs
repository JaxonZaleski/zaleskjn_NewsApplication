namespace NewsApplication.Pages;

public partial class NewsDetailsPage : ContentPage
{
	string SelectedTitle = "";
	public NewsDetailsPage(string selectedTitle)
	{
		InitializeComponent();

		SelectedTitle = selectedTitle;
	}
}