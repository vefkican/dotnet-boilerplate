namespace boilerplate.Core.Common;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Data { get; }
    public string? Error { get; }
    public int StatusCode { get; }

    private Result(bool isSuccess, T? data, string? error, int statusCode)
    {
        IsSuccess = isSuccess;
        Data = data;
        Error = error;
        StatusCode = statusCode;
    }

    public static Result<T> Success(T data, int statusCode = 200)
        => new(true, data, null, statusCode);

    public static Result<T> Failure(string error, int statusCode = 400)
        => new(false, default, error, statusCode);

    public static Result<T> NotFound(string error = "Kaynak bulunamadı.")
        => new(false, default, error, 404);

    public static Result<T> Unauthorized(string error = "Yetkisiz erişim.")
        => new(false, default, error, 401);
}