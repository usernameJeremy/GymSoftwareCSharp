namespace GymSoftware.Web.Models
{
    public class Result<T>
    {
        public int ResultCode { get; set; }
        public string? ResultDescription { get; set; }
        public T? ResultData { get; set; }
    }
}