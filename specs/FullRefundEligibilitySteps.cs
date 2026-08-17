using Reqnroll;

namespace specs;

[Binding]
public class FullRefundEligibilitySteps
{
    [Given("活動開始時間為 {string}")]
    public void Given活動開始時間為(string p0)
    {
        ScenarioContext.StepIsPending();
    }

    [When("參加者在 {string} 取消報名")]
    public void When參加者在取消報名(string p0)
    {
        ScenarioContext.StepIsPending();
    }

    [Then("應符合全額退費資格")]
    public void Then應符合全額退費資格()
    {
        ScenarioContext.StepIsPending();
    }

    [Then("應不符合全額退費資格")]
    public void Then應不符合全額退費資格()
    {
        ScenarioContext.StepIsPending();
    }
}