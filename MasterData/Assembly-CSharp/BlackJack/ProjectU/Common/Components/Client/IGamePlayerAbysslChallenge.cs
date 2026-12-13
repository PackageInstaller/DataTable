using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerAbysslChallenge : IGamePlayerAbysslChallengeBase
{
	void _0024lSd(int _1, bool _1);

	void _0024LSd(BattleRecord _1, BattleResultStatInfo _1);

	void _0024mSd(int _1, int _1, int _1);

	IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024qSd(int _1);

	void _0024MSd(int _1);

	void _0024nSd(int _1, int _1);

	int _0024NSd();

	int _0024oSd();

	bool _0024OSd();

	void _0024pSd(Dictionary<int, int> _1);

	Dictionary<int, int> _0024PSd();
}
