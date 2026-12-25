using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class AppointUtils
{
	public static AppointActorPropertyType m_characterSortType;

	private static bool m_notSupportGD;

	public static ActorSign m_sortActorSign = ActorSign.ActorSign_Unknow;

	public static CareerType m_sortCareerType = CareerType.CareerType_Swordsman;

	public static InnerPowerType m_sortPowerType = InnerPowerType.InnerPowerType_Unknow;

	public static ActorGender m_sortGenderType = ActorGender.ActorGender_male;

	public static bool IsOpen(bool p1 = false)
	{
		return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Appoint, p1);
	}

	public static void EnterAppointUI(UIIntent p1)
	{
		if (IsAppointRunning() || GameStaticVar.gamePlayer._0024Cud().State == AppointState.Complete)
		{
			AppointCancelUITask.StartUITask(p1);
		}
		else
		{
			AppointMainUITask.StartUITask(p1);
		}
	}

	public static void EnterAppointInfoUI(UIIntent p1, int p2)
	{
		AppointUnitInfo appointUnitInfo = new AppointUnitInfo(ConfigDataLoader.Instance.GetConfigDataAppointInfo(p2));
		if (!appointUnitInfo.m_isOpen)
		{
			TipWindowUITask.ShowTipWindow(appointUnitInfo.m_config.UnlockStr);
		}
		else if (IsAppointRunning() || GameStaticVar.gamePlayer._0024Cud().State == AppointState.Complete)
		{
			AppointCancelUITask.StartUITask(p1);
		}
		else
		{
			AppointInfoTask.StartUITask(p1, appointUnitInfo);
		}
	}

	public static bool IsAppointRunning()
	{
		AppointInfo appointInfo = GameStaticVar.gamePlayer._0024Cud();
		if (appointInfo != null && appointInfo.State == AppointState.Running)
		{
			return true;
		}
		return false;
	}

	public static AppointUnitInfo GetAppointUnitInfo(ConfigDataAppointInfo p1)
	{
		return new AppointUnitInfo(p1);
	}

	public static bool IsAppointUnitOpen(int p1, bool p2 = false)
	{
		bool flag = IsOpen(p2);
		if (!flag)
		{
			return flag;
		}
		ConfigDataAppointInfo configDataAppointInfo = ConfigDataLoader.Instance.GetConfigDataAppointInfo(p1);
		if (configDataAppointInfo == null)
		{
			return true;
		}
		AppointUnitInfo appointUnitInfo = new AppointUnitInfo(configDataAppointInfo);
		if (p2 && !appointUnitInfo.m_isOpen)
		{
			TipWindowUITask.ShowTipWindow(appointUnitInfo.m_config.UnlockStr);
		}
		return appointUnitInfo.m_isComplete;
	}

	public static void GetTotalCount(out int p1, out int p2)
	{
		p1 = 0;
		p2 = 0;
		GameFunctionType[] array = new GameFunctionType[3]
		{
			GameFunctionType.GameFunctionType_ExpInstance,
			GameFunctionType.GameFunctionType_CreateLife,
			GameFunctionType.GameFunctionType_SpiritLight
		};
		foreach (GameFunctionType p3 in array)
		{
			p1 += GameStaticVar.gamePlayer._0024XhD(p3);
			p2 += GameStaticVar.gamePlayer._0024xhD(p3);
		}
	}

	public static void GetAppointTotalCount(out int p1, out int p2)
	{
		p1 = 0;
		p2 = 0;
		foreach (GameFunctionType item in GameStaticVar.gamePlayer._0024eud())
		{
			p1 += GameStaticVar.gamePlayer._0024XhD(item);
			p2 += GameStaticVar.gamePlayer._0024xhD(item);
		}
	}

	public static void GetAppointPercent(out float p1)
	{
		AppointInfo appointInfo = GameStaticVar.gamePlayer._0024Cud();
		p1 = 0f;
		if (appointInfo.State == AppointState.Complete)
		{
			int completeRound = appointInfo.CompleteRound;
			p1 = (float)completeRound / (float)appointInfo.TotalRound;
			return;
		}
		if (appointInfo.State == AppointState.NotRunning)
		{
			p1 = 0f;
			return;
		}
		int num = appointInfo.LeftCompleteTimeSec + appointInfo.LeftRound * appointInfo.CompleteTimeSecPerRound;
		DateTime dateTime = appointInfo.StartTime.AddSeconds(num);
		int num2 = appointInfo.CompleteTimeSecPerRound * appointInfo.TotalRound;
		float num3 = (float)(dateTime - GameStaticVar.playerContext.GetCurrServerTime()).TotalSeconds / (float)num2;
		p1 = 1f - num3;
	}

	public static void GetAppointImage(out string p1)
	{
		p1 = string.Empty;
		AppointInfo appointInfo = GameStaticVar.gamePlayer._0024Cud();
		if (appointInfo.State == AppointState.NotRunning || appointInfo.AppointInfoId == 0)
		{
			return;
		}
		if (appointInfo.RewardList.Count == 0)
		{
			if (ConfigDataLoader.Instance.GetConfigDataAppointInfo(appointInfo.AppointInfoId) != null)
			{
				p1 = ConfigDataLoader.Instance.GetConfigDataAppointInfo(appointInfo.AppointInfoId).ItemICon;
			}
			return;
		}
		BagItem bagItem = null;
		foreach (AppointRewardInfo reward in appointInfo.RewardList)
		{
			foreach (BagItem reward2 in reward.Rewards)
			{
				if (bagItem == null)
				{
					bagItem = reward2;
				}
				else if (reward2.ItemConfig.Rarity > bagItem.ItemConfig.Rarity)
				{
					bagItem = reward2;
				}
				else if (reward2.ItemConfig.Rarity == bagItem.ItemConfig.Rarity && reward2.m_count > bagItem.m_count)
				{
					bagItem = reward2;
				}
				if (bagItem != null && bagItem.ItemConfig.Rarity == Rarity.Rarity_SSR)
				{
					break;
				}
			}
		}
		if (bagItem != null)
		{
			p1 = bagItem.ItemConfig.ItemIcon;
		}
	}

	public static void UpdateRedPoint()
	{
		bool flag = false;
		AppointInfo appointInfo = GameStaticVar.gamePlayer._0024Cud();
		if (appointInfo != null && appointInfo.State != AppointState.NotRunning)
		{
			int num = 0;
			num = ((appointInfo.State != AppointState.Complete) ? (appointInfo.TotalRound - appointInfo.LeftRound - 1) : appointInfo.TotalRound);
			if (num != LocalUserConfig.Instance.Data.m_appointRound)
			{
				flag = true;
			}
		}
		string p = Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_Appoint);
		Singleton<RedPointSystem>.Instance._0024WPb(p, flag ? 1 : 0);
	}

	public static void ResetRecordRound()
	{
		LocalUserConfig.Instance.Data.m_appointRound = 0;
		LocalUserConfig.Instance.Save();
	}

	public static void RecordRound()
	{
		AppointInfo appointInfo = GameStaticVar.gamePlayer._0024Cud();
		if (appointInfo != null)
		{
			if (appointInfo.State == AppointState.Complete)
			{
				LocalUserConfig.Instance.Data.m_appointRound = appointInfo.TotalRound;
			}
			else
			{
				LocalUserConfig.Instance.Data.m_appointRound = appointInfo.TotalRound - appointInfo.LeftRound - 1;
			}
			LocalUserConfig.Instance.Save();
		}
	}

	public static int GetSpDropId(StaticActor p1, AppointActorPropertyType p2, List<AppointDropPair> p3)
	{
		int result = 0;
		switch (p2)
		{
		case AppointActorPropertyType.AppointActorPropertyType_Career:
		{
			CareerType careerType = p1._0024ZgC();
			foreach (AppointDropPair item in p3)
			{
				if (item.Property == (int)careerType)
				{
					result = item.DropId;
					break;
				}
			}
			break;
		}
		case AppointActorPropertyType.AppointActorPropertyType_Sign:
		{
			ActorSign actorSign = p1._0024XgC();
			foreach (AppointDropPair item2 in p3)
			{
				if (item2.Property == (int)actorSign)
				{
					result = item2.DropId;
					break;
				}
			}
			break;
		}
		case AppointActorPropertyType.AppointActorPropertyType_InnerPowerType:
		{
			InnerPowerType innerPowerType = CharacterInnerUIUtil.GetInnerPowerType(p1._0024IJC(), CharacterInnerUIUtil.GetMainLastUnit(p1._0024IJC()));
			foreach (AppointDropPair item3 in p3)
			{
				if (item3.Property == (int)innerPowerType)
				{
					result = item3.DropId;
					break;
				}
			}
			break;
		}
		case AppointActorPropertyType.AppointActorPropertyType_Gender:
		{
			ActorGender actorGender = p1._0024zgC();
			foreach (AppointDropPair item4 in p3)
			{
				if (item4.Property == (int)actorGender)
				{
					result = item4.DropId;
					break;
				}
			}
			break;
		}
		}
		return result;
	}

	public static void SetAppointIds(int p1, List<int> p2)
	{
		string value = p2.Aggregate("", (string text, int num) => text + num + ",");
		PlayerPrefs.SetString(GameStaticVar.gamePlayer._0024qkD() + "AppointType" + p1, value);
		PlayerPrefs.Save();
	}

	public static List<int> GetAppointIds(int p1)
	{
		string text = PlayerPrefs.GetString(GameStaticVar.gamePlayer._0024qkD() + "AppointType" + p1);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		string[] array = text.Split(',');
		List<int> list = new List<int>();
		string[] array2 = array;
		foreach (string text2 in array2)
		{
			if (!string.IsNullOrEmpty(text2))
			{
				list.Add(int.Parse(text2));
			}
		}
		return list;
	}

	public static void HeroSignNor(List<StaticActor> p1, bool p2)
	{
		m_characterSortType = AppointActorPropertyType.AppointActorPropertyType_Unknow;
		m_notSupportGD = p2;
		p1.Sort(HeroSortItem);
	}

	public static void HeroProfSort(List<StaticActor> p1, CareerType p2, bool p3)
	{
		m_characterSortType = AppointActorPropertyType.AppointActorPropertyType_Career;
		m_notSupportGD = p3;
		m_sortCareerType = p2;
		p1.Sort(HeroSortItem);
	}

	public static void HeroSignfSort(List<StaticActor> p1, ActorSign p2, bool p3)
	{
		m_characterSortType = AppointActorPropertyType.AppointActorPropertyType_Sign;
		m_notSupportGD = p3;
		m_sortActorSign = p2;
		p1.Sort(HeroSortItem);
	}

	public static void HeroInnerSort(List<StaticActor> p1, InnerPowerType p2, bool p3)
	{
		m_characterSortType = AppointActorPropertyType.AppointActorPropertyType_InnerPowerType;
		m_notSupportGD = p3;
		m_sortPowerType = p2;
		p1.Sort(HeroSortItem);
	}

	public static void HeroGenderSort(List<StaticActor> p1, ActorGender p2, bool p3)
	{
		m_characterSortType = AppointActorPropertyType.AppointActorPropertyType_Gender;
		m_notSupportGD = p3;
		m_sortGenderType = p2;
		p1.Sort(HeroSortItem);
	}

	private static int HeroSortItem(StaticActor p1, StaticActor p2)
	{
		int num = p2._0024aGC() - p1._0024aGC();
		int num2 = p2._0024AKC() - p1._0024AKC();
		int result = p1._0024Qmd().ID - p2._0024Qmd().ID;
		if (m_notSupportGD)
		{
			bool flag = GodDemonUIUtil.IsGodDemon(p1._0024IJC());
			bool flag2 = GodDemonUIUtil.IsGodDemon(p2._0024IJC());
			if (flag != flag2)
			{
				if (!flag)
				{
					return -1;
				}
				return 1;
			}
		}
		if (m_characterSortType == AppointActorPropertyType.AppointActorPropertyType_Sign)
		{
			int num3 = ((p2._0024XgC() == m_sortActorSign) ? 1 : 0);
			int num4 = ((p1._0024XgC() == m_sortActorSign) ? 1 : 0);
			int num5 = num3 - num4;
			if (num5 != 0)
			{
				return num5;
			}
			if (num2 != 0)
			{
				return num2;
			}
			return result;
		}
		if (m_characterSortType == AppointActorPropertyType.AppointActorPropertyType_Career)
		{
			int num6 = ((p2._0024ZgC() == m_sortCareerType) ? 1 : 0);
			int num7 = ((p1._0024ZgC() == m_sortCareerType) ? 1 : 0);
			int num8 = num6 - num7;
			if (num8 != 0)
			{
				return num8;
			}
			if (num2 != 0)
			{
				return num2;
			}
			return result;
		}
		if (m_characterSortType == AppointActorPropertyType.AppointActorPropertyType_InnerPowerType)
		{
			int num9 = ((CharacterInnerUIUtil.GetInnerPowerType(p2._0024IJC(), CharacterInnerUIUtil.GetMainLastUnit(p2._0024IJC())) == m_sortPowerType) ? 1 : 0);
			int num10 = ((CharacterInnerUIUtil.GetInnerPowerType(p1._0024IJC(), CharacterInnerUIUtil.GetMainLastUnit(p1._0024IJC())) == m_sortPowerType) ? 1 : 0);
			int num11 = num9 - num10;
			if (num11 != 0)
			{
				return num11;
			}
			if (num2 != 0)
			{
				return num2;
			}
			return result;
		}
		if (m_characterSortType == AppointActorPropertyType.AppointActorPropertyType_Gender)
		{
			int num12 = ((p2._0024zgC() == m_sortGenderType) ? 1 : 0);
			int num13 = ((p1._0024zgC() == m_sortGenderType) ? 1 : 0);
			int num14 = num12 - num13;
			if (num14 != 0)
			{
				return num14;
			}
			if (num2 != 0)
			{
				return num2;
			}
			return result;
		}
		if (num != 0)
		{
			return num;
		}
		if (num2 != 0)
		{
			return num2;
		}
		return result;
	}
}
