using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerAbysslChallenge : IGamePlayerAbysslChallengeBase
{
	void _0024hod(int _1, bool _1);

	void _0024Hod(BattleRecord _1, BattleResultStatInfo _1);

	void _0024iod(int _1, int _1, int _1);

	IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024mod(int _1);

	void _0024Iod(int _1);

	void _0024jod(int _1, int _1);

	int _0024Jod();

	int _0024kod();

	bool _0024Kod();

	void _0024lod(Dictionary<int, int> _1);

	Dictionary<int, int> _0024Lod();
}
