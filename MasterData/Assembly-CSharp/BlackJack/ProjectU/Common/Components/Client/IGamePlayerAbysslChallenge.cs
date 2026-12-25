using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerAbysslChallenge : IGamePlayerAbysslChallengeBase
{
	void _0024nTd(int p1, bool p2);

	void _0024NTd(BattleRecord p1, BattleResultStatInfo p2);

	void _0024oTd(int p1, int p2, int p3);

	IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024sTd(int p1);

	void _0024OTd(int p1);

	void _0024pTd(int p1, int p2);

	int _0024PTd();

	int _0024qTd();

	bool _0024QTd();

	void _0024rTd(Dictionary<int, int> p1);

	Dictionary<int, int> _0024RTd();
}
