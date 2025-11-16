

namespace OOP_ASIMANT
{
   public class USER
    { private static int _id = 0;
    public int id { get;private set;}
        private string _name { get; set; }
        public string name
        {
            get
            {
                return _name;
            }
            set
            {
                if (string.IsNullOrEmpty(value))
                    _name = " invalid name";
                else
                {
                    _name = value;
                }



            }
        }

        private string _email { get; set; }
        public string email
        {
            get
            {
                return _email;
            }
            set
            {
                if (!value.Contains("@"))
                {
                    throw new ArgumentException("invaild email")}



            }



        }




        public string taskes { get; set; }
        public List<TASKAPP> Taskapps { get;private set; }
        public USER(){
            taskes = new List<TASKAPP>;
        }
        
      public void AddUser(TASKAPP)
        {if( taskes==null){
                throw new ArgumentNullException("task cont be null");

        }
        public void RemoveUser(int taskId)
        {

        }
        public List<TASKAPP> getactevUserTask()
        {
            return Taskapps.Where(t => t.stute !="done").ToList();
        }

    }
}

    

