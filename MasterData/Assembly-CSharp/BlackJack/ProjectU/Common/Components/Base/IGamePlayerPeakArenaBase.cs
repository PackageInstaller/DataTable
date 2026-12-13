using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerPeakArenaBase
{
	bool _0024NxD();

	List<ConfigDataPVPLobbyBattleTeamInfo> _0024oxD();

	GSPVPLobbyInfo _0024OxD();

	bool _0024pxD(int _1, List<int> _1, List<int> _1, out int _1);

	List<CharInstanceInfo> _0024PxD(PVPLobbyBattleModeType _1);

	List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024qxD(PVPLobbyBattleModeType _1);

	void _0024QxD(PVPLobbyRoomBaseInfo _1);

	void _0024rxD(PVPLobbyRoomBaseInfo _1);

	bool _0024RxD(PVPLobbyRoomUpdateState _1);

	bool _0024sxD(int _1, PVPLobbyRoomInitInfo _1, out PVPLobbyRoomBaseInfo _1, out int _1);

	bool _0024SxD(int _1, List<int> _1, out PVPLobbyRoomBaseInfo _1, out int _1);

	bool _0024txD(int _1, out PVPLobbyRoomBaseInfo _1, out int _1);

	bool _0024TxD(int _1, string _1, out PVPLobbyRoomBaseInfo _1, out int _1);

	bool _0024uxD(int _1, bool _1, out PVPLobbyRoomBaseInfo _1, out int _1);

	bool _0024UxD(List<int> _1, List<int> _1, out int _1);

	bool _0024WxD(out PVPLobbyRoomBaseInfo _1, out int _1);

	void _0024vxD(PVPLobbyBattleReportInfo _1);

	List<PVPLobbyBattleReportInfo> _0024wxD();

	int _0024VxD();

	int _0024xuD();

	PeakArenaPlayerInfo _0024cAD();

	PeakArenaSeasonInfo _0024CAD();

	bool _0024DAD();

	TimeSpan _0024XuD();

	void _0024yuD(DateTime _1);

	void _0024dAD(PeakArenaBattleReportInfo _1);

	List<PeakArenaBattleReportInfo> _0024zuD();

	int _0024YuD();

	bool _0024ZuD(ulong _1, int _1, out int _1);

	PeakArenaBattleReportInfo _0024aUD(ulong _1);

	void _0024AUD(ulong _1);

	bool _0024bUD(out int _1);

	bool _0024BUD(int _1, int _1);

	void _0024cUD(BattleType _1, List<int> _1, List<int> _1, List<int> _1, List<int> _1);

	bool _0024CUD(int _1);

	bool _0024dUD(int _1);

	bool _0024DUD(int _1);

	bool _0024eUD(int _1);

	void _0024EUD(out List<int> _1, out List<int> _1, out List<int> _1, out List<int> _1);

	void _0024fUD(out List<int> _1, out List<int> _1);

	void _0024FUD(out List<int> _1);

	bool _0024gUD(int _1, bool _1, int _1, out int _1);

	bool _0024GUD(int _1, bool _1, int _1, out int _1);

	IStaticActor _0024hUD(int _1);

	bool _0024HUD(int _1, out int _1);

	void _0024iUD();

	bool _0024IUD(string _1 = null);

	PeakArenaPlayOffMatchupInfo _0024Kud(string _1);

	void _0024jUD(ulong _1);

	ulong _0024JUD();

	int _0024kUD(int _1);

	int _0024KUD(int _1);

	bool _0024lUD(int _1, out int _1);

	bool _0024lud(int _1, string _1, int _1, out int _1);

	void _0024Lud(int _1, int _1, string _1, int _1);

	int _0024LUD(int _1, string _1);

	bool _0024mUD(int _1);

	void _0024MUD(int _1);

	PeakArenaInfo _0024nUD(int _1);

	IEnumerable<PeakArenaInfo> _0024NUD();

	bool _0024oUD(int _1, out int _1);

	int _0024OUD();

	PeakArenaInfo _0024pUD();

	int _0024gsD();

	int _0024GsD();

	bool _0024hsD(int _1, out int _1);

	void _0024HsD();

	void _0024isD();

	bool _0024IsD();

	void _0024jsD(int _1);

	int _0024JsD();

	int _0024ksD();

	void _0024KsD(int _1);

	int _0024lsD();

	int _0024LsD();

	int _0024msD();

	bool _0024MsD(ulong _1);

	ConfigDataPeakArenaProtectStarActivityInfo _0024nsD();

	void _0024NsD(PeakArenaBattleDataInfo _1);

	bool _0024osD(int _1, int _1, out int _1);

	bool _0024OsD(List<int> _1, out int _1);

	IEnumerable<PeakArenaPlayerSeasonInfo> _0024psD();

	PeakArenaPlayerSeasonInfo _0024PsD(int _1);

	IEnumerable<PeakArenaCharacterTotalInfo> _0024qsD();

	PeakArenaCharacterTotalInfo _0024QsD(int _1);

	PeakArenaAchieveInfo _0024rsD();
}
