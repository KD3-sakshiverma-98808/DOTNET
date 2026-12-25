namespace FoodOrdering.Models
{
    public class ApiResult
    {
        public string Status { get; set; }
        public object Data { get; set; }
        public string Error { get; set; }
    }
}
