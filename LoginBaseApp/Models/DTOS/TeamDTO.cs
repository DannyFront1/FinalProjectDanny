using SQLite;

namespace LoginBaseApp.Models.DTOS
{
  public class TeamDTO
  {
    [PrimaryKey]
    [AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; }

    // Serialized!!!!!
    public string TeamMemberIdsSerialized { get; set; }

    // Only for serialization purposes, not stored in the database!!!!!
    [Ignore]
    public List<int> MemberIds
    {
      get => TeamMemberIdsSerialized?.Split(',').Where(s => !string.IsNullOrWhiteSpace(s)).Select(int.Parse).ToList() ?? new List<int>();
      set => TeamMemberIdsSerialized = string.Join(",", value);
    }
    
    public TeamDTO() { }

    
    public TeamDTO(Team team)
    {
      Id = team.Id;
      Name = team.Name;
      MemberIds = team.Members.Select(i => i.Id).ToList();
    }

    public Team ToTeam(List<User> users)
    {
      Team team = new Team
      {
        Id = this.Id,
        Name = this.Name,
        Members = users.Where(u => this.MemberIds.Contains(u.Id)).ToList()
      };
      return team;
    }
  }
}
