using System;
using System.Collections.Generic; 

namespace TaskTrackerApp
{
	  public class Task
	  {
        // private instance variables (Task Class main attributes)

        private int iTaskID;
        private string sTaskTitle;
        private int iPriority;
        private string sStatus;
        private DateTime dtDueDate;

         // public properties

         public string Title { get => sTaskTitle; set => sTaskTitle = value; }
         public string Status { get => sStatus; set => sStatus = value; }
         public int Priority { get => iPriority; set => iPriority = value; }
         public int ID { get => iTaskID; private set => iTaskID = value; }
         public DateTime DueDate { get => dtDueDate; set => dtDueDate = value; }
         


         
      }

	    

}
