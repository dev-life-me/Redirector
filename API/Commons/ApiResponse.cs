namespace API.Commons
{
    public class ApiResponse
    {
        public string Message { get; set; } = string.Empty;
        public object Data { get; set; } = null!;
    }

}
