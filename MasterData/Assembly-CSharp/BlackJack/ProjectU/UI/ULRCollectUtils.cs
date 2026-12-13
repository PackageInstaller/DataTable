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

	public static ULRBoxInfo GetBoxInfoById(int _1)
	{
		return GameStaticVar.gamePlayer._0024gYd().FirstOrDefault((ULRBoxInfo uLRBoxInfo) => uLRBoxInfo.BoxId == _1);
	}

	public static ULRBoxInfo GetBoxInfoDefault()
	{
		int boxId = LocalUserConfig.Instance.Data.m_ulrDefaultId;
		List<ULRBoxInfo> list = GameStaticVar.gamePlayer._0024gYd().ToList();
		if (list.Count == 0)
		{
			return null;
		}
		if (boxId == 0)
		{
			return list.GetValueSafely(0);
		}
		ULRBoxInfo uLRBoxInfo = list.FirstOrDefault((ULRBoxInfo uLRBoxInfo2) => uLRBoxInfo2.BoxId == boxId);
		if (uLRBoxInfo == null)
		{
			return list.GetValueSafely(0);
		}
		return uLRBoxInfo;
	}

	public static void RegisterEvent()
	{
		GameStaticVar.gamePlayer._0024Ykd(OnBoxUpgradeEvent);
	}

	public static void UnRegisterEvent()
	{
		GameStaticVar.gamePlayer._0024zkd(OnBoxUpgradeEvent);
	}

	public static void OnBoxUpgradeEvent(int _1, bool _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataULRBoxInfo(_1).ShowUnlockTip != 0)
		{
			if (!CanShowTip())
			{
				m_showBoxId = _1;
				return;
			}
			ShowUnLockTask(_1);
			m_showBoxId = 0;
		}
	}

	private static void ShowUnLockTask(int _1, Action _1 = null)
	{
		ULRBoxInfo uLRBoxInfo = GameStaticVar.gamePlayer._0024gYd().FirstOrDefault((ULRBoxInfo uLRBoxInfo2) => uLRBoxInfo2.BoxId == _1);
		if (uLRBoxInfo == null)
		{
			_1?.Invoke();
		}
		else
		{
			ULRCollectUnLockUITask.StartUITask(uLRBoxInfo, null, null, _1);
		}
	}

	public static void ShowUnLockTask(Action _1 = null)
	{
		if (m_showBoxId == 0)
		{
			if (_1 != null)
			{
				_1();
			}
		}
		else if (!CanShowTip())
		{
			if (_1 != null)
			{
				_1();
			}
		}
		else if (WorldMapUtil.CurrentStateIsCamp || WorldMapUtil.IsCurMapWorldMap())
		{
			Singleton<TimerManager>.Instance.Start(0.2f, () =>
			{
				ShowUnLockTask(m_showBoxId, _1);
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

	public static string GetAssetByType(ULRBoxPosIndex _1, ConfigDataULRBoxOtherInfo _1)
	{
		string result = string.Empty;
		switch (_1)
		{
		case ULRBoxPosIndex.ULRBoxPosIndex_Box:
			result = _1.BoxAsset;
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HeroDisplay:
			result = _1.HeroDisplayAsset;
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_Sound:
			result = _1.CdAsset;
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_Clay:
			result = _1.ULRClayAsset;
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HangSet:
			result = _1.SetOfSetupAsset;
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HangPicture:
			result = _1.HangPaintAsset;
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_HeadPorite:
			result = _1.ULRBadgeAset;
			break;
		case ULRBoxPosIndex.ULRBoxPosIndex_EntryBox:
			result = _1.EntryBoxAsset;
			break;
		}
		return result;
	}

	public static string GetNameByType(ULRBoxPosIndex _1, ConfigDataULRBoxOtherInfo _1, int _1)
	{
		string result = string.Empty;
		switch (_1)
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
			ConfigDataULRBoxCardInfo configDataULRBoxCardInfo = ConfigDataLoader.Instance.GetConfigDataULRBoxCardInfo(_1);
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
		foreach (ULRBoxInfo item in GameStaticVar.gamePlayer._0024gYd())
		{
			int num = PlayerPrefs.GetInt(GameStaticVar.gamePlayer._0024PeD() + "URLBoxLv" + item.BoxId);
			Debug.LogWarning("boxInfo id is " + item.BoxId + "  ret is " + num);
			string text = string.Format(Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_ULR_Card_ID), item.BoxId);
			Singleton<RedPointSystem>.Instance._0024Lpb(text, (num == 0) ? 1 : 0);
		}
	}

	public static bool IsFrameUnlock(ULRBoxInfo _1)
	{
		int unlockHeadFrame = _1._0024QMb().UnlockHeadFrame;
		if (unlockHeadFrame == 0)
		{
			int num = _1.BoxConf.OtherIds.get_Item((!_1.ULRVersion) ? 1 : 0);
			unlockHeadFrame = ConfigDataLoader.Instance.GetConfigDataULRBoxOtherInfo(num).UnlockHeadFrame;
			if (unlockHeadFrame == 0)
			{
				return false;
			}
		}
		return GameStaticVar.gamePlayer._0024DED().Contains(unlockHeadFrame);
	}

	public static void RecordBox()
	{
		foreach (ULRBoxInfo item in GameStaticVar.gamePlayer._0024gYd())
		{
			PlayerPrefs.SetInt(GameStaticVar.gamePlayer._0024PeD() + "URLBoxLv" + item.BoxId, 1);
		}
		PlayerPrefs.Save();
	}

	public static void RecordBox(int _1)
	{
		PlayerPrefs.SetInt(GameStaticVar.gamePlayer._0024PeD() + "URLBoxLv" + _1, 1);
		PlayerPrefs.Save();
	}

	public static bool IsBoxRed(int _1)
	{
		string text = string.Format(Singleton<RedPointSystem>.Instance._0024opb(RedPointSystem.E_UIList.E_MAIN_ULR_Card_ID), _1);
		return Singleton<RedPointSystem>.Instance._0024mpb(text) > 0;
	}
}
