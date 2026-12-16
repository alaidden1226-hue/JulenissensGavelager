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
    //public DateTime Dato { get; set; } 

//for test
    public override string ToString()
    {
        return $"{GiftName}|{ReceiverName}|{ReceiverAge}|{IsWrapped}|{Price}";
    }
    }