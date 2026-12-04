using CSnap.Core;

namespace CustomGamePlay;

public class S2CShowDialogNotifyReliable : BaseReliableMsg
{
	public int dialogGroupId;

	public int dialogIndexId;

	public override void OnReset()
	{
		dialogGroupId = 0;
		dialogIndexId = 0;
	}
}
