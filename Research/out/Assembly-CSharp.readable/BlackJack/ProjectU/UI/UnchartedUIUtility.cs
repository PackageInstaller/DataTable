using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.ConfigData;
using BlackJack.ProjectU.ActivityCamp;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class UnchartedUIUtility
{
	public static bool isAutoMatching;

	private static int m_msgBoxId;

	private static List<int> m_btnActivityIdList;

	private const int s_pastActivityReadIndex = 999;

	static UnchartedUIUtility()
	{
		m_btnActivityIdList = new List<int>();
		foreach (KeyValuePair<int, ConfigDataOperationalActivityButtonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataOperationalActivityButtonInfo())
		{
			m_btnActivityIdList.Add(item.Value.ActivityId);
		}
	}

	public static bool CanSweepSecretsDailyCopy(SecretsCopyType p1, int p2, out bool p3, out int p4)
	{
		if (CanSweepSecretsDailyCopyBySweepCount(p1, p2: false, out var p5))
		{
			bool result = GameStaticVar.gamePlayer._0024azD(p1, p2, p3: false, out p5);
			p4 = p5;
			p3 = false;
			return result;
		}
		if (CanSweepSecretsDailyCopyBySweepCount(p1, p2: true, out var p6))
		{
			bool result2 = GameStaticVar.gamePlayer._0024azD(p1, p2, p3: true, out p6);
			p4 = p6;
			p3 = true;
			return result2;
		}
		p4 = p5;
		p3 = false;
		return false;
	}

	private static bool CanSweepSecretsDailyCopyBySweepCount(SecretsCopyType p1, bool p2, out int p3)
	{
		if (!p2)
		{
			if (GameStaticVar.gamePlayer._0024CzD() <= 0)
			{
				p3 = 5101;
				return false;
			}
		}
		else
		{
			ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(p1);
			if (secretsDailyInfo.SweepItemId <= 0)
			{
				p3 = 5109;
				return false;
			}
			if (!(GameStaticVar.gamePlayer is GamePlayerBase gamePlayerBase) || !gamePlayerBase._0024vyD(secretsDailyInfo.SweepItemId, 1))
			{
				p3 = 3002;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public static bool SendSweepSecretsDailyCopyNetTask(SecretsCopyType p1, int p2, ItemGetApproachData p3 = null, Action p4 = null, Action<int> p5 = null)
	{
		if (!CanSweepSecretsDailyCopy(p1, p2, out var p6, out var p7))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p7);
			return false;
		}
		if (p6)
		{
			MessageBox.Show(GetSweepMsgBoxContent(p1), () =>
			{
				SendSweepSecretsDailyCopyNetTask(p1, p2, p3: true, p3, p4, p5);
			}, null);
		}
		else
		{
			SendSweepSecretsDailyCopyNetTask(p1, p2, p3: false, p3, p4, p5);
		}
		return true;
	}

	public static string GetSweepMsgBoxContent(SecretsCopyType p1)
	{
		return string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_SweepUseSweepItemMsgBox), GetSweepItemCount(p1));
	}

	public static int GetSweepItemCount(SecretsCopyType p1)
	{
		ConfigDataSecretsDailyInfo configDataSecretsDailyInfo = null;
		foreach (KeyValuePair<int, ConfigDataSecretsDailyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSecretsDailyInfo())
		{
			if (item.Value.Type == p1)
			{
				configDataSecretsDailyInfo = item.Value;
				break;
			}
		}
		if (configDataSecretsDailyInfo != null && configDataSecretsDailyInfo.SweepItemId > 0)
		{
			return GameStaticVar.gamePlayer._0024Sud(configDataSecretsDailyInfo.SweepItemId, ItemType.ItemType_Item);
		}
		return 0;
	}

	private static void SendSweepSecretsDailyCopyNetTask(SecretsCopyType p1, int p2, bool p3, ItemGetApproachData p4 = null, Action p5 = null, Action<int> p6 = null)
	{
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		SweepSecretsDailyCopyNetTask task = new SweepSecretsDailyCopyNetTask(p1, p2, p3);
		task.EventOnStop += (Task task2) =>
		{
			if (task.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(task.Result);
			}
			else
			{
				collection.CollectFromTaskAfterReceive(task);
				Singleton<EventManager>.Instance._0024BOb(EventID.UnchartedSweepComplete, (int)p1);
				collection.AddGoldItem();
				SweepResultUITask.StartTaskSecrets(task.info.CopyType, task.info.SectionId, collection, p4, (bool flag) =>
				{
					Singleton<EventManager>.Instance._0024BOb(EventID.UnchartedSweepComplete, (int)p1);
					if (flag && p5 != null)
					{
						p5();
					}
				}, p6);
			}
		};
		task.Start();
	}

	public static void SendStartSecretsDailyCopyNetTask(SecretsCopyType p1, int p2, int p3, Action<Task> p4)
	{
		StartSecretsDailyCopyNetTask startSecretsDailyCopyNetTask = new StartSecretsDailyCopyNetTask(p1, p2, p3);
		if (p4 != null)
		{
			startSecretsDailyCopyNetTask.EventOnStop += p4;
		}
		startSecretsDailyCopyNetTask.Start();
	}

	public static void SendStartSecretsDailyCopyNetTask(SecretsCopyType p1, int p2)
	{
		SendStartSecretsDailyCopyNetTask(p1, p2, 0, OnStartSecretsDailyCopyNetTaskStop);
	}

	public static bool CheckItemAssist(int p1)
	{
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(p1);
		if (configDataMountainItemInfo == null)
		{
			return false;
		}
		if (configDataMountainItemInfo.Type != MountainItemType.MountainItemType_AssistReplace)
		{
			return configDataMountainItemInfo.Type == MountainItemType.MountainItemType_AssistAdd;
		}
		return true;
	}

	public static bool CheckItemRevive(int p1)
	{
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(p1);
		if (configDataMountainItemInfo == null)
		{
			return false;
		}
		return configDataMountainItemInfo.Type == MountainItemType.MountainItemType_Resurgence;
	}

	private static void OnStartSecretsDailyCopyNetTaskStop(Task p1)
	{
		if (!(p1 is StartSecretsDailyCopyNetTask startSecretsDailyCopyNetTask))
		{
			return;
		}
		if (startSecretsDailyCopyNetTask.Result != 0)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(startSecretsDailyCopyNetTask.Result);
			return;
		}
		int num = 0;
		switch (startSecretsDailyCopyNetTask.copyType)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
			num = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(startSecretsDailyCopyNetTask.id).BattleSceneId;
			break;
		case SecretsCopyType.SecretsCopyType_SpiritLight:
			num = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(startSecretsDailyCopyNetTask.id).BattleSceneId;
			break;
		case SecretsCopyType.SecretsCopyType_ArrestWarrant:
			num = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(startSecretsDailyCopyNetTask.id).BattleSceneId;
			break;
		case SecretsCopyType.SecretsCopyType_ExpInstance:
			num = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(startSecretsDailyCopyNetTask.id).BattleSceneId;
			break;
		}
		if (num > 0)
		{
			Singleton<BattleManager>.Instance.StartBattle(num);
		}
	}

	public static int GetSpiritLightId(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataSpiritLightInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSpiritLightInfo())
		{
			for (int i = 0; i < item.Value.LevelList.Count; i++)
			{
				int p2 = item.Value.LevelList.get_Item(i);
				ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(p2);
				if (configDataSpiritLightLevelInfo != null && configDataSpiritLightLevelInfo.BattleSceneId == p1)
				{
					return item.Key;
				}
			}
		}
		return -1;
	}

	public static SecretsCopyType AdaptSecretsCopyType(GameFunctionType p1)
	{
		return p1 switch
		{
			GameFunctionType.GameFunctionType_CreateLife => SecretsCopyType.SecretsCopyType_CreateLife, 
			GameFunctionType.GameFunctionType_SpiritLight => SecretsCopyType.SecretsCopyType_SpiritLight, 
			GameFunctionType.GameFunctionType_ArrestWarrant => SecretsCopyType.SecretsCopyType_ArrestWarrant, 
			GameFunctionType.GameFunctionType_Mountain => SecretsCopyType.SecretsCopyType_CaveRaid, 
			GameFunctionType.GameFunctionType_ExpInstance => SecretsCopyType.SecretsCopyType_ExpInstance, 
			_ => SecretsCopyType.SecretsCopyType_None, 
		};
	}

	public static SecretsCopyType AdaptSecretsCopyType(BattleType p1)
	{
		return p1 switch
		{
			BattleType.BattleType_SecretsCreateLife => SecretsCopyType.SecretsCopyType_CreateLife, 
			BattleType.BattleType_SecretsSpiritLight => SecretsCopyType.SecretsCopyType_SpiritLight, 
			BattleType.BattleType_SecretsArrestWarrant => SecretsCopyType.SecretsCopyType_ArrestWarrant, 
			BattleType.BattleType_Mountain => SecretsCopyType.SecretsCopyType_CaveRaid, 
			BattleType.BattleType_ExpInstance => SecretsCopyType.SecretsCopyType_ExpInstance, 
			_ => SecretsCopyType.SecretsCopyType_None, 
		};
	}

	public static GameFunctionType AdaptGameFunctionType(SecretsCopyType p1)
	{
		return p1 switch
		{
			SecretsCopyType.SecretsCopyType_CreateLife => GameFunctionType.GameFunctionType_CreateLife, 
			SecretsCopyType.SecretsCopyType_SpiritLight => GameFunctionType.GameFunctionType_SpiritLight, 
			SecretsCopyType.SecretsCopyType_ArrestWarrant => GameFunctionType.GameFunctionType_ArrestWarrant, 
			SecretsCopyType.SecretsCopyType_CaveRaid => GameFunctionType.GameFunctionType_Mountain, 
			SecretsCopyType.SecretsCopyType_ExpInstance => GameFunctionType.GameFunctionType_ExpInstance, 
			SecretsCopyType.SecretsCopyType_JiuRuTower => GameFunctionType.GameFunctionType_JiuruTower, 
			SecretsCopyType.SecretsCopyType_AbyssChallenge => GameFunctionType.GameFunctionType_AbysslChallenge, 
			SecretsCopyType.SecretsCopyType_SouShen => GameFunctionType.GameFunctionType_SouShenEntry, 
			SecretsCopyType.SecretsCopyType_AbyssChallengeNewHard => GameFunctionType.GameFunctionType_AbysslChallengeNewHard, 
			SecretsCopyType.SecretsCopyType_GDTribulation => GameFunctionType.GameFunctionType_GDTribulation, 
			SecretsCopyType.SecretsCopyType_SixXuanXu => GameFunctionType.GameFunctionType_SixXuanXu, 
			_ => GameFunctionType.GameFunctionType_None, 
		};
	}

	public static GameFunctionType AdaptGameFunctionType(OperationalActivityType p1)
	{
		switch (p1)
		{
		case OperationalActivityType.OperationalActivityType_MotseTheroy:
		case OperationalActivityType.OperationalActivityType_MoziYunNiHeJi:
			return GameFunctionType.GameFunctionType_Mozi;
		case OperationalActivityType.OperationalActivityType_UnrealSea:
		case OperationalActivityType.OperationalActivityType_DianCang:
			return GameFunctionType.GameFunctionType_UnrealSea;
		case OperationalActivityType.OperationalActivityType_StrangeMaze:
			return GameFunctionType.GameFunctionType_NewYear;
		case OperationalActivityType.OperationalActivityType_Buddha:
			return GameFunctionType.GameFunctionType_Buddha;
		case OperationalActivityType.OperationalActivityType_XianJian:
			return GameFunctionType.GameFunctionType_XianJian;
		case OperationalActivityType.OperationalActivityType_ClimbTower:
			return GameFunctionType.GameFunctionType_ClimbTower;
		case OperationalActivityType.OperationalActivityType_QianNv:
			return GameFunctionType.GameFunctionType_QianNv;
		case OperationalActivityType.OperationalActivityType_BaoQingTian:
			return GameFunctionType.GameFunctionType_BaoQingTian;
		case OperationalActivityType.OperationalActivityType_BossChallengeEx:
			return GameFunctionType.GameFunctionType_BossChallengeExBattle;
		case OperationalActivityType.OperationalActivityType_GreenSnake:
			return GameFunctionType.GameFunctionType_GreenSnake;
		case OperationalActivityType.OperationalActivityType_TianDiZhanJi:
			return GameFunctionType.GameFunctionType_TianDiZhanJi;
		case OperationalActivityType.OperationalActivityType_DunHuang:
			return GameFunctionType.GameFunctionType_DunHuang;
		case OperationalActivityType.OperationalActivityType_YunShan:
			return GameFunctionType.GameFunctionType_YunShan;
		case OperationalActivityType.OperationalActivityType_XiyouStory:
			return GameFunctionType.GameFunctionType_Xiyou;
		case OperationalActivityType.OperationalActivityType_JiuruCompanion:
			return GameFunctionType.GameFunctionType_JiuruCompanion;
		case OperationalActivityType.OperationalActivityType_RiftReview:
			return GameFunctionType.GameFunctionType_RiftReview;
		case OperationalActivityType.OperationalActivityType_GDTribulation:
			return GameFunctionType.GameFunctionType_GDTribulation;
		case OperationalActivityType.OperationalActivityType_FengShenStory:
			return GameFunctionType.GameFunctionType_UnrealSea;
		default:
			return GameFunctionType.GameFunctionType_None;
		}
	}

	public static SecretsCopyType AdaptSecretsType(CliqueMissionType p1)
	{
		return p1 switch
		{
			CliqueMissionType.CliqueMissionType_CreateLife => SecretsCopyType.SecretsCopyType_CreateLife, 
			CliqueMissionType.CliqueMissionType_SpiritLight => SecretsCopyType.SecretsCopyType_SpiritLight, 
			_ => SecretsCopyType.SecretsCopyType_None, 
		};
	}

	public static GameFunctionType AdaptGameFunctionType(CliqueMissionType p1)
	{
		return p1 switch
		{
			CliqueMissionType.CliqueMissionType_CreateLife => GameFunctionType.GameFunctionType_CreateLife, 
			CliqueMissionType.CliqueMissionType_SpiritLight => GameFunctionType.GameFunctionType_SpiritLight, 
			_ => GameFunctionType.GameFunctionType_None, 
		};
	}

	public static bool NeedShowEntrustBtn()
	{
		SecretsCopyType secretsCopyType = AdaptSecretsCopyType(BattleStaticVar.battleType);
		if (secretsCopyType == SecretsCopyType.SecretsCopyType_CreateLife || secretsCopyType == SecretsCopyType.SecretsCopyType_SpiritLight || secretsCopyType == SecretsCopyType.SecretsCopyType_ExpInstance)
		{
			int key = GameStaticVar.gamePlayer._0024KKd(2);
			return ConfigDataLoader.Instance.GetAllConfigDataCliqueMission().ContainsKey(key);
		}
		return false;
	}

	public static void CheckAutoMatchAndCancel(Action p1, Action p2 = null)
	{
		if (!isAutoMatching)
		{
			if (p1 != null)
			{
				p1();
			}
			return;
		}
		m_msgBoxId = MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_CancelAutoMatchNotify), () =>
		{
			new TeamAutoMatchCancelNetTask().Start(() =>
			{
				Singleton<EventManager>.Instance._0024bOb(EventID.TeamSelect_AutoMatchCanceled);
				if (p1 != null)
				{
					p1();
				}
			});
		}, p2);
	}

	public static int GetCaveRaidLeftCount()
	{
		if (GameStaticVar.gamePlayer._0024Ozd() != MountainSeasonState.NotStart)
		{
			return 0;
		}
		return 1;
	}

	public static void CloseAutoMatchCancelMessageBox()
	{
		MessageBox.Close(m_msgBoxId);
		m_msgBoxId = 0;
	}

	public static bool NeedShowEntrustRedMark(SecretsCopyType p1 = SecretsCopyType.SecretsCopyType_None, int p2 = 0)
	{
		Singleton<UnchartedManager>.Instance.UpdateOpenedEntrustList();
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_BambooRoom, out var p3))
		{
			return false;
		}
		if (p1 == SecretsCopyType.SecretsCopyType_None)
		{
			foreach (EntrustInfo item in Singleton<UnchartedManager>.Instance.GetOpenedEntrustListEnumerator())
			{
				if (GameStaticVar.gamePlayer._0024dVD(item.groupItemInfo.funcType, out p3))
				{
					return true;
				}
			}
		}
		if (p1 == SecretsCopyType.SecretsCopyType_SpiritLight || p1 == SecretsCopyType.SecretsCopyType_CreateLife || p1 == SecretsCopyType.SecretsCopyType_ExpInstance)
		{
			if (!GameStaticVar.gamePlayer._0024dVD(AdaptGameFunctionType(p1), out p3))
			{
				return false;
			}
			foreach (EntrustInfo item2 in Singleton<UnchartedManager>.Instance.GetOpenedEntrustListEnumerator())
			{
				if (item2.groupItemInfo.groupInfo.secretsType == p1)
				{
					if (p2 == 0)
					{
						return true;
					}
					if (item2.groupItemInfo.groupInfo.id == p2)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public static bool NeedShowRootRedMark()
	{
		if (!NeedShowRedMarkOnSpecialTopType() && !NeedShowRootRedMarkByActivity() && !HasNewPastActivity())
		{
			return NeedShowRedMarkByGameFunction();
		}
		return true;
	}

	public static bool NeedShowRedMarkByGameFunction(GameFunctionType p1 = GameFunctionType.GameFunctionType_None)
	{
		if (OldWorldClassicUtil.OldWorldClassicOpen)
		{
			return false;
		}
		if ((p1 == GameFunctionType.GameFunctionType_None || p1 == GameFunctionType.GameFunctionType_OldRegionBattle) && Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_OLDREGION)) > 0 && GameStaticVar.gamePlayer._0024TJD(GameFunctionType.GameFunctionType_OldRegionBattle))
		{
			return true;
		}
		return false;
	}

	public static bool NeedShowRedMarkOnSpecialTopType(int p1 = -1)
	{
		foreach (KeyValuePair<int, ConfigDataSecretsInfo> item in from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataSecretsInfo()
			where keyValuePair.Value.TopType == SecretsTopType.SecretsTopType_Special
			select keyValuePair)
		{
			if ((p1 < 0 || item.Key == p1) && item.Value.CopyType != SecretsCopyType.SecretsCopyType_SouShen && item.Value.CopyType != SecretsCopyType.SecretsCopyType_GDTribulation)
			{
				GameFunctionType p2 = AdaptGameFunctionType(item.Value.CopyType);
				if (GameStaticVar.gamePlayer._0024TJD(p2) && GameStaticVar.gamePlayer._0024XaD(p2))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool NeedShowRootRedMarkByActivity(OperationalActivityType p1 = OperationalActivityType.OperationalActivityType_None, int p2 = 0, bool p3 = false)
	{
		Singleton<UnchartedManager>.Instance.UpdateOpenedEntrustList();
		if (!CheckPastActivityFuncOpen(p2))
		{
			return false;
		}
		if (p3)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>(ConfigDataLoader.Instance.GetAllConfigDataOperationalActivityButtonInfo().Values.Select((ConfigDataOperationalActivityButtonInfo configDataOperationalActivityButtonInfo) => configDataOperationalActivityButtonInfo.ActivityId));
		foreach (ILBOperationalActivityBase item in GameStaticVar.gamePlayer._0024vZD())
		{
			if (!hashSet.Contains(item._0024eke()) || !item._0024Mke() || !OperateActivityUIUtil.IsValidActivity(item) || (p1 != OperationalActivityType.OperationalActivityType_None && p1 != item._0024fke()) || p3 != OperateActivityUIUtil.IsPastActivity(item._0024eke()) || !GameStaticVar.gamePlayer._0024dVD(AdaptGameFunctionType(OperationalActivityType.OperationalActivityType_UnrealSea), out var _))
			{
				continue;
			}
			OperationalActivityType operationalActivityType = item._0024fke();
			if (operationalActivityType == OperationalActivityType.OperationalActivityType_UnrealSea || operationalActivityType == OperationalActivityType.OperationalActivityType_QianNv || operationalActivityType == OperationalActivityType.OperationalActivityType_DianCang)
			{
				if (p2 > 0)
				{
					if (MidAutumnActivityUtils.GetActivityId() == p2)
					{
						return MidAutumnActivityUtils.UpdateRedPoint(MidAutumnActivityVersion.OB33);
					}
					if (UnRealSeaManualUITask.HasCanStartLevel(p2))
					{
						return true;
					}
				}
				else if (IsActivityHasUnchartedButton(item._0024eke()) && UnRealSeaManualUITask.HasCanStartLevel(item._0024eke()))
				{
					return true;
				}
			}
			if (operationalActivityType == OperationalActivityType.OperationalActivityType_StrangeMaze && StrangeMazeUtil.IsStrgangeMazeHasRedPoint())
			{
				return true;
			}
			if ((operationalActivityType == OperationalActivityType.OperationalActivityType_MotseTheroy || operationalActivityType == OperationalActivityType.OperationalActivityType_MoziYunNiHeJi) && MoziRoadUtils.IsMoziRoadShowRedPoint((p2 != 0) ? p2 : item._0024eke()))
			{
				return true;
			}
			if (operationalActivityType == OperationalActivityType.OperationalActivityType_Buddha && BuddhaUIUtil.IsActivityShowRedPoint())
			{
				return true;
			}
			if (operationalActivityType == OperationalActivityType.OperationalActivityType_XianJian && ActivityCampMapTask.IsActivityShowRedPoint())
			{
				return true;
			}
			if (operationalActivityType == OperationalActivityType.OperationalActivityType_ClimbTower && XuanYuanSwordMainUtil.RefreshRedPoint())
			{
				return true;
			}
			if (operationalActivityType == OperationalActivityType.OperationalActivityType_BossChallengeEx)
			{
				NewBossChallengeUtils.UpdateRedPoint();
				if (Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_NEWBOSSCHALLENGE)) > 0)
				{
					return true;
				}
			}
			if (operationalActivityType == OperationalActivityType.OperationalActivityType_TianDiZhanJi)
			{
				TianDiZhanJiUtils.UpdateRedPoint();
				if (Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_TIANDIZHANJI)) > 0)
				{
					return true;
				}
			}
			if (operationalActivityType == OperationalActivityType.OperationalActivityType_BaoQingTian)
			{
				BaoQTUtilty.UpdateRedPoint();
				if (Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_BAOQING_TIAN)) > 0)
				{
					return true;
				}
			}
			switch (operationalActivityType)
			{
			case OperationalActivityType.OperationalActivityType_DunHuang:
				DunHuangHelper.UpdateRedPoint();
				if (Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_DUNHUANG)) > 0)
				{
					return true;
				}
				break;
			case OperationalActivityType.OperationalActivityType_RiftReview:
				RiftReviewUtils.UpdateRedPoint();
				if (Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_RiftReview)) > 0)
				{
					return true;
				}
				break;
			}
			switch (operationalActivityType)
			{
			case OperationalActivityType.OperationalActivityType_YunShan:
				return YunShanBigMapUIUtil.RefreshRedPoint();
			case OperationalActivityType.OperationalActivityType_GDTribulation:
				GDTribulationMainUtil.UpdateRedPoint();
				if (Singleton<RedPointSystem>.Instance._0024xPb(Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId, GDTribulationMainUtil.GetCurEntryId())) > 0)
				{
					return true;
				}
				break;
			}
			if (operationalActivityType != OperationalActivityType.OperationalActivityType_GreenSnake)
			{
				continue;
			}
			if (StrangeMazeUtil.HasExchangeNewGood(GreenSnakeUtils.GetSnakeActivityInfo()?._0024eke() ?? 0))
			{
				return true;
			}
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_GreenSnake);
			if (activityInfo != null)
			{
				ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = activityInfo._0024Fke();
				int p5 = ((OperateActivityUIUtil.IsActivityOpen(activityInfo) && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0) ? configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2 : 0);
				GameStaticVar.gamePlayer._0024fyD(p5, out var p6);
				if (p6 == 3625)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool NeedShowUnchartedItemByActivity(int p1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(p1);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (currServerTime > iLBOperationalActivityBase._0024gke())
		{
			return currServerTime < iLBOperationalActivityBase._0024Hke();
		}
		return false;
	}

	public static void ShowEntrustLevelInfo(EntrustInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.needShowDialog)
		{
			DialogUITask.StartDialogUITask(p1.dialogId, DialogCallType.Normal, (int num) =>
			{
				EntrustReadyUITask.StartTask(p1);
			});
		}
		else
		{
			EntrustReadyUITask.StartTask(p1);
		}
	}

	public static bool IsActivityHasUnchartedButton(int p1)
	{
		return m_btnActivityIdList.Contains(p1);
	}

	public static bool IsNewPastActivity(int p1)
	{
		if (!OperateActivityUIUtil.IsPastActivity(p1))
		{
			return false;
		}
		if (OperateActivityUIUtil.GetActivityInfo(p1)._0024Mke())
		{
			return false;
		}
		if (!CheckPastActivityFuncOpen(p1))
		{
			return false;
		}
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_PreviousActivity, 999, out var p2);
		if (p2 == null)
		{
			p2 = new List<int>();
		}
		if (!p2.Contains(p1))
		{
			return true;
		}
		return false;
	}

	public static bool HasNewPastActivity()
	{
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_PreviousActivity, out var _))
		{
			return false;
		}
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_PreviousActivity, 999, out var p2);
		if (p2 == null)
		{
			p2 = new List<int>();
		}
		foreach (int pastActivity in OperateActivityUIUtil.GetPastActivityList())
		{
			if (CheckPastActivityFuncOpen(pastActivity) && !p2.Contains(pastActivity) && !OperateActivityUIUtil.GetActivityInfo(pastActivity)._0024Mke())
			{
				return true;
			}
		}
		return false;
	}

	public static void SetPastActivityReadRedPoint()
	{
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_PreviousActivity, 999);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_PreviousActivity, 999, OperateActivityUIUtil.GetPastActivityList());
	}

	public static bool CheckPastActivityFuncOpen(int p1)
	{
		if (OperateActivityUIUtil.IsPastActivity(p1) && !UIUtility.CheckFunctionOpen(AdaptGameFunctionType(OperateActivityUIUtil.GetActivityInfo(p1)._0024fke()), p2: false))
		{
			return false;
		}
		return true;
	}

	public static void SpiritLightSweep(int p1, ItemGetApproachData p2)
	{
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		SweepSpiritLightNetTask netTask = new SweepSpiritLightNetTask(p1, 1);
		netTask.EventOnStop += (Task task) =>
		{
			if (netTask.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(netTask.Result);
			}
			else
			{
				collection.CollectFromTaskAfterReceive(netTask);
				SweepResultUITask.StartSweepTask(SweepResultUITask.ESweepType.SpiritLight, p1, collection, p2, null);
			}
		};
		netTask.Start();
	}
}
