using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerSouShenBase
{
	bool _0024see(out int _1);

	bool _0024See(out int _1);

	bool _0024tee(out int _1);

	bool _0024Tee(out int _1);

	bool _0024uee(out int _1);

	SouShenTimeInfo _0024Uee();

	SouShenGuildHallInfo _0024vee();

	SouShenGuildHallMonsterRefinerInfo _0024Vee(int _1);

	IEnumerable<SouShenGuildHallMonsterRefinerInfo> _0024wee();

	bool _0024Wee(out int _1);

	bool _0024xee(int _1, int _1, out int _1);

	bool _0024Xee(bool _1, int _1, int _1, bool _1, out int _1);

	bool _0024yee(int _1, string _1, out int _1);

	bool _0024Yee(int _1, out int _1);

	bool _0024zee(List<int> _1, out int _1);

	bool _0024Zee(int _1, int _1, int _1, bool _1, bool _1, out int _1);

	SouShenCardGroupInfo _0024aEe(int _1);

	IEnumerable<SouShenCardGroupInfo> _0024AEe();

	int _0024bEe(SouShenDayPeriod _1);

	bool _0024BEe(int _1, out int _1);

	int _0024cEe();

	bool _0024CEe(int _1, out int _1);

	bool _0024dEe(List<int> _1, out int _1);

	bool _0024DEe(int _1, out int _1);

	bool _0024eEe(SouShenCardGroupExportInfo _1, out SouShenCardGroupExportInfo _1, out bool _1);

	bool _0024EEe(int _1, SouShenCardGroupExportInfo _1, out int _1);

	bool _0024fEe(int _1, out int _1);

	SouShenFengYaoLuInfo _0024FEe(int _1);

	IEnumerable<SouShenFengYaoLuInfo> _0024gEe();

	int _0024mEe();

	void _0024LEe(SouShenCardGroupInfo _1);

	bool _0024GEe(bool _1, int _1, int _1, out int _1);

	bool _0024hEe(BattleRecord _1, out int _1);

	void _0024HEe(int _1);

	bool _0024iEe(SouShenAchieveType _1, out int _1);

	int _0024IEe(SouShenAchieveType _1);

	bool _0024jEe(SouShenAchieveType _1);

	bool _0024JEe(int _1, out int _1);

	bool _0024MEe(int _1);

	bool _0024nEe(int _1, out int _1);

	bool _0024NEe(int _1, out BattleType _1, out int _1, out int _1, out int _1);

	bool _0024kEe(out int _1);

	bool _0024KEe(out int _1);

	bool _0024lEe(ulong _1, out int _1);

	bool _0024oEe(int _1, int _1, out int _1);

	bool _0024OEe(int _1, out int _1);

	bool _0024pEe(int _1, out int _1);

	bool _0024PEe(out int _1);
}
