using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public interface IGamePlayerEventDispatcherBase
{
	void _0024ipd(IGamePlayerEventListener p1);

	void _0024Ipd(IGamePlayerEventListener p1);

	void _0024jpd(Action<int> p1);

	void _0024Jpd(Action<int> p1);

	void _0024kpd(Action<int, int> p1);

	void _0024Kpd(Action<int, int> p1);

	void _0024lpd(Action<CurrencyType, long> p1);

	void _0024Lpd(Action<CurrencyType, long> p1);

	void _0024mpd(Action<CurrencyType, long> p1);

	void _0024Mpd(Action<CurrencyType, long> p1);

	void _0024npd(Action<int, int> p1);

	void _0024Npd(Action<int, int> p1);

	void _0024opd(Action<DistrictType, PrestigeLevel> p1);

	void _0024Opd(Action<DistrictType, PrestigeLevel> p1);

	void _0024ppd(Action<DistrictType> p1);

	void _0024Ppd(Action<DistrictType> p1);

	void _0024qpd(Action<DistrictType> p1);

	void _0024Qpd(Action<DistrictType> p1);

	void _0024rpd(Action p1);

	void _0024Rpd(Action p1);

	void _0024spd(Action p1);

	void _0024Spd(Action p1);

	void _0024tpd(Action<int> p1);

	void _0024Tpd(Action<int> p1);

	void _0024upd(Action p1);

	void _0024Upd(Action p1);

	void _0024vpd(Action<ILBProcessingDelegateMissionBase> p1);

	void _0024Vpd(Action<ILBProcessingDelegateMissionBase> p1);

	void _0024wpd(Action<int, int, int> p1);

	void _0024Wpd(Action<int, int, int> p1);

	void _0024xpd(Action<ILBGamePlayerProcessingMissionBase, bool> p1);

	void _0024Xpd(Action<ILBGamePlayerProcessingMissionBase, bool> p1);

	void _0024ypd(Action p1);

	void _0024Ypd(Action p1);

	void _0024zpd(Action<ILBGamePlayerProcessingMissionBase> p1);

	void _0024Zpd(Action<ILBGamePlayerProcessingMissionBase> p1);

	void _0024aPd(Action<ILBGamePlayerProcessingMissionBase, int, int> p1);

	void _0024APd(Action<ILBGamePlayerProcessingMissionBase, int, int> p1);

	void _0024bPd(Action<ILBGamePlayerProcessingMissionBase> p1);

	void _0024BPd(Action<ILBGamePlayerProcessingMissionBase> p1);

	void _0024cPd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> p1);

	void _0024CPd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> p1);

	void _0024dPd(Action<List<RandomEvent>> p1);

	void _0024DPd(Action<List<RandomEvent>> p1);

	void _0024ePd(Action<GameFunctionType> p1);

	void _0024EPd(Action<GameFunctionType> p1);

	void _0024fPd(Action p1);

	void _0024FPd(Action p1);

	void _0024gPd(Action p1);

	void _0024GPd(Action p1);

	void _0024hPd(Action<List<int>> p1);

	void _0024HPd(Action<List<int>> p1);

	void _0024iPd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> p1);

	void _0024IPd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> p1);

	void _0024jPd(Action p1);

	void _0024JPd(Action p1);

	void _0024kPd(Action<UserSummary, bool> p1);

	void _0024KPd(Action<UserSummary, bool> p1);

	void _0024lPd(Action<List<ulong>> p1);

	void _0024LPd(Action<List<ulong>> p1);

	void _0024mPd(Action<BagItem> p1, ItemType p2, int p3);

	void _0024MPd(Action<BagItem> p1, ItemType p2, int p3);

	void _0024nPd(Action<int> p1);

	void _0024NPd(Action<int> p1);

	void _0024oPd(Action<DateTime> p1);

	void _0024OPd(Action<DateTime> p1);

	void _0024pPd(Action<int, bool> p1);

	void _0024PPd(Action<int, bool> p1);

	void _0024qPd(Action<int> p1);

	void _0024QPd(Action<int> p1);

	void _0024rPd(Action<ILBOperationalActivityBase> p1);

	void _0024RPd(Action<ILBOperationalActivityBase> p1);

	void _0024sPd(Action<ILBOperationalActivityBase> p1);

	void _0024SPd(Action<ILBOperationalActivityBase> p1);

	void _0024tPd(Action<ILBOperationalActivityBase> p1);

	void _0024TPd(Action<ILBOperationalActivityBase> p1);

	void _0024uPd(Action<int, int> p1);

	void _0024UPd(Action<int, int> p1);

	void _0024vPd(Action<int, int, int> p1);

	void _0024VPd(Action<int, int, int> p1);

	void _0024wPd(Action<int> p1);

	void _0024WPd(Action<int> p1);

	void _0024xPd(Action<HomeTravelEventTextProcess> p1);

	void _0024XPd(Action<HomeTravelEventTextProcess> p1);

	void _0024yPd(Action<int> p1);

	void _0024YPd(Action<int> p1);

	void _0024zPd(Action<IEnumerable<int>> p1);

	void _0024ZPd(Action<IEnumerable<int>> p1);

	void _0024aqd(Action<IEnumerable<BagItem>> p1);

	void _0024Aqd(Action<IEnumerable<BagItem>> p1);

	void _0024bqd(Action<int, int> p1);

	void _0024Bqd(Action<int, int> p1);

	void _0024cqd(Action p1);

	void _0024Cqd(Action<AppointCompleteInfo> p1);

	void _0024dqd(Action<AppointCompleteInfo> p1);

	void _0024Dqd(Action<int, bool> p1);

	void _0024eqd(Action<int, bool> p1);
}
