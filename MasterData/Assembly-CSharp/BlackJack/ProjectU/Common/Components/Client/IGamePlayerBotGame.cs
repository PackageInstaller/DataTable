using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBotGame : IGamePlayerBotGameBase
{
	void _0024yTd(BotGameDisplayInfo _1, BotGameSeasonRedisInfo _1);

	void _0024YTd(List<CharSimplestInfo> _1);

	void _0024zTd(int _1, bool _1, BotGameBottedInfo _1);

	void _0024ZTd(int _1, List<BagItem> _1);

	void _0024aud();

	void _0024Aud(int _1, ulong _1, BattleRecord _1, BattleResultStatInfo _1);

	void _0024bud(int _1, List<BagItem> _1);

	int _0024Bud();

	void _0024cud(int _1, List<BagItem> _1);

	void _0024Cud();

	void _0024dud(int _1, BattleRecord _1, BattleResultStatInfo _1);
}
