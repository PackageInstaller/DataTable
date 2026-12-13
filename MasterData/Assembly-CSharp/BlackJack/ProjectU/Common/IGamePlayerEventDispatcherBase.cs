using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public interface IGamePlayerEventDispatcherBase
{
	void _0024god(IGamePlayerEventListener _1);

	void _0024God(IGamePlayerEventListener _1);

	void _0024hod(Action<int> _1);

	void _0024Hod(Action<int> _1);

	void _0024iod(Action<int, int> _1);

	void _0024Iod(Action<int, int> _1);

	void _0024jod(Action<CurrencyType, long> _1);

	void _0024Jod(Action<CurrencyType, long> _1);

	void _0024kod(Action<CurrencyType, long> _1);

	void _0024Kod(Action<CurrencyType, long> _1);

	void _0024lod(Action<int, int> _1);

	void _0024Lod(Action<int, int> _1);

	void _0024mod(Action<DistrictType, PrestigeLevel> _1);

	void _0024Mod(Action<DistrictType, PrestigeLevel> _1);

	void _0024nod(Action<DistrictType> _1);

	void _0024Nod(Action<DistrictType> _1);

	void _0024ood(Action<DistrictType> _1);

	void _0024Ood(Action<DistrictType> _1);

	void _0024pod(Action _1);

	void _0024Pod(Action _1);

	void _0024qod(Action _1);

	void _0024Qod(Action _1);

	void _0024rod(Action<int> _1);

	void _0024Rod(Action<int> _1);

	void _0024sod(Action _1);

	void _0024Sod(Action _1);

	void _0024tod(Action<ILBProcessingDelegateMissionBase> _1);

	void _0024Tod(Action<ILBProcessingDelegateMissionBase> _1);

	void _0024uod(Action<int, int, int> _1);

	void _0024Uod(Action<int, int, int> _1);

	void _0024vod(Action<ILBGamePlayerProcessingMissionBase, bool> _1);

	void _0024Vod(Action<ILBGamePlayerProcessingMissionBase, bool> _1);

	void _0024wod(Action _1);

	void _0024Wod(Action _1);

	void _0024xod(Action<ILBGamePlayerProcessingMissionBase> _1);

	void _0024Xod(Action<ILBGamePlayerProcessingMissionBase> _1);

	void _0024yod(Action<ILBGamePlayerProcessingMissionBase, int, int> _1);

	void _0024Yod(Action<ILBGamePlayerProcessingMissionBase, int, int> _1);

	void _0024zod(Action<ILBGamePlayerProcessingMissionBase> _1);

	void _0024Zod(Action<ILBGamePlayerProcessingMissionBase> _1);

	void _0024aOd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _1);

	void _0024AOd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _1);

	void _0024bOd(Action<List<RandomEvent>> _1);

	void _0024BOd(Action<List<RandomEvent>> _1);

	void _0024cOd(Action<GameFunctionType> _1);

	void _0024COd(Action<GameFunctionType> _1);

	void _0024dOd(Action _1);

	void _0024DOd(Action _1);

	void _0024eOd(Action _1);

	void _0024EOd(Action _1);

	void _0024fOd(Action<List<int>> _1);

	void _0024FOd(Action<List<int>> _1);

	void _0024gOd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _1);

	void _0024GOd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _1);

	void _0024hOd(Action _1);

	void _0024HOd(Action _1);

	void _0024iOd(Action<UserSummary, bool> _1);

	void _0024IOd(Action<UserSummary, bool> _1);

	void _0024jOd(Action<List<ulong>> _1);

	void _0024JOd(Action<List<ulong>> _1);

	void _0024kOd(Action<BagItem> _1, ItemType _1, int _1);

	void _0024KOd(Action<BagItem> _1, ItemType _1, int _1);

	void _0024lOd(Action<int> _1);

	void _0024LOd(Action<int> _1);

	void _0024mOd(Action<DateTime> _1);

	void _0024MOd(Action<DateTime> _1);

	void _0024nOd(Action<int, bool> _1);

	void _0024NOd(Action<int, bool> _1);

	void _0024oOd(Action<int> _1);

	void _0024OOd(Action<int> _1);

	void _0024pOd(Action<ILBOperationalActivityBase> _1);

	void _0024POd(Action<ILBOperationalActivityBase> _1);

	void _0024qOd(Action<ILBOperationalActivityBase> _1);

	void _0024QOd(Action<ILBOperationalActivityBase> _1);

	void _0024rOd(Action<ILBOperationalActivityBase> _1);

	void _0024ROd(Action<ILBOperationalActivityBase> _1);

	void _0024sOd(Action<int, int> _1);

	void _0024SOd(Action<int, int> _1);

	void _0024tOd(Action<int, int, int> _1);

	void _0024TOd(Action<int, int, int> _1);

	void _0024uOd(Action<int> _1);

	void _0024UOd(Action<int> _1);

	void _0024vOd(Action<HomeTravelEventTextProcess> _1);

	void _0024VOd(Action<HomeTravelEventTextProcess> _1);

	void _0024wOd(Action<int> _1);

	void _0024WOd(Action<int> _1);

	void _0024xOd(Action<IEnumerable<int>> _1);

	void _0024XOd(Action<IEnumerable<int>> _1);

	void _0024yOd(Action<IEnumerable<BagItem>> _1);

	void _0024YOd(Action<IEnumerable<BagItem>> _1);

	void _0024zOd(Action<int, int> _1);

	void _0024ZOd(Action<int, int> _1);

	void _0024apd(Action _1);

	void _0024Apd(Action<AppointCompleteInfo> _1);

	void _0024bpd(Action<AppointCompleteInfo> _1);

	void _0024Bpd(Action<int, bool> _1);

	void _0024cpd(Action<int, bool> _1);
}
