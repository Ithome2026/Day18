namespace EventRegistration.Legacy;

public sealed class EventRegistrationService
{
    public bool IsEligibleForFullRefund(
        DateTimeOffset eventStartsAt,
        DateTimeOffset cancelledAt)
    {
        var fullRefundDate = eventStartsAt.Date.AddDays(-3);
        return cancelledAt.Date <= fullRefundDate;
    }
}
