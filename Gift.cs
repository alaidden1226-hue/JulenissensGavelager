    public class Gift
    {
    public Gift()
    {
    }

        public string GiftName { get; set; }
        public string ReceiverName { get; set; }
        public int ReceiverAge { get; set; }
        public bool IsWrapped { get; set; }
        public double Price { get; set; }
        public bool IsDelivered{ get; set; }
        public DateOnly SaveDate{ get; set; }
    //public DateTime Dato { get; set; } 

    }