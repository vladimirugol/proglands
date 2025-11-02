namespace lab1.communication;

public class Response
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; }
    public Response(bool isSuccess, string message)
    {
        IsSuccess = isSuccess;
        Message = message;
    }

    public Response(string message) : this(true, message)
    {
    }

    public static Response Error(string errorMessage) => new Response(false, errorMessage);

    public static Response Success(string successMessage) => new Response(true, successMessage);
}