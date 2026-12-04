namespace CustomGamePlay;

public class OnCauseDamageCommandArgs : PassiveCommandArgs
{
	public ApplyDamageInfo? CurApplyDamageInfo;

	public OnCauseDamageCommandArgs()
	{
		OwnerCommandID = CommandID.ECauseDamage;
	}
}
