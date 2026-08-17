using System.Globalization;
using EventRegistration.Legacy;
using Reqnroll;  
using Xunit;  
  
namespace specs;  
  
[Binding]  
public class FullRefundEligibilitySteps  
{  
    private readonly EventRegistrationService _service = new();  
    private DateTimeOffset _eventStartsAt;  
    private bool? _isEligibleForFullRefund;  
      
    [Given("活動開始時間為 {string}")]  
    public void Given活動開始時間為(string eventStartsAt)  
        => _eventStartsAt = ParseDateTime(eventStartsAt);  
  
    [When("參加者在 {string} 取消報名")]  
    public void When參加者在取消報名(string cancelledAt)  
        => _isEligibleForFullRefund = _service.IsEligibleForFullRefund(  
            _eventStartsAt,  
            ParseDateTime(cancelledAt));  
  
    [Then("應符合全額退費資格")]  
    public void Then應符合全額退費資格()  
        => Assert.True(Eligibility);  
  
    [Then("應不符合全額退費資格")]  
    public void Then應不符合全額退費資格()  
        => Assert.False(Eligibility);  
      
    private bool Eligibility =>  
        _isEligibleForFullRefund  
        ?? throw new InvalidOperationException("情境尚未判斷全額退費資格。");  
      
    private static DateTimeOffset ParseDateTime(string value) =>  
        DateTimeOffset.ParseExact(  
            value,  
            "yyyy-MM-dd HH:mm zzz",  
            CultureInfo.InvariantCulture);  
}