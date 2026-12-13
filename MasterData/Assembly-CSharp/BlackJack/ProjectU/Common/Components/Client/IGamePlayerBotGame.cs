using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBotGame : IGamePlayerBotGameBase
{
	void _0024upd(BotGameDisplayInfo _1, BotGameSeasonRedisInfo _1);

	void _0024Upd(List<CharSimplestInfo> _1);

	void _0024vpd(int _1, bool _1, BotGameBottedInfo _1);

	void _0024Vpd(int _1, List<BagItem> _1);

	void _0024wpd();

	void _0024Wpd(int _1, ulong _1, BattleRecord _1, BattleResultStatInfo _1);

	void _0024xpd(int _1, List<BagItem> _1);

	int _0024Xpd();

	void _0024ypd(int _1, List<BagItem> _1);

	void _0024Ypd();

	void _0024zpd(int _1, BattleRecord _1, BattleResultStatInfo _1);
}
