namespace WebAPI_Versioning.Model
{
    public class Product
    {
        public int ProdId { get; set; }
        public string? Name { get; set; }
        public int Price { get; set; }
        public string? Currency { get; set; } // ? om Currency kan saknas
                                              // = string.Empty om Currency alltid ska finnas. 
    }
}
