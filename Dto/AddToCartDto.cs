namespace ecommerce.Dto
{
    public class AddToCartDto
    {
        public string UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

    }
}
