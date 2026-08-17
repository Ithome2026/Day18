using EventRegistration.Legacy;

namespace test;

public class EventRegistrationServiceTests
{
    [Fact]
    public void 活動開始前七十一小時五十九分五十九秒取消_應判定不符合全額退費資格()
    {
        var service = new EventRegistrationService();
        var eventStartsAt = new DateTimeOffset(
            2026, 9, 20, 19, 0, 0, TimeSpan.FromHours(8));
        var cancelledAt = new DateTimeOffset(
            2026, 9, 17, 19, 0, 1, TimeSpan.FromHours(8));

        var actual = service.IsEligibleForFullRefund(
            eventStartsAt,
            cancelledAt);

        Assert.False(actual);
    }
}