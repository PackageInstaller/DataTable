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

	public static DelegateConditionParamInfo GetConditionParamInfo(EDelegateConditionParamType p1)
	{
		if (m_conditionParamMap.TryGetValue((int)p1, out var value))
		{
			return value;
		}
		return null;
	}

	public static bool IsMissionDistrictOpen(int p1)
	{
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo == null)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024lyD(configDataDelegateMissionInfo.District);
	}

	public static bool CanDelegateMissionStart(int p1, IList<int> p2)
	{
		List<IStaticActor> charList = GetCharList(p2);
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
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

	public static string GetConditionTargetStr(DelegateAcceptCondInfo p1)
	{
		if (m_conditionInfoMap.TryGetValue((int)p1.Type, out var value))
		{
			return value.GetTargetStr(p1);
		}
		return string.Empty;
	}

	public static string GetConditionProgressStr(DelegateAcceptCondInfo p1, IList<int> p2)
	{
		List<IStaticActor> charList = GetCharList(p2);
		if (m_conditionInfoMap.TryGetValue((int)p1.Type, out var value))
		{
			int conditionProgressCount = GetConditionProgressCount(p1, charList);
			return value.GetProgressStr(p1, conditionProgressCount);
		}
		return string.Empty;
	}

	public static bool CheckConditionReach(DelegateAcceptCondInfo p1, IList<int> p2)
	{
		if (m_conditionInfoMap.TryGetValue((int)p1.Type, out var value))
		{
			List<IStaticActor> charList = GetCharList(p2);
			int conditionProgressCount = GetConditionProgressCount(p1, charList);
			return value.CheckCountComplete(conditionProgressCount, value.GetMaxCount(p1));
		}
		return false;
	}

	public static int GetConditionProgressCount(DelegateAcceptCondInfo p1, IList<int> p2)
	{
		return GetConditionProgressCount(p1, GetCharList(p2));
	}

	public static int GetConditionProgressCount(DelegateAcceptCondInfo p1, IList<IStaticActor> p2)
	{
		int num = 0;
		if (m_conditionInfoMap.TryGetValue((int)p1.Type, out var value))
		{
			value.AnalyzeParams(p1);
			foreach (IStaticActor item in p2)
			{
				num += value.GetCount(item);
			}
		}
		return num;
	}

	public static bool CheckConditionProgressCount(DelegateAcceptCondInfo p1, IList<IStaticActor> p2)
	{
		if (m_conditionInfoMap.TryGetValue((int)p1.Type, out var value))
		{
			value.AnalyzeParams(p1);
			int num = 0;
			foreach (IStaticActor item in p2)
			{
				num += value.GetCount(item);
			}
			if (num < value.GetMaxCount(p1))
			{
				return false;
			}
		}
		return true;
	}

	public static bool CheckMissionAlwaysShow(ConfigDataDelegateMissionInfo p1)
	{
		if (!GameStaticVar.gamePlayer._0024CrD(p1.ID) && CheckMissionAlwaysShowByCondition(p1))
		{
			return true;
		}
		return false;
	}

	public static bool CheckMissionAlwaysShowByCondition(ConfigDataDelegateMissionInfo p1)
	{
		if (p1.MissionShowType != MissionShowType.MissionShowType_PlayerLevel)
		{
			return p1.MissionShowType == MissionShowType.MissionShowType_PrestigeLevel;
		}
		return true;
	}

	public static List<IStaticActor> GetCharList(IList<int> p1)
	{
		m_tempCharInfoList.Clear();
		GamePlayer gamePlayer = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer as GamePlayer;
		foreach (int item in p1)
		{
			IStaticActor staticActor = gamePlayer._0024snD(item);
			if (staticActor != null)
			{
				m_tempCharInfoList.Add(staticActor);
			}
		}
		return m_tempCharInfoList;
	}

	public static int OnRewardItemSort(ItemInfo p1, ItemInfo p2)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1.ItemId);
		ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2.ItemId);
		if (configDataItemInfo == null || configDataItemInfo2 == null)
		{
			return 0;
		}
		int num = configDataItemInfo2.Rarity.CompareTo(configDataItemInfo.Rarity);
		if (num == 0)
		{
			num = p1.ItemId.CompareTo(p2.ItemId);
		}
		return num;
	}

	public static void RefreshItemPool(GameObjectPool p1, ConfigDataDelegateMissionInfo p2, List<int> p3, bool p4)
	{
		p1.ReleaseAll();
		Predicate<ItemInfo> p5 = null;
		if (IsMissionActorPiece(p2) && p3 != null)
		{
			List<ItemInfo> actorFregmentItemList = GetActorFregmentItemList(p2, p3);
			UIUtility.RefreshItemPool(p1, actorFregmentItemList, p4, p4: false, RefreshNormalItem);
			p5 = OnCheckRemoveRewardItem;
		}
		RefreshDropGroupIdList(p2, p3, m_tempIntList, m_tempIntList2);
		RefreshItemPool(p1, m_tempIntList, p5, RefreshNormalItem);
		RefreshItemPool(p1, m_tempIntList2, p5, RefreshBonusItem);
	}

	public static void RefreshItemCtrlList(List<CommonItemIconUIController> p1, ConfigDataDelegateMissionInfo p2, List<int> p3, bool p4)
	{
		int p5 = 0;
		Predicate<ItemInfo> p6 = null;
		if (IsMissionActorPiece(p2) && p3 != null)
		{
			List<ItemInfo> actorFregmentItemList = GetActorFregmentItemList(p2, p3);
			UIUtility.RefreshItemCtrlList(p1, actorFregmentItemList, p4, p5, RefreshNormalItem);
			p5 += actorFregmentItemList.Count;
			p6 = OnCheckRemoveRewardItem;
		}
		RefreshDropGroupIdList(p2, p3, m_tempIntList, m_tempIntList2);
		RefreshItemCtrlList(p1, m_tempIntList, ref p5, p6, RefreshNormalItem);
		RefreshItemCtrlList(p1, m_tempIntList2, ref p5, p6, RefreshBonusItem);
	}

	private static List<ItemInfo> GetActorFregmentItemList(ConfigDataDelegateMissionInfo p1, List<int> p2)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		int count = GameStaticVar.gamePlayer._0024SrD(p1, p2);
		for (int i = 0; i < p2.Count; i++)
		{
			int p3 = p2.get_Item(i);
			ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p3);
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

	private static void RefreshNormalItem(CommonItemIconUIController p1, ItemInfo p2)
	{
		p1.ShowBonusMark(p1: false);
	}

	private static void RefreshBonusItem(CommonItemIconUIController p1, ItemInfo p2)
	{
		p1.ShowBonusMark(p1: true);
	}

	private static void RefreshDropGroupIdList(ConfigDataDelegateMissionInfo p1, IList<int> p2, List<int> p3, List<int> p4)
	{
		p3.Clear();
		p4.Clear();
		p3.Add(p1.CompletedDrop);
		if (p2 != null)
		{
			CheckAndAddDropByBonus(p1.BonusCond1, p1.BonusDropReward1, p2, p4);
			CheckAndAddDropByBonus(p1.BonusCond2, p1.BonusDropReward2, p2, p4);
			CheckAndAddDropByBonus(p1.BonusCond3, p1.BonusDropReward3, p2, p4);
		}
		else
		{
			p4.Add(p1.BonusDropReward1);
			p4.Add(p1.BonusDropReward2);
			p4.Add(p1.BonusDropReward3);
		}
	}

	private static void RefreshItemPool(GameObjectPool p1, List<int> p2, Predicate<ItemInfo> p3, Action<CommonItemIconUIController, ItemInfo> p4 = null)
	{
		for (int i = 0; i < p2.Count; i++)
		{
			UIUtility.AddItemInfoToListByDropGroup(p2.get_Item(i), m_tempItemInfoList);
		}
		if (p3 != null)
		{
			m_tempItemInfoList.RemoveAll(p3);
		}
		m_tempItemInfoList.Sort(UIUtility.OnBagItemSort);
		UIUtility.RefreshItemPool(p1, m_tempItemInfoList, p3: true, p4: false, p4);
		m_tempItemInfoList.Clear();
	}

	public static void RefreshItemCtrlList(List<CommonItemIconUIController> p1, List<int> p2, ref int p3, Predicate<ItemInfo> p4, Action<CommonItemIconUIController, ItemInfo> p5 = null)
	{
		m_tempItemInfoList.Clear();
		for (int i = 0; i < p2.Count; i++)
		{
			UIUtility.AddItemInfoToListByDropGroup(p2.get_Item(i), m_tempItemInfoList);
		}
		if (p4 != null)
		{
			m_tempItemInfoList.RemoveAll(p4);
		}
		m_tempItemInfoList.Sort(UIUtility.OnBagItemSort);
		for (int j = p3; j < p1.Count; j++)
		{
			int num = j - p3;
			if (num >= 0 && num < m_tempItemInfoList.Count)
			{
				ItemInfo itemInfo = m_tempItemInfoList.get_Item(num);
				CommonItemIconUIController commonItemIconUIController = p1.get_Item(j);
				commonItemIconUIController.SetItemInfo(itemInfo, itemInfo.Count > 0);
				commonItemIconUIController.SetActiveSafely(p2: true);
				p5?.Invoke(commonItemIconUIController, itemInfo);
			}
			else
			{
				p1.get_Item(j).SetActiveSafely(p2: false);
			}
		}
		p3 += m_tempItemInfoList.Count;
		m_tempItemInfoList.Clear();
	}

	private static bool OnCheckRemoveRewardItem(ItemInfo p1)
	{
		if (p1.ItemType == ItemType.ItemType_SpecialItem)
		{
			return p1.ItemId == ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_DelegateMissionSpecialDropShow);
		}
		return false;
	}

	private static void CheckAndAddDropByBonus(IList<DelegateAcceptCondInfo> p1, int p2, IList<int> p3, List<int> p4)
	{
		bool flag = true;
		foreach (DelegateAcceptCondInfo item in p1)
		{
			if (!CheckConditionReach(item, p3))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			p4.Add(p2);
		}
	}

	public static void RefreshMissionLeftTimeText(Text p1, DateTime p2, ref int p3)
	{
		TimeSpan p4 = p2 - GameStaticVar.playerContext.GetCurrServerTime();
		int num = (int)p4.TotalSeconds;
		if (num != p3)
		{
			p3 = num;
			string empty = string.Empty;
			empty = ((p3 > 0) ? UIUtility.TimeSpanToStringDay2(p4) : "--:--:--");
			p1.text = empty;
		}
	}

	public static bool IsMissionUnique(int p1)
	{
		return IsMissionUnique(ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1));
	}

	public static bool IsMissionUnique(ConfigDataDelegateMissionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return p1.Quality == DelegateQualityType.DelegateQualityType_SSR;
	}

	public static bool IsMissionActorPiece(int p1)
	{
		return IsMissionActorPiece(ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1));
	}

	public static bool IsMissionActorPiece(ConfigDataDelegateMissionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return p1.CharacterFregment > 0;
	}

	public static bool IsMissionAssist(int p1)
	{
		return IsMissionAssist(ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1));
	}

	public static bool IsMissionAssist(ConfigDataDelegateMissionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return p1.Quality == DelegateQualityType.DelegateQualityType_R;
	}

	public static bool IsMissionDaily(int p1)
	{
		return IsMissionDaily(ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1));
	}

	public static bool IsMissionDaily(ConfigDataDelegateMissionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return p1.Quality == DelegateQualityType.DelegateQualityType_SR;
	}

	public static bool IsMissionLimitDaily(int p1)
	{
		return IsMissionLimitDaily(ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1));
	}

	public static bool IsMissionLimitDaily(ConfigDataDelegateMissionInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return p1.Quality == DelegateQualityType.DelegateQualityType_Active;
	}

	public static int GetDelegateProcessSlotMaxCount()
	{
		return ConfigDataLoader.Instance.GetAllConfigDataDelegateMissionSlotInfo().Count;
	}

	public static int GetStashMissionSlotMaxCount()
	{
		return ConfigDataUtils._0024Uhb(ConfigableConstId.ConfigableConstId_MaxDelegateMissionAddSlotCount);
	}

	public static int GetStashMissionSlotCount()
	{
		return (GameStaticVar.gamePlayer as GamePlayer)._0024ZqD(RectificationFunctionType.AddDelegateSlotCount);
	}

	public static int GetProcessingMissionCount(bool p1 = false)
	{
		int num = 0;
		foreach (ILBProcessingDelegateMissionBase item in GameStaticVar.gamePlayer._0024yQD())
		{
			if (!((ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item._0024wrD()).Type == DelegateType.DelegateType_Assist) & p1) && !item._0024ZrD())
			{
				num++;
			}
		}
		return num;
	}

	public static int GetCompleteMissionCount(bool p1 = false)
	{
		int num = 0;
		foreach (ILBProcessingDelegateMissionBase item in GameStaticVar.gamePlayer._0024yQD())
		{
			if (!((ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(item._0024wrD()).Type == DelegateType.DelegateType_Assist) & p1) && item._0024ZrD())
			{
				num++;
			}
		}
		return num;
	}

	public static int GetCompleteTimeInSecond(ConfigDataDelegateMissionInfo p1)
	{
		int num = GameStaticVar.gamePlayer._0024dAe(MonthCardEffectType.MonthCardEffectType_DelegateReduceTime);
		if (num > 0 && num <= 100)
		{
			return (10000 - num * 100) * p1.CompleteTime * 60 / 10000;
		}
		return p1.CompleteTime * 60;
	}
}
