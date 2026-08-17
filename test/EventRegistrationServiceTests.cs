using EventRegistration.Legacy;

namespace test;

public class EventRegistrationServiceTests
{
    [Fact]
    public void 活動前三個日曆日取消_目前會判定符合全額退費資格()
    {
        var service = new EventRegistrationService();
        var eventStartsAt = new DateTimeOffset(
            2026, 9, 20, 19, 0, 0, TimeSpan.FromHours(8));
        var cancelledAt = new DateTimeOffset(
            2026, 9, 17, 23, 0, 0, TimeSpan.FromHours(8));

        var actual = service.IsEligibleForFullRefund(
            eventStartsAt,
            cancelledAt);

        Assert.True(actual);
    }
}