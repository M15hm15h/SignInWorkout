using SignInWorkout.Models;
using SignInWorkout.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignInWorkout.ViewModels
{
    public class UsersListViewModel : ViewModelBase
    {
        #region Fields
        private string? _searchText; //Text entered in the search bar
        private List<User> _allUsers; //List of users to be displayed
        DBMockup _db;
        #endregion

        #region Properties
        public string? SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged();
                    ClearFilterCommand?.ChangeCanExecute();
                }
            }
        }
        public ObservableCollection<User> AllUsers { get; set; }

        #endregion

        #region Commands
        public Command? SearchCommand { get; }
        public Command? ClearFilterCommand { get; }
        public Command? GetAllUsersCommand
        {
            get
            {
                return new Command(() =>
                {
                    // This command can be used to fetch all users from the database
                    // For example, it could be bound to a button to refresh the user list
                    _allUsers = _db.Users;
                    AllUsers.Clear(); // Clear the existing collection
                    foreach (var user in _allUsers)
                    {
                        AllUsers.Add(user); // Add each user to the ObservableCollection
                    }
                });
            }
        }
        #endregion

         
        public UsersListViewModel()
        {
            _db = new DBMockup();
            AllUsers = new();
            //Initialize properties and commands here
            SearchCommand = new Command(OnSearch);
            ClearFilterCommand = new Command(ClearFilter,() => string.IsNullOrEmpty(SearchText));
        }
        private void ClearFilter()
        {

            throw new NotImplementedException();

        }
        private void OnSearch()
        {

            throw new NotImplementedException();

        }
    }
}
