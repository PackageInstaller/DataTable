using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public static class TravelUIUtility
{
	public static bool IsEnableShowCharExp;

	public static bool IsEnablePreviewBook;

	public static void SetHeroTags(RectTransform p1, List<HomeTravelCharacterTagType> p2)
	{
		List<string> list = new List<string>(2);
		if (p2 != null)
		{
			foreach (HomeTravelCharacterTagType item in p2)
			{
				ConfigDataHomeTravelCharacterTagTextInfo configDataHomeTravelCharacterTagTextInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataHomeTravelCharacterTagTextInfo((int)item);
				if (configDataHomeTravelCharacterTagTextInfo != null && configDataHomeTravelCharacterTagTextInfo.Visibility)
				{
					list.Add(configDataHomeTravelCharacterTagTextInfo.GetLocText());
				}
			}
		}
		SetHeroTags(p1, list);
	}

	public static void SetHeroTags(RectTransform p1, List<string> p2)
	{
		for (int i = 0; i <= 1; i++)
		{
			bool flag = p2.IsIndexValid(i) && p2.get_Item(i) != null;
			string text = $"Specialty{i + 1}";
			Transform transform = p1.Find(text);
			if (transform != null)
			{
				CommonUIStateController component = transform.GetComponent<CommonUIStateController>();
				if ((bool)component)
				{
					component.SetToUIStateExtra(flag ? "Normal" : "Gray");
				}
				Transform transform2 = transform.Find("Text");
				if ((bool)transform2)
				{
					transform2.GetComponent<Text>().SetTextSafely(flag ? p2.get_Item(i) : string.Empty);
				}
			}
			else
			{
				Debug.LogError($"SetHeroTags failed! Not find child '{text}' in parent '{p1.name}', hero tag is '{(flag ? p2.get_Item(i) : string.Empty)}'.");
			}
		}
	}

	public static void SetFilterTagNameText(Text p1, HomeTravelCharacterTagType p2)
	{
		string p3 = string.Empty;
		if (p2 == HomeTravelCharacterTagType.HomeTravelCharacterTagType_None)
		{
			p3 = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTravelLoc12);
		}
		else
		{
			ConfigDataHomeTravelCharacterTagTextInfo configDataHomeTravelCharacterTagTextInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterTagTextInfo((int)p2);
			if (configDataHomeTravelCharacterTagTextInfo != null)
			{
				p3 = configDataHomeTravelCharacterTagTextInfo.GetLocText();
			}
		}
		p1.SetTextSafely(p3);
	}

	public static void SetSpecialtyHourRateText(Text p1, int p2)
	{
		string p3 = p2 + "/" + ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Hour);
		p1.SetTextSafely(p3);
		p1.SetActiveSafely(p2: true);
	}

	public static void SetSpecialtyHourRateTextAndIcon(Text p1, int p2, Image p3, string p4)
	{
		SetSpecialtyHourRateText(p1, p2);
		if (string.IsNullOrEmpty(p4))
		{
			p3.SetActiveSafely(p2: false);
			return;
		}
		p3.SetSpriteSafely(AssetUtility.GetSprite(p4));
		p3.SetActiveSafely(p2: true);
	}

	public static string GetFormatTravelTime(double p1)
	{
		if (p1 < 0.0)
		{
			p1 = 0.0;
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds(p1);
		return $"{timeSpan.Days * 24 + timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
	}

	public static void SetTravelBookProgressText(Text p1, int p2, int p3)
	{
		int num = Mathf.FloorToInt((p3 > 0) ? (100f * (float)p2 / (float)p3) : 0f);
		p1.SetTextSafely($"{num}%");
	}

	public static string GetCarriageSpineAnimNameByPathDirection(TravelPathDirection p1)
	{
		switch (p1)
		{
		case TravelPathDirection.RightToLeft:
		case TravelPathDirection.LeftToRight:
			return "side";
		case TravelPathDirection.TopToDown:
			return "front";
		case TravelPathDirection.DownToTop:
			return "back";
		default:
			return "front";
		}
	}

	public static void ShowMultiFoodNotEnoughTips(List<int> p1)
	{
		if (p1.IsNullOrEmpty())
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (int item2 in p1.Distinct())
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item2);
			if (configDataItemInfo != null)
			{
				string item = ConfigDataUtils._0024Shb(configDataItemInfo.ItemNameStrKey);
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		string format = ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTravelLoc14);
		for (int i = 0; i < list.Count; i++)
		{
			stringBuilder.AppendFormat(format, list.get_Item(i));
			if (i < list.Count - 1)
			{
				stringBuilder.AppendLine();
			}
		}
		TipWindowUITask.ShowTipWindow(stringBuilder.ToString());
	}

	public static bool IsCityUnlock(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataHomeTravelCityInfo(p1).IsCityUnlock();
	}

	public static bool IsCityUnlock(this ConfigDataHomeTravelCityInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		int p2;
		return GameStaticVar.gamePlayer._0024cQD(p1.Conditions, out p2);
	}

	public static ConfigDataHomeTravelCityDailyEventInfo GetTodayCityDailyEventVO(int p1)
	{
		DayOfWeek dayOfWeek = GameStaticVar.gamePlayer._0024fJD();
		foreach (KeyValuePair<int, ConfigDataHomeTravelCityDailyEventInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCityDailyEventInfo())
		{
			if (item.Value.CityId == p1 && item.Value.Week == (int)dayOfWeek)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static int CalcSpecialtyHourRateByIntervalTime(int p1, int p2)
	{
		if (p1 <= 0 || p2 <= 0)
		{
			return 0;
		}
		return (int)Math.Floor((float)p2 * 3600f / (float)p1);
	}

	public static int CalcSpecialtyHourRateByIntervalTimeAndFixValue(int p1, int p2, double p3)
	{
		if (p1 <= 0 || p2 <= 0)
		{
			return 0;
		}
		return (int)Math.Floor((double)p2 * p3 * 3600.0 / (double)p1);
	}

	public static int GetSpecialtyHourRate(this ConfigDataHomeTravelCityLevelInfo p1)
	{
		if (p1 == null)
		{
			return 0;
		}
		if (p1.Product.IsNullOrEmpty())
		{
			return 0;
		}
		int count = p1.Product.get_Item(0).Count;
		return CalcSpecialtyHourRateByIntervalTime(p1.ProductIntervalTime, count);
	}

	public static void GetSpecialtyHourRateAndIcon(int p1, int p2, out int p3, out string p4)
	{
		p3 = 0;
		p4 = string.Empty;
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(p1, p2);
		if (homeTravelCityLevelConf == null)
		{
			return;
		}
		p3 = homeTravelCityLevelConf.GetSpecialtyHourRate();
		if (!homeTravelCityLevelConf.Product.IsNullOrEmpty())
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(homeTravelCityLevelConf.Product.get_Item(0).ItemId);
			if (configDataItemInfo != null)
			{
				p4 = configDataItemInfo.ItemIcon;
			}
		}
	}

	public static string GetSpecialtyIcon(int p1, int p2)
	{
		string result = string.Empty;
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(p1, p2);
		if (homeTravelCityLevelConf == null)
		{
			return result;
		}
		if (homeTravelCityLevelConf.Product.IsNullOrEmpty())
		{
			return result;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(homeTravelCityLevelConf.Product.get_Item(0).ItemId);
		if (configDataItemInfo != null)
		{
			result = configDataItemInfo.ItemIcon;
		}
		return result;
	}

	public static ItemInfo GetCityConsumeFood(int p1, int p2)
	{
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(p1, p2);
		if (homeTravelCityLevelConf != null && !homeTravelCityLevelConf.ConsumeFood.IsNullOrEmpty())
		{
			return homeTravelCityLevelConf.ConsumeFood.get_Item(0);
		}
		return null;
	}

	public static List<ConfigDataHomeTravelFoodFixInfo> GetFoodCfgsToShow()
	{
		List<ConfigDataHomeTravelFoodFixInfo> list = new List<ConfigDataHomeTravelFoodFixInfo>();
		List<int> unlockCookingFoodIds = GetUnlockCookingFoodIds();
		if (unlockCookingFoodIds.Count == 0)
		{
			TravelDispatchUITask.Log("unlockedFoodIds is empty!");
			return list;
		}
		foreach (KeyValuePair<int, ConfigDataHomeTravelFoodFixInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelFoodFixInfo())
		{
			if (!item.Value.IsAutoFood && unlockCookingFoodIds.Contains(item.Key))
			{
				list.Add(item.Value);
			}
		}
		list.Sort((ConfigDataHomeTravelFoodFixInfo p1, ConfigDataHomeTravelFoodFixInfo p2) =>
		{
			IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
			int num = gamePlayer._0024Sud(p1.ID, ItemType.ItemType_HomeFood);
			int num2 = gamePlayer._0024Sud(p2.ID, ItemType.ItemType_HomeFood);
			return (num != num2) ? (-num.CompareTo(num2)) : p1.ID.CompareTo(p2.ID);
		});
		return list;
	}

	private static List<int> GetUnlockCookingFoodIds()
	{
		List<int> list = new List<int>();
		CookingHomeBuilding cookingHomeBuilding = GameStaticVar.gamePlayer._0024bce<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
		if (cookingHomeBuilding != null)
		{
			list.AddRange(cookingHomeBuilding.GetAllUnlockFoodIds());
		}
		return list;
	}

	public static int GetFoodSlotMaxCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataHomeTravelFoodCountInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelFoodCountInfo())
		{
			num = Math.Max(num, item.Value.FoodCount);
		}
		return num;
	}

	public static int GetFoodSlotCountByLevel(int p1)
	{
		int result = 0;
		foreach (ConfigDataHomeTravelFoodCountInfo item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelFoodCountInfo().Values.OrderBy((ConfigDataHomeTravelFoodCountInfo configDataHomeTravelFoodCountInfo) => configDataHomeTravelFoodCountInfo.ID).ToList())
		{
			if (item.ID <= p1)
			{
				result = item.FoodCount;
				continue;
			}
			break;
		}
		return result;
	}

	public static ConfigDataHomeTravelAchievementInfo GetTravelAchievementVO(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataHomeTravelAchievementInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelAchievementInfo())
		{
			if (item.Value != null && item.Value.EventTextId == p1)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static int GetAllTravelBookAchievementCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, ConfigDataHomeTravelNoteInfo> item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataHomeTravelNoteInfo())
		{
			ConfigDataHomeTravelNoteInfo value = item.Value;
			num += value.GetAchievementCount();
		}
		return num;
	}

	public static List<ConfigDataHomeTravelAchievementInfo> GetAchievementVOs(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataHomeTravelNoteInfo(p1).GetAchievementVOs();
	}

	public static List<ConfigDataHomeTravelAchievementInfo> GetAchievementVOs(this ConfigDataHomeTravelNoteInfo p1)
	{
		if (p1 == null || p1.Achievements.IsNullOrEmpty())
		{
			return new List<ConfigDataHomeTravelAchievementInfo>();
		}
		int count = p1.Achievements.Count;
		List<ConfigDataHomeTravelAchievementInfo> list = new List<ConfigDataHomeTravelAchievementInfo>(count);
		for (int i = 0; i < count; i++)
		{
			ConfigDataHomeTravelAchievementInfo configDataHomeTravelAchievementInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelAchievementInfo(p1.Achievements.get_Item(i));
			if (configDataHomeTravelAchievementInfo != null)
			{
				list.Add(configDataHomeTravelAchievementInfo);
			}
		}
		return list;
	}

	public static int GetAchievementCount(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataHomeTravelNoteInfo(p1).GetAchievementCount();
	}

	public static int GetAchievementCount(this ConfigDataHomeTravelNoteInfo p1)
	{
		if (p1 == null || p1.Achievements == null)
		{
			return 0;
		}
		return p1.Achievements.Count;
	}

	public static bool IsCustom(this HomeTravelInfo p1)
	{
		return p1.CustomId != 0;
	}

	public static Dictionary<HomeTravelEventPoolType, TravelStageVO> GetStages(this HomeTravelInfo p1)
	{
		Dictionary<HomeTravelEventPoolType, TravelStageVO> dictionary = new Dictionary<HomeTravelEventPoolType, TravelStageVO>();
		for (int i = 1; i <= 4; i++)
		{
			TravelStageVO travelStageVO = new TravelStageVO
			{
				EventPoolType = (HomeTravelEventPoolType)i
			};
			p1.GetStartEndTimeByEventPoolType(travelStageVO.EventPoolType, out travelStageVO.StartDt, out travelStageVO.EndDt);
			dictionary.set_Item(travelStageVO.EventPoolType, travelStageVO);
		}
		LogStages(dictionary, p1);
		return dictionary;
	}

	public static void LogStages(Dictionary<HomeTravelEventPoolType, TravelStageVO> p1, HomeTravelInfo p2)
	{
		Debug.Log(string.Format("[TravelStages] cityId: {0}, travel start: {1}, end: {2}", p2.CityId, p2.StartTime.ToString("yyyy-MM-dd HH:mm:ss:ms"), p2.EndTime.ToString("yyyy-MM-dd HH:mm:ss:ms")));
		foreach (TravelStageVO value in p1.Values)
		{
			Debug.Log("[TravelStages] " + value.ToString());
		}
	}

	public static string ToPrint(this HomeTravelEventTextProcess p1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TextId: ");
		stringBuilder.Append(p1.TextId);
		stringBuilder.Append(", EndTime: ");
		stringBuilder.Append(p1.EndTime.ToString("yyyy-MM-dd HH:mm:ss:ms"));
		stringBuilder.Append(", IsCompleted: ");
		stringBuilder.Append(p1.IsCompleted);
		return stringBuilder.ToString();
	}

	public static bool HasCharWishLable(int p1, int p2, TravelHomeBuilding p3)
	{
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		if (staticActor == null)
		{
			return false;
		}
		HomeTravelCharacterInfo characterInfo = p3.GetCharacterInfo(p1);
		if (characterInfo == null)
		{
			return false;
		}
		ConfigDataHomeCharacterDailyMissionInfo configDataHomeCharacterDailyMissionInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterDailyMissionInfo(characterInfo.DailyMission);
		if (configDataHomeCharacterDailyMissionInfo == null)
		{
			return false;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024mLd(configDataHomeCharacterDailyMissionInfo.ID);
		if (iLBStaticActorProcessingAchievement == null)
		{
			return false;
		}
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = iLBStaticActorProcessingAchievement._0024ELd();
		if (configDataCharacterAchievementInfo == null || configDataCharacterAchievementInfo.CompleteType != CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomeTravel || configDataCharacterAchievementInfo.P1 != p2)
		{
			return false;
		}
		return !iLBStaticActorProcessingAchievement._0024GLd();
	}

	public static bool HasRedPointForTravelNote(TravelHomeBuilding p1, int p2)
	{
		return HasRedPointForTravelNote(p1, ConfigDataLoader.Instance.GetConfigDataHomeTravelNoteInfo(p2));
	}

	public static bool HasRedPointForTravelNote(TravelHomeBuilding p1, ConfigDataHomeTravelNoteInfo p2)
	{
		if (p2 == null)
		{
			return false;
		}
		int iD = p2.ID;
		List<ConfigDataHomeTravelAchievementInfo> achievementVOs = p2.GetAchievementVOs();
		int count = achievementVOs.Count;
		int num = Enumerable.Count(achievementVOs, (ConfigDataHomeTravelAchievementInfo configDataHomeTravelAchievementInfo) => p1.GetAchievementInfo(configDataHomeTravelAchievementInfo.ID)?.IsComplete ?? false);
		bool num2 = count > 0 && num >= count;
		HomeTravelNoteInfo note = p1.GetNote(iD);
		if (num2 && note != null && !note.IsReceiveReward)
		{
			List<BagItem> p3 = null;
			CommonLogicUtil.ConvertDropIdToBagItemBase(p2.Reward, out p3);
			if (!p3.IsNullOrEmpty())
			{
				return true;
			}
		}
		foreach (ConfigDataHomeTravelAchievementInfo item in achievementVOs)
		{
			HomeTravelNoteAchievementInfo achievementInfo = p1.GetAchievementInfo(item.ID);
			if (achievementInfo != null && achievementInfo.IsComplete && !achievementInfo.IsReceiveReward)
			{
				List<BagItem> p3 = null;
				CommonLogicUtil.ConvertDropIdToBagItemBase(item.Reward, out p3);
				if (!p3.IsNullOrEmpty())
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HasRedPointForAnyTravelNote(TravelHomeBuilding p1)
	{
		foreach (KeyValuePair<int, ConfigDataHomeTravelNoteInfo> item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataHomeTravelNoteInfo())
		{
			ConfigDataHomeTravelNoteInfo value = item.Value;
			if (HasRedPointForTravelNote(p1, value))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasRedPointForCity(TravelHomeBuilding p1, ConfigDataHomeTravelCityInfo p2, bool p3)
	{
		HomeBuildingBubbleInfo homeBubbleForTravelByCity = GetHomeBubbleForTravelByCity(p1, p2);
		if (p3)
		{
			if (homeBubbleForTravelByCity.m_status != HomeBubbleStatus.CanUp)
			{
				return homeBubbleForTravelByCity.m_status == HomeBubbleStatus.Completed;
			}
			return true;
		}
		return homeBubbleForTravelByCity.m_status == HomeBubbleStatus.CanUp;
	}

	public static bool HasRedPointForAnyCity(TravelHomeBuilding p1, bool p2)
	{
		foreach (KeyValuePair<int, ConfigDataHomeTravelCityInfo> item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataHomeTravelCityInfo())
		{
			ConfigDataHomeTravelCityInfo value = item.Value;
			if (HasRedPointForCity(p1, value, p2))
			{
				return true;
			}
		}
		return false;
	}

	public static HomeBuildingBubbleInfo GetHomeBubbleForTravel()
	{
		HomeBuildingBubbleInfo result = HomeBuildingBubbleInfo.Empty;
		result.m_status = HomeBubbleStatus.None;
		result.m_buildingType = HomeBuildingType.HomeBuildingType_Travel;
		TravelHomeBuilding travelHomeBuilding = GameStaticVar.gamePlayer._0024bce<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
		if (travelHomeBuilding == null)
		{
			return result;
		}
		foreach (ConfigDataHomeTravelCityInfo item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCityInfoEx())
		{
			HomeBuildingBubbleInfo homeBubbleForTravelByCity = GetHomeBubbleForTravelByCity(travelHomeBuilding, item);
			if (homeBubbleForTravelByCity.m_status == HomeBubbleStatus.Completed)
			{
				return homeBubbleForTravelByCity;
			}
			if (homeBubbleForTravelByCity.m_status > result.m_status)
			{
				result = homeBubbleForTravelByCity;
			}
			else if (homeBubbleForTravelByCity.m_status == result.m_status && result.m_status == HomeBubbleStatus.LevelUp && homeBubbleForTravelByCity.m_endTime < result.m_endTime)
			{
				result = homeBubbleForTravelByCity;
			}
		}
		return result;
	}

	public static HomeBuildingBubbleInfo GetHomeBubbleForTravelByCity(TravelHomeBuilding p1, ConfigDataHomeTravelCityInfo p2)
	{
		int iD = p2.ID;
		HomeBuildingBubbleInfo empty = HomeBuildingBubbleInfo.Empty;
		empty.m_id = iD;
		if (!p2.IsCityUnlock())
		{
			return empty;
		}
		if (GameStaticVar.gamePlayer._0024ICe(iD, out var p3))
		{
			HomeTravelInfo travelInfo = p1.GetTravelInfo(iD);
			float totalTime = Mathf.Max(0f, (float)(travelInfo.EndTime - travelInfo.StartTime).TotalSeconds);
			empty.m_status = HomeBubbleStatus.Completed;
			empty.m_endTime = travelInfo.EndTime;
			empty.m_totalTime = totalTime;
		}
		else
		{
			switch (p3)
			{
			case 10846:
			{
				HomeTravelInfo travelInfo2 = p1.GetTravelInfo(iD);
				if (travelInfo2 != null)
				{
					float totalTime2 = Mathf.Max(0f, (float)(travelInfo2.EndTime - travelInfo2.StartTime).TotalSeconds);
					empty.m_endTime = travelInfo2.EndTime;
					empty.m_totalTime = totalTime2;
					empty.m_status = HomeBubbleStatus.LevelUp;
				}
				break;
			}
			case 10845:
			{
				int currTravelCharacterCount = p1.GetCurrTravelCharacterCount();
				int num = GameStaticVar.gamePlayer._0024nCe();
				if (currTravelCharacterCount >= num)
				{
					break;
				}
				List<int> list = new List<int>();
				List<int> p4 = new List<int>();
				foreach (HomeTravelCharacterInfo characterInfo in p1.GetCharacterInfos())
				{
					list.Clear();
					list.Add(characterInfo.CharacterId);
					if (GameStaticVar.gamePlayer._0024iCe(iD, list, p4, out var _))
					{
						empty.m_status = HomeBubbleStatus.CanUp;
						break;
					}
				}
				break;
			}
			}
		}
		return empty;
	}

	public static void ShowTip1(int p1)
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelLoc01, TipWindowUITask.TipType.Normal, p1);
	}

	public static void ShowTip2()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelLoc02);
	}

	public static void ShowTip3()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelLoc03);
	}

	public static void ShowTip4()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelLoc04);
	}

	public static void ShowTip5()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelLoc05);
	}

	public static void ShowTip6()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelLoc06);
	}

	public static string GetLocName(this ConfigDataHomeTravelCityInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.NameLoc);
		}
		return string.Empty;
	}

	public static string GetLocUnlockDesc(this ConfigDataHomeTravelCityInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.UnlockDescLoc);
		}
		return string.Empty;
	}

	public static string GetLocText(this ConfigDataHomeTravelCharacterTagTextInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.TextLoc);
		}
		return string.Empty;
	}

	public static string GetLocName(this ConfigDataHomeTravelCityDailyEventInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.NameLoc);
		}
		return string.Empty;
	}

	public static string GetLocName(this ConfigDataHomeTravelNoteInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.NameLoc);
		}
		return string.Empty;
	}

	public static string GetLocDescTitle(this ConfigDataHomeTravelNoteInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.DescTitleLoc);
		}
		return string.Empty;
	}

	public static string GetLocDescContent(this ConfigDataHomeTravelNoteInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.DescContentLoc);
		}
		return string.Empty;
	}

	public static string GetLocText(this ConfigDataHomeTravelEventTextInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.TextLoc);
		}
		return string.Empty;
	}

	public static string GetLocTitle(this ConfigDataHomeTravelAchievementInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.TitleLoc);
		}
		return string.Empty;
	}

	public static string GetLocDesc(this ConfigDataHomeTravelAchievementInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.DescLoc);
		}
		return string.Empty;
	}

	public static string GetLocDesc(this ConfigDataHomeTravelFoodFixInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.DescLoc);
		}
		return string.Empty;
	}
}
