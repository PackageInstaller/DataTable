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

	public static bool IsFuncOpen(int p1, bool p2 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_GDTribulation, out var _))
		{
			if (p2)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_GDTribulation);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_GDTribulation, p2))
		{
			result = false;
		}
		if (GetCurEntryId() == p1)
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulation);
			GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024ZXd();
			if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()) || gDTribulationEntryInfo == null)
			{
				if (p2)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
				}
				result = false;
			}
		}
		else
		{
			ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
			if (GameStaticVar.gamePlayer._0024ayd(p1) == null || configDataGDTribulationEntryInfo == null || !configDataGDTribulationEntryInfo.IsResident)
			{
				if (p2)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
				}
				result = false;
			}
		}
		return result;
	}

	public static UITaskBase StartMainUITask(UIIntent p1, int p2, int p3 = 0, Action<bool> p4 = null, bool p5 = false)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p2);
		if (configDataGDTribulationEntryInfo == null)
		{
			return null;
		}
		if (configDataGDTribulationEntryInfo.Type == 1)
		{
			return GDTribulationMainType2UITask.StartUITask(p1, p2, p3, p4);
		}
		if (configDataGDTribulationEntryInfo.Type == 2)
		{
			return GDTribulationMainType3UITask.StartUITask(p1, p2, p3, p4);
		}
		if (configDataGDTribulationEntryInfo.Type == 3)
		{
			int p6 = (p5 ? p3 : 0);
			return GDTribulationMainType4UITask.StartUITask(p1, p2, p6, p4);
		}
		return GDTribulationMainUITask.StartUITask(p1, p2, p3, p4);
	}

	public static bool StartMainUITaskCheckDialog(UIIntent p1, int p2, Action<bool> p3 = null)
	{
		ConfigDataGDTribulationEntryInfo entryConfig = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p2);
		if (entryConfig == null)
		{
			return false;
		}
		if (!IsFuncOpen(p2, p2: true))
		{
			return false;
		}
		Func<bool> func = () =>
		{
			if (entryConfig.DialogBeforeId <= 0)
			{
				return false;
			}
			if (IsLevelPass(p2, entryConfig.Levelds.get_Item(0)))
			{
				return false;
			}
			List<int> p4 = null;
			GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulation, m_dialogRedPointIndex, out p4);
			return p4 == null || !p4.Contains(p2);
		};
		Action saveDialogRedPoint = () =>
		{
			List<int> p4 = null;
			GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulation, m_dialogRedPointIndex, out p4);
			if (p4 == null)
			{
				p4 = new List<int>();
			}
			if (!p4.Contains(p2))
			{
				p4.Add(p2);
				GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_GDTribulation, m_dialogRedPointIndex);
				GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_GDTribulation, m_dialogRedPointIndex, p4);
			}
		};
		if (!func())
		{
			StartMainUITask(p1, p2, 0, p3);
		}
		else
		{
			DialogUITask.StartDialogUITask(entryConfig.DialogBeforeId, DialogCallType.Normal, (int num) =>
			{
				UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(DialogUITask).Name);
				if (uITaskBase != null && uITaskBase.State != Task.TaskState.Stopped)
				{
					saveDialogRedPoint();
					CommonUITask.Instance.ShowFade(p1: true);
					if (StartMainUITask(p1, p2, 0, (bool obj) =>
					{
						CommonUITask.Instance.ShowFade(p1: false);
						p3?.Invoke(obj);
					}) == null)
					{
						CommonUITask.Instance.ShowFade(p1: false);
					}
				}
			});
		}
		return true;
	}

	public static UITaskBase StartBossChallengeUITask(UIIntent p1, int p2, int p3 = 0, Action<bool> p4 = null)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p2);
		if (configDataGDTribulationEntryInfo == null)
		{
			return null;
		}
		if (configDataGDTribulationEntryInfo.Type == 1)
		{
			return GDTribulationBossChallengeMainType2UITask.StartUITask(p1, p2, p3);
		}
		if (configDataGDTribulationEntryInfo.Type == 2)
		{
			return GDTribulationMainType3UITask.StartUITask(p1, p2, p3, p4);
		}
		return GDTribulationBossChallengeMainUITask.StartUITask(p1, p2, p3);
	}

	public static bool UpdateRedPoint(int p1 = -1)
	{
		bool flag = false;
		if (p1 == -1)
		{
			p1 = GetCurEntryId();
		}
		if (!IsFuncOpen(p1))
		{
			return false;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
		if (gDTribulationEntryInfo == null)
		{
			return false;
		}
		if (GetRemainSlotPointCount(p1) > 0)
		{
			flag = true;
			SetRedPoint(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId_FaBao, p1, 1);
		}
		else
		{
			SetRedPoint(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId_FaBao, p1, 0);
		}
		if (GDTribulationSpUtil.GetNewCharacterIds(p1).Count > 0 && gDTribulationEntryInfo.Config.Type != 1)
		{
			flag = true;
			SetRedPoint(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId_SpHero, p1, 1);
		}
		else
		{
			SetRedPoint(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId_SpHero, p1, 0);
		}
		flag |= UpdateBossChallengeRedPoint(p1);
		return flag | UpdateGDTribulationChallengeRedPoint(p1);
	}

	public static bool UpdateGDTribulationChallengeRedPoint(int p1 = -1)
	{
		bool flag = false;
		if (p1 == -1)
		{
			p1 = GetCurEntryId();
		}
		if (GameStaticVar.gamePlayer._0024zXd(p1) == null)
		{
			return false;
		}
		if (p1 == GetCurEntryId())
		{
			bool flag2 = false;
			ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_GDTribulationChallenge);
			if (iLBOperationalActivityBase != null && iLBOperationalActivityBase._0024ike(GameStaticVar.gamePlayer._0024PUd()) && ConfigDataGDTribulationChallengeInfo.ActivityId2ContentDict.TryGetValue(iLBOperationalActivityBase._0024eke(), out var value))
			{
				string p2 = RankingListHelper._0024Elb(RankingListType.RankingListType_GDTribulationChallengeLS2, value.JoinLevelId);
				RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p2);
				if (rankingListInfo == null)
				{
					CommonActivityRankUITask.SendRankingListReq(RankingListType.RankingListType_GDTribulationChallengeLS2, value.JoinLevelId);
				}
				else
				{
					for (int i = 0; i < value.Rewards.Count; i++)
					{
						if (GameStaticVar.gamePlayer._0024NVD(i + 1, rankingListInfo.RankCount, out var _))
						{
							flag2 = true;
							break;
						}
					}
				}
			}
			SetRedPoint(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId_JiYiChallenge_Reward, p1, flag2 ? 1 : 0);
			flag |= flag2;
		}
		return flag;
	}

	public static bool UpdateBossChallengeRedPoint(int p1 = -1)
	{
		bool result = false;
		if (p1 == -1)
		{
			p1 = GetCurEntryId();
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
		if (gDTribulationEntryInfo == null)
		{
			return false;
		}
		bool flag = CanBossChallengeGetCreditReward(gDTribulationEntryInfo.Id);
		SetRedPoint(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId_BossChallenge_ScoreReward, p1, flag ? 1 : 0);
		if (flag)
		{
			result = true;
		}
		return result;
	}

	public static int GetCurEntryId()
	{
		return GameStaticVar.gamePlayer._0024gVD()?.ID ?? 0;
	}

	public static GDTribulationLevelInfo GetGDTribulationLevelInfo(int p1)
	{
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p1);
		if (configDataGDTribulationLevelInfo == null)
		{
			return null;
		}
		GDTribulationLevelInfo gDTribulationLevelInfo = GameStaticVar.gamePlayer._0024Ayd(configDataGDTribulationLevelInfo.EntryId, p1);
		if (gDTribulationLevelInfo == null)
		{
			return new GDTribulationLevelInfo(p1);
		}
		return gDTribulationLevelInfo;
	}

	public static DateTime GetChallengeTreasureEndTime(int p1, LimitTreasureInfo p2)
	{
		if (p2.EndWeeks <= 0)
		{
			return DateTime.MaxValue;
		}
		IGamePlayer gamePlayer = GameStaticVar.gamePlayer;
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo == null || configDataGDTribulationEntryInfo.IsResident)
		{
			return DateTime.MaxValue;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = gamePlayer._0024zXd(configDataGDTribulationEntryInfo.ID);
		if (gDTribulationEntryInfo == null)
		{
			return DateTime.MaxValue;
		}
		DateTime startTime = gDTribulationEntryInfo.StartTime;
		int num = p2.EndWeeks * 7;
		return startTime.AddDays(num);
	}

	public static bool IsSPCharacter(int p1, int p2)
	{
		return ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1)?.SPCharSetupCfg.SPCharIds.Contains(p2) ?? false;
	}

	public static bool IsSPCharacter(int p1, BattleActorChar p2)
	{
		if (p2 == null)
		{
			return false;
		}
		CharInstanceInfo charInstanceInfo = p2._0024mI();
		if (charInstanceInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_FriendAid || charInstanceInfo.SourceFrom == CharInstanceSourceFrom.SourceFrom_BotGameAid)
		{
			return false;
		}
		return IsSPCharacter(p1, p2._0024IJC());
	}

	public static bool IsSPCharacter(int p1, IStaticActor p2)
	{
		if (p2._0024qMD() == StaticActorSourceFromType.BotGameAid || p2._0024qMD() == StaticActorSourceFromType.FriendAid)
		{
			return false;
		}
		return IsSPCharacter(p1, p2._0024IJC());
	}

	public static bool IsLevelPass(int p1, int p2)
	{
		return GameStaticVar.gamePlayer._0024Ayd(p1, p2)?.FirstPass ?? false;
	}

	public static bool IsLevelTimeUnlock(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
		if (gDTribulationEntryInfo == null)
		{
			return false;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p2);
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

	public static bool IsLevelUnlock(int p1, int p2)
	{
		if (!IsLevelTimeUnlock(p1, p2))
		{
			return false;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p2);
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

	public static void SetCloudUnlock(int p1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		List<int> list = new List<int>();
		foreach (GDTCloudUnlockInfo cloudUnlockInfo in configDataGDTribulationEntryInfo.CloudUnlockInfoList)
		{
			if (IsLevelTimeUnlock(p1, cloudUnlockInfo.BindLevelId))
			{
				list.Add(cloudUnlockInfo.BindLevelId);
			}
		}
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_GDTribulation, m_cloudUnlockRedPointIndex);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_GDTribulation, m_cloudUnlockRedPointIndex, list);
	}

	public static bool IsCloudUnlocked(int p1, int p2)
	{
		if (p2 == 0)
		{
			return false;
		}
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return false;
		}
		if (configDataGDTribulationEntryInfo.IsResident)
		{
			return true;
		}
		if (IsLevelPass(p1, p2))
		{
			return true;
		}
		List<int> p3 = null;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulation, m_cloudUnlockRedPointIndex, out p3);
		return p3?.Contains(p2) ?? false;
	}

	public static bool IsCloudStateChange(int p1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return false;
		}
		List<int> p2 = null;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulation, m_cloudUnlockRedPointIndex, out p2);
		if (p2 == null)
		{
			p2 = new List<int>();
		}
		foreach (GDTCloudUnlockInfo cloudUnlockInfo in configDataGDTribulationEntryInfo.CloudUnlockInfoList)
		{
			if (IsLevelTimeUnlock(p1, cloudUnlockInfo.BindLevelId) && !p2.Contains(cloudUnlockInfo.BindLevelId))
			{
				return true;
			}
		}
		return false;
	}

	public static List<int> GetMapFxChangeList(int p1)
	{
		List<int> list = new List<int>();
		if (p1 == 0)
		{
			return list;
		}
		foreach (ConfigDataGDTribulationMapFxInfo value in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationMapFxInfo().Values)
		{
			if (value.GroupId == p1 && IsMapFxChange(value.ID))
			{
				list.Add(value.ID);
			}
		}
		return list;
	}

	public static bool IsMapFxChange(int p1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataGDTribulationMapFxInfo(p1) == null)
		{
			return false;
		}
		bool flag = IsFxConditionMatch(p1, p2: true);
		bool flag2 = HasMapFxChange(p1, p2: true);
		bool flag3 = IsFxConditionMatch(p1, p2: false);
		bool flag4 = HasMapFxChange(p1, p2: false);
		bool flag5 = flag3 && !flag4;
		return (flag && !flag2 && !flag3) | flag5;
	}

	public static void ResetMapFxState(int p1)
	{
		if (p1 != 0)
		{
			List<int> p2 = null;
			List<int> p3 = null;
			int p4 = p1 * 1000 + m_fxShowRedPointIndex;
			int p5 = p1 * 1000 + m_fxHideRedPointIndex;
			bool flag = GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulation, p4, out p2);
			bool flag2 = GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulation, p5, out p3);
			if (!flag || !flag2)
			{
				SetMapFxState(p1);
			}
		}
	}

	public static void SetMapFxState(int p1)
	{
		if (p1 == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (ConfigDataGDTribulationMapFxInfo value in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationMapFxInfo().Values)
		{
			if (value.GroupId == p1)
			{
				if (IsFxConditionMatch(value.ID, p2: true))
				{
					list.Add(value.ID);
				}
				if (IsFxConditionMatch(value.ID, p2: false))
				{
					list2.Add(value.ID);
				}
			}
		}
		int p2 = p1 * 1000 + m_fxShowRedPointIndex;
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_GDTribulation, p2);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_GDTribulation, p2, list);
		int p3 = p1 * 1000 + m_fxHideRedPointIndex;
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_GDTribulation, p3);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_GDTribulation, p3, list2);
	}

	public static void Get3DSceneItemLocalState(int p1, int p2, out bool p3, out bool p4)
	{
		p3 = false;
		p4 = false;
		int p5 = -p1 * 1000 + m_fxShowRedPointIndex;
		int p6 = -p1 * 1000 + m_fxHideRedPointIndex;
		List<int> p7 = null;
		List<int> p8 = null;
		bool flag = GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulation, p5, out p7);
		bool flag2 = GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulation, p6, out p8);
		if (flag && p7.Contains(p2))
		{
			p3 = true;
		}
		if (flag2 && p8.Contains(p2))
		{
			p4 = true;
		}
	}

	public static void Set3DSceneItemLocalState(List<GDTribulationSceneItemData> p1)
	{
		if (p1 == null || p1.Count < 1)
		{
			return;
		}
		int groupId = p1.get_Item(0).SceneItemConfig.GroupId;
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		int p2 = -groupId * 1000 + m_fxShowRedPointIndex;
		int p3 = -groupId * 1000 + m_fxHideRedPointIndex;
		foreach (GDTribulationSceneItemData item in p1)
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
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_GDTribulation, p2);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_GDTribulation, p2, list);
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_GDTribulation, p3);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_GDTribulation, p3, list2);
	}

	public static bool HasMapFxChange(int p1, bool p2)
	{
		ConfigDataGDTribulationMapFxInfo configDataGDTribulationMapFxInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationMapFxInfo(p1);
		if (configDataGDTribulationMapFxInfo == null)
		{
			return false;
		}
		int num = (p2 ? m_fxShowRedPointIndex : m_fxHideRedPointIndex);
		num += configDataGDTribulationMapFxInfo.GroupId * 1000;
		List<int> p3 = null;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulation, num, out p3);
		if (p3 == null)
		{
			p3 = new List<int>();
		}
		return p3.Contains(p1);
	}

	public static bool HasPathPointUnlockAni(int p1, int p2)
	{
		if (p1 <= 0 || p2 <= 0)
		{
			return false;
		}
		List<int> p3 = null;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulation, GetPathPointUnlockAniRedPointIndex(p1), out p3);
		return p3?.Contains(p2) ?? false;
	}

	public static void SetPathPointUnlockAniPlayed(int p1, int p2)
	{
		if (p1 > 0 && p2 > 0)
		{
			int pathPointUnlockAniRedPointIndex = GetPathPointUnlockAniRedPointIndex(p1);
			List<int> p3 = null;
			GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulation, pathPointUnlockAniRedPointIndex, out p3);
			if (p3 == null)
			{
				p3 = new List<int>();
			}
			if (!p3.Contains(p2))
			{
				p3.Add(p2);
				GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_GDTribulation, pathPointUnlockAniRedPointIndex);
				GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_GDTribulation, pathPointUnlockAniRedPointIndex, p3);
			}
		}
	}

	public static bool HasMapFxProcessAniPlayed(int p1, bool p2)
	{
		ConfigDataGDTribulationMapFxInfo configDataGDTribulationMapFxInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationMapFxInfo(p1);
		if (configDataGDTribulationMapFxInfo == null || configDataGDTribulationMapFxInfo.GroupId <= 0)
		{
			return false;
		}
		List<int> p3 = null;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulation, GetMapFxProcessAniRedPointIndex(configDataGDTribulationMapFxInfo.GroupId, p2), out p3);
		return p3?.Contains(p1) ?? false;
	}

	public static void SetMapFxProcessAniPlayed(int p1, bool p2)
	{
		ConfigDataGDTribulationMapFxInfo configDataGDTribulationMapFxInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationMapFxInfo(p1);
		if (configDataGDTribulationMapFxInfo != null && configDataGDTribulationMapFxInfo.GroupId > 0)
		{
			int mapFxProcessAniRedPointIndex = GetMapFxProcessAniRedPointIndex(configDataGDTribulationMapFxInfo.GroupId, p2);
			List<int> p3 = null;
			GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_GDTribulation, mapFxProcessAniRedPointIndex, out p3);
			if (p3 == null)
			{
				p3 = new List<int>();
			}
			if (!p3.Contains(p1))
			{
				p3.Add(p1);
				GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_GDTribulation, mapFxProcessAniRedPointIndex);
				GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_GDTribulation, mapFxProcessAniRedPointIndex, p3);
			}
		}
	}

	private static int GetPathPointUnlockAniRedPointIndex(int p1)
	{
		return -p1 * 1000 + m_pathPointUnlockAniRedPointIndex;
	}

	private static int GetMapFxProcessAniRedPointIndex(int p1, bool p2)
	{
		return p1 * 1000 + (p2 ? m_fxShowRedPointIndex : m_fxHideRedPointIndex);
	}

	public static bool IsFxConditionMatch(int p1, bool p2)
	{
		ConfigDataGDTribulationMapFxInfo configDataGDTribulationMapFxInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationMapFxInfo(p1);
		if (configDataGDTribulationMapFxInfo == null)
		{
			return false;
		}
		int p3 = 0;
		if (p2)
		{
			return GameStaticVar.gamePlayer._0024cQD(configDataGDTribulationMapFxInfo.ShowCond, out p3);
		}
		if (configDataGDTribulationMapFxInfo.HideCond != null && configDataGDTribulationMapFxInfo.HideCond.Count != 0)
		{
			return GameStaticVar.gamePlayer._0024cQD(configDataGDTribulationMapFxInfo.HideCond, out p3);
		}
		return false;
	}

	public static int GetSpCharacterEnergy(int p1, int p2)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
		IStaticActor staticActor;
		if (gDTribulationEntryInfo == null)
		{
			staticActor = GameStaticVar.gamePlayer._0024snD(p2);
		}
		else
		{
			IStaticActor staticActor2 = GameStaticVar.gamePlayer._0024lVD(gDTribulationEntryInfo.Id, p2) as StaticActor;
			staticActor = staticActor2;
		}
		int num = staticActor?._0024NiC() ?? 5;
		int num2 = ((gDTribulationEntryInfo != null && gDTribulationEntryInfo.SPCharInfos.ContainsKey(p2)) ? gDTribulationEntryInfo.SPCharInfos.get_Item(p2).UpInnerCosts : 0);
		return num + num2;
	}

	public static int GetRemainSlotPointCount(int p1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
		ConfigDataGDTribulationFaBaoSetupInfo configDataGDTribulationFaBaoSetupInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoSetupInfo(gDTribulationEntryInfo.Config.FaBaoSetup);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationFaBaoSetupInfo.SlotPointItemId);
		return GameStaticVar.gamePlayer._0024Sud(configDataGDTribulationFaBaoSetupInfo.SlotPointItemId, configDataItemInfo.ItemType);
	}

	public static int GetTotalSlotPointCount(int p1)
	{
		int remainSlotPointCount = GetRemainSlotPointCount(p1);
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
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

	public static int GetRemainStrengthPointCount(int p1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
		ConfigDataGDTribulationFaBaoSetupInfo configDataGDTribulationFaBaoSetupInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFaBaoSetupInfo(gDTribulationEntryInfo.Config.FaBaoSetup);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationFaBaoSetupInfo.StrengthPointItemId);
		return GameStaticVar.gamePlayer._0024Sud(configDataGDTribulationFaBaoSetupInfo.StrengthPointItemId, configDataItemInfo.ItemType);
	}

	public static int GetTotalStrengthPointCount(int p1)
	{
		int remainStrengthPointCount = GetRemainStrengthPointCount(p1);
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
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

	public static FaBaoStrengthLevelInfo GetStrengthLevelConfig(List<int> p1, int p2, int p3)
	{
		if (p1 == null || p3 < 0)
		{
			return null;
		}
		foreach (int item in p1)
		{
			ConfigDataGDTribulationFabaoStrengthInfo configDataGDTribulationFabaoStrengthInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationFabaoStrengthInfo(item);
			if (configDataGDTribulationFabaoStrengthInfo != null && configDataGDTribulationFabaoStrengthInfo.SType == (GDTribulationFabaoStrengthType)p2)
			{
				if (p3 + 1 > configDataGDTribulationFabaoStrengthInfo.LevelInfos.Count)
				{
					return null;
				}
				return configDataGDTribulationFabaoStrengthInfo.LevelInfos.get_Item(p3);
			}
		}
		return null;
	}

	public static int GetAddFaBaoPoint(int p1, out int p2)
	{
		p2 = 0;
		if (GameStaticVar.gamePlayer._0024zXd(p1) == null)
		{
			return 0;
		}
		int remainSlotPointCount = GetRemainSlotPointCount(p1);
		Dictionary<int, int> gDTFaBaoItemReadInfo = LocalUserConfig.Instance.Data.GDTFaBaoItemReadInfo;
		if (!gDTFaBaoItemReadInfo.ContainsKey(p1))
		{
			return remainSlotPointCount;
		}
		if (gDTFaBaoItemReadInfo.get_Item(p1) != remainSlotPointCount)
		{
			p2 = gDTFaBaoItemReadInfo.get_Item(p1);
			return remainSlotPointCount - gDTFaBaoItemReadInfo.get_Item(p1);
		}
		return 0;
	}

	public static string GetFabaoCharExtDesc(int p1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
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

	public static int GetFabaoCharExtSlotRatio(int p1)
	{
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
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

	public static string GetFabaoNextFreshTime(int p1)
	{
		if (p1 != GetCurEntryId())
		{
			return string.Empty;
		}
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(GetCurEntryId());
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
			return UIUtility.TimeSpanToString(dateTime - GameStaticVar.playerContext.GetCurrServerTime(), p2: true);
		}
		return string.Empty;
	}

	public static UIIntent GetBattleReturnIntent(int p1 = 0)
	{
		return GetReturnIntent(GetMainUITask(p1));
	}

	public static UIIntent GetBossBattleReturnIntent(int p1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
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

	private static UITaskBase GetMainUITask(int p1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ((p1 > 0) ? ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1) : null);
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

	private static UIIntent GetReturnIntent(UITaskBase p1)
	{
		if (p1 == null)
		{
			return null;
		}
		if (p1.CurrentIntent is UIIntentReturnable uIIntentReturnable)
		{
			return uIIntentReturnable.PrevTaskIntent;
		}
		return null;
	}

	public static Sprite GetSpItemSprite(int p1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		return AssetUtility.GetSprite(ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationEntryInfo.SPItemID).ItemIcon);
	}

	public static string GetLevelName(int p1)
	{
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p1);
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_NormalBattle)
		{
			return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataGDTribulationLevelInfo.NormalBattleInfo.BattleSceneID).SceneName;
		}
		if (configDataGDTribulationLevelInfo.LevelType == GDTribulationLevelType.GDTribulationLevelType_ChallengeBattle)
		{
			GDTribulationLevelInfo gDTribulationLevelInfo = GameStaticVar.gamePlayer._0024Ayd(configDataGDTribulationLevelInfo.EntryId, p1);
			int index = ((gDTribulationLevelInfo != null) ? ((gDTribulationLevelInfo.BattleRecordInfos.Count < configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.Count) ? gDTribulationLevelInfo.BattleRecordInfos.Count : (configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.Count - 1)) : 0);
			GDChallengeLevelInfo gDChallengeLevelInfo = configDataGDTribulationLevelInfo.ChallengeBattleInfo.BattleSceneIDS.get_Item(index);
			return ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(gDChallengeLevelInfo.BattleSceneId).SceneName;
		}
		return null;
	}

	public static bool CanBossChallengeGetCreditReward(int p1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		if (configDataGDTribulationEntryInfo == null)
		{
			return false;
		}
		foreach (ConfigDataGDTribulationCreditRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationCreditRewardInfo().Values)
		{
			if (value.GroupId == configDataGDTribulationEntryInfo.BossCreditGroupId && GameStaticVar.gamePlayer._0024JVD(p1, value.StageIndex, out var _))
			{
				return true;
			}
		}
		return false;
	}

	public static bool CanEnterBossBattle(int p1, bool p2 = true)
	{
		bool result = true;
		int p3 = 0;
		if (!IsFuncOpen(p1, p2))
		{
			result = false;
		}
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_GDTribulationBossBattle, out p3))
		{
			if (p2)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_GDTribulation);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_GDTribulationBossBattle, p2))
		{
			result = false;
		}
		return result;
	}

	public static void InitRedPointComponent(int p1, GameObject p2)
	{
		RedPointComponent[] componentsInChildren = p2.GetComponentsInChildren<RedPointComponent>();
		foreach (RedPointComponent obj in componentsInChildren)
		{
			obj._0024OPb(0, p1);
			obj._0024nPb();
		}
	}

	public static List<int> GetResidentRewardList(int p1, out int p2)
	{
		p2 = 0;
		List<int> list = new List<int>();
		foreach (ConfigDataGDTribulationResidentRewardInfo value in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationResidentRewardInfo().Values)
		{
			if (value.EntryId == p1)
			{
				list.Add(value.ID);
				if (IsResidentRewardGet(p1, value.ID))
				{
					p2++;
				}
			}
		}
		return list;
	}

	public static bool IsResidentRewardGet(int p1, int p2)
	{
		bool flag = false;
		ConfigDataGDTribulationResidentRewardInfo configDataGDTribulationResidentRewardInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationResidentRewardInfo(p2);
		foreach (int bindLevel in configDataGDTribulationResidentRewardInfo.BindLevelList)
		{
			if (IsLevelPass(p1, bindLevel))
			{
				flag = true;
				break;
			}
		}
		bool flag2 = false;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataGDTribulationResidentRewardInfo.RewardItemId);
		flag2 = configDataItemInfo.ItemType != ItemType.ItemType_KillEffectSkin || !ConfigDataCharacterKillEffectInfo.KillEffectIdGetByUnlockItemId(configDataItemInfo.ID, out var p3) || GameStaticVar.gamePlayer._0024wvd(p3);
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

	private static void SetRedPoint(RedPointSystem.E_UIList p1, int p2, int p3)
	{
		string p4 = Singleton<RedPointSystem>.Instance._0024ZPb(p1, p2);
		Singleton<RedPointSystem>.Instance._0024WPb(p4, p3);
	}
}
