using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginBaseApp.Models;

[SQLite.Table("WorkToolsTbl")]//לא חייבים להגדיר את השם של הטבלה, אם לא נכתוב הוא ישתמש בשם של המחלקה
public class WorkTools
    {
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  
      public  string ToolName { get; set; }

  
      public string? Picture { get; set; }

    }
