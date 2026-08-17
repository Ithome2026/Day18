namespace EventRegistration.Legacy;

public sealed class EventRegistrationService
{
    public bool IsEligibleForFullRefund(
        DateTimeOffset eventStartsAt,
        DateTimeOffset cancelledAt)
    {
        var noticePeriod = eventStartsAt - cancelledAt;
        return noticePeriod >= TimeSpan.FromHours(72);
    }
}
