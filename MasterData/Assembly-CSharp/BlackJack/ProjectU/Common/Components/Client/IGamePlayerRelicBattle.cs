using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerRelicBattle : IGamePlayerRelicBattleBase
{
	void _0024tUd(int _1, int _1);

	void _0024TUd(int _1, int _1, List<int> _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1);

	void _0024uUd(int _1, int _1);

	IEnumerable<RelicBattleEntryInfo> _0024UUd();

	IEnumerable<int> _0024vUd();

	int _0024VUd();

	int _0024wUd();

	int _0024WUd();
}
