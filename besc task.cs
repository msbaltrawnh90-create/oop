

namespace OOP_ASIMANT
{
   public class besc_task
    {
        public string titel { get; set; }
        public string description { get; set; }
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




        public string stauts { get; set; }

        
        

    }
}

    

