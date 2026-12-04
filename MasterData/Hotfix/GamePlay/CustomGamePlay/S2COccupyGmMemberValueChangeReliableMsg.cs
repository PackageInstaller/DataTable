using CSnap.Core;

namespace CustomGamePlay;

public class S2COccupyGmMemberValueChangeReliableMsg : BaseReliableMsg
{
	public int TeamId;

	public int Value;

	public override void OnReset()
	{
		TeamId = 0;
		Value = 0;
	}
}
