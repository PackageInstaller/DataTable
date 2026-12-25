using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCliqueChallenge
{
	void _0024UVd(int p1, bool p2);

	void _0024vVd(int p1, bool p2, BattleRecord p3, bool p4, List<int> p5, List<BagItem> p6, out CliqueChallengeBattleFinishInterfaceInfo p7);

	void _0024VVd(CliqueChallengeEventInfo p1);

	void _0024wVd(List<CliqueChallengeEventInfo> p1);

	void _0024WVd(List<CliqueChallengeCliqueType> p1, int p2, List<BagItem> p3);

	void _0024xVd(List<BagItem> p1);

	CliqueChallengeEventInfo _0024XVd(int p1);

	CliqueChallenge _0024yVd();

	int _0024YVd();

	int _0024zVd();

	CliqueChallengeCollectLimitOpenInfo _0024ZVd(CliqueChallengeCliqueType p1);

	void _0024awd(int p1, List<BagItem> p2);

	void _0024Awd(int p1, int p2, List<BagItem> p3);
}
