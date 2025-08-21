using LoginBaseApp.Models;
using LoginBaseApp.Service;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace LoginBaseApp.ViewModels
{
    public class TeamsPageViewModel : ViewModelBase
    {
    IApplicationService serviceProvider;
    List<User> users;
    private ObservableCollection<User> _users;
    public ObservableCollection<User> Users
    {
      get => _users;
      set
      {
        _users = value;
        OnPropertyChanged(nameof(Users));
      }
    }

        private string teamName;
        public string TeamName
        {
            get { return teamName; }
            set
            {
                if (teamName != value && !string.IsNullOrEmpty(teamName))
                {
                    teamName = value;

                    OnPropertyChanged();
                    team.Name = teamName;
                }
            }
        }

        ObservableCollection<User> selectedUsers;
    public ObservableCollection<User> SelectedUsers
    {
      get { return selectedUsers; }
      set { selectedUsers = value;
        
      }
    }

    ObservableCollection<User> unselectedUsers;
    public ObservableCollection<User> UnselectedUsers
    {
      get { return unselectedUsers; }
      set { unselectedUsers = value;
    
      }
    }


    private Team team;
  

    
    private bool isLoading;

    public bool IsLoading
    {
      get { return isLoading; }
      set { isLoading = value; }
    }
    public ICommand LoadListCommand { get; }
    public ICommand AddUserCommand { get; }
    public ICommand RemoveUserCommand { get; }

    public TeamsPageViewModel(IApplicationService serviceProvider) 
    {
      this.serviceProvider = serviceProvider;
      Users = new();
      LoadListCommand = new Command(async () => await LoadList());
      AddUserCommand = new Command<User>((u) => AddUser(u));
      RemoveUserCommand = new Command<User>((u) => RemoveUser(u));

      LoadListCommand.Execute(null);
    }

    private void RemoveUser(User u)
    {
      SelectedUsers.Remove(u);
      UnselectedUsers.Add(u);
      Team b = new Team() { Id = team.Id, Name = team.Name, Members = SelectedUsers.ToList() };
      var tf = serviceProvider.SaveTeam(b);

    }

    private void AddUser(User u)
    {
      SelectedUsers.Add(u);
      UnselectedUsers.Remove(u);
      Team b = new Team() { Id = team.Id, Name = team.Name, Members = SelectedUsers.ToList() };
      var tf = serviceProvider.SaveTeam(b);
    }

    private async Task LoadList()
    {
      if (!IsLoading)
      {
        try
        {
          IsBusy = true;
          IsLoading = true;

          Users.Clear(); // Clear existing items

          var _tmpusers = await serviceProvider.GetUsers();
          Users = new ObservableCollection<User>(_tmpusers);
          team = await serviceProvider.GetTeam();
          UnselectedUsers = new();
          SelectedUsers = new();
          SelectedUsers = new ObservableCollection<User>(team.Members);
          var unselectedUsers = Users
        .Where(user => !SelectedUsers.Any(selected => selected.Username == user.Username))
        .ToList();

          UnselectedUsers = new ObservableCollection<User>(unselectedUsers);

          OnPropertyChanged(nameof(SelectedUsers));
          OnPropertyChanged(nameof(UnselectedUsers));



        }
        catch (Exception ex)
        {
          await App.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
          IsLoading = false;
          IsBusy = false;
        }
      }
    }
  }
}
