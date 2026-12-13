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

	public static void SetHeroTags(RectTransform _1, List<HomeTravelCharacterTagType> _1)
	{
		List<string> list = new List<string>(2);
		if (_1 != null)
		{
			foreach (HomeTravelCharacterTagType item in _1)
			{
				ConfigDataHomeTravelCharacterTagTextInfo configDataHomeTravelCharacterTagTextInfo = ConfigDataHelper.ConfigDataLoader.GetConfigDataHomeTravelCharacterTagTextInfo((int)item);
				if (configDataHomeTravelCharacterTagTextInfo != null && configDataHomeTravelCharacterTagTextInfo.Visibility)
				{
					list.Add(configDataHomeTravelCharacterTagTextInfo.GetLocText());
				}
			}
		}
		SetHeroTags(_1, list);
	}

	public static void SetHeroTags(RectTransform _1, List<string> _1)
	{
		for (int i = 0; i <= 1; i++)
		{
			bool flag = _1.IsIndexValid(i) && _1.get_Item(i) != null;
			string text = $"Specialty{i + 1}";
			Transform transform = _1.Find(text);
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
					transform2.GetComponent<Text>().SetTextSafely(flag ? _1.get_Item(i) : string.Empty);
				}
			}
			else
			{
				Debug.LogError($"SetHeroTags failed! Not find child '{text}' in parent '{_1.name}', hero tag is '{(flag ? _1.get_Item(i) : string.Empty)}'.");
			}
		}
	}

	public static void SetFilterTagNameText(Text _1, HomeTravelCharacterTagType _1)
	{
		string text = string.Empty;
		if (_1 == HomeTravelCharacterTagType.HomeTravelCharacterTagType_None)
		{
			text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeTravelLoc12);
		}
		else
		{
			ConfigDataHomeTravelCharacterTagTextInfo configDataHomeTravelCharacterTagTextInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelCharacterTagTextInfo((int)_1);
			if (configDataHomeTravelCharacterTagTextInfo != null)
			{
				text = configDataHomeTravelCharacterTagTextInfo.GetLocText();
			}
		}
		_1.SetTextSafely(text);
	}

	public static void SetSpecialtyHourRateText(Text _1, int _1)
	{
		string text = _1 + "/" + ConfigDataUtils._0024nGb(StringTableId.StringTableId_Time_Hour);
		_1.SetTextSafely(text);
		_1.SetActiveSafely(_1: true);
	}

	public static void SetSpecialtyHourRateTextAndIcon(Text _1, int _1, Image _1, string _1)
	{
		SetSpecialtyHourRateText(_1, _1);
		if (string.IsNullOrEmpty(_1))
		{
			_1.SetActiveSafely(_1: false);
			return;
		}
		_1.SetSpriteSafely(AssetUtility.GetSprite(_1));
		_1.SetActiveSafely(_1: true);
	}

	public static string GetFormatTravelTime(double _1)
	{
		if (_1 < 0.0)
		{
			_1 = 0.0;
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds(_1);
		return $"{timeSpan.Days * 24 + timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
	}

	public static void SetTravelBookProgressText(Text _1, int _1, int _1)
	{
		int num = Mathf.FloorToInt((_1 > 0) ? (100f * (float)_1 / (float)_1) : 0f);
		_1.SetTextSafely($"{num}%");
	}

	public static string GetCarriageSpineAnimNameByPathDirection(TravelPathDirection _1)
	{
		switch (_1)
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

	public static void ShowMultiFoodNotEnoughTips(List<int> _1)
	{
		if (_1.IsNullOrEmpty())
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (int item2 in _1.Distinct())
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item2);
			if (configDataItemInfo != null)
			{
				string item = ConfigDataUtils._0024MGb(configDataItemInfo.ItemNameStrKey);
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
		string format = ConfigDataUtils._0024nGb(StringTableId.StringTableId_HomeTravelLoc14);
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

	public static bool IsCityUnlock(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataHomeTravelCityInfo(_1).IsCityUnlock();
	}

	public static bool IsCityUnlock(this ConfigDataHomeTravelCityInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		int _2;
		return GameStaticVar.gamePlayer._0024aPD(_1.Conditions, out _2);
	}

	public static ConfigDataHomeTravelCityDailyEventInfo GetTodayCityDailyEventVO(int _1)
	{
		DayOfWeek dayOfWeek = GameStaticVar.gamePlayer._0024dID();
		foreach (KeyValuePair<int, ConfigDataHomeTravelCityDailyEventInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelCityDailyEventInfo())
		{
			if (item.Value.CityId == _1 && item.Value.Week == (int)dayOfWeek)
			{
				return item.Value;
			}
		}
		return null;
	}

	public static int CalcSpecialtyHourRateByIntervalTime(int _1, int _1)
	{
		if (_1 <= 0 || _1 <= 0)
		{
			return 0;
		}
		return (int)Math.Floor((float)_1 * 3600f / (float)_1);
	}

	public static int CalcSpecialtyHourRateByIntervalTimeAndFixValue(int _1, int _1, double _1)
	{
		if (_1 <= 0 || _1 <= 0)
		{
			return 0;
		}
		return (int)Math.Floor((double)_1 * _1 * 3600.0 / (double)_1);
	}

	public static int GetSpecialtyHourRate(this ConfigDataHomeTravelCityLevelInfo _1)
	{
		if (_1 == null)
		{
			return 0;
		}
		if (_1.Product.IsNullOrEmpty())
		{
			return 0;
		}
		int count = _1.Product.get_Item(0).Count;
		return CalcSpecialtyHourRateByIntervalTime(_1.ProductIntervalTime, count);
	}

	public static void GetSpecialtyHourRateAndIcon(int _1, int _1, out int _1, out string _1)
	{
		_1 = 0;
		_1 = string.Empty;
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(_1, _1);
		if (homeTravelCityLevelConf == null)
		{
			return;
		}
		_1 = homeTravelCityLevelConf.GetSpecialtyHourRate();
		if (!homeTravelCityLevelConf.Product.IsNullOrEmpty())
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(homeTravelCityLevelConf.Product.get_Item(0).ItemId);
			if (configDataItemInfo != null)
			{
				_1 = configDataItemInfo.ItemIcon;
			}
		}
	}

	public static string GetSpecialtyIcon(int _1, int _1)
	{
		string result = string.Empty;
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(_1, _1);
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

	public static ItemInfo GetCityConsumeFood(int _1, int _1)
	{
		ConfigDataHomeTravelCityLevelInfo homeTravelCityLevelConf = ConfigDataLoader.Instance.GetHomeTravelCityLevelConf(_1, _1);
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
		list.Sort((ConfigDataHomeTravelFoodFixInfo configDataHomeTravelFoodFixInfo, ConfigDataHomeTravelFoodFixInfo configDataHomeTravelFoodFixInfo2) =>
		{
			IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
			int num = gamePlayer._0024Qtd(configDataHomeTravelFoodFixInfo.ID, ItemType.ItemType_HomeFood);
			int num2 = gamePlayer._0024Qtd(configDataHomeTravelFoodFixInfo2.ID, ItemType.ItemType_HomeFood);
			return (num != num2) ? (-num.CompareTo(num2)) : configDataHomeTravelFoodFixInfo.ID.CompareTo(configDataHomeTravelFoodFixInfo2.ID);
		});
		return list;
	}

	private static List<int> GetUnlockCookingFoodIds()
	{
		List<int> list = new List<int>();
		CookingHomeBuilding cookingHomeBuilding = GameStaticVar.gamePlayer._0024zAe<CookingHomeBuilding>(HomeBuildingType.HomeBuildingType_Cook);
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

	public static int GetFoodSlotCountByLevel(int _1)
	{
		int result = 0;
		foreach (ConfigDataHomeTravelFoodCountInfo item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelFoodCountInfo().Values.OrderBy((ConfigDataHomeTravelFoodCountInfo configDataHomeTravelFoodCountInfo) => configDataHomeTravelFoodCountInfo.ID).ToList())
		{
			if (item.ID <= _1)
			{
				result = item.FoodCount;
				continue;
			}
			break;
		}
		return result;
	}

	public static ConfigDataHomeTravelAchievementInfo GetTravelAchievementVO(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataHomeTravelAchievementInfo> item in ConfigDataLoader.Instance.GetAllConfigDataHomeTravelAchievementInfo())
		{
			if (item.Value != null && item.Value.EventTextId == _1)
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

	public static List<ConfigDataHomeTravelAchievementInfo> GetAchievementVOs(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataHomeTravelNoteInfo(_1).GetAchievementVOs();
	}

	public static List<ConfigDataHomeTravelAchievementInfo> GetAchievementVOs(this ConfigDataHomeTravelNoteInfo _1)
	{
		if (_1 == null || _1.Achievements.IsNullOrEmpty())
		{
			return new List<ConfigDataHomeTravelAchievementInfo>();
		}
		int count = _1.Achievements.Count;
		List<ConfigDataHomeTravelAchievementInfo> list = new List<ConfigDataHomeTravelAchievementInfo>(count);
		for (int i = 0; i < count; i++)
		{
			ConfigDataHomeTravelAchievementInfo configDataHomeTravelAchievementInfo = ConfigDataLoader.Instance.GetConfigDataHomeTravelAchievementInfo(_1.Achievements.get_Item(i));
			if (configDataHomeTravelAchievementInfo != null)
			{
				list.Add(configDataHomeTravelAchievementInfo);
			}
		}
		return list;
	}

	public static int GetAchievementCount(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataHomeTravelNoteInfo(_1).GetAchievementCount();
	}

	public static int GetAchievementCount(this ConfigDataHomeTravelNoteInfo _1)
	{
		if (_1 == null || _1.Achievements == null)
		{
			return 0;
		}
		return _1.Achievements.Count;
	}

	public static bool IsCustom(this HomeTravelInfo _1)
	{
		return _1.CustomId != 0;
	}

	public static Dictionary<HomeTravelEventPoolType, TravelStageVO> GetStages(this HomeTravelInfo _1)
	{
		Dictionary<HomeTravelEventPoolType, TravelStageVO> dictionary = new Dictionary<HomeTravelEventPoolType, TravelStageVO>();
		for (int i = 1; i <= 4; i++)
		{
			TravelStageVO travelStageVO = new TravelStageVO
			{
				EventPoolType = (HomeTravelEventPoolType)i
			};
			_1.GetStartEndTimeByEventPoolType(travelStageVO.EventPoolType, out travelStageVO.StartDt, out travelStageVO.EndDt);
			dictionary.set_Item(travelStageVO.EventPoolType, travelStageVO);
		}
		LogStages(dictionary, _1);
		return dictionary;
	}

	public static void LogStages(Dictionary<HomeTravelEventPoolType, TravelStageVO> _1, HomeTravelInfo _1)
	{
		Debug.Log(string.Format("[TravelStages] cityId: {0}, travel start: {1}, end: {2}", _1.CityId, _1.StartTime.ToString("yyyy-MM-dd HH:mm:ss:ms"), _1.EndTime.ToString("yyyy-MM-dd HH:mm:ss:ms")));
		foreach (TravelStageVO value in _1.Values)
		{
			Debug.Log("[TravelStages] " + value.ToString());
		}
	}

	public static string ToPrint(this HomeTravelEventTextProcess _1)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TextId: ");
		stringBuilder.Append(_1.TextId);
		stringBuilder.Append(", EndTime: ");
		stringBuilder.Append(_1.EndTime.ToString("yyyy-MM-dd HH:mm:ss:ms"));
		stringBuilder.Append(", IsCompleted: ");
		stringBuilder.Append(_1.IsCompleted);
		return stringBuilder.ToString();
	}

	public static bool HasCharWishLable(int _1, int _1, TravelHomeBuilding _1)
	{
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		if (staticActor == null)
		{
			return false;
		}
		HomeTravelCharacterInfo characterInfo = _1.GetCharacterInfo(_1);
		if (characterInfo == null)
		{
			return false;
		}
		ConfigDataHomeCharacterDailyMissionInfo configDataHomeCharacterDailyMissionInfo = ConfigDataLoader.Instance.GetConfigDataHomeCharacterDailyMissionInfo(characterInfo.DailyMission);
		if (configDataHomeCharacterDailyMissionInfo == null)
		{
			return false;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024kKd(configDataHomeCharacterDailyMissionInfo.ID);
		if (iLBStaticActorProcessingAchievement == null)
		{
			return false;
		}
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = iLBStaticActorProcessingAchievement._0024CKd();
		if (configDataCharacterAchievementInfo == null || configDataCharacterAchievementInfo.CompleteType != CharacterAchievementCompleteType.CharacterAchievementCompleteType_HomeTravel || configDataCharacterAchievementInfo.P1 != _1)
		{
			return false;
		}
		return !iLBStaticActorProcessingAchievement._0024EKd();
	}

	public static bool HasRedPointForTravelNote(TravelHomeBuilding _1, int _1)
	{
		return HasRedPointForTravelNote(_1, ConfigDataLoader.Instance.GetConfigDataHomeTravelNoteInfo(_1));
	}

	public static bool HasRedPointForTravelNote(TravelHomeBuilding _1, ConfigDataHomeTravelNoteInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		int iD = _1.ID;
		List<ConfigDataHomeTravelAchievementInfo> achievementVOs = _1.GetAchievementVOs();
		int count = achievementVOs.Count;
		int num = Enumerable.Count(achievementVOs, (ConfigDataHomeTravelAchievementInfo configDataHomeTravelAchievementInfo) => _1.GetAchievementInfo(configDataHomeTravelAchievementInfo.ID)?.IsComplete ?? false);
		bool num2 = count > 0 && num >= count;
		HomeTravelNoteInfo note = _1.GetNote(iD);
		if (num2 && note != null && !note.IsReceiveReward)
		{
			List<BagItem> _2 = null;
			CommonLogicUtil.ConvertDropIdToBagItemBase(_1.Reward, out _2);
			if (!_2.IsNullOrEmpty())
			{
				return true;
			}
		}
		foreach (ConfigDataHomeTravelAchievementInfo item in achievementVOs)
		{
			HomeTravelNoteAchievementInfo achievementInfo = _1.GetAchievementInfo(item.ID);
			if (achievementInfo != null && achievementInfo.IsComplete && !achievementInfo.IsReceiveReward)
			{
				List<BagItem> _2 = null;
				CommonLogicUtil.ConvertDropIdToBagItemBase(item.Reward, out _2);
				if (!_2.IsNullOrEmpty())
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HasRedPointForAnyTravelNote(TravelHomeBuilding _1)
	{
		foreach (KeyValuePair<int, ConfigDataHomeTravelNoteInfo> item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataHomeTravelNoteInfo())
		{
			ConfigDataHomeTravelNoteInfo value = item.Value;
			if (HasRedPointForTravelNote(_1, value))
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasRedPointForCity(TravelHomeBuilding _1, ConfigDataHomeTravelCityInfo _1, bool _1)
	{
		HomeBuildingBubbleInfo homeBubbleForTravelByCity = GetHomeBubbleForTravelByCity(_1, _1);
		if (_1)
		{
			if (homeBubbleForTravelByCity.m_status != HomeBubbleStatus.CanUp)
			{
				return homeBubbleForTravelByCity.m_status == HomeBubbleStatus.Completed;
			}
			return true;
		}
		return homeBubbleForTravelByCity.m_status == HomeBubbleStatus.CanUp;
	}

	public static bool HasRedPointForAnyCity(TravelHomeBuilding _1, bool _1)
	{
		foreach (KeyValuePair<int, ConfigDataHomeTravelCityInfo> item in ConfigDataHelper.ConfigDataLoader.GetAllConfigDataHomeTravelCityInfo())
		{
			ConfigDataHomeTravelCityInfo value = item.Value;
			if (HasRedPointForCity(_1, value, _1))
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
		TravelHomeBuilding travelHomeBuilding = GameStaticVar.gamePlayer._0024zAe<TravelHomeBuilding>(HomeBuildingType.HomeBuildingType_Travel);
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

	public static HomeBuildingBubbleInfo GetHomeBubbleForTravelByCity(TravelHomeBuilding _1, ConfigDataHomeTravelCityInfo _1)
	{
		int iD = _1.ID;
		HomeBuildingBubbleInfo empty = HomeBuildingBubbleInfo.Empty;
		empty.m_id = iD;
		if (!_1.IsCityUnlock())
		{
			return empty;
		}
		if (GameStaticVar.gamePlayer._0024GBe(iD, out var _2))
		{
			HomeTravelInfo travelInfo = _1.GetTravelInfo(iD);
			float totalTime = Mathf.Max(0f, (float)(travelInfo.EndTime - travelInfo.StartTime).TotalSeconds);
			empty.m_status = HomeBubbleStatus.Completed;
			empty.m_endTime = travelInfo.EndTime;
			empty.m_totalTime = totalTime;
		}
		else
		{
			switch (_2)
			{
			case 10846:
			{
				HomeTravelInfo travelInfo2 = _1.GetTravelInfo(iD);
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
				int currTravelCharacterCount = _1.GetCurrTravelCharacterCount();
				int num = GameStaticVar.gamePlayer._0024lBe();
				if (currTravelCharacterCount >= num)
				{
					break;
				}
				List<int> list = new List<int>();
				List<int> list2 = new List<int>();
				foreach (HomeTravelCharacterInfo characterInfo in _1.GetCharacterInfos())
				{
					list.Clear();
					list.Add(characterInfo.CharacterId);
					if (GameStaticVar.gamePlayer._0024gBe(iD, list, list2, out var _))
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

	public static void ShowTip1(int _1)
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeTravelLoc01, TipWindowUITask.TipType.Normal, _1);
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

	public static string GetLocName(this ConfigDataHomeTravelCityInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024MGb(_1.NameLoc);
		}
		return string.Empty;
	}

	public static string GetLocUnlockDesc(this ConfigDataHomeTravelCityInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024MGb(_1.UnlockDescLoc);
		}
		return string.Empty;
	}

	public static string GetLocText(this ConfigDataHomeTravelCharacterTagTextInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024MGb(_1.TextLoc);
		}
		return string.Empty;
	}

	public static string GetLocName(this ConfigDataHomeTravelCityDailyEventInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024MGb(_1.NameLoc);
		}
		return string.Empty;
	}

	public static string GetLocName(this ConfigDataHomeTravelNoteInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024MGb(_1.NameLoc);
		}
		return string.Empty;
	}

	public static string GetLocDescTitle(this ConfigDataHomeTravelNoteInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024MGb(_1.DescTitleLoc);
		}
		return string.Empty;
	}

	public static string GetLocDescContent(this ConfigDataHomeTravelNoteInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024MGb(_1.DescContentLoc);
		}
		return string.Empty;
	}

	public static string GetLocText(this ConfigDataHomeTravelEventTextInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024MGb(_1.TextLoc);
		}
		return string.Empty;
	}

	public static string GetLocTitle(this ConfigDataHomeTravelAchievementInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024MGb(_1.TitleLoc);
		}
		return string.Empty;
	}

	public static string GetLocDesc(this ConfigDataHomeTravelAchievementInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024MGb(_1.DescLoc);
		}
		return string.Empty;
	}

	public static string GetLocDesc(this ConfigDataHomeTravelFoodFixInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024MGb(_1.DescLoc);
		}
		return string.Empty;
	}
}
