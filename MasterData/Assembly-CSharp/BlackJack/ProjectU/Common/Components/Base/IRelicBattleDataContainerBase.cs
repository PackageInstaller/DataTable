using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IRelicBattleDataContainerBase
{
	IEnumerable<RelicBattleEntryInfo> _0024hye();

	RelicBattleEntryInfo _0024Hye(int _1);

	void _0024iye(int _1);

	RelicBattleEntryInfo _0024Iye(int _1, DateTime _1, DateTime _1);

	RelicBattleEntryInfo _0024jye(int _1, DateTime _1, DateTime _1);

	RelicBattleLevelInfo _0024Jye(int _1, int _1, bool _1 = true);

	void _0024kye(int _1, RelicBattleLevelRecordInfo _1);

	void _0024Kye(int _1, int _1);

	void _0024lye(int _1, int _1);

	void _0024Lye(int _1, int _1, int _1);

	void _0024mye(int _1, int _1, int _1);

	void _0024Mye(int _1, int _1);

	void _0024nye(int _1, int _1, int _1);

	void _0024Nye(int _1, int _1);

	void _0024oye(List<RelicBattleEntryRankInfo> _1);
}
