using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBotGame : IGamePlayerBotGameBase
{
	void _0024avd(BotGameDisplayInfo p1, BotGameSeasonRedisInfo p2);

	void _0024zQe(List<CharSimplestInfo> p1, List<int> p2);

	void _0024bvd(int p1, bool p2, BotGameBottedInfo p3);

	void _0024Bvd(int p1, List<BagItem> p2);

	void _0024cvd();

	void _0024Cvd(int p1, ulong p2, BattleRecord p3, BattleResultStatInfo p4);

	void _0024dvd(int p1, List<BagItem> p2);

	int _0024Dvd();

	void _0024evd(int p1, List<BagItem> p2);

	void _0024Evd();

	void _0024fvd(int p1, BattleRecord p2, BattleResultStatInfo p3);
}
