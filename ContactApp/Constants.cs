
namespace ContactApp
{
    public static class Constants
    {
        public static readonly string BaseUrl = "http://localhost:3000/api/v1/";
    }

    public class  ErrorMessageApi
    {
        public string Message { get; set; } = string.Empty;
        public int StatusCode { get; set; }

        public string Error { get; set; } = string.Empty;
        
        public override string ToString()
        {
            return $"Error: {Error}, StatusCode: {StatusCode}";
        }
    }
}
