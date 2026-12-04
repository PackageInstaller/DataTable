using CSnap.Core;

namespace CustomGamePlay;

public class BroadcastNotifyReliable : BaseReliableMsg
{
	public int TipsID;

	public string TipsParam;

	public bool BreakState;

	public ETeam TeamId;

	public override void OnReset()
	{
		TipsID = 0;
		BreakState = false;
		TipsParam = null;
		TeamId = ETeam.NoTeam;
	}
}
