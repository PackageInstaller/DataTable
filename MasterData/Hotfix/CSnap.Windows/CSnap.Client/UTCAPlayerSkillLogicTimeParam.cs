namespace CSnap.Client;

public class UTCAPlayerSkillLogicTimeParam : UTCAParamBase
{
	public int leftTime;

	public float percent;

	public override void Reset()
	{
		percent = 0f;
		leftTime = 0;
		base.Reset();
	}
}
