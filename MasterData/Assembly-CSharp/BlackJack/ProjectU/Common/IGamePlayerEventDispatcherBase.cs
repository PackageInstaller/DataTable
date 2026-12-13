using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public interface IGamePlayerEventDispatcherBase
{
	void _0024dJd(IGamePlayerEventListener _1);

	void _0024DJd(IGamePlayerEventListener _1);

	void _0024eJd(Action<int> _1);

	void _0024EJd(Action<int> _1);

	void _0024fJd(Action<int, int> _1);

	void _0024FJd(Action<int, int> _1);

	void _0024gJd(Action<CurrencyType, long> _1);

	void _0024GJd(Action<CurrencyType, long> _1);

	void _0024hJd(Action<CurrencyType, long> _1);

	void _0024HJd(Action<CurrencyType, long> _1);

	void _0024iJd(Action<int, int> _1);

	void _0024IJd(Action<int, int> _1);

	void _0024jJd(Action<DistrictType, PrestigeLevel> _1);

	void _0024JJd(Action<DistrictType, PrestigeLevel> _1);

	void _0024kJd(Action<DistrictType> _1);

	void _0024KJd(Action<DistrictType> _1);

	void _0024lJd(Action<DistrictType> _1);

	void _0024LJd(Action<DistrictType> _1);

	void _0024mJd(Action _1);

	void _0024MJd(Action _1);

	void _0024nJd(Action _1);

	void _0024NJd(Action _1);

	void _0024oJd(Action<int> _1);

	void _0024OJd(Action<int> _1);

	void _0024pJd(Action _1);

	void _0024PJd(Action _1);

	void _0024qJd(Action<ILBProcessingDelegateMissionBase> _1);

	void _0024QJd(Action<ILBProcessingDelegateMissionBase> _1);

	void _0024rJd(Action<int, int, int> _1);

	void _0024RJd(Action<int, int, int> _1);

	void _0024sJd(Action<ILBGamePlayerProcessingMissionBase, bool> _1);

	void _0024SJd(Action<ILBGamePlayerProcessingMissionBase, bool> _1);

	void _0024tJd(Action _1);

	void _0024TJd(Action _1);

	void _0024uJd(Action<ILBGamePlayerProcessingMissionBase> _1);

	void _0024UJd(Action<ILBGamePlayerProcessingMissionBase> _1);

	void _0024vJd(Action<ILBGamePlayerProcessingMissionBase, int, int> _1);

	void _0024VJd(Action<ILBGamePlayerProcessingMissionBase, int, int> _1);

	void _0024wJd(Action<ILBGamePlayerProcessingMissionBase> _1);

	void _0024WJd(Action<ILBGamePlayerProcessingMissionBase> _1);

	void _0024xJd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _1);

	void _0024XJd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _1);

	void _0024yJd(Action<List<RandomEvent>> _1);

	void _0024YJd(Action<List<RandomEvent>> _1);

	void _0024zJd(Action<GameFunctionType> _1);

	void _0024ZJd(Action<GameFunctionType> _1);

	void _0024akd(Action _1);

	void _0024Akd(Action _1);

	void _0024bkd(Action _1);

	void _0024Bkd(Action _1);

	void _0024ckd(Action<List<int>> _1);

	void _0024Ckd(Action<List<int>> _1);

	void _0024dkd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _1);

	void _0024Dkd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _1);

	void _0024ekd(Action _1);

	void _0024Ekd(Action _1);

	void _0024fkd(Action<UserSummary, bool> _1);

	void _0024Fkd(Action<UserSummary, bool> _1);

	void _0024gkd(Action<List<ulong>> _1);

	void _0024Gkd(Action<List<ulong>> _1);

	void _0024hkd(Action<BagItem> _1, ItemType _1, int _1);

	void _0024Hkd(Action<BagItem> _1, ItemType _1, int _1);

	void _0024ikd(Action<int> _1);

	void _0024Ikd(Action<int> _1);

	void _0024jkd(Action<DateTime> _1);

	void _0024Jkd(Action<DateTime> _1);

	void _0024kkd(Action<int, bool> _1);

	void _0024Kkd(Action<int, bool> _1);

	void _0024lkd(Action<int> _1);

	void _0024Lkd(Action<int> _1);

	void _0024mkd(Action<ILBOperationalActivityBase> _1);

	void _0024Mkd(Action<ILBOperationalActivityBase> _1);

	void _0024nkd(Action<ILBOperationalActivityBase> _1);

	void _0024Nkd(Action<ILBOperationalActivityBase> _1);

	void _0024okd(Action<ILBOperationalActivityBase> _1);

	void _0024Okd(Action<ILBOperationalActivityBase> _1);

	void _0024pkd(Action<int, int> _1);

	void _0024Pkd(Action<int, int> _1);

	void _0024qkd(Action<int, int, int> _1);

	void _0024Qkd(Action<int, int, int> _1);

	void _0024rkd(Action<int> _1);

	void _0024Rkd(Action<int> _1);

	void _0024skd(Action<HomeTravelEventTextProcess> _1);

	void _0024Skd(Action<HomeTravelEventTextProcess> _1);

	void _0024tkd(Action<int> _1);

	void _0024Tkd(Action<int> _1);

	void _0024ukd(Action<IEnumerable<int>> _1);

	void _0024Ukd(Action<IEnumerable<int>> _1);

	void _0024vkd(Action<IEnumerable<BagItem>> _1);

	void _0024Vkd(Action<IEnumerable<BagItem>> _1);

	void _0024wkd(Action<int, int> _1);

	void _0024Wkd(Action<int, int> _1);

	void _0024xkd(Action _1);

	void _0024Xkd(Action<AppointCompleteInfo> _1);

	void _0024ykd(Action<AppointCompleteInfo> _1);

	void _0024Ykd(Action<int, bool> _1);

	void _0024zkd(Action<int, bool> _1);
}
