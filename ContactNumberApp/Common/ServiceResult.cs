namespace ContactNumberApp.Common;

public class ServiceResult(bool IsSuccess, string Message)
{
    public static ServiceResult Success(string message)
    {
        return new ServiceResult(true, message);
    }

    public static ServiceResult Failure(string message)
    {
        return new ServiceResult(false, message);
    }
}