using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginBaseApp.Models;


public class Team
{
  [PrimaryKey]
  public int Id { get; set; }
 
  public  string Name { get; set; }
  public string Specialty { get; set; }

  [Ignore]
  public List<User> Members { get; set; } = new List<User>();
}
