using LoginBaseApp.Models;
using LoginBaseApp.Models.DTOS;
using SQLite;
using SQLiteNetExtensionsAsync.Extensions;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WorkTools = LoginBaseApp.Models.WorkTools;

namespace LoginBaseApp.Service
{
  public class SQLitetService : IApplicationService
  {
    const string DB_NAME = "LoginBaseApp1.db3";
    List<User> users = new List<User>();
    List<WorkTools> tools = new List<WorkTools>();
    List<Team> teams = new List<Team>();
    User loginUser;

    public const SQLite.SQLiteOpenFlags FLAGS =
      SQLite.SQLiteOpenFlags.ReadWrite |
      SQLite.SQLiteOpenFlags.Create |
      SQLite.SQLiteOpenFlags.SharedCache;

    string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, DB_NAME);

    SQLiteAsyncConnection dbConn;


    public async Task LoadSampleDataAsync()
    {
      List<UserDTO> tmpusers = new List<UserDTO>();
      List<WorkTools> tmpWorkTools = new List<WorkTools>();
      List<TeamDTO> tmpTeams = new List<TeamDTO>();
      tmpWorkTools.Add(new WorkTools() { Id = 1, ToolName = "מעדר", Picture = "Tools\\mader.jpeg" });
      tmpWorkTools.Add(new WorkTools() { Id = 2, ToolName = "מגרפה", Picture = "Tools\\magrefa.jpeg" });
      tmpWorkTools.Add(new WorkTools() { Id = 3, ToolName = "מקדחה", Picture = "Tools\\makdeha.jpeg" });
      tmpWorkTools.Add(new WorkTools() { Id = 4, ToolName = "מסור", Picture = "Tools\\masor.jpeg" });
      tmpWorkTools.Add(new WorkTools() { Id = 5, ToolName = "מברג", Picture = "Tools\\mavreg.png" });
      tmpWorkTools.Add(new WorkTools() { Id = 6, ToolName = "סולם", Picture = "Tools\\solam.jpeg" });
      tmpWorkTools.Add(new WorkTools() { Id = 7, ToolName = "פטיש", Picture = "Tools\\patish.jpeg" });

      User u1 = new User { Id = 1, Username = "admin", Password = "admin", Address = "הרצל 8 נהריה", Email = "ad@ad.com", FullName = "רוני דופמין", PhoneNumber = "972-33-22-1111", BirthDate = new DateTime(1945, 8, 22), IsAdmin = true, Avatar = "Icons\\man.png", Tools = tmpWorkTools[1] };
      tmpusers.Add(new UserDTO(u1));
      User u2 = new User { Id = 2, Username = "user1", Password = "password1", Address = "הרצוג 5 ירושלים", Email = "usr1@gmail.com", FullName = "לואי ארמסטרונג", PhoneNumber = "972-33-22-2211", BirthDate = new DateTime(1985, 8, 19), IsAdmin = false, Avatar = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQDJJyrR6i2ot7Gl2AIoOSE8PeF4FKCwtLXOi0pigFLjq-iHe9x1z4FpQ01pCec5SUVcec&usqp=CAU", Tools = tmpWorkTools[6] };
      tmpusers.Add(new UserDTO(u2 ));
      tmpusers.Add(new UserDTO(new User { Id = 3, Username = "user2", Password = "password2", Address = "תל אביב 15 אילת", Email = "usr2@gmail.com", FullName = "טראמפ", PhoneNumber = "888-33-22-2221", BirthDate = new DateTime(1915, 4, 7), IsAdmin = false, Avatar = "https://assets.vogue.com/photos/603970803d808cc9eac3bdda/4:3/w_2160,h_1620,c_limit/GettyImages-104476113%20(1).jpg", Tools = tmpWorkTools[5] }) );
      tmpusers.Add(new UserDTO(new User { Id = 4, Username = "user3", Password = "password3", Address = "תל אביב 15 אילת", Email = "usr3@gmail.com", FullName = "קנדי", PhoneNumber = "111-33-2232221", BirthDate = new DateTime(1921, 8, 19), IsAdmin = false, Avatar = "https://encrypted-tbn2.gstatic.com/images?q=tbn:ANd9GcQlVZWAjzznqC7LiR8KeHVZhXXlRaJP8vA9NRKQQLW7yBnqtUtcSuoX-k3qXihIcqAnbSrBucuoDLa2tSUsmM49NfPoV4oPYaElMB0BVTw", Tools = tmpWorkTools[4] }) );
      tmpusers.Add(new UserDTO(new User { Id = 5, Username = "user4", Password = "password4", Address = "תל אביב 15 אילת", Email = "usr4@gmail.com", FullName = "שמיר", PhoneNumber = "050-999-333", BirthDate = new DateTime(1930, 8, 19), IsAdmin = false, Avatar = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRyB_I7Y5yX4ecEP5b3veI0RZUPFKFhhVXR_A&s", Tools = tmpWorkTools[5] }) );
      tmpusers.Add(new UserDTO(new User { Id = 6, Username = "user5", Password = "password5", Address = "תל אביב 15 אילת", Email = "usr5@gmail.com", FullName = "בגין", PhoneNumber = "050-999-333", BirthDate = new DateTime(1926, 8, 19), IsAdmin = false, Avatar = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcS1DavBc1KsQrQ4aZyhrPMObcZFGQDZLwLOKTKVxwcGkk1cV4M5RgRedvLKoWwsvNSX-HY&usqp=CAU", Tools = tmpWorkTools[5] }) );
      tmpusers.Add(new UserDTO(new User { Id = 7, Username = "user6", Password = "password6", Address = "תל אביב 15 אילת", Email = "usr6@gmail.com", FullName = "רבין", PhoneNumber = "050-999-333", BirthDate = new DateTime(2001, 8, 19), IsAdmin = false, Avatar = "https://t3.gstatic.com/images?q=tbn:ANd9GcT22mKB1nwyDeqqsAsA23Bf2q7JWgHjvwdhvg3ygLjYJ6KF058arg", Tools = tmpWorkTools[5] }) );
      tmpusers.Add(new UserDTO(new User { Id = 8, Username = "user7", Password = "password7", Address = "תל אביב 15 אילת", Email = "usr7@gmail.com", FullName = "בן גוריון", PhoneNumber = "050-999-333", BirthDate = new DateTime(1920, 8, 19), IsAdmin = false, Avatar = "https://encrypted-tbn0.gstatic.com/licensed-image?q=tbn:ANd9GcQuewH4ABkrEpKj0SJwT4pIGw828sQTNTcbpPvChwEgrpfqptmgpDcD9CNxGanyUvKgmESao2mCvf9fl7k", Tools = tmpWorkTools[5] }) );
     

      Team team = new Team { Id=1,Name= "Generic Name", Members = new List<User>() { u1, u2 } };
      tmpTeams.Add(new TeamDTO(team));

      await Init();

      try
      {
        await dbConn.DeleteAllAsync<UserDTO>();
        await dbConn.DeleteAllAsync<WorkTools>();
        await dbConn.DeleteAllAsync<TeamDTO>();

      }
      catch (Exception ex)
      {
        throw ex;
      }

      try
      {
        if ((await dbConn.Table<WorkTools>().CountAsync()) == 0)
        {
          await dbConn.InsertAllAsync(tmpWorkTools);
        }
        if ((await dbConn.Table<UserDTO>().CountAsync()) == 0)
        {
          await dbConn.InsertAllAsync(tmpusers);
        }
        if ((await dbConn.Table<TeamDTO>().CountAsync()) == 0)
        {
          await dbConn.InsertAllAsync(tmpTeams);
        }
        // TESTING
        var tools = await dbConn.GetAllWithChildrenAsync<WorkTools>();
        var usersDTO = await dbConn.GetAllWithChildrenAsync<UserDTO>();
        var teamsDTO = await dbConn.GetAllWithChildrenAsync<TeamDTO>();

        // TEST Users
        List<User> debugUsers = new List<User>();
        foreach (var u in usersDTO)
        {
          debugUsers.Add(u.ToUser(tools));
        }
        //TEST Teams
        List<Team> debugTeams = new List<Team>();
        foreach (var b in teamsDTO)
        {
          debugTeams.Add(b.ToTeam(debugUsers));
        }
        Console.WriteLine("Initial Data Inserted");
      }
      catch (Exception ex)
      {
       
        throw ex;
      
      }
      
    }


    private async Task Init()//Lazy loading of the database
    {
      //->>>>>>>>>>>>>>>>>>>> TODO for debugging only - add remarks
      if (dbConn is not null)
        return;
      try
      {
        dbConn = new SQLiteAsyncConnection(DatabasePath, FLAGS);
        
        await dbConn.CreateTableAsync<UserDTO>();
        await dbConn.CreateTableAsync<WorkTools>();
        await dbConn.CreateTableAsync<TeamDTO>();

      }
      catch (Exception ex)
      {
        Console.WriteLine(ex.ToString());
        throw ex;
      }
      finally{
        // TESTING

      }
    }

    public async Task<bool> AddUser(User user)
    {
      try
      {
        await Init();
        await dbConn.InsertAsync(new UserDTO(user));
        return true;
      }
      catch (Exception ex)
      {

        throw ex;
      }
     
    }

    public async Task<bool> DeleteUser(User user)
    {
      await Init();
      try
      {
        int userIdToBeErased = user.Id;
        await dbConn.DeleteAsync(new UserDTO(user));
        var teams = await dbConn.Table<TeamDTO>().ToListAsync();

        foreach (var band in teams)
        {
          if (band.MemberIds.Contains(userIdToBeErased))
          {
            band.MemberIds.Remove(userIdToBeErased);
            await dbConn.UpdateAsync(band);
          }
        }
        return true;
      }
      catch (Exception ex)
      {
        return false;
      }
      throw new NotImplementedException();
    }

    public async Task<Team> GetTeam()
    {
      try
      {
        await Init();
        var bandDTOs = await dbConn.GetAllWithChildrenAsync<TeamDTO>();
        teams = new List<Team>();
        foreach (var b in bandDTOs)
        {
          teams.Add(b.ToTeam(users));
        }
        return teams[0];
      }
      catch (Exception ex)
      {
        return new List<Team>()[0];
      }
      return new List<Team>()[0];
    }

    public List<User> GetCashedUsers()
    {
      return users;
    }

    public async Task<List<WorkTools>> GetInstuments()
    {
      if (tools.Count > 0)
        return tools; // Return cached tools if available
      try
      {
        await Init();
        var tools = await dbConn.GetAllWithChildrenAsync<WorkTools>();
        return tools;
      }
      catch (Exception ex)
      {
        return new List<WorkTools>();
      }
      return new List<WorkTools>();
    }

    public User GetLoginUser()
    {
      return loginUser;
    }

    public async Task<List<User>> GetUsers()
    {
      try
      {
        await Init();
        tools = await dbConn.GetAllWithChildrenAsync<WorkTools>();
        var usersDTO = await dbConn.GetAllWithChildrenAsync<UserDTO>();
        List<User> tmpusers = new List<User>();
        users = new List<User>();
        foreach (var u in usersDTO)
        {
          tmpusers.Add(u.ToUser(tools));
        }
        users = tmpusers;//This is the cached users
        return users;
      }
      catch (Exception ex)
      {
        return new List<User>();
      }
      return new List<User>();
    }

    public async Task<bool> Login(string username, string password)
    {
      await Init();
      try
      {
        var usersDTO = await dbConn.Table<UserDTO>()
        .Where(u => u.Username == username && u.Password == password)
        .FirstOrDefaultAsync();
        var tools = await dbConn.GetAllWithChildrenAsync<WorkTools>();
        loginUser = usersDTO.ToUser(tools);
        return true;


        if (usersDTO == null)
          return false;

      }
      catch (Exception ex)
      {

        throw ex;
      }
    }

    public async Task<bool> Register(string username, string password, string fullName, string address, string email, string phoneNumber, DateTime birthDate, bool isAdmin)
    {
      await Init(); // 👈 Lazy-load the database before proceeding


      // For example:
      var newUser = new User
      {
        Username = username,
        Password = password,
        FullName = fullName,
        Address = address,
        Email = email,
        PhoneNumber = phoneNumber,
        BirthDate = birthDate,
        IsAdmin = isAdmin
      };

      try
      {
        await Init();
        await dbConn.InsertAsync(new UserDTO(newUser));
        return true;

       
      }
      catch (Exception ex)
      {
        // Handle or log the error
        return false;
      }
    }

    public async Task<bool> SaveTeam(Team team)
    {
      TeamDTO teamDTO = new TeamDTO(team);
      try
      {
        await Init();
        await dbConn.UpdateAsync(teamDTO);
      }
      catch (Exception ex)
      {

        throw ex;
      }
      
      return true;
    }

    public async Task<bool> UpdateUser(User user)
    {
      await Init();
      try
      {
        await dbConn.UpdateAsync(new UserDTO(user));
        return true;
      }
      catch (Exception)
      {

        throw;
      }
      

    }

    public async Task InitializeAsync()
    {
      await Init();
      throw new NotImplementedException();
    }
  }
}
