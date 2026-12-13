using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class EightDiagramUtils
{
	public const string m_fireSpineBg = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Lydz_ABS/Scene_Lydz_Huo_Graphic_Prefab.prefab";

	public const string m_iceSpineBg = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Lydz_ABS/Scene_Lydz_Bing_Graphic_Prefab.prefab";

	public const string m_eleSpineBg = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Lydz_ABS/Scene_Lydz_Lei_Graphic_Prefab.prefab";

	public const string m_lightSpineBg = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Lydz_ABS/Scene_Lydz_Guang_Graphic_Prefab.prefab";

	public const string m_shadowSpineBg = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Lydz_ABS/Scene_Lydz_An_Graphic_Prefab.prefab";

	public const string m_dustSpineBg = "Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Lydz_ABS/Scene_Lydz_You_Graphic_Prefab.prefab";

	public static bool IsActivityOpen(bool _1 = false)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_EightDiagram, _1))
		{
			return false;
		}
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_EightDiagram);
		if (activityInfo == null)
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		if (!activityInfo._0024hCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			}
			return false;
		}
		return true;
	}

	public static void GetAllUsedAssistLst(ref List<int> _1)
	{
		_1.Clear();
		IEnumerable<int> collection = GameStaticVar.gamePlayer._0024XQd(0);
		_1.AddRange(collection);
	}

	public static bool IsBossOpen(ConfigDataEightDiagramEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		bool result = true;
		foreach (int level in _1.LevelList)
		{
			ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(level);
			EightDiagramRewardInfo eightDiagramRewardInfo = GameStaticVar.gamePlayer._0024xQd(level);
			if (!configDataEightDiagramLevelInfo.Boss && (eightDiagramRewardInfo == null || !eightDiagramRewardInfo.GotHardReward || !eightDiagramRewardInfo.GotNormalReward))
			{
				result = false;
			}
		}
		return result;
	}

	public static ConfigDataEightDiagramEntryInfo GetCurEntryInfo()
	{
		ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_EightDiagram);
		if (activityInfo == null)
		{
			return null;
		}
		foreach (KeyValuePair<int, ConfigDataEightDiagramEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataEightDiagramEntryInfo())
		{
			if (item.Value.ActivityId == activityInfo._0024dCe())
			{
				return item.Value;
			}
		}
		return null;
	}

	public static ConfigDataBattleAssistInfo GetBattleAssistInfoForActorInEightDiagram(int _1)
	{
		foreach (int assist in GetCurEntryInfo().AssistList)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(assist);
			if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.EyeCharacter == _1)
			{
				return configDataBattleAssistInfo;
			}
		}
		return null;
	}

	public static SpineActor CreateBgSpine(ActorSign _1, GameObject _1)
	{
		if (_1 != ActorSign.ActorSign_Fire && _1 != ActorSign.ActorSign_Ice && _1 != ActorSign.ActorSign_Electricity && _1 != ActorSign.ActorSign_Light && _1 != ActorSign.ActorSign_Shadow)
		{
			_ = 64;
		}
		return XiYouUtils.CreateSpine("Assets/GameProject/RuntimeAssets/Spine/LittleGameSpine/Scene_Lydz_ABS/Scene_Lydz_Huo_Graphic_Prefab.prefab", _1);
	}

	public static bool IsLevelPass(int _1, ref int _1)
	{
		EightDiagramRewardInfo eightDiagramRewardInfo = GameStaticVar.gamePlayer._0024xQd(_1);
		EightDiagramFightRecord eightDiagramFightRecord = GameStaticVar.gamePlayer._0024WQd(_1);
		_1 = 0;
		if (eightDiagramFightRecord == null)
		{
			return false;
		}
		_1 = eightDiagramFightRecord.UsedAssistId;
		if (eightDiagramRewardInfo != null)
		{
			if (!eightDiagramRewardInfo.GotNormalReward)
			{
				return eightDiagramRewardInfo.GotHardReward;
			}
			return true;
		}
		return false;
	}

	public static bool HasPassHard(ConfigDataEightDiagramEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (int level in _1.LevelList)
		{
			ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(level);
			EightDiagramRewardInfo eightDiagramRewardInfo = GameStaticVar.gamePlayer._0024xQd(level);
			if (eightDiagramRewardInfo != null && eightDiagramRewardInfo.GotNormalReward)
			{
				return true;
			}
		}
		ConfigDataEightDiagramEntryInfo curEntryInfo = GetCurEntryInfo();
		if (GameStaticVar.gamePlayer._0024VdD() >= curEntryInfo.HardLevel)
		{
			return true;
		}
		return false;
	}

	public static ConfigDataEightDiagramLevelInfo GetBossConf(ConfigDataEightDiagramEntryInfo _1)
	{
		foreach (int level in _1.LevelList)
		{
			ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(level);
			if (configDataEightDiagramLevelInfo.Boss)
			{
				return configDataEightDiagramLevelInfo;
			}
		}
		return null;
	}

	public static void GetCanUseBattleAssistIdListInBattle(List<int> _1)
	{
		if (_1 == null)
		{
			Debug.LogError("assistIdList==null");
			return;
		}
		_1.Clear();
		int num = GameStaticVar.gamePlayer._0024Gfd(0);
		ConfigDataEightDiagramEntryInfo curEntryInfo = GetCurEntryInfo();
		_1.AddRange(curEntryInfo.AssistList);
		foreach (int level in curEntryInfo.LevelList)
		{
			if (level != num)
			{
				_ = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(level).Boss;
			}
		}
		foreach (int item in GameStaticVar.gamePlayer._0024XQd(num))
		{
			if (_1.Contains(item))
			{
				_1.Remove(item);
			}
		}
	}

	public static bool IsAssistEyeInBattle(int _1)
	{
		foreach (int assist in GetCurEntryInfo().AssistList)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(assist);
			if (configDataBattleAssistInfo != null && configDataBattleAssistInfo.EyeCharacter == _1)
			{
				return true;
			}
		}
		return false;
	}

	public static bool HasAssistLockedInBattle()
	{
		ConfigDataEightDiagramEntryInfo curEntryInfo = GetCurEntryInfo();
		int num = GameStaticVar.gamePlayer._0024Gfd(0);
		for (int i = 0; i < 3; i++)
		{
			if (curEntryInfo.LevelList.get_Item(i) != num)
			{
				EightDiagramFightRecord eightDiagramFightRecord = GameStaticVar.gamePlayer._0024WQd(curEntryInfo.LevelList.get_Item(i));
				if (eightDiagramFightRecord != null && eightDiagramFightRecord.UsedAssistId != 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void TryAddEightDiagramTipProcessClip()
	{
		if (Singleton<BattleManager>.HasInstance && BattleStaticVar.curTurnNum <= 1 && BattleStaticVar.ActiveTeamControllerId == ControllerId.ControllerId_None && !Singleton<BattleManager>.Instance.isSkipBattle && !BattleLocalManager.Instance.IsReplaying && BattleStaticVar.battleType == BattleType.BattleType_EightDiagram && HasAssistLockedInBattle())
		{
			Singleton<BattleManager>.Instance.AddEndClip(EightDiagramTipProcessClip.Create());
		}
	}

	public static void UpdateRedPoint()
	{
	}
}
