using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Camp;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRCollectUtils
{
	public static int m_showBoxId;

	public static ULRBoxInfo GetBoxInfoById(int p1)
	{
		return GameStaticVar.gamePlayer._0024FED().FirstOrDefault((ULRBoxInfo uLRBoxInfo) => uLRBoxInfo.BoxId == p1);
	}

	public static ULRBoxInfo GetBoxInfoDefault()
	{
		int boxId = LocalUserConfig.Instance.Data.m_ulrDefaultId;
		List<ULRBoxInfo> list = GameStaticVar.gamePlayer._0024FED().ToList();
		if (list.Count == 0)
		{
			return null;
		}
		if (boxId == 0)
		{
			return list.GetValueSafely(0);
		}
		ULRBoxInfo uLRBoxInfo = list.FirstOrDefault((ULRBoxInfo p1) => p1.BoxId == boxId);
		if (uLRBoxInfo == null)
		{
			return list.GetValueSafely(0);
		}
		return uLRBoxInfo;
	}

	public static void RegisterEvent()
	{
		GameStaticVar.gamePlayer._0024Dqd(OnBoxUpgradeEvent);
	}

	public static void UnRegisterEvent()
	{
		GameStaticVar.gamePlayer._0024eqd(OnBoxUpgradeEvent);
	}

	public static void OnBoxUpgradeEvent(int p1, bool p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(p1).ShowUnlockTip != 0)
		{
			if (!CanShowTip())
			{
				m_showBoxId = p1;
				return;
			}
			ShowUnLockTask(p1);
			m_showBoxId = 0;
		}
	}

	private static void ShowUnLockTask(int p1, Action p2 = null)
	{
		ULRBoxInfo uLRBoxInfo = GameStaticVar.gamePlayer._0024FED().FirstOrDefault((ULRBoxInfo uLRBoxInfo2) => uLRBoxInfo2.BoxId == p1);
		if (uLRBoxInfo == null)
		{
			p2?.Invoke();
		}
		else
		{
			ULRCollectUnLockUITask.StartUITask(uLRBoxInfo, null, null, p2);
		}
	}

	public static void ShowUnLockTask(Action p1 = null)
	{
		if (m_showBoxId == 0)
		{
			if (p1 != null)
			{
				p1();
			}
		}
		else if (!CanShowTip())
		{
			if (p1 != null)
			{
				p1();
			}
		}
		else if (WorldMapUtil.CurrentStateIsCamp || WorldMapUtil.IsCurMapWorldMap())
		{
			Singleton<TimerManager>.Instance.Start(0.2f, () =>
			{
				ShowUnLockTask(m_showBoxId, p1);
				m_showBoxId = 0;
			});
		}
	}

	public static bool CanShowTip()
	{
		if (WorldMapUITask.Instance != null && WorldMapUITask.Instance.State == Task.TaskState.Running && CampMapTask.Instance != null && CampMapTask.Instance.State == Task.TaskState.Running && !Singleton<GuideManager>.Instance.isGuiding && Singleton<HappeningManager>.Instance.Happening.m_step == HappeningStep.None)
		{
			return true;
		}
		return false;
	}

	public static string GetAssetByType(ULRBoxPosIndex p1, ConfigDataULRBoxOtherInfo p2)
	{
		string result = string.Empty;
		switch (p1)
		{
		case ULRBoxPosIndex.ULRBoxPosIndex_Box:
			result = p2.BoxAsset;
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HeroDisplay:
			result = p2.HeroDisplayAsset;
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_Sound:
			result = p2.CdAsset;
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_Clay:
			result = p2.ULRClayAsset;
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HangSet:
			result = p2.SetOfSetupAsset;
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HangPicture:
			result = p2.HangPaintAsset;
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HeadPorite:
			result = p2.ULRBadgeAset;
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_EntryBox:
			result = p2.EntryBoxAsset;
			break;
		}
		return result;
	}

	public static string GetNameByType(ULRBoxPosIndex p1, ConfigDataULRBoxOtherInfo p2, int p3)
	{
		string result = string.Empty;
		switch (p1)
		{
		case ULRBoxPosIndex.ULRBoxPosIndex_Box:
			result = StringTableId.StringTableId_ULRBoxName.GetString();
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HeroDisplay:
			result = StringTableId.StringTableId_ULRHeroDisplayName.GetString();
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_Sound:
			result = StringTableId.StringTableId_ULRCdName.GetString();
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_Clay:
			result = StringTableId.StringTableId_ULRClayName.GetString();
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HangSet:
			result = StringTableId.StringTableId_ULRSetUpName.GetString();
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HangPicture:
			result = StringTableId.StringTableId_ULRHangUpName.GetString();
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HeadPorite:
			result = StringTableId.StringTableId_ULRBadgeName.GetString();
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_EntryBox:
			result = StringTableId.StringTableId_ULREntryBoxName.GetString();
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HeroCard:
		{
			ConfigDataULRBoxCardInfo configDataULRBoxCardInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCardInfo(p3);
			if (configDataULRBoxCardInfo != null)
			{
				result = configDataULRBoxCardInfo.Name;
			}
			break;
		}
		}
		return result;
	}

	public static void UpdateRedPoint()
	{
		foreach (ULRBoxInfo item in GameStaticVar.gamePlayer._0024FED())
		{
			int num = PlayerPrefs.GetInt(GameStaticVar.gamePlayer._0024qkD() + "URLBoxLv" + item.BoxId);
			Debug.LogWarning("boxInfo id is " + item.BoxId + "  ret is " + num);
			string p = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_ULR_Card_ID), item.BoxId);
			Singleton<RedPointSystem>.Instance._0024WPb(p, (num == 0) ? 1 : 0);
		}
	}

	public static bool IsFrameUnlock(ULRBoxInfo p1)
	{
		int unlockHeadFrame = p1._0024aNb().UnlockHeadFrame;
		if (unlockHeadFrame == 0)
		{
			int p2 = p1.BoxConf.OtherIds.get_Item((!p1.ULRVersion) ? 1 : 0);
			unlockHeadFrame = ConfigDataLoader.Instance.GetConfigDataULRBoxOtherInfo(p2).UnlockHeadFrame;
			if (unlockHeadFrame == 0)
			{
				return false;
			}
		}
		return GameStaticVar.gamePlayer._0024eKD().Contains(unlockHeadFrame);
	}

	public static void RecordBox()
	{
		foreach (ULRBoxInfo item in GameStaticVar.gamePlayer._0024FED())
		{
			PlayerPrefs.SetInt(GameStaticVar.gamePlayer._0024qkD() + "URLBoxLv" + item.BoxId, 1);
		}
		PlayerPrefs.Save();
	}

	public static void RecordBox(int p1)
	{
		PlayerPrefs.SetInt(GameStaticVar.gamePlayer._0024qkD() + "URLBoxLv" + p1, 1);
		PlayerPrefs.Save();
	}

	public static bool IsBoxRed(int p1)
	{
		string p2 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_ULR_Card_ID), p1);
		return Singleton<RedPointSystem>.Instance._0024xPb(p2) > 0;
	}
}
