using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerPeakArenaBase
{
	bool _0024uDe();

	List<ConfigDataPVPLobbyBattleTeamInfo> _0024UDe();

	GSPVPLobbyInfo _0024vDe();

	bool _0024VDe(int p1, List<int> p2, List<int> p3, out int p4);

	List<CharInstanceInfo> _0024wDe(PVPLobbyBattleModeType p1);

	List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024WDe(PVPLobbyBattleModeType p1);

	void _0024xDe(PVPLobbyRoomBaseInfo p1);

	void _0024XDe(PVPLobbyRoomBaseInfo p1);

	bool _0024yDe(PVPLobbyRoomUpdateState p1);

	bool _0024YDe(int p1, PVPLobbyRoomInitInfo p2, out PVPLobbyRoomBaseInfo p3, out int p4);

	bool _0024zDe(int p1, List<int> p2, out PVPLobbyRoomBaseInfo p3, out int p4);

	bool _0024ZDe(int p1, out PVPLobbyRoomBaseInfo p2, out int p3);

	bool _0024aee(int p1, string p2, out PVPLobbyRoomBaseInfo p3, out int p4);

	bool _0024Aee(int p1, bool p2, out PVPLobbyRoomBaseInfo p3, out int p4);

	bool _0024bee(List<int> p1, List<int> p2, out int p3);

	bool _0024dee(out PVPLobbyRoomBaseInfo p1, out int p2);

	void _0024Bee(PVPLobbyBattleReportInfo p1);

	List<PVPLobbyBattleReportInfo> _0024Cee();

	int _0024cee();

	int _0024QAe();

	PeakArenaPlayerInfo _0024CGD();

	PeakArenaSeasonInfo _0024dGD();

	bool _0024eGD();

	TimeSpan _0024rAe();

	void _0024RAe(DateTime p1);

	void _0024DGD(PeakArenaBattleReportInfo p1);

	List<PeakArenaBattleReportInfo> _0024SAe();

	int _0024sAe();

	bool _0024tAe(ulong p1, int p2, out int p3);

	PeakArenaBattleReportInfo _0024TAe(ulong p1);

	void _0024uAe(ulong p1);

	bool _0024UAe(out int p1);

	bool _0024vAe(int p1, int p2);

	void _0024VAe(BattleType p1, List<int> p2, List<int> p3, List<int> p4, List<int> p5);

	bool _0024wAe(int p1);

	bool _0024WAe(int p1);

	bool _0024xAe(int p1);

	bool _0024XAe(int p1);

	void _0024yAe(out List<int> p1, out List<int> p2, out List<int> p3, out List<int> p4);

	void _0024YAe(out List<int> p1, out List<int> p2);

	void _0024zAe(out List<int> p1);

	bool _0024ZAe(int p1, bool p2, int p3, out int p4);

	bool _0024abe(int p1, bool p2, int p3, out int p4);

	IStaticActor _0024Abe(int p1);

	bool _0024bbe(int p1, out int p2);

	void _0024Bbe();

	bool _0024cbe(string p1 = null);

	PeakArenaPlayOffMatchupInfo _0024WZd(string p1);

	void _0024Cbe(ulong p1);

	ulong _0024dbe();

	int _0024Dbe(int p1);

	int _0024ebe(int p1);

	bool _0024Ebe(int p1, out int p2);

	bool _0024xZd(int p1, string p2, int p3, out int p4);

	void _0024XZd(int p1, int p2, string p3, int p4);

	int _0024fbe(int p1, string p2);

	bool _0024Fbe(int p1);

	void _0024gbe(int p1);

	PeakArenaInfo _0024Gbe(int p1);

	IEnumerable<PeakArenaInfo> _0024hbe();

	bool _0024Hbe(int p1, out int p2);

	int _0024ibe();

	PeakArenaInfo _0024Ibe();

	int _0024ZyD();

	int _0024aYD();

	bool _0024AYD(int p1, out int p2);

	void _0024bYD();

	void _0024BYD();

	bool _0024cYD();

	void _0024CYD(int p1);

	int _0024dYD();

	int _0024DYD();

	void _0024eYD(int p1);

	int _0024EYD();

	int _0024fYD();

	int _0024FYD();

	bool _0024gYD(ulong p1);

	ConfigDataPeakArenaProtectStarActivityInfo _0024GYD();

	void _0024hYD(PeakArenaBattleDataInfo p1);

	bool _0024HYD(int p1, int p2, out int p3);

	bool _0024iYD(List<int> p1, out int p2);

	IEnumerable<PeakArenaPlayerSeasonInfo> _0024IYD();

	PeakArenaPlayerSeasonInfo _0024jYD(int p1);

	IEnumerable<PeakArenaCharacterTotalInfo> _0024JYD();

	PeakArenaCharacterTotalInfo _0024kYD(int p1);

	PeakArenaAchieveInfo _0024KYD();
}
