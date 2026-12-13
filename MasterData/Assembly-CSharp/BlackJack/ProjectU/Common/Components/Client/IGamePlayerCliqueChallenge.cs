using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCliqueChallenge
{
	void _0024SUd(int _1, bool _1);

	void _0024tUd(int _1, bool _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, out CliqueChallengeBattleFinishInterfaceInfo _1);

	void _0024TUd(CliqueChallengeEventInfo _1);

	void _0024uUd(List<CliqueChallengeEventInfo> _1);

	void _0024UUd(List<CliqueChallengeCliqueType> _1, int _1, List<BagItem> _1);

	void _0024vUd(List<BagItem> _1);

	CliqueChallengeEventInfo _0024VUd(int _1);

	CliqueChallenge _0024wUd();

	int _0024WUd();

	int _0024xUd();

	CliqueChallengeCollectLimitOpenInfo _0024XUd(CliqueChallengeCliqueType _1);

	void _0024yUd(int _1, List<BagItem> _1);

	void _0024YUd(int _1, int _1, List<BagItem> _1);
}
