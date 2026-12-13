using System.Threading.Channels;
using Notification.Domain.Common;

namespace Notification.UnitTests.Domain;

public class OtpCodeFormatTests
{
    
    [Fact]
    public void IsValid_WhenCodeHasSixDigits_ReturnsTrue()
    {
      //Arrange
      string code = "123456";

      //Act
      bool result = OtpCodeFormat.IsValid(code);

      //Assert
      Assert.True(result);
    }


    [Theory]
    [InlineData("12345")]
    [InlineData("1234567")]
    [InlineData("ABCDEF")]
    [InlineData("123ABC")]
    [InlineData("")]
    [InlineData(null)]
    public void IsValid_WhenCodeIsInvalid_ReturnsFalse(string? code)
    {
        //Act
        bool result = OtpCodeFormat.IsValid(code);

        //Assert
        Assert.False(result);
    }

}
