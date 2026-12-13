using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IPeakArenaDataContainerBase
{
	byte NextPVPLobbyBattleReportIndex { get; set; }

	byte NextBattleReportIndex { get; set; }

	GSPVPLobbyInfo _0024NDE();

	void _0024oDE(int _1, List<int> _1, List<int> _1);

	void _0024ODE(int _1);

	int _0024pDE();

	List<PVPLobbyBattleReportInfo> _0024PDE();

	int _0024qDE();

	void _0024QDE(int _1, PVPLobbyBattleReportInfo _1);

	void _0024rDE(PVPLobbyBattleReportInfo _1);

	void _0024RDE(ulong _1);

	void _0024sDE(PeakArenaPlayerInfo _1);

	PeakArenaPlayerInfo _0024SDE();

	void _0024tDE(PeakArenaSeasonInfo _1);

	PeakArenaSeasonInfo _0024TDE();

	IEnumerable<PeakArenaInfo> _0024uDE();

	PeakArenaInfo _0024UDE(int _1);

	bool _0024vDE(int _1);

	void _0024VDE(PeakArenaInfo _1);

	void _0024wDE(int _1);

	int _0024WDE();

	void _0024xDE(int _1);

	void _0024XDE(int _1, int _1);

	void _0024yDE(DateTime _1);

	void _0024YDE();

	void _0024zDE();

	void _0024ZDE(DateTime _1);

	PeakArenaBattleReportInfo _0024aeE(ulong _1);

	int _0024AeE();

	void _0024beE();

	void _0024BeE(int _1, PeakArenaBattleReportInfo _1);

	void _0024ceE(PeakArenaBattleReportInfo _1);

	void _0024CeE(ulong _1);

	int _0024deE();

	void _0024DeE(int _1);

	List<PeakArenaBattleReportInfo> _0024eeE();

	void _0024EeE();

	void _0024feE(List<int> _1, List<int> _1, List<int> _1, List<int> _1);

	void _0024FeE(List<int> _1, List<int> _1);

	void _0024geE(List<int> _1);

	bool _0024GeE(int _1);

	bool _0024heE(int _1);

	bool _0024HeE(int _1);

	bool _0024ieE(int _1);

	void _0024IeE(List<int> _1, List<int> _1);

	void _0024jeE(List<PeakArenaSelectedPublicBoxCharacterInfo> _1);

	void _0024JeE(int _1, List<int> _1, List<int> _1);

	void _0024keE(int _1, List<int> _1, List<int> _1);

	PeakArenaPublicBoxCharacterCustomInfo _0024KeE(int _1);

	void _0024leE(int _1, int _1);

	void _0024LeE(int _1, int _1, string _1, int _1);

	void _0024meE(int _1);

	void _0024MeE(int _1);

	void _0024neE(int _1);

	int _0024NeE();

	void _0024oeE(int _1);

	int _0024OeE();

	void _0024peE(int _1);

	void _0024PeE();

	void _0024qeE();

	void _0024QeE();

	void _0024reE();

	void _0024ReE(List<int> _1);

	void _0024seE(int _1, int _1, PeakArenaCharCategoryType _1, bool _1, Dictionary<PeakArenaBattleCharStatisticType, int> _1, bool _1);

	void _0024SeE(int _1, int _1, int _1, bool _1);

	int _0024teE(int _1, int _1, int _1, int _1);

	bool _0024TeE(int _1);

	PeakArenaPlayerSeasonInfo _0024ueE(int _1);

	void _0024UeE(int _1, PeakArenaInfo _1);

	IEnumerable<PeakArenaPlayerSeasonInfo> _0024veE();

	IEnumerable<PeakArenaCharacterTotalInfo> _0024VeE();

	PeakArenaCharacterTotalInfo _0024weE(int _1);

	PeakArenaAchieveInfo _0024WeE();

	void _0024xeE(int _1, int _1);

	void _0024XeE(int _1);

	void _0024yeE(List<int> _1);

	void _0024YeE(int _1, int _1);

	void _0024zeE(int _1);
}
