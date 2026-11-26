using System.Collections.Generic;
using Protocal.Cs;

namespace Azur.Gameplay.Dungeon;

public interface IMultipleDungeonVoteHandler
{
	void OnClickSureBtn();

	void OnClickCancelBtn();

	int GetVoteNum();

	float GetLeftTime();

	float GetDuration();

	IEnumerable<WorldVotingVal> GetCurrentVotingVal();

	WorldVotingVal GetSelfVotingVal();

	WorldVotingType GetVotingType();
}
