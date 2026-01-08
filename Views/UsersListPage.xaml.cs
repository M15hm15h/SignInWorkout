using SignInWorkout.ViewModels;

namespace SignInWorkout.Views;

public partial class UsersListPage : ContentPage
{
	public UsersListPage()
	{
		InitializeComponent();
		BindingContext = new ViewModels.UsersListViewModel();
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        // Optionally, you can call a method to load data when the page appears
        if (BindingContext is UsersListViewModel viewModel)
        {

            viewModel.GetAllUsersCommand?.Execute(null);

        }
    }
}