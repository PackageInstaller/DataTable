using CSnap.Core;

namespace CustomGamePlay;

public class S2COccupyGmVictoryValueChangeReliableMsg : BaseReliableMsg
{
	public int TeamId;

	public int Value;

	public override void OnReset()
	{
		TeamId = 0;
		Value = 0;
	}
}
