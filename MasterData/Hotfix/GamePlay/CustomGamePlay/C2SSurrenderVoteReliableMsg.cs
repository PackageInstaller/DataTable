using CSnap.Core;

namespace CustomGamePlay;

public class C2SSurrenderVoteReliableMsg : BaseReliableMsg
{
	public EGameSurrenderValueEnum VoteValue;

	public override void OnReset()
	{
		VoteValue = EGameSurrenderValueEnum.None;
	}
}
