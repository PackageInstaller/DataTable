using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerPeakArenaBase
{
	bool _0024LCe();

	List<ConfigDataPVPLobbyBattleTeamInfo> _0024mCe();

	GSPVPLobbyInfo _0024MCe();

	bool _0024nCe(int _1, List<int> _1, List<int> _1, out int _1);

	List<CharInstanceInfo> _0024NCe(PVPLobbyBattleModeType _1);

	List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024oCe(PVPLobbyBattleModeType _1);

	void _0024OCe(PVPLobbyRoomBaseInfo _1);

	void _0024pCe(PVPLobbyRoomBaseInfo _1);

	bool _0024PCe(PVPLobbyRoomUpdateState _1);

	bool _0024qCe(int _1, PVPLobbyRoomInitInfo _1, out PVPLobbyRoomBaseInfo _1, out int _1);

	bool _0024QCe(int _1, List<int> _1, out PVPLobbyRoomBaseInfo _1, out int _1);

	bool _0024rCe(int _1, out PVPLobbyRoomBaseInfo _1, out int _1);

	bool _0024RCe(int _1, string _1, out PVPLobbyRoomBaseInfo _1, out int _1);

	bool _0024sCe(int _1, bool _1, out PVPLobbyRoomBaseInfo _1, out int _1);

	bool _0024SCe(List<int> _1, List<int> _1, out int _1);

	bool _0024UCe(out PVPLobbyRoomBaseInfo _1, out int _1);

	void _0024tCe(PVPLobbyBattleReportInfo _1);

	List<PVPLobbyBattleReportInfo> _0024uCe();

	int _0024TCe();

	int _0024OZD();

	PeakArenaPlayerInfo _0024AFD();

	PeakArenaSeasonInfo _0024bFD();

	bool _0024cFD();

	TimeSpan _0024pZD();

	void _0024PZD(DateTime _1);

	void _0024BFD(PeakArenaBattleReportInfo _1);

	List<PeakArenaBattleReportInfo> _0024QZD();

	int _0024qZD();

	bool _0024rZD(ulong _1, int _1, out int _1);

	PeakArenaBattleReportInfo _0024RZD(ulong _1);

	void _0024sZD(ulong _1);

	bool _0024SZD(out int _1);

	bool _0024tZD(int _1, int _1);

	void _0024TZD(BattleType _1, List<int> _1, List<int> _1, List<int> _1, List<int> _1);

	bool _0024uZD(int _1);

	bool _0024UZD(int _1);

	bool _0024vZD(int _1);

	bool _0024VZD(int _1);

	void _0024wZD(out List<int> _1, out List<int> _1, out List<int> _1, out List<int> _1);

	void _0024WZD(out List<int> _1, out List<int> _1);

	void _0024xZD(out List<int> _1);

	bool _0024XZD(int _1, bool _1, int _1, out int _1);

	bool _0024yZD(int _1, bool _1, int _1, out int _1);

	IStaticActor _0024YZD(int _1);

	bool _0024zZD(int _1, out int _1);

	void _0024ZZD();

	bool _0024aae(string _1 = null);

	PeakArenaPlayOffMatchupInfo _0024UYd(string _1);

	void _0024Aae(ulong _1);

	ulong _0024bae();

	int _0024Bae(int _1);

	int _0024cae(int _1);

	bool _0024Cae(int _1, out int _1);

	bool _0024vYd(int _1, string _1, int _1, out int _1);

	void _0024VYd(int _1, int _1, string _1, int _1);

	int _0024dae(int _1, string _1);

	bool _0024Dae(int _1);

	void _0024eae(int _1);

	PeakArenaInfo _0024Eae(int _1);

	IEnumerable<PeakArenaInfo> _0024fae();

	bool _0024Fae(int _1, out int _1);

	int _0024gae();

	PeakArenaInfo _0024Gae();

	int _0024XxD();

	int _0024yxD();

	bool _0024YxD(int _1, out int _1);

	void _0024zxD();

	void _0024ZxD();

	bool _0024aXD();

	void _0024AXD(int _1);

	int _0024bXD();

	int _0024BXD();

	void _0024cXD(int _1);

	int _0024CXD();

	int _0024dXD();

	int _0024DXD();

	bool _0024eXD(ulong _1);

	ConfigDataPeakArenaProtectStarActivityInfo _0024EXD();

	void _0024fXD(PeakArenaBattleDataInfo _1);

	bool _0024FXD(int _1, int _1, out int _1);

	bool _0024gXD(List<int> _1, out int _1);

	IEnumerable<PeakArenaPlayerSeasonInfo> _0024GXD();

	PeakArenaPlayerSeasonInfo _0024hXD(int _1);

	IEnumerable<PeakArenaCharacterTotalInfo> _0024HXD();

	PeakArenaCharacterTotalInfo _0024iXD(int _1);

	PeakArenaAchieveInfo _0024IXD();
}
