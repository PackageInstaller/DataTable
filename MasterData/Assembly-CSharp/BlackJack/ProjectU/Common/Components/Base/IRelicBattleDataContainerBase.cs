using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IRelicBattleDataContainerBase
{
	IEnumerable<RelicBattleEntryInfo> _0024PEE();

	RelicBattleEntryInfo _0024qEE(int _1);

	void _0024QEE(int _1);

	RelicBattleEntryInfo _0024rEE(int _1, DateTime _1, DateTime _1);

	RelicBattleEntryInfo _0024REE(int _1, DateTime _1, DateTime _1);

	RelicBattleLevelInfo _0024sEE(int _1, int _1, bool _1 = true);

	void _0024SEE(int _1, RelicBattleLevelRecordInfo _1);

	void _0024tEE(int _1, int _1);

	void _0024TEE(int _1, int _1);

	void _0024uEE(int _1, int _1, int _1);

	void _0024UEE(int _1, int _1, int _1);

	void _0024vEE(int _1, int _1);

	void _0024VEE(int _1, int _1, int _1);

	void _0024wEE(int _1, int _1);

	void _0024WEE(List<RelicBattleEntryRankInfo> _1);
}
