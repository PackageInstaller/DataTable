using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerRelicBattleBase
{
	ConfigDataRelicBattleEntryInfo _0024yCe();

	RelicBattleEntryInfo _0024XCe(int _1);

	bool _0024YCe(int _1, int _1, out int _1);

	bool _0024zCe(int _1, int _1, out int _1);

	void _0024ZCe(List<RelicBattleEntryRankInfo> _1);
}
