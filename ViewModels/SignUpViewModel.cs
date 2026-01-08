using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using SignInWorkout.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SignInWorkout.ViewModels
{
    public class SignUpViewModel : ViewModelBase
    {
        private string? _firstName;
        private string? _lastName;
        private string? _userEmail;
        private string? _password;
        private string? _mobile;
        private bool _entryAsPassword;
        private string? _passwordIconCode;

        public string? FirstName
        {
            get => _firstName;
            set
            {
                if (_firstName != value)
                {
                    _firstName = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? UserEmail
        {
            get => _userEmail;
            set
            {
                if (_userEmail != value)
                {
                    _userEmail = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? UserPassword
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? UserMobile
        {
            get => _mobile;
            set
            {
                if (_mobile != value)
                {
                    _mobile = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool EntryAsPassword
        {
            get => _entryAsPassword;
            set
            {
                if (_entryAsPassword != value)
                {
                    _entryAsPassword = value;
                    OnPropertyChanged();
                }
            }
        }
        public string? PasswordIconCode
        {
            get => _passwordIconCode;
            set
            {
                if (_passwordIconCode != value)
                {
                    _passwordIconCode = value;
                    OnPropertyChanged();
                }
            }
        }
        public ICommand? ShowPasswordCommand { get; }
        public ICommand? SignUpCommand { get; }

        private void TogglePasswordButton_Clicked()
        {
            EntryAsPassword = !EntryAsPassword;
            if (EntryAsPassword)
                PasswordIconCode = FontHelper.CLOSED_EYE_ICON;
            else
                PasswordIconCode = FontHelper.OPEN_EYE_ICON;
        }

        private void SignUpButton_Clicked()
        {
            //Register user into DB
            //Save User to Current User
            //Go to Main Page

            //using CommunityToolkit.Maui.Alerts;
            var message = "Hello" + FirstName;
            Toast.Make(message, ToastDuration.Short, 14).Show();
        }
        private bool Validate()
        {
            var fnameOK = !string.IsNullOrEmpty(FirstName);
            var lnameOK = !string.IsNullOrEmpty(LastName);
            var emailOK = !string.IsNullOrEmpty(UserEmail);
            var passOK = string.IsNullOrEmpty(UserPassword) ? false : UserPassword.Length > 5;
            var mobileOK = string.IsNullOrEmpty(UserMobile) ? false : UserMobile.Length == 10;
            return fnameOK && lnameOK && emailOK && passOK && mobileOK;
        }
         public SignUpViewModel()
         {
            _entryAsPassword = true;
            _passwordIconCode = FontHelper.CLOSED_EYE_ICON;
            ShowPasswordCommand = new Command(TogglePasswordButton_Clicked);
            SignUpCommand = new Command(SignUpButton_Clicked, Validate);
         }
    }
}
