namespace ContactNumberApp.Common;

public class ServiceResult
{
    
    public bool IsSuccess { get; }

    public string Message { get; }

    private ServiceResult(bool isSuccess, string message)
    {
        IsSuccess = isSuccess;
        Message = message;
    }
    
    public static ServiceResult Success(string message)
    {
        return new ServiceResult(true, message);
    }

    public static ServiceResult Failure(string message)
    {
        return new ServiceResult(false, message);
    }
}