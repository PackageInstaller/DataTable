using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class DelegateUIUtility
{
	private static Dictionary<int, DelegateConditionParamInfo> m_conditionParamMap;

	private static Dictionary<int, DelegateConditionInfo> m_conditionInfoMap;

	private static List<IStaticActor> m_tempCharInfoList;

	private static List<int> m_tempIntList;

	private static List<int> m_tempIntList2;

	private static List<ItemInfo> m_tempItemInfoList;

	static DelegateUIUtility()
	{
		m_conditionParamMap = new Dictionary<int, DelegateConditionParamInfo>();
		m_conditionInfoMap = new Dictionary<int, DelegateConditionInfo>();
		m_tempCharInfoList = new List<IStaticActor>();
		m_tempIntList = new List<int>();
		m_tempIntList2 = new List<int>();
		m_tempItemInfoList = new List<ItemInfo>();
		InitConditionParamInfos();
		foreach (DelegateConditionInfo item in new List<DelegateConditionInfo>
		{
			new CharacterLevelDelegateConditionInfo(),
			new CharacterGenderDelegateConditionInfo(),
			new CharacterCareerDelegateConditionInfo(),
			new CharacterActorSignDelegateConditionInfo(),
			new CharacterRarityDelegateConditionInfo(),
			new CharacterFightDelegateConditionInfo(),
			new CharacterCliqueDelegateConditionInfo(),
			new ParticularCharacterDelegateConditionInfo(),
			new CharacterStarDelegateConditionInfo(),
			new AssignCharacterLevelDelegateConditionInfo(),
			new AssignCharacterFightDelegateConditionInfo(),
			new AssignCharacterStarDelegateConditionInfo(),
			new CharacterTotalFightConditionInfo(),
			new CharacterUseCountConditionInfo(),
			new CharacterWeaponLevelConditionInfo()
		})
		{
			item.InitParamInfoList();
			m_conditionInfoMap.Add((int)item.condType, item);
		}
	}

	private static void InitConditionParamInfos()
	{
		NameDelegateParamInfo nameDelegateParamInfo = new NameDelegateParamInfo();
		foreach (KeyValuePair<int, ConfigDataActorGenderInfo> item in ConfigDataLoader.Instance.GetAllConfigDataActorGenderInfo())
		{
			nameDelegateParamInfo.Add(item.Value.ID, item.Value.NameStrKey);
		}
		NameDelegateParamInfo nameDelegateParamInfo2 = new NameDelegateParamInfo();
		foreach (KeyValuePair<int, ConfigDataCareerInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataCareerInfo())
		{
			nameDelegateParamInfo2.Add(item2.Value.ID, item2.Value.NameStrKey);
		}
		NameDelegateParamInfo nameDelegateParamInfo3 = new NameDelegateParamInfo();
		foreach (KeyValuePair<int, ConfigDataActorSignInfo> item3 in ConfigDataLoader.Instance.GetAllConfigDataActorSignInfo())
		{
			nameDelegateParamInfo3.Add(item3.Value.ID, item3.Value.NameStrKey);
		}
		NameDelegateParamInfo nameDelegateParamInfo4 = new NameDelegateParamInfo();
		foreach (KeyValuePair<int, ConfigDataRarityInfo> item4 in ConfigDataLoader.Instance.GetAllConfigDataRarityInfo())
		{
			nameDelegateParamInfo4.Add(item4.Value.ID, item4.Value.NameStrKey);
		}
		NameDelegateParamInfo nameDelegateParamInfo5 = new NameDelegateParamInfo();
		foreach (KeyValuePair<int, ConfigDataCliqueInfo> item5 in ConfigDataLoader.Instance.GetAllConfigDataCliqueInfo())
		{
			nameDelegateParamInfo5.Add(item5.Value.ID, item5.Value.NameStrKey);
		}
		m_conditionParamMap.Add(0, new NumberDelegateParamInfo());
		m_conditionParamMap.Add(1, new ActorNameDelegateParamInfo());
		m_conditionParamMap.Add(2, nameDelegateParamInfo);
		m_conditionParamMap.Add(3, nameDelegateParamInfo2);
		m_conditionParamMap.Add(4, nameDelegateParamInfo3);
		m_conditionParamMap.Add(5, nameDelegateParamInfo4);
		m_conditionParamMap.Add(6, nameDelegateParamInfo5);
	}

	public static DelegateConditionParamInfo GetConditionParamInfo(EDelegateConditionParamType _1)
	{
		if (m_conditionParamMap.TryGetValue((int)_1, out var value))
		{
			return value;
		}
		return null;
	}

	public static bool IsMissionDistrictOpen(int _1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024jxD(configDataDelegateMissionInfo.District);
	}

	public static bool CanDelegateMissionStart(int _1, IList<int> _1)
	{
		List<IStaticActor> charList = GetCharList(_1);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo == null)
		{
			return false;
		}
		foreach (DelegateAcceptCondInfo acceptCond in configDataDelegateMissionInfo.AcceptCondList)
		{
			if (!CheckConditionProgressCount(acceptCond, charList))
			{
				return false;
			}
		}
		return true;
	}

	public static string GetConditionTargetStr(DelegateAcceptCondInfo _1)
	{
		if (m_conditionInfoMap.TryGetValue((int)_1.Type, out var value))
		{
			return value.GetTargetStr(_1);
		}
		return string.Empty;
	}

	public static string GetConditionProgressStr(DelegateAcceptCondInfo _1, IList<int> _1)
	{
		List<IStaticActor> charList = GetCharList(_1);
		if (m_conditionInfoMap.TryGetValue((int)_1.Type, out var value))
		{
			int conditionProgressCount = GetConditionProgressCount(_1, charList);
			return value.GetProgressStr(_1, conditionProgressCount);
		}
		return string.Empty;
	}

	public static bool CheckConditionReach(DelegateAcceptCondInfo _1, IList<int> _1)
	{
		if (m_conditionInfoMap.TryGetValue((int)_1.Type, out var value))
		{
			List<IStaticActor> charList = GetCharList(_1);
			int conditionProgressCount = GetConditionProgressCount(_1, charList);
			return value.CheckCountComplete(conditionProgressCount, value.GetMaxCount(_1));
		}
		return false;
	}

	public static int GetConditionProgressCount(DelegateAcceptCondInfo _1, IList<int> _1)
	{
		return GetConditionProgressCount(_1, GetCharList(_1));
	}

	public static int GetConditionProgressCount(DelegateAcceptCondInfo _1, IList<IStaticActor> _1)
	{
		int num = 0;
		if (m_conditionInfoMap.TryGetValue((int)_1.Type, out var value))
		{
			value.AnalyzeParams(_1);
			foreach (IStaticActor item in _1)
			{
				num += value.GetCount(item);
			}
		}
		return num;
	}

	public static bool CheckConditionProgressCount(DelegateAcceptCondInfo _1, IList<IStaticActor> _1)
	{
		if (m_conditionInfoMap.TryGetValue((int)_1.Type, out var value))
		{
			value.AnalyzeParams(_1);
			int num = 0;
			foreach (IStaticActor item in _1)
			{
				num += value.GetCount(item);
			}
			if (num < value.GetMaxCount(_1))
			{
				return false;
			}
		}
		return true;
	}

	public static bool CheckMissionAlwaysShow(ConfigDataDelegateMissionInfo _1)
	{
		if (!GameStaticVar.gamePlayer._0024AqD(_1.ID) && CheckMissionAlwaysShowByCondition(_1))
		{
			return true;
		}
		return false;
	}

	public static bool CheckMissionAlwaysShowByCondition(ConfigDataDelegateMissionInfo _1)
	{
		if (_1.MissionShowType != MissionShowType.MissionShowType_PlayerLevel)
		{
			return _1.MissionShowType == MissionShowType.MissionShowType_PrestigeLevel;
		}
		return true;
	}

	public static List<IStaticActor> GetCharList(IList<int> _1)
	{
		m_tempCharInfoList.Clear();
		GamePlayer gamePlayer = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer as GamePlayer;
		foreach (int item in _1)
		{
			IStaticActor staticActor = gamePlayer._0024qmD(item);
			if (staticActor != null)
			{
				m_tempCharInfoList.Add(staticActor);
			}
		}
		return m_tempCharInfoList;
	}

	public static int OnRewardItemSort(ItemInfo _1, ItemInfo _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.ItemId);
		if (configDataItemInfo == null || configDataItemInfo2 == null)
		{
			return 0;
		}
		int num = configDataItemInfo2.Rarity.CompareTo(configDataItemInfo.Rarity);
		if (num == 0)
		{
			num = _1.ItemId.CompareTo(_1.ItemId);
		}
		return num;
	}

	public static void RefreshItemPool(GameObjectPool _1, ConfigDataDelegateMissionInfo _1, List<int> _1, bool _1)
	{
		_1.ReleaseAll();
		Predicate<ItemInfo> predicate = null;
		if (IsMissionActorPiece(_1) && _1 != null)
		{
			List<ItemInfo> actorFregmentItemList = GetActorFregmentItemList(_1, _1);
			UIUtility.RefreshItemPool(_1, actorFregmentItemList, _1, _1: false, RefreshNormalItem);
			predicate = OnCheckRemoveRewardItem;
		}
		RefreshDropGroupIdList(_1, _1, m_tempIntList, m_tempIntList2);
		RefreshItemPool(_1, m_tempIntList, predicate, RefreshNormalItem);
		RefreshItemPool(_1, m_tempIntList2, predicate, RefreshBonusItem);
	}

	public static void RefreshItemCtrlList(List<CommonItemIconUIController> _1, ConfigDataDelegateMissionInfo _1, List<int> _1, bool _1)
	{
		int _2 = 0;
		Predicate<ItemInfo> predicate = null;
		if (IsMissionActorPiece(_1) && _1 != null)
		{
			List<ItemInfo> actorFregmentItemList = GetActorFregmentItemList(_1, _1);
			UIUtility.RefreshItemCtrlList(_1, actorFregmentItemList, _1, _2, RefreshNormalItem);
			_2 += actorFregmentItemList.Count;
			predicate = OnCheckRemoveRewardItem;
		}
		RefreshDropGroupIdList(_1, _1, m_tempIntList, m_tempIntList2);
		RefreshItemCtrlList(_1, m_tempIntList, ref _2, predicate, RefreshNormalItem);
		RefreshItemCtrlList(_1, m_tempIntList2, ref _2, predicate, RefreshBonusItem);
	}

	private static List<ItemInfo> GetActorFregmentItemList(ConfigDataDelegateMissionInfo _1, List<int> _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		int count = GameStaticVar.gamePlayer._0024QqD(_1, _1);
		for (int i = 0; i < _1.Count; i++)
		{
			int num = _1.get_Item(i);
			ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num);
			if (configDataCharacterBaseInfo != null)
			{
				ItemInfo itemInfo = new ItemInfo();
				itemInfo.ItemType = ItemType.ItemType_CharacterFragment;
				itemInfo.ItemId = configDataCharacterBaseInfo.FragmentItem_ID;
				itemInfo.Count = count;
				list.Add(itemInfo);
			}
		}
		return list;
	}

	private static void RefreshNormalItem(CommonItemIconUIController _1, ItemInfo _1)
	{
		_1.ShowBonusMark(_1: false);
	}

	private static void RefreshBonusItem(CommonItemIconUIController _1, ItemInfo _1)
	{
		_1.ShowBonusMark(_1: true);
	}

	private static void RefreshDropGroupIdList(ConfigDataDelegateMissionInfo _1, IList<int> _1, List<int> _1, List<int> _1)
	{
		_1.Clear();
		_1.Clear();
		_1.Add(_1.CompletedDrop);
		if (_1 != null)
		{
			CheckAndAddDropByBonus(_1.BonusCond1, _1.BonusDropReward1, _1, _1);
			CheckAndAddDropByBonus(_1.BonusCond2, _1.BonusDropReward2, _1, _1);
			CheckAndAddDropByBonus(_1.BonusCond3, _1.BonusDropReward3, _1, _1);
		}
		else
		{
			_1.Add(_1.BonusDropReward1);
			_1.Add(_1.BonusDropReward2);
			_1.Add(_1.BonusDropReward3);
		}
	}

	private static void RefreshItemPool(GameObjectPool _1, List<int> _1, Predicate<ItemInfo> _1, Action<CommonItemIconUIController, ItemInfo> _1 = null)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			UIUtility.AddItemInfoToListByDropGroup(_1.get_Item(i), m_tempItemInfoList);
		}
		if (_1 != null)
		{
			m_tempItemInfoList.RemoveAll(_1);
		}
		m_tempItemInfoList.Sort(UIUtility.OnBagItemSort);
		UIUtility.RefreshItemPool(_1, m_tempItemInfoList, _1: true, _1: false, _1);
		m_tempItemInfoList.Clear();
	}

	public static void RefreshItemCtrlList(List<CommonItemIconUIController> _1, List<int> _1, ref int _1, Predicate<ItemInfo> _1, Action<CommonItemIconUIController, ItemInfo> _1 = null)
	{
		m_tempItemInfoList.Clear();
		for (int i = 0; i < _1.Count; i++)
		{
			UIUtility.AddItemInfoToListByDropGroup(_1.get_Item(i), m_tempItemInfoList);
		}
		if (_1 != null)
		{
			m_tempItemInfoList.RemoveAll(_1);
		}
		m_tempItemInfoList.Sort(UIUtility.OnBagItemSort);
		for (int j = _1; j < _1.Count; j++)
		{
			int num = j - _1;
			if (num >= 0 && num < m_tempItemInfoList.Count)
			{
				ItemInfo itemInfo = m_tempItemInfoList.get_Item(num);
				CommonItemIconUIController commonItemIconUIController = _1.get_Item(j);
				commonItemIconUIController.SetItemInfo(itemInfo, itemInfo.Count > 0);
				commonItemIconUIController.SetActiveSafely(_1: true);
				_1?.Invoke(commonItemIconUIController, itemInfo);
			}
			else
			{
				_1.get_Item(j).SetActiveSafely(_1: false);
			}
		}
		_1 += m_tempItemInfoList.Count;
		m_tempItemInfoList.Clear();
	}

	private static bool OnCheckRemoveRewardItem(ItemInfo _1)
	{
		if (_1.ItemType == ItemType.ItemType_SpecialItem)
		{
			return _1.ItemId == ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_DelegateMissionSpecialDropShow);
		}
		return false;
	}

	private static void CheckAndAddDropByBonus(IList<DelegateAcceptCondInfo> _1, int _1, IList<int> _1, List<int> _1)
	{
		bool flag = true;
		foreach (DelegateAcceptCondInfo item in _1)
		{
			if (!CheckConditionReach(item, _1))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			_1.Add(_1);
		}
	}

	public static void RefreshMissionLeftTimeText(Text _1, DateTime _1, ref int _1)
	{
		TimeSpan timeSpan = _1 - GameStaticVar.playerContext.GetCurrServerTime();
		int num = (int)timeSpan.TotalSeconds;
		if (num != _1)
		{
			_1 = num;
			string empty = string.Empty;
			empty = ((_1 > 0) ? UIUtility.TimeSpanToStringDay2(timeSpan) : "--:--:--");
			_1.text = empty;
		}
	}

	public static bool IsMissionUnique(int _1)
	{
		return IsMissionUnique(ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1));
	}

	public static bool IsMissionUnique(ConfigDataDelegateMissionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _1.Quality == DelegateQualityType.DelegateQualityType_SSR;
	}

	public static bool IsMissionActorPiece(int _1)
	{
		return IsMissionActorPiece(ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1));
	}

	public static bool IsMissionActorPiece(ConfigDataDelegateMissionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _1.CharacterFregment > 0;
	}

	public static bool IsMissionAssist(int _1)
	{
		return IsMissionAssist(ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1));
	}

	public static bool IsMissionAssist(ConfigDataDelegateMissionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _1.Quality == DelegateQualityType.DelegateQualityType_R;
	}

	public static bool IsMissionDaily(int _1)
	{
		return IsMissionDaily(ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1));
	}

	public static bool IsMissionDaily(ConfigDataDelegateMissionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _1.Quality == DelegateQualityType.DelegateQualityType_SR;
	}

	public static bool IsMissionLimitDaily(int _1)
	{
		return IsMissionLimitDaily(ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1));
	}

	public static bool IsMissionLimitDaily(ConfigDataDelegateMissionInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _1.Quality == DelegateQualityType.DelegateQualityType_Active;
	}

	public static int GetDelegateProcessSlotMaxCount()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataDelegateMissionSlotInfo().Count;
	}

	public static int GetStashMissionSlotMaxCount()
	{
		return ConfigDataUtils._0024OGb(ConfigableConstId.ConfigableConstId_MaxDelegateMissionAddSlotCount);
	}

	public static int GetStashMissionSlotCount()
	{
		return (GameStaticVar.gamePlayer as GamePlayer)._0024XpD(RectificationFunctionType.AddDelegateSlotCount);
	}

	public static int GetProcessingMissionCount(bool _1 = false)
	{
		int num = 0;
		foreach (ILBProcessingDelegateMissionBase item in GameStaticVar.gamePlayer._0024wPD())
		{
			if (!((ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item._0024uqD()).Type == DelegateType.DelegateType_Assist) & _1) && !item._0024XqD())
			{
				num++;
			}
		}
		return num;
	}

	public static int GetCompleteMissionCount(bool _1 = false)
	{
		int num = 0;
		foreach (ILBProcessingDelegateMissionBase item in GameStaticVar.gamePlayer._0024wPD())
		{
			if (!((ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item._0024uqD()).Type == DelegateType.DelegateType_Assist) & _1) && item._0024XqD())
			{
				num++;
			}
		}
		return num;
	}

	public static int GetCompleteTimeInSecond(ConfigDataDelegateMissionInfo _1)
	{
		int num = GameStaticVar.gamePlayer._0024bZD(MonthCardEffectType.MonthCardEffectType_DelegateReduceTime);
		if (num > 0 && num <= 100)
		{
			return (10000 - num * 100) * _1.CompleteTime * 60 / 10000;
		}
		return _1.CompleteTime * 60;
	}
}
