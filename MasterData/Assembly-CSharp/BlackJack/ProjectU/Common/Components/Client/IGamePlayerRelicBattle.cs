using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerRelicBattle : IGamePlayerRelicBattleBase
{
	void _0024dZd(int _1, int _1);

	void _0024DZd(int _1, int _1, List<int> _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1);

	void _0024eZd(int _1, int _1);

	IEnumerable<RelicBattleEntryInfo> _0024EZd();

	IEnumerable<int> _0024fZd();

	int _0024FZd();

	int _0024gZd();

	int _0024GZd();
}
