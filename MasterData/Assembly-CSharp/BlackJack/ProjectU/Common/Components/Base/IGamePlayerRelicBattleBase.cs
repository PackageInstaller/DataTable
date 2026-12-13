using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerRelicBattleBase
{
	ConfigDataRelicBattleEntryInfo _0024aXD();

	RelicBattleEntryInfo _0024ZxD(int _1);

	bool _0024AXD(int _1, int _1, out int _1);

	bool _0024bXD(int _1, int _1, out int _1);

	void _0024BXD(List<RelicBattleEntryRankInfo> _1);
}
