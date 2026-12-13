using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCliqueChallenge
{
	void _0024Oqd(int _1, bool _1);

	void _0024pqd(int _1, bool _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, out CliqueChallengeBattleFinishInterfaceInfo _1);

	void _0024Pqd(CliqueChallengeEventInfo _1);

	void _0024qqd(List<CliqueChallengeEventInfo> _1);

	void _0024Qqd(List<CliqueChallengeCliqueType> _1, int _1, List<BagItem> _1);

	void _0024rqd(List<BagItem> _1);

	CliqueChallengeEventInfo _0024Rqd(int _1);

	CliqueChallenge _0024sqd();

	int _0024Sqd();

	int _0024tqd();

	CliqueChallengeCollectLimitOpenInfo _0024Tqd(CliqueChallengeCliqueType _1);

	void _0024uqd(int _1, List<BagItem> _1);

	void _0024Uqd(int _1, int _1, List<BagItem> _1);
}
