using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerRelicBattleBase
{
	ConfigDataRelicBattleEntryInfo _0024Gee();

	RelicBattleEntryInfo _0024gee(int p1);

	bool _0024hee(int p1, int p2, out int p3);

	bool _0024Hee(int p1, int p2, out int p3);

	void _0024iee(List<RelicBattleEntryRankInfo> p1);
}
