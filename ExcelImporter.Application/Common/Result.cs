public class Result
{
    public bool Success { get; }

    public string Message { get; }

    protected Result(bool success, string message)
    {
        Success = success;
        Message = message;
    }

    public static Result Ok(string message = "")
        => new(true, message);

    public static Result Fail(string message)
        => new(false, message);
}

public class Result<T> : Result
{
    public T Data { get; }

    private Result(
        bool success,
        string message,
        T data)
        : base(success, message)
    {
        Data = data;
    }

    public static Result<T> SuccessResult(T data)
        => new(true, string.Empty, data);

    public static Result<T> Failure(string message)
        => new(false, message, default);
}