using CSnap.Core;

namespace CustomGamePlay;

public class PoiContinueC2SReliableMsg : BaseReliableMsg
{
	public EPoiContinueVoteType VoteType;

	public int CurTowerStage;

	public uint playerId;

	public bool isAgree;

	public override void OnReset()
	{
		VoteType = EPoiContinueVoteType.None;
		CurTowerStage = 0;
		playerId = 0u;
		isAgree = false;
	}
}
