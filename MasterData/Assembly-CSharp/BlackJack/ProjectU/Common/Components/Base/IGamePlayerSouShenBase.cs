using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerSouShenBase
{
	bool _0024uYD(out int _1);

	bool _0024UYD(out int _1);

	bool _0024vYD(out int _1);

	bool _0024VYD(out int _1);

	bool _0024wYD(out int _1);

	SouShenTimeInfo _0024WYD();

	SouShenGuildHallInfo _0024xYD();

	SouShenGuildHallMonsterRefinerInfo _0024XYD(int _1);

	IEnumerable<SouShenGuildHallMonsterRefinerInfo> _0024yYD();

	bool _0024YYD(out int _1);

	bool _0024zYD(int _1, int _1, out int _1);

	bool _0024ZYD(bool _1, int _1, int _1, bool _1, out int _1);

	bool _0024azD(int _1, string _1, out int _1);

	bool _0024AzD(int _1, out int _1);

	bool _0024bzD(List<int> _1, out int _1);

	bool _0024BzD(int _1, int _1, int _1, bool _1, bool _1, out int _1);

	SouShenCardGroupInfo _0024czD(int _1);

	IEnumerable<SouShenCardGroupInfo> _0024CzD();

	int _0024dzD(SouShenDayPeriod _1);

	bool _0024DzD(int _1, out int _1);

	int _0024ezD();

	bool _0024EzD(int _1, out int _1);

	bool _0024fzD(List<int> _1, out int _1);

	bool _0024FzD(int _1, out int _1);

	bool _0024gzD(SouShenCardGroupExportInfo _1, out SouShenCardGroupExportInfo _1, out bool _1);

	bool _0024GzD(int _1, SouShenCardGroupExportInfo _1, out int _1);

	bool _0024hzD(int _1, out int _1);

	SouShenFengYaoLuInfo _0024HzD(int _1);

	IEnumerable<SouShenFengYaoLuInfo> _0024izD();

	int _0024ozD();

	void _0024NzD(SouShenCardGroupInfo _1);

	bool _0024IzD(bool _1, int _1, int _1, out int _1);

	bool _0024jzD(BattleRecord _1, out int _1);

	void _0024JzD(int _1);

	bool _0024kzD(SouShenAchieveType _1, out int _1);

	int _0024KzD(SouShenAchieveType _1);

	bool _0024lzD(SouShenAchieveType _1);

	bool _0024LzD(int _1, out int _1);

	bool _0024OzD(int _1);

	bool _0024pzD(int _1, out int _1);

	bool _0024PzD(int _1, out BattleType _1, out int _1, out int _1, out int _1);

	bool _0024mzD(out int _1);

	bool _0024MzD(out int _1);

	bool _0024nzD(ulong _1, out int _1);

	bool _0024qzD(int _1, int _1, out int _1);

	bool _0024QzD(int _1, out int _1);

	bool _0024rzD(int _1, out int _1);

	bool _0024RzD(out int _1);
}
