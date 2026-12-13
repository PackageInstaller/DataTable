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

	public static bool IsOpen(bool _1 = false)
	{
		return UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_Appoint, _1);
	}

	public static void EnterAppointUI(UIIntent _1)
	{
		if (IsAppointRunning() || GameStaticVar.gamePlayer._0024Wod().State == AppointState.Complete)
		{
			AppointCancelUITask.StartUITask(_1);
		}
		else
		{
			AppointMainUITask.StartUITask(_1);
		}
	}

	public static void EnterAppointInfoUI(UIIntent _1, int _1)
	{
		AppointUnitInfo appointUnitInfo = new AppointUnitInfo(ConfigDataLoader.Instance.GetConfigDataAppointInfo(_1));
		if (!appointUnitInfo.m_isOpen)
		{
			TipWindowUITask.ShowTipWindow(appointUnitInfo.m_config.UnlockStr);
		}
		else if (IsAppointRunning() || GameStaticVar.gamePlayer._0024Wod().State == AppointState.Complete)
		{
			AppointCancelUITask.StartUITask(_1);
		}
		else
		{
			AppointInfoTask.StartUITask(_1, appointUnitInfo);
		}
	}

	public static bool IsAppointRunning()
	{
		AppointInfo appointInfo = GameStaticVar.gamePlayer._0024Wod();
		if (appointInfo != null && appointInfo.State == AppointState.Running)
		{
			return true;
		}
		return false;
	}

	public static AppointUnitInfo GetAppointUnitInfo(ConfigDataAppointInfo _1)
	{
		return new AppointUnitInfo(_1);
	}

	public static bool IsAppointUnitOpen(int _1, bool _1 = false)
	{
		bool flag = IsOpen(_1);
		if (!flag)
		{
			return flag;
		}
		ConfigDataAppointInfo configDataAppointInfo = ConfigDataLoader.Instance.GetConfigDataAppointInfo(_1);
		if (configDataAppointInfo == null)
		{
			return true;
		}
		AppointUnitInfo appointUnitInfo = new AppointUnitInfo(configDataAppointInfo);
		if (_1 && !appointUnitInfo.m_isOpen)
		{
			TipWindowUITask.ShowTipWindow(appointUnitInfo.m_config.UnlockStr);
		}
		return appointUnitInfo.m_isComplete;
	}

	public static void GetTotalCount(out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		GameFunctionType[] array = new GameFunctionType[3]
		{
			GameFunctionType.GameFunctionType_ExpInstance,
			GameFunctionType.GameFunctionType_CreateLife,
			GameFunctionType.GameFunctionType_SpiritLight
		};
		foreach (GameFunctionType gameFunctionType in array)
		{
			_1 += GameStaticVar.gamePlayer._0024xbD(gameFunctionType);
			_1 += GameStaticVar.gamePlayer._0024WbD(gameFunctionType);
		}
	}

	public static void GetAppointTotalCount(out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		foreach (GameFunctionType item in GameStaticVar.gamePlayer._0024yod())
		{
			_1 += GameStaticVar.gamePlayer._0024xbD(item);
			_1 += GameStaticVar.gamePlayer._0024WbD(item);
		}
	}

	public static void GetAppointPercent(out float _1)
	{
		AppointInfo appointInfo = GameStaticVar.gamePlayer._0024Wod();
		_1 = 0f;
		if (appointInfo.State == AppointState.Complete)
		{
			int completeRound = appointInfo.CompleteRound;
			_1 = (float)completeRound / (float)appointInfo.TotalRound;
			return;
		}
		if (appointInfo.State == AppointState.NotRunning)
		{
			_1 = 0f;
			return;
		}
		int num = appointInfo.LeftCompleteTimeSec + appointInfo.LeftRound * appointInfo.CompleteTimeSecPerRound;
		DateTime dateTime = appointInfo.StartTime.AddSeconds(num);
		int num2 = appointInfo.CompleteTimeSecPerRound * appointInfo.TotalRound;
		float num3 = (float)(dateTime - GameStaticVar.playerContext.GetCurrServerTime()).TotalSeconds / (float)num2;
		_1 = 1f - num3;
	}

	public static void GetAppointImage(out string _1)
	{
		_1 = string.Empty;
		AppointInfo appointInfo = GameStaticVar.gamePlayer._0024Wod();
		if (appointInfo.State == AppointState.NotRunning || appointInfo.AppointInfoId == 0)
		{
			return;
		}
		if (appointInfo.RewardList.Count == 0)
		{
			if (ConfigDataLoader.Instance.GetConfigDataAppointInfo(appointInfo.AppointInfoId) != null)
			{
				_1 = ConfigDataLoader.Instance.GetConfigDataAppointInfo(appointInfo.AppointInfoId).ItemICon;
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
			_1 = bagItem.ItemConfig.ItemIcon;
		}
	}

	public static void UpdateRedPoint()
	{
		bool flag = false;
		AppointInfo appointInfo = GameStaticVar.gamePlayer._0024Wod();
		if (appointInfo != null && appointInfo.State != AppointState.NotRunning)
		{
			int num = 0;
			num = ((appointInfo.State != AppointState.Complete) ? (appointInfo.TotalRound - appointInfo.LeftRound - 1) : appointInfo.TotalRound);
			if (num != LocalUserConfig.Instance.Data.m_appointRound)
			{
				flag = true;
			}
		}
		string text = Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_Appoint);
		Singleton<RedPointSystem>.Instance._0024Lpb(text, flag ? 1 : 0);
	}

	public static void ResetRecordRound()
	{
		LocalUserConfig.Instance.Data.m_appointRound = 0;
		LocalUserConfig.Instance.Save();
	}

	public static void RecordRound()
	{
		AppointInfo appointInfo = GameStaticVar.gamePlayer._0024Wod();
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

	public static int GetSpDropId(StaticActor _1, AppointActorPropertyType _1, List<AppointDropPair> _1)
	{
		int result = 0;
		switch (_1)
		{
		case AppointActorPropertyType.AppointActorPropertyType_Career:
		{
			CareerType careerType = _1._0024ibC();
			foreach (AppointDropPair item in _1)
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
			ActorSign actorSign = _1._0024gbC();
			foreach (AppointDropPair item2 in _1)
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
			InnerPowerType innerPowerType = CharacterInnerUIUtil.GetInnerPowerType(_1._0024QeC(), CharacterInnerUIUtil.GetMainLastUnit(_1._0024QeC()));
			foreach (AppointDropPair item3 in _1)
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
			ActorGender actorGender = _1._0024HbC();
			foreach (AppointDropPair item4 in _1)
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

	public static void SetAppointIds(int _1, List<int> _1)
	{
		string value = _1.Aggregate("", (string text, int num) => text + num + ",");
		PlayerPrefs.SetString(GameStaticVar.gamePlayer._0024PeD() + "AppointType" + _1, value);
		PlayerPrefs.Save();
	}

	public static List<int> GetAppointIds(int _1)
	{
		string text = PlayerPrefs.GetString(GameStaticVar.gamePlayer._0024PeD() + "AppointType" + _1);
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

	public static void HeroSignNor(List<StaticActor> _1, bool _1)
	{
		m_characterSortType = AppointActorPropertyType.AppointActorPropertyType_Unknow;
		m_notSupportGD = _1;
		_1.Sort(HeroSortItem);
	}

	public static void HeroProfSort(List<StaticActor> _1, CareerType _1, bool _1)
	{
		m_characterSortType = AppointActorPropertyType.AppointActorPropertyType_Career;
		m_notSupportGD = _1;
		m_sortCareerType = _1;
		_1.Sort(HeroSortItem);
	}

	public static void HeroSignfSort(List<StaticActor> _1, ActorSign _1, bool _1)
	{
		m_characterSortType = AppointActorPropertyType.AppointActorPropertyType_Sign;
		m_notSupportGD = _1;
		m_sortActorSign = _1;
		_1.Sort(HeroSortItem);
	}

	public static void HeroInnerSort(List<StaticActor> _1, InnerPowerType _1, bool _1)
	{
		m_characterSortType = AppointActorPropertyType.AppointActorPropertyType_InnerPowerType;
		m_notSupportGD = _1;
		m_sortPowerType = _1;
		_1.Sort(HeroSortItem);
	}

	public static void HeroGenderSort(List<StaticActor> _1, ActorGender _1, bool _1)
	{
		m_characterSortType = AppointActorPropertyType.AppointActorPropertyType_Gender;
		m_notSupportGD = _1;
		m_sortGenderType = _1;
		_1.Sort(HeroSortItem);
	}

	private static int HeroSortItem(StaticActor _1, StaticActor _1)
	{
		int num = _1._0024IbC() - _1._0024IbC();
		int num2 = _1._0024GfC() - _1._0024GfC();
		int result = _1._0024mGd().ID - _1._0024mGd().ID;
		if (m_notSupportGD)
		{
			bool flag = GodDemonUIUtil.IsGodDemon(_1._0024QeC());
			bool flag2 = GodDemonUIUtil.IsGodDemon(_1._0024QeC());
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
			int num3 = ((_1._0024gbC() == m_sortActorSign) ? 1 : 0);
			int num4 = ((_1._0024gbC() == m_sortActorSign) ? 1 : 0);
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
			int num6 = ((_1._0024ibC() == m_sortCareerType) ? 1 : 0);
			int num7 = ((_1._0024ibC() == m_sortCareerType) ? 1 : 0);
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
			int num9 = ((CharacterInnerUIUtil.GetInnerPowerType(_1._0024QeC(), CharacterInnerUIUtil.GetMainLastUnit(_1._0024QeC())) == m_sortPowerType) ? 1 : 0);
			int num10 = ((CharacterInnerUIUtil.GetInnerPowerType(_1._0024QeC(), CharacterInnerUIUtil.GetMainLastUnit(_1._0024QeC())) == m_sortPowerType) ? 1 : 0);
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
			int num12 = ((_1._0024HbC() == m_sortGenderType) ? 1 : 0);
			int num13 = ((_1._0024HbC() == m_sortGenderType) ? 1 : 0);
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
