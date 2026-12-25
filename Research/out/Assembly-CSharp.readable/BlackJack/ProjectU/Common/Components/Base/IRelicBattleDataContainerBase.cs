using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IRelicBattleDataContainerBase
{
	IEnumerable<RelicBattleEntryInfo> _0024ggE();

	RelicBattleEntryInfo _0024GgE(int p1);

	void _0024hgE(int p1);

	RelicBattleEntryInfo _0024HgE(int p1, DateTime p2, DateTime p3);

	RelicBattleEntryInfo _0024igE(int p1, DateTime p2, DateTime p3);

	RelicBattleLevelInfo _0024IgE(int p1, int p2, bool p3 = true);

	void _0024jgE(int p1, RelicBattleLevelRecordInfo p2);

	void _0024JgE(int p1, int p2);

	void _0024kgE(int p1, int p2);

	void _0024KgE(int p1, int p2, int p3);

	void _0024lgE(int p1, int p2, int p3);

	void _0024LgE(int p1, int p2);

	void _0024mgE(int p1, int p2, int p3);

	void _0024MgE(int p1, int p2);

	void _0024ngE(List<RelicBattleEntryRankInfo> p1);
}
