namespace Notification.Domain.Common;

public static class OtpCodeFormat
{
    public static bool IsValid(string? code)
    {
        if(code is null || code.Length != 6)
         return false;

        return code.All(char.IsDigit);
    }
}
