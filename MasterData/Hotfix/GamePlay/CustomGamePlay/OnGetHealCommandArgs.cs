namespace CustomGamePlay;

public class OnGetHealCommandArgs : PassiveCommandArgs
{
	public ApplyHealInfo? ApplyHealInfo;

	public OnGetHealCommandArgs()
	{
		OwnerCommandID = CommandID.EOnGetHeal;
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
