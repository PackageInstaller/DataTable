using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IPeakArenaDataContainerBase
{
	byte NextPVPLobbyBattleReportIndex { get; set; }

	byte NextBattleReportIndex { get; set; }

	GSPVPLobbyInfo _0024fxe();

	void _0024Fxe(int _1, List<int> _1, List<int> _1);

	void _0024gxe(int _1);

	int _0024Gxe();

	List<PVPLobbyBattleReportInfo> _0024hxe();

	int _0024Hxe();

	void _0024ixe(int _1, PVPLobbyBattleReportInfo _1);

	void _0024Ixe(PVPLobbyBattleReportInfo _1);

	void _0024jxe(ulong _1);

	void _0024Jxe(PeakArenaPlayerInfo _1);

	PeakArenaPlayerInfo _0024kxe();

	void _0024Kxe(PeakArenaSeasonInfo _1);

	PeakArenaSeasonInfo _0024lxe();

	IEnumerable<PeakArenaInfo> _0024Lxe();

	PeakArenaInfo _0024mxe(int _1);

	bool _0024Mxe(int _1);

	void _0024nxe(PeakArenaInfo _1);

	void _0024Nxe(int _1);

	int _0024oxe();

	void _0024Oxe(int _1);

	void _0024pxe(int _1, int _1);

	void _0024Pxe(DateTime _1);

	void _0024qxe();

	void _0024Qxe();

	void _0024rxe(DateTime _1);

	PeakArenaBattleReportInfo _0024Rxe(ulong _1);

	int _0024sxe();

	void _0024Sxe();

	void _0024txe(int _1, PeakArenaBattleReportInfo _1);

	void _0024Txe(PeakArenaBattleReportInfo _1);

	void _0024uxe(ulong _1);

	int _0024Uxe();

	void _0024vxe(int _1);

	List<PeakArenaBattleReportInfo> _0024Vxe();

	void _0024wxe();

	void _0024Wxe(List<int> _1, List<int> _1, List<int> _1, List<int> _1);

	void _0024xxe(List<int> _1, List<int> _1);

	void _0024Xxe(List<int> _1);

	bool _0024yxe(int _1);

	bool _0024Yxe(int _1);

	bool _0024zxe(int _1);

	bool _0024Zxe(int _1);

	void _0024aXe(List<int> _1, List<int> _1);

	void _0024AXe(List<PeakArenaSelectedPublicBoxCharacterInfo> _1);

	void _0024bXe(int _1, List<int> _1, List<int> _1);

	void _0024BXe(int _1, List<int> _1, List<int> _1);

	PeakArenaPublicBoxCharacterCustomInfo _0024cXe(int _1);

	void _0024CXe(int _1, int _1);

	void _0024dXe(int _1, int _1, string _1, int _1);

	void _0024DXe(int _1);

	void _0024eXe(int _1);

	void _0024EXe(int _1);

	int _0024fXe();

	void _0024FXe(int _1);

	int _0024gXe();

	void _0024GXe(int _1);

	void _0024hXe();

	void _0024HXe();

	void _0024iXe();

	void _0024IXe();

	void _0024jXe(List<int> _1);

	void _0024JXe(int _1, int _1, PeakArenaCharCategoryType _1, bool _1, Dictionary<PeakArenaBattleCharStatisticType, int> _1, bool _1);

	void _0024kXe(int _1, int _1, int _1, bool _1);

	int _0024KXe(int _1, int _1, int _1, int _1);

	bool _0024lXe(int _1);

	PeakArenaPlayerSeasonInfo _0024LXe(int _1);

	void _0024mXe(int _1, PeakArenaInfo _1);

	IEnumerable<PeakArenaPlayerSeasonInfo> _0024MXe();

	IEnumerable<PeakArenaCharacterTotalInfo> _0024nXe();

	PeakArenaCharacterTotalInfo _0024NXe(int _1);

	PeakArenaAchieveInfo _0024oXe();

	void _0024OXe(int _1, int _1);

	void _0024pXe(int _1);

	void _0024PXe(List<int> _1);

	void _0024qXe(int _1, int _1);

	void _0024QXe(int _1);
}
