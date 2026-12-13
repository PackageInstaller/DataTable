using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class GDTribulationMainUtil
{
	private static int m_type2OrType3 = 1;

	private static int m_cloudUnlockRedPointIndex = 10;

	private static int m_fxShowRedPointIndex = 11;

	private static int m_fxHideRedPointIndex = 12;

	private static int m_pathPointUnlockAniRedPointIndex = 13;

	private static int m_dialogRedPointIndex = 0;

	public static bool IsFuncOpen(int _1, bool _1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_GDTribulation, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_GDTribulation);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_GDTribulation, _1))
		{
			result = false;
		}
		if (GetCurEntryId() == _1)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_GDTribulation);
			GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024XWd();
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()) || gDTribulationEntryInfo == null)
			{
				if (_1)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
				}
				result = false;
			}
		}
		else
		{
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
			if (GameStaticVar.gamePlayer._0024yWd(_1) == null || configDataGDTribulationEntryInfo == null || !configDataGDTribulationEntryInfo.IsResident)
			{
				if (_1)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
				}
				result = false;
			}
		}
		return result;
	}

	public static UITaskBase StartMainUITask(UIIntent _1, int _1, int _1 = 0, Action<bool> _1 = null, bool _1 = false)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return null;
		}
		if (configDataGDTribulationEntryInfo.Type == 1)
		{
			return GDTribulationMainType2UITask.StartUITask(_1, _1, _1, _1);
		}
		if (configDataGDTribulationEntryInfo.Type == 2)
		{
			return GDTribulationMainType3UITask.StartUITask(_1, _1, _1, _1);
		}
		if (configDataGDTribulationEntryInfo.Type == 3)
		{
			int num = (_1 ? _1 : 0);
			return GDTribulationMainType4UITask.StartUITask(_1, _1, num, _1);
		}
		return GDTribulationMainUITask.StartUITask(_1, _1, _1, _1);
	}

	public static bool StartMainUITaskCheckDialog(UIIntent _1, int _1, Action<bool> _1 = null)
	{
		ConfigDataGDTribulationEntryInfo entryConfig = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (entryConfig == null)
		{
			return false;
		}
		if (!IsFuncOpen(_1, _1: true))
		{
			return false;
		}
		Func<bool> func = () =>
		{
			if (entryConfig.DialogBeforeId <= 0)
			{
				return false;
			}
			if (IsLevelPass(_1, entryConfig.Levelds.get_Item(0)))
			{
				return false;
			}
			List<int> _2 = null;
			GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulation, m_dialogRedPointIndex, out _2);
			return _2 == null || !_2.Contains(_1);
		};
		Action saveDialogRedPoint = () =>
		{
			List<int> _2 = null;
			GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulation, m_dialogRedPointIndex, out _2);
			if (_2 == null)
			{
				_2 = new List<int>();
			}
			if (!_2.Contains(_1))
			{
				_2.Add(_1);
				GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_GDTribulation, m_dialogRedPointIndex);
				GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_GDTribulation, m_dialogRedPointIndex, _2);
			}
		};
		if (!func())
		{
			StartMainUITask(_1, _1, 0, _1);
		}
		else
		{
			DialogUITask.StartDialogUITask(entryConfig.DialogBeforeId, DialogCallType.Normal, delegate
			{
				UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(DialogUITask).Name);
				if (uITaskBase != null && uITaskBase.State != Task.TaskState.Stopped)
				{
					saveDialogRedPoint();
					CommonUITask.Instance.ShowFade(_1: true);
					if (StartMainUITask(_1, _1, 0, (bool obj) =>
					{
						CommonUITask.Instance.ShowFade(_1: false);
						_1?.Invoke(obj);
					}) == null)
					{
						CommonUITask.Instance.ShowFade(_1: false);
					}
				}
			});
		}
		return true;
	}

	public static UITaskBase StartBossChallengeUITask(UIIntent _1, int _1, int _1 = 0, Action<bool> _1 = null)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return null;
		}
		if (configDataGDTribulationEntryInfo.Type == 1)
		{
			return GDTribulationBossChallengeMainType2UITask.StartUITask(_1, _1, _1);
		}
		if (configDataGDTribulationEntryInfo.Type == 2)
		{
			return GDTribulationMainType3UITask.StartUITask(_1, _1, _1, _1);
		}
		return GDTribulationBossChallengeMainUITask.StartUITask(_1, _1, _1);
	}

	public static bool UpdateRedPoint(int _1 = -1)
	{
		bool flag = false;
		if (_1 == -1)
		{
			_1 = GetCurEntryId();
		}
		if (!IsFuncOpen(_1))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(_1);
		if (gDTribulationEntryInfo == null)
		{
			return false;
		}
		if (GetRemainSlotPointCount(_1) > 0)
		{
			flag = true;
			SetRedPoint(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId_FaBao, _1, 1);
		}
		else
		{
			SetRedPoint(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId_FaBao, _1, 0);
		}
		if (GDTribulationSpUtil.GetNewCharacterIds(_1).Count > 0 && gDTribulationEntryInfo.Config.Type != 1)
		{
			flag = true;
			SetRedPoint(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId_SpHero, _1, 1);
		}
		else
		{
			SetRedPoint(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId_SpHero, _1, 0);
		}
		flag |= UpdateBossChallengeRedPoint(_1);
		return flag | UpdateGDTribulationChallengeRedPoint(_1);
	}

	public static bool UpdateGDTribulationChallengeRedPoint(int _1 = -1)
	{
		bool flag = false;
		if (_1 == -1)
		{
			_1 = GetCurEntryId();
		}
		if (GameStaticVar.gamePlayer._0024xWd(_1) == null)
		{
			return false;
		}
		if (_1 == GetCurEntryId())
		{
			bool flag2 = false;
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024tIe(GameStaticVar.gamePlayer._0024NTd()) && ConfigDataGDTribulationChallengeInfo.ActivityId2ContentDict.TryGetValue(iLBOperationalActivityBase._0024pIe(), out var value))
			{
				string text = RankingListHelper._0024Ykb(RankingListType.RankingListType_GDTribulationChallengeLS2, value.JoinLevelId);
				RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(text);
				if (rankingListInfo == null)
				{
					CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_GDTribulationChallengeLS2, value.JoinLevelId);
				}
				else
				{
					for (int i = 0; i < value.Rewards.Count; i++)
					{
						if (GameStaticVar.gamePlayer._0024LUD(i + 1, rankingListInfo.RankCount, out var _))
						{
							flag2 = true;
							break;
						}
					}
				}
			}
			SetRedPoint(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId_JiYiChallenge_Reward, _1, flag2 ? 1 : 0);
			flag |= flag2;
		}
		return flag;
	}

	public static bool UpdateBossChallengeRedPoint(int _1 = -1)
	{
		bool result = false;
		if (_1 == -1)
		{
			_1 = GetCurEntryId();
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(_1);
		if (gDTribulationEntryInfo == null)
		{
			return false;
		}
		bool flag = CanBossChallengeGetCreditReward(gDTribulationEntryInfo.Id);
		SetRedPoint(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId_BossChallenge_ScoreReward, _1, flag ? 1 : 0);
		if (flag)
		{
			result = true;
		}
		return result;
	}

	public static int GetCurEntryId()
	{
		return GameStaticVar.gamePlayer._0024eUD()?.ID ?? 0;
	}

	public static GDTribulationLevelInfo GetGDTribulationLevelInfo(int _1)
	{
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (configDataGDTribulationLevelInfo == null)
		{
			return null;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = GameStaticVar.gamePlayer._0024YWd(configDataGDTribulationLevelInfo.EntryId, _1);
		if (gDTribulationLevelInfo == null)
		{
			return new GDTribulationLevelInfo(_1);
		}
		return gDTribulationLevelInfo;
	}

	public static DateTime GetChallengeTreasureEndTime(int _1, LimitTreasureInfo _1)
	{
		if (_1.EndWeeks <= 0)
		{
			return DateTime.MaxValue;
		}
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null || configDataGDTribulationEntryInfo.IsResident)
		{
			return DateTime.MaxValue;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = gamePlayer._0024xWd(configDataGDTribulationEntryInfo.ID);
		if (gDTribulationEntryInfo == null)
		{
			return DateTime.MaxValue;
		}
		DateTime startTime = gDTribulationEntryInfo.StartTime;
		int num = _1.EndWeeks * 7;
		return startTime.AddDays(num);
	}

	public static bool IsSPCharacter(int _1, int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1)?.SPCharSetupCfg.SPCharIds.Contains(_1) ?? false;
	}

	public static bool IsSPCharacter(int _1, BattleActorChar _1)
	{
		if (_1 == null)
		{
			return false;
		}
		CharInstanceInfo charInstanceInfo = _1._0024mI();
		if (charInstanceInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_FriendAid || charInstanceInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_BotGameAid)
		{
			return false;
		}
		return IsSPCharacter(_1, _1._0024MIC());
	}

	public static bool IsSPCharacter(int _1, IStaticActor _1)
	{
		if (_1._0024oLD() == StaticActorSourceFromType.BotGameAid || _1._0024oLD() == StaticActorSourceFromType.FriendAid)
		{
			return false;
		}
		return IsSPCharacter(_1, _1._0024MIC());
	}

	public static bool IsLevelPass(int _1, int _1)
	{
		return GameStaticVar.gamePlayer._0024YWd(_1, _1)?.FirstPass ?? false;
	}

	public static bool IsLevelTimeUnlock(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(_1);
		if (gDTribulationEntryInfo == null)
		{
			return false;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (configDataGDTribulationLevelInfo == null)
		{
			return false;
		}
		if (configDataGDTribulationLevelInfo.StartWeeks > 0 && gDTribulationEntryInfo.StartTime.AddDays(configDataGDTribulationLevelInfo.StartWeeks * 7) > GameStaticVar.playerContext.GetCurrServerTime())
		{
			return false;
		}
		return true;
	}

	public static bool IsLevelUnlock(int _1, int _1)
	{
		if (!IsLevelTimeUnlock(_1, _1))
		{
			return false;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (configDataGDTribulationLevelInfo == null)
		{
			return false;
		}
		bool flag = GetGDTribulationLevelInfo(configDataGDTribulationLevelInfo.PreLevelID)?.FirstPass ?? false;
		if (configDataGDTribulationLevelInfo.PreLevelID > 0 && !flag)
		{
			return false;
		}
		return true;
	}

	public static void SetCloudUnlock(int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		List<int> list = new List<int>();
		foreach (GDTCloudUnlockInfo cloudUnlockInfo in configDataGDTribulationEntryInfo.CloudUnlockInfoList)
		{
			if (IsLevelTimeUnlock(_1, cloudUnlockInfo.BindLevelId))
			{
				list.Add(cloudUnlockInfo.BindLevelId);
			}
		}
		GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_GDTribulation, m_cloudUnlockRedPointIndex);
		GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_GDTribulation, m_cloudUnlockRedPointIndex, list);
	}

	public static bool IsCloudUnlocked(int _1, int _1)
	{
		if (_1 == 0)
		{
			return false;
		}
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return false;
		}
		if (configDataGDTribulationEntryInfo.IsResident)
		{
			return true;
		}
		if (IsLevelPass(_1, _1))
		{
			return true;
		}
		List<int> _2 = null;
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulation, m_cloudUnlockRedPointIndex, out _2);
		return _2?.Contains(_1) ?? false;
	}

	public static bool IsCloudStateChange(int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return false;
		}
		List<int> _2 = null;
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulation, m_cloudUnlockRedPointIndex, out _2);
		if (_2 == null)
		{
			_2 = new List<int>();
		}
		foreach (GDTCloudUnlockInfo cloudUnlockInfo in configDataGDTribulationEntryInfo.CloudUnlockInfoList)
		{
			if (IsLevelTimeUnlock(_1, cloudUnlockInfo.BindLevelId) && !_2.Contains(cloudUnlockInfo.BindLevelId))
			{
				return true;
			}
		}
		return false;
	}

	public static List<int> GetMapFxChangeList(int _1)
	{
		List<int> list = new List<int>();
		if (_1 == 0)
		{
			return list;
		}
		foreach (ConfigDataGDTribulationMapFxInfo value in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationMapFxInfo().Values)
		{
			if (value.GroupId == _1 && IsMapFxChange(value.ID))
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	public static bool IsMapFxChange(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationMapFxInfo(_1) == null)
		{
			return false;
		}
		bool flag = IsFxConditionMatch(_1, _1: true);
		bool flag2 = HasMapFxChange(_1, _1: true);
		bool flag3 = IsFxConditionMatch(_1, _1: false);
		bool flag4 = HasMapFxChange(_1, _1: false);
		bool flag5 = flag3 && !flag4;
		return (flag && !flag2 && !flag3) | flag5;
	}

	public static void ResetMapFxState(int _1)
	{
		if (_1 != 0)
		{
			List<int> _2 = null;
			List<int> _3 = null;
			int num = _1 * 1000 + m_fxShowRedPointIndex;
			int num2 = _1 * 1000 + m_fxHideRedPointIndex;
			bool flag = GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulation, num, out _2);
			bool flag2 = GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulation, num2, out _3);
			if (!flag || !flag2)
			{
				SetMapFxState(_1);
			}
		}
	}

	public static void SetMapFxState(int _1)
	{
		if (_1 == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (ConfigDataGDTribulationMapFxInfo value in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationMapFxInfo().Values)
		{
			if (value.GroupId == _1)
			{
				if (IsFxConditionMatch(value.ID, _1: true))
				{
					list.Add(value.ID);
				}
				if (IsFxConditionMatch(value.ID, _1: false))
				{
					list2.Add(value.ID);
				}
			}
		}
		int num = _1 * 1000 + m_fxShowRedPointIndex;
		GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_GDTribulation, num);
		GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_GDTribulation, num, list);
		int num2 = _1 * 1000 + m_fxHideRedPointIndex;
		GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_GDTribulation, num2);
		GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_GDTribulation, num2, list2);
	}

	public static void Get3DSceneItemLocalState(int _1, int _1, out bool _1, out bool _1)
	{
		_1 = false;
		_1 = false;
		int num = -_1 * 1000 + m_fxShowRedPointIndex;
		int num2 = -_1 * 1000 + m_fxHideRedPointIndex;
		List<int> _2 = null;
		List<int> _3 = null;
		bool flag = GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulation, num, out _2);
		bool flag2 = GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulation, num2, out _3);
		if (flag && _2.Contains(_1))
		{
			_1 = true;
		}
		if (flag2 && _3.Contains(_1))
		{
			_1 = true;
		}
	}

	public static void Set3DSceneItemLocalState(List<GDTribulationSceneItemData> _1)
	{
		if (_1 == null || _1.Count < 1)
		{
			return;
		}
		int groupId = _1.get_Item(0).SceneItemConfig.GroupId;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		int num = -groupId * 1000 + m_fxShowRedPointIndex;
		int num2 = -groupId * 1000 + m_fxHideRedPointIndex;
		foreach (GDTribulationSceneItemData item in _1)
		{
			if (item != null)
			{
				if (item.IsLocalUnlock)
				{
					list.Add(item.SceneItemConfig.ID);
				}
				if (item.IsLocalComplete)
				{
					list2.Add(item.SceneItemConfig.ID);
				}
			}
		}
		GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_GDTribulation, num);
		GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_GDTribulation, num, list);
		GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_GDTribulation, num2);
		GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_GDTribulation, num2, list2);
	}

	public static bool HasMapFxChange(int _1, bool _1)
	{
		ConfigDataGDTribulationMapFxInfo configDataGDTribulationMapFxInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationMapFxInfo(_1);
		if (configDataGDTribulationMapFxInfo == null)
		{
			return false;
		}
		int num = (_1 ? m_fxShowRedPointIndex : m_fxHideRedPointIndex);
		num += configDataGDTribulationMapFxInfo.GroupId * 1000;
		List<int> _2 = null;
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulation, num, out _2);
		if (_2 == null)
		{
			_2 = new List<int>();
		}
		return _2.Contains(_1);
	}

	public static bool HasPathPointUnlockAni(int _1, int _1)
	{
		if (_1 <= 0 || _1 <= 0)
		{
			return false;
		}
		List<int> _2 = null;
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulation, GetPathPointUnlockAniRedPointIndex(_1), out _2);
		return _2?.Contains(_1) ?? false;
	}

	public static void SetPathPointUnlockAniPlayed(int _1, int _1)
	{
		if (_1 > 0 && _1 > 0)
		{
			int pathPointUnlockAniRedPointIndex = GetPathPointUnlockAniRedPointIndex(_1);
			List<int> _2 = null;
			GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulation, pathPointUnlockAniRedPointIndex, out _2);
			if (_2 == null)
			{
				_2 = new List<int>();
			}
			if (!_2.Contains(_1))
			{
				_2.Add(_1);
				GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_GDTribulation, pathPointUnlockAniRedPointIndex);
				GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_GDTribulation, pathPointUnlockAniRedPointIndex, _2);
			}
		}
	}

	public static bool HasMapFxProcessAniPlayed(int _1, bool _1)
	{
		ConfigDataGDTribulationMapFxInfo configDataGDTribulationMapFxInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationMapFxInfo(_1);
		if (configDataGDTribulationMapFxInfo == null || configDataGDTribulationMapFxInfo.GroupId <= 0)
		{
			return false;
		}
		List<int> _2 = null;
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulation, GetMapFxProcessAniRedPointIndex(configDataGDTribulationMapFxInfo.GroupId, _1), out _2);
		return _2?.Contains(_1) ?? false;
	}

	public static void SetMapFxProcessAniPlayed(int _1, bool _1)
	{
		ConfigDataGDTribulationMapFxInfo configDataGDTribulationMapFxInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationMapFxInfo(_1);
		if (configDataGDTribulationMapFxInfo != null && configDataGDTribulationMapFxInfo.GroupId > 0)
		{
			int mapFxProcessAniRedPointIndex = GetMapFxProcessAniRedPointIndex(configDataGDTribulationMapFxInfo.GroupId, _1);
			List<int> _2 = null;
			GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_GDTribulation, mapFxProcessAniRedPointIndex, out _2);
			if (_2 == null)
			{
				_2 = new List<int>();
			}
			if (!_2.Contains(_1))
			{
				_2.Add(_1);
				GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_GDTribulation, mapFxProcessAniRedPointIndex);
				GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_GDTribulation, mapFxProcessAniRedPointIndex, _2);
			}
		}
	}

	private static int GetPathPointUnlockAniRedPointIndex(int _1)
	{
		return -_1 * 1000 + m_pathPointUnlockAniRedPointIndex;
	}

	private static int GetMapFxProcessAniRedPointIndex(int _1, bool _1)
	{
		return _1 * 1000 + (_1 ? m_fxShowRedPointIndex : m_fxHideRedPointIndex);
	}

	public static bool IsFxConditionMatch(int _1, bool _1)
	{
		ConfigDataGDTribulationMapFxInfo configDataGDTribulationMapFxInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationMapFxInfo(_1);
		if (configDataGDTribulationMapFxInfo == null)
		{
			return false;
		}
		int _2 = 0;
		if (_1)
		{
			return GameStaticVar.gamePlayer._0024aPD(configDataGDTribulationMapFxInfo.ShowCond, out _2);
		}
		if (configDataGDTribulationMapFxInfo.HideCond != null && configDataGDTribulationMapFxInfo.HideCond.Count != 0)
		{
			return GameStaticVar.gamePlayer._0024aPD(configDataGDTribulationMapFxInfo.HideCond, out _2);
		}
		return false;
	}

	public static int GetSpCharacterEnergy(int _1, int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(_1);
		IStaticActor staticActor;
		if (gDTribulationEntryInfo == null)
		{
			staticActor = GameStaticVar.gamePlayer._0024qmD(_1);
		}
		else
		{
			IStaticActor staticActor2 = GameStaticVar.gamePlayer._0024jUD(gDTribulationEntryInfo.Id, _1) as StaticActor;
			staticActor = staticActor2;
		}
		int num = staticActor?._0024RhC() ?? 5;
		int num2 = ((gDTribulationEntryInfo != null && gDTribulationEntryInfo.SPCharInfos.ContainsKey(_1)) ? gDTribulationEntryInfo.SPCharInfos.get_Item(_1).UpInnerCosts : 0);
		return num + num2;
	}

	public static int GetRemainSlotPointCount(int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(_1);
		ConfigDataGDTribulationFaBaoSetupInfo configDataGDTribulationFaBaoSetupInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoSetupInfo(gDTribulationEntryInfo.Config.FaBaoSetup);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationFaBaoSetupInfo.SlotPointItemId);
		return GameStaticVar.gamePlayer._0024Qtd(configDataGDTribulationFaBaoSetupInfo.SlotPointItemId, configDataItemInfo.ItemType);
	}

	public static int GetTotalSlotPointCount(int _1)
	{
		int remainSlotPointCount = GetRemainSlotPointCount(_1);
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(_1);
		int num = 0;
		foreach (int unlockFaBaoSlotId in gDTribulationEntryInfo.UnlockFaBaoSlotIds)
		{
			ConfigDataGDTribulationFaBaoInfo configDataGDTribulationFaBaoInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoInfo(unlockFaBaoSlotId);
			if (configDataGDTribulationFaBaoInfo != null)
			{
				num += configDataGDTribulationFaBaoInfo.StudyNeedPoints;
			}
		}
		return remainSlotPointCount + num;
	}

	public static int GetRemainStrengthPointCount(int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(_1);
		ConfigDataGDTribulationFaBaoSetupInfo configDataGDTribulationFaBaoSetupInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoSetupInfo(gDTribulationEntryInfo.Config.FaBaoSetup);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationFaBaoSetupInfo.StrengthPointItemId);
		return GameStaticVar.gamePlayer._0024Qtd(configDataGDTribulationFaBaoSetupInfo.StrengthPointItemId, configDataItemInfo.ItemType);
	}

	public static int GetTotalStrengthPointCount(int _1)
	{
		int remainStrengthPointCount = GetRemainStrengthPointCount(_1);
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(_1);
		ConfigDataGDTribulationFaBaoSetupInfo configDataGDTribulationFaBaoSetupInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoSetupInfo(gDTribulationEntryInfo.Config.FaBaoSetup);
		int num = 0;
		foreach (KeyValuePair<int, int> strengthLevelInfo in gDTribulationEntryInfo.StrengthLevelInfos)
		{
			int value = strengthLevelInfo.Value;
			for (int i = 1; i <= value; i++)
			{
				FaBaoStrengthLevelInfo strengthLevelConfig = GetStrengthLevelConfig(configDataGDTribulationFaBaoSetupInfo.FaBaoStrengthIds, strengthLevelInfo.Key, i);
				if (strengthLevelConfig != null)
				{
					num += strengthLevelConfig.NeedPoints;
				}
			}
		}
		return remainStrengthPointCount + num;
	}

	public static FaBaoStrengthLevelInfo GetStrengthLevelConfig(List<int> _1, int _1, int _1)
	{
		if (_1 == null || _1 < 0)
		{
			return null;
		}
		foreach (int item in _1)
		{
			ConfigDataGDTribulationFabaoStrengthInfo configDataGDTribulationFabaoStrengthInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFabaoStrengthInfo(item);
			if (configDataGDTribulationFabaoStrengthInfo != null && configDataGDTribulationFabaoStrengthInfo.SType == (GDTribulationFabaoStrengthType)_1)
			{
				if (_1 + 1 > configDataGDTribulationFabaoStrengthInfo.LevelInfos.Count)
				{
					return null;
				}
				return configDataGDTribulationFabaoStrengthInfo.LevelInfos.get_Item(_1);
			}
		}
		return null;
	}

	public static int GetAddFaBaoPoint(int _1, out int _1)
	{
		_1 = 0;
		if (GameStaticVar.gamePlayer._0024xWd(_1) == null)
		{
			return 0;
		}
		int remainSlotPointCount = GetRemainSlotPointCount(_1);
		Dictionary<int, int> gDTFaBaoItemReadInfo = LocalUserConfig.Instance.Data.GDTFaBaoItemReadInfo;
		if (!gDTFaBaoItemReadInfo.ContainsKey(_1))
		{
			return remainSlotPointCount;
		}
		if (gDTFaBaoItemReadInfo.get_Item(_1) != remainSlotPointCount)
		{
			_1 = gDTFaBaoItemReadInfo.get_Item(_1);
			return remainSlotPointCount - gDTFaBaoItemReadInfo.get_Item(_1);
		}
		return 0;
	}

	public static string GetFabaoCharExtDesc(int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(_1);
		foreach (int item in ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoSetupInfo(gDTribulationEntryInfo.Config.FaBaoSetup).FaBaoExtChar)
		{
			ConfigDataGDTribulationFaBaoCharExtInfo configDataGDTribulationFaBaoCharExtInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoCharExtInfo(item);
			if (configDataGDTribulationFaBaoCharExtInfo.StudyFaBaoNum == gDTribulationEntryInfo.FaBaoLevel)
			{
				return configDataGDTribulationFaBaoCharExtInfo.Desc;
			}
		}
		return string.Empty;
	}

	public static int GetFabaoCharExtSlotRatio(int _1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(_1);
		foreach (int item in ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoSetupInfo(gDTribulationEntryInfo.Config.FaBaoSetup).FaBaoExtChar)
		{
			ConfigDataGDTribulationFaBaoCharExtInfo configDataGDTribulationFaBaoCharExtInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoCharExtInfo(item);
			if (configDataGDTribulationFaBaoCharExtInfo.StudyFaBaoNum == gDTribulationEntryInfo.FaBaoLevel)
			{
				return ConfigDataLoader.Instance.GetConfigDataFaBaoCarry(configDataGDTribulationFaBaoCharExtInfo.CarryId).GetSlotInfoOfCarry(1)?.SlotRatio ?? 0;
			}
		}
		return 0;
	}

	public static string GetFabaoNextFreshTime(int _1)
	{
		if (_1 != GetCurEntryId())
		{
			return string.Empty;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(GetCurEntryId());
		ConfigDataGDTribulationEntryInfo config = gDTribulationEntryInfo.Config;
		DateTime dateTime = gDTribulationEntryInfo.FaBaoPointLastFreshTime;
		if (dateTime == DateTime.MinValue)
		{
			dateTime = gDTribulationEntryInfo.StartTime;
		}
		if (gDTribulationEntryInfo.FaBaoPointGiveTimes < config.FaBaoSetupCfg.GiveFaBaoLevelWeeks)
		{
			dateTime = dateTime.AddDays(config.FaBaoSetupCfg.GiveFaBaoLevelStep);
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			while (dateTime <= currServerTime)
			{
				dateTime = dateTime.AddDays(config.FaBaoSetupCfg.GiveFaBaoLevelStep);
			}
			return UIUtility.TimeSpanToString(dateTime - GameStaticVar.playerContext.GetCurrServerTime(), true);
		}
		return string.Empty;
	}

	public static UIIntent GetBattleReturnIntent(int _1 = 0)
	{
		return GetReturnIntent(GetMainUITask(_1));
	}

	public static UIIntent GetBossBattleReturnIntent(int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return null;
		}
		UITaskBase uITaskBase = null;
		if (configDataGDTribulationEntryInfo.Type == 1)
		{
			uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(GDTribulationBossChallengeMainType2UITask).Name);
		}
		else
		{
			uITaskBase = ((configDataGDTribulationEntryInfo.Type != 2) ? UIManager.Instance.FindUITaskWithName(typeof(GDTribulationBossChallengeMainUITask).Name) : UIManager.Instance.FindUITaskWithName(typeof(GDTribulationMainType3UITask).Name));
		}
		return GetReturnIntent(uITaskBase);
	}

	private static UITaskBase GetMainUITask(int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ((_1 > 0) ? ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1) : null);
		if (configDataGDTribulationEntryInfo != null)
		{
			if (configDataGDTribulationEntryInfo.Type == 1)
			{
				return UIManager.Instance.FindUITaskWithName(typeof(GDTribulationMainType2UITask).Name);
			}
			if (configDataGDTribulationEntryInfo.Type == 2)
			{
				return UIManager.Instance.FindUITaskWithName(typeof(GDTribulationMainType3UITask).Name);
			}
			if (configDataGDTribulationEntryInfo.Type == 3)
			{
				return UIManager.Instance.FindUITaskWithName(typeof(GDTribulationMainType4UITask).Name) ?? UIManager.Instance.FindUITaskWithName(typeof(GDTribulationMainType4HouShanUITask).Name);
			}
			return UIManager.Instance.FindUITaskWithName(typeof(GDTribulationMainUITask).Name);
		}
		return null;
	}

	private static UIIntent GetReturnIntent(UITaskBase _1)
	{
		if (_1 == null)
		{
			return null;
		}
		if (_1.CurrentIntent is UIIntentReturnable uIIntentReturnable)
		{
			return uIIntentReturnable.PrevTaskIntent;
		}
		return null;
	}

	public static Sprite GetSpItemSprite(int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		return AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationEntryInfo.SPItemID).ItemIcon);
	}

	public static string GetLevelName(int _1)
	{
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1);
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_NormalBattle)
		{
			return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataGDTribulationLevelInfo.NormalBattleInfo.BattleSceneID).SceneName;
		}
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
		{
			GDTribulationLevelInfo gDTribulationLevelInfo = GameStaticVar.gamePlayer._0024YWd(configDataGDTribulationLevelInfo.EntryId, _1);
			int index = ((gDTribulationLevelInfo != null) ? ((gDTribulationLevelInfo.BattleRecordInfos.Count < configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.Count) ? gDTribulationLevelInfo.BattleRecordInfos.Count : (configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.Count - 1)) : 0);
			GDChallengeLevelInfo gDChallengeLevelInfo = configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.get_Item(index);
			return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(gDChallengeLevelInfo.BattleSceneId).SceneName;
		}
		return null;
	}

	public static bool CanBossChallengeGetCreditReward(int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return false;
		}
		foreach (ConfigDataGDTribulationCreditRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationCreditRewardInfo().Values)
		{
			if (value.GroupId == configDataGDTribulationEntryInfo.BossCreditGroupId && GameStaticVar.gamePlayer._0024HUD(_1, value.StageIndex, out var _))
			{
				return true;
			}
		}
		return false;
	}

	public static bool CanEnterBossBattle(int _1, bool _1 = true)
	{
		bool result = true;
		int _2 = 0;
		if (!IsFuncOpen(_1, _1))
		{
			result = false;
		}
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_GDTribulationBossBattle, out _2))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_GDTribulation);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_GDTribulationBossBattle, _1))
		{
			result = false;
		}
		return result;
	}

	public static void InitRedPointComponent(int _1, GameObject _1)
	{
		RedPointComponent[] componentsInChildren = _1.GetComponentsInChildren<RedPointComponent>();
		foreach (RedPointComponent obj in componentsInChildren)
		{
			obj._0024hpb(0, _1);
			obj._0024Fpb();
		}
	}

	public static List<int> GetResidentRewardList(int _1, out int _1)
	{
		_1 = 0;
		List<int> list = new List<int>();
		foreach (ConfigDataGDTribulationResidentRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationResidentRewardInfo().Values)
		{
			if (value.EntryId == _1)
			{
				list.Add(value.ID);
				if (IsResidentRewardGet(_1, value.ID))
				{
					_1++;
				}
			}
		}
		return list;
	}

	public static bool IsResidentRewardGet(int _1, int _1)
	{
		bool flag = false;
		ConfigDataGDTribulationResidentRewardInfo configDataGDTribulationResidentRewardInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationResidentRewardInfo(_1);
		foreach (int bindLevel in configDataGDTribulationResidentRewardInfo.BindLevelList)
		{
			if (IsLevelPass(_1, bindLevel))
			{
				flag = true;
				break;
			}
		}
		bool flag2 = false;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationResidentRewardInfo.RewardItemId);
		flag2 = configDataItemInfo.ItemType != ItemType.ItemType_KillEffectSkin || !ConfigDataCharacterKillEffectInfo.KillEffectIdGetByUnlockItemId(configDataItemInfo.ID, out var _2) || GameStaticVar.gamePlayer._0024uud(_2);
		return flag & flag2;
	}

	public static bool IsLoadingTaskActive()
	{
		if (UIManager.Instance.FindUITaskWithName(typeof(LoadingUITask).Name) is LoadingUITask loadingUITask)
		{
			return loadingUITask.State == Task.TaskState.Running;
		}
		return false;
	}

	private static void SetRedPoint(RedPointSystem.E_UIList _1, int _1, int _1)
	{
		string text = Singleton<RedPointSystem>.Instance._0024spb(_1, _1);
		Singleton<RedPointSystem>.Instance._0024ppb(text, _1);
	}
}
