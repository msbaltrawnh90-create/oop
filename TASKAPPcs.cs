

namespace OOP_ASIMANT
{
  public  class TASKAPP
    {
        public string titel { get; set; }
        public string description { get; set; }
        public string stute { get; set; }
        private DateOnly? _dueDate { get; set; }
        public DateOnly? dueDate
            
        {
            get
            {
                return _dueDate;
            }
            set
            {
                if (value < DateOnly.FromDateTime(DateTime.Now))

                {
                    _dueDate = null;
                }
                else
                {
                    _dueDate = value;
                }
            }
        }






        public string MarkAsDone() 
        {if (stute.Equals("done"))
                stute = "as done";
            return stute = "not value";
             
            }
  } 

 }         
    


    
    

