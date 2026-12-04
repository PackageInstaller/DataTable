namespace CustomGamePlay;

public class ApplyHealCommandArgs : PassiveCommandArgs
{
	public ApplyHealInfo? ApplyHealInfo;

	public ApplyHealCommandArgs()
	{
		OwnerCommandID = CommandID.EApplyHeal;
	}

	public void Init(ApplyHealInfo applyHealInfo)
	{
		ApplyHealInfo = applyHealInfo;
	}

	public override void OnReset()
	{
		ApplyHealInfo = null;
	}
}
