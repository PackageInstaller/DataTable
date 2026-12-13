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

	public static bool CanSweepSecretsDailyCopy(SecretsCopyType _1, int _1, out bool _1, out int _1)
	{
		if (CanSweepSecretsDailyCopyBySweepCount(_1, _1: false, out var _2))
		{
			bool result = GameStaticVar.gamePlayer._0024yXD(_1, _1, _1: false, out _2);
			_1 = _2;
			_1 = false;
			return result;
		}
		if (CanSweepSecretsDailyCopyBySweepCount(_1, _1: true, out var _3))
		{
			bool result2 = GameStaticVar.gamePlayer._0024yXD(_1, _1, _1: true, out _3);
			_1 = _3;
			_1 = true;
			return result2;
		}
		_1 = _2;
		_1 = false;
		return false;
	}

	private static bool CanSweepSecretsDailyCopyBySweepCount(SecretsCopyType _1, bool _1, out int _1)
	{
		if (!_1)
		{
			if (GameStaticVar.gamePlayer._0024AyD() <= 0)
			{
				_1 = 5101;
				return false;
			}
		}
		else
		{
			ConfigDataSecretsDailyInfo secretsDailyInfo = ConfigDataLoader.Instance.GetSecretsDailyInfo(_1);
			if (secretsDailyInfo.SweepItemId <= 0)
			{
				_1 = 5109;
				return false;
			}
			if (!(GameStaticVar.gamePlayer is GamePlayerBase gamePlayerBase) || !gamePlayerBase._0024txD(secretsDailyInfo.SweepItemId, 1))
			{
				_1 = 3002;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public static bool SendSweepSecretsDailyCopyNetTask(SecretsCopyType _1, int _1, ItemGetApproachData _1 = null, Action _1 = null, Action<int> _1 = null)
	{
		if (!CanSweepSecretsDailyCopy(_1, _1, out var _2, out var _3))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(_3);
			return false;
		}
		if (_2)
		{
			MessageBox.Show(GetSweepMsgBoxContent(_1), () =>
			{
				SendSweepSecretsDailyCopyNetTask(_1, _1, _1: true, _1, _1, _1);
			}, null);
		}
		else
		{
			SendSweepSecretsDailyCopyNetTask(_1, _1, _1: false, _1, _1, _1);
		}
		return true;
	}

	public static string GetSweepMsgBoxContent(SecretsCopyType _1)
	{
		return string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SweepUseSweepItemMsgBox), GetSweepItemCount(_1));
	}

	public static int GetSweepItemCount(SecretsCopyType _1)
	{
		ConfigDataSecretsDailyInfo configDataSecretsDailyInfo = null;
		foreach (KeyValuePair<int, ConfigDataSecretsDailyInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSecretsDailyInfo())
		{
			if (item.Value.Type == _1)
			{
				configDataSecretsDailyInfo = item.Value;
				break;
			}
		}
		if (configDataSecretsDailyInfo != null && configDataSecretsDailyInfo.SweepItemId > 0)
		{
			return GameStaticVar.gamePlayer._0024Qtd(configDataSecretsDailyInfo.SweepItemId, ItemType.ItemType_Item);
		}
		return 0;
	}

	private static void SendSweepSecretsDailyCopyNetTask(SecretsCopyType _1, int _1, bool _1, ItemGetApproachData _1 = null, Action _1 = null, Action<int> _1 = null)
	{
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		SweepSecretsDailyCopyNetTask task = new SweepSecretsDailyCopyNetTask(_1, _1, _1);
		task.EventOnStop += delegate
		{
			if (task.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(task.Result);
			}
			else
			{
				collection.CollectFromTaskAfterReceive(task);
				Singleton<EventManager>.Instance._0024VNb(EventID.UnchartedSweepComplete, (int)_1);
				collection.AddGoldItem();
				SweepResultUITask.StartTaskSecrets(task.info.CopyType, task.info.SectionId, collection, _1, (bool flag) =>
				{
					Singleton<EventManager>.Instance._0024VNb(EventID.UnchartedSweepComplete, (int)_1);
					if (flag && _1 != null)
					{
						_1();
					}
				}, _1);
			}
		};
		task.Start();
	}

	public static void SendStartSecretsDailyCopyNetTask(SecretsCopyType _1, int _1, int _1, Action<Task> _1)
	{
		StartSecretsDailyCopyNetTask startSecretsDailyCopyNetTask = new StartSecretsDailyCopyNetTask(_1, _1, _1);
		if (_1 != null)
		{
			startSecretsDailyCopyNetTask.EventOnStop += _1;
		}
		startSecretsDailyCopyNetTask.Start();
	}

	public static void SendStartSecretsDailyCopyNetTask(SecretsCopyType _1, int _1)
	{
		SendStartSecretsDailyCopyNetTask(_1, _1, 0, OnStartSecretsDailyCopyNetTaskStop);
	}

	public static bool CheckItemAssist(int _1)
	{
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(_1);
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

	public static bool CheckItemRevive(int _1)
	{
		ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(_1);
		if (configDataMountainItemInfo == null)
		{
			return false;
		}
		return configDataMountainItemInfo.Type == MountainItemType.MountainItemType_Resurgence;
	}

	private static void OnStartSecretsDailyCopyNetTaskStop(Task _1)
	{
		if (!(_1 is StartSecretsDailyCopyNetTask startSecretsDailyCopyNetTask))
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

	public static int GetSpiritLightId(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataSpiritLightInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSpiritLightInfo())
		{
			for (int i = 0; i < item.Value.LevelList.Count; i++)
			{
				int num = item.Value.LevelList.get_Item(i);
				ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(num);
				if (configDataSpiritLightLevelInfo != null && configDataSpiritLightLevelInfo.BattleSceneId == _1)
				{
					return item.Key;
				}
			}
		}
		return -1;
	}

	public static SecretsCopyType AdaptSecretsCopyType(GameFunctionType _1)
	{
		return _1 switch
		{
			GameFunctionType.GameFunctionType_CreateLife => SecretsCopyType.SecretsCopyType_CreateLife, 
			GameFunctionType.GameFunctionType_SpiritLight => SecretsCopyType.SecretsCopyType_SpiritLight, 
			GameFunctionType.GameFunctionType_ArrestWarrant => SecretsCopyType.SecretsCopyType_ArrestWarrant, 
			GameFunctionType.GameFunctionType_Mountain => SecretsCopyType.SecretsCopyType_CaveRaid, 
			GameFunctionType.GameFunctionType_ExpInstance => SecretsCopyType.SecretsCopyType_ExpInstance, 
			_ => SecretsCopyType.SecretsCopyType_None, 
		};
	}

	public static SecretsCopyType AdaptSecretsCopyType(BattleType _1)
	{
		return _1 switch
		{
			BattleType.BattleType_SecretsCreateLife => SecretsCopyType.SecretsCopyType_CreateLife, 
			BattleType.BattleType_SecretsSpiritLight => SecretsCopyType.SecretsCopyType_SpiritLight, 
			BattleType.BattleType_SecretsArrestWarrant => SecretsCopyType.SecretsCopyType_ArrestWarrant, 
			BattleType.BattleType_Mountain => SecretsCopyType.SecretsCopyType_CaveRaid, 
			BattleType.BattleType_ExpInstance => SecretsCopyType.SecretsCopyType_ExpInstance, 
			_ => SecretsCopyType.SecretsCopyType_None, 
		};
	}

	public static GameFunctionType AdaptGameFunctionType(SecretsCopyType _1)
	{
		return _1 switch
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

	public static GameFunctionType AdaptGameFunctionType(OperationalActivityType _1)
	{
		switch (_1)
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

	public static SecretsCopyType AdaptSecretsType(CliqueMissionType _1)
	{
		return _1 switch
		{
			CliqueMissionType.CliqueMissionType_CreateLife => SecretsCopyType.SecretsCopyType_CreateLife, 
			CliqueMissionType.CliqueMissionType_SpiritLight => SecretsCopyType.SecretsCopyType_SpiritLight, 
			_ => SecretsCopyType.SecretsCopyType_None, 
		};
	}

	public static GameFunctionType AdaptGameFunctionType(CliqueMissionType _1)
	{
		return _1 switch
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
			int key = GameStaticVar.gamePlayer._0024IJd(2);
			return ConfigDataLoader.Instance.GetAllConfigDataCliqueMission().ContainsKey(key);
		}
		return false;
	}

	public static void CheckAutoMatchAndCancel(Action _1, Action _1 = null)
	{
		if (!isAutoMatching)
		{
			if (_1 != null)
			{
				_1();
			}
			return;
		}
		m_msgBoxId = MessageBox.Show(ConfigDataUtils._0024nGb(StringTableId.StringTableId_CancelAutoMatchNotify), () =>
		{
			new TeamAutoMatchCancelNetTask().Start(() =>
			{
				Singleton<EventManager>.Instance._0024vNb(EventID.TeamSelect_AutoMatchCanceled);
				if (_1 != null)
				{
					_1();
				}
			});
		}, _1);
	}

	public static int GetCaveRaidLeftCount()
	{
		if (GameStaticVar.gamePlayer._0024Myd() != MountainSeasonState.NotStart)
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

	public static bool NeedShowEntrustRedMark(SecretsCopyType _1 = SecretsCopyType.SecretsCopyType_None, int _1 = 0)
	{
		Singleton<UnchartedManager>.Instance.UpdateOpenedEntrustList();
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_BambooRoom, out var _2))
		{
			return false;
		}
		if (_1 == SecretsCopyType.SecretsCopyType_None)
		{
			foreach (EntrustInfo item in Singleton<UnchartedManager>.Instance.GetOpenedEntrustListEnumerator())
			{
				if (GameStaticVar.gamePlayer._0024bUD(item.groupItemInfo.funcType, out _2))
				{
					return true;
				}
			}
		}
		if (_1 == SecretsCopyType.SecretsCopyType_SpiritLight || _1 == SecretsCopyType.SecretsCopyType_CreateLife || _1 == SecretsCopyType.SecretsCopyType_ExpInstance)
		{
			if (!GameStaticVar.gamePlayer._0024bUD(AdaptGameFunctionType(_1), out _2))
			{
				return false;
			}
			foreach (EntrustInfo item2 in Singleton<UnchartedManager>.Instance.GetOpenedEntrustListEnumerator())
			{
				if (item2.groupItemInfo.groupInfo.secretsType == _1)
				{
					if (_1 == 0)
					{
						return true;
					}
					if (item2.groupItemInfo.groupInfo.id == _1)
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

	public static bool NeedShowRedMarkByGameFunction(GameFunctionType _1 = GameFunctionType.GameFunctionType_None)
	{
		if (OldWorldClassicUtil.OldWorldClassicOpen)
		{
			return false;
		}
		if ((_1 == GameFunctionType.GameFunctionType_None || _1 == GameFunctionType.GameFunctionType_OldRegionBattle) && Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_OLDREGION)) > 0 && GameStaticVar.gamePlayer._0024RID(GameFunctionType.GameFunctionType_OldRegionBattle))
		{
			return true;
		}
		return false;
	}

	public static bool NeedShowRedMarkOnSpecialTopType(int _1 = -1)
	{
		foreach (KeyValuePair<int, ConfigDataSecretsInfo> item in from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataSecretsInfo()
			where keyValuePair.Value.TopType == SecretsTopType.SecretsTopType_Special
			select keyValuePair)
		{
			if ((_1 < 0 || item.Key == _1) && item.Value.CopyType != SecretsCopyType.SecretsCopyType_SouShen && item.Value.CopyType != SecretsCopyType.SecretsCopyType_GDTribulation)
			{
				GameFunctionType gameFunctionType = AdaptGameFunctionType(item.Value.CopyType);
				if (GameStaticVar.gamePlayer._0024RID(gameFunctionType) && GameStaticVar.gamePlayer._0024Vzd(gameFunctionType))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool NeedShowRootRedMarkByActivity(OperationalActivityType _1 = OperationalActivityType.OperationalActivityType_None, int _1 = 0, bool _1 = false)
	{
		Singleton<UnchartedManager>.Instance.UpdateOpenedEntrustList();
		if (!CheckPastActivityFuncOpen(_1))
		{
			return false;
		}
		if (_1)
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>(ConfigDataLoader.Instance.GetAllConfigDataOperationalActivityButtonInfo().Values.Select((ConfigDataOperationalActivityButtonInfo configDataOperationalActivityButtonInfo) => configDataOperationalActivityButtonInfo.ActivityId));
		foreach (ILBOperationalActivityBase item in GameStaticVar.gamePlayer._0024tYD())
		{
			if (!hashSet.Contains(item._0024pIe()) || !item._0024XIe() || !OperateActivityUIUtil.IsValidActivity(item) || (_1 != OperationalActivityType.OperationalActivityType_None && _1 != item._0024qIe()) || _1 != OperateActivityUIUtil.IsPastActivity(item._0024pIe()) || !GameStaticVar.gamePlayer._0024bUD(AdaptGameFunctionType(OperationalActivityType.OperationalActivityType_UnrealSea), out var _))
			{
				continue;
			}
			OperationalActivityType operationalActivityType = item._0024qIe();
			if (operationalActivityType == OperationalActivityType.OperationalActivityType_UnrealSea || operationalActivityType == OperationalActivityType.OperationalActivityType_QianNv || operationalActivityType == OperationalActivityType.OperationalActivityType_DianCang)
			{
				if (_1 > 0)
				{
					if (MidAutumnActivityUtils.GetActivityId() == _1)
					{
						return MidAutumnActivityUtils.UpdateRedPoint(MidAutumnActivityVersion.OB33);
					}
					if (UnRealSeaManualUITask.HasCanStartLevel(_1))
					{
						return true;
					}
				}
				else if (IsActivityHasUnchartedButton(item._0024pIe()) && UnRealSeaManualUITask.HasCanStartLevel(item._0024pIe()))
				{
					return true;
				}
			}
			if (operationalActivityType == OperationalActivityType.OperationalActivityType_StrangeMaze && StrangeMazeUtil.IsStrgangeMazeHasRedPoint())
			{
				return true;
			}
			if ((operationalActivityType == OperationalActivityType.OperationalActivityType_MotseTheroy || operationalActivityType == OperationalActivityType.OperationalActivityType_MoziYunNiHeJi) && MoziRoadUtils.IsMoziRoadShowRedPoint((_1 != 0) ? _1 : item._0024pIe()))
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
				if (Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_NEWBOSSCHALLENGE)) > 0)
				{
					return true;
				}
			}
			if (operationalActivityType == OperationalActivityType.OperationalActivityType_TianDiZhanJi)
			{
				TianDiZhanJiUtils.UpdateRedPoint();
				if (Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_TIANDIZHANJI)) > 0)
				{
					return true;
				}
			}
			if (operationalActivityType == OperationalActivityType.OperationalActivityType_BaoQingTian)
			{
				BaoQTUtilty.UpdateRedPoint();
				if (Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_BAOQING_TIAN)) > 0)
				{
					return true;
				}
			}
			switch (operationalActivityType)
			{
			case OperationalActivityType.OperationalActivityType_DunHuang:
				DunHuangHelper.UpdateRedPoint();
				if (Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_DUNHUANG)) > 0)
				{
					return true;
				}
				break;
			case OperationalActivityType.OperationalActivityType_RiftReview:
				RiftReviewUtils.UpdateRedPoint();
				if (Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_RiftReview)) > 0)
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
				if (Singleton<RedPointSystem>.Instance._0024Ppb(Singleton<RedPointSystem>.Instance._0024spb(RedPointSystem.E_UIList.E_MAIN_GDTribulation_EntryId, GDTribulationMainUtil.GetCurEntryId())) > 0)
				{
					return true;
				}
				break;
			}
			if (operationalActivityType != OperationalActivityType.OperationalActivityType_GreenSnake)
			{
				continue;
			}
			if (StrangeMazeUtil.HasExchangeNewGood(GreenSnakeUtils.GetSnakeActivityInfo()?._0024pIe() ?? 0))
			{
				return true;
			}
			ILBOperationalActivityBase activityInfo = OperateActivityUIUtil.GetActivityInfo(OperationalActivityType.OperationalActivityType_GreenSnake);
			if (activityInfo != null)
			{
				ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = activityInfo._0024QIe();
				int num = ((OperateActivityUIUtil.IsActivityOpen(activityInfo) && configDataOperationalActivityInfo.OperationalActivityParms.Count > 0) ? configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2 : 0);
				GameStaticVar.gamePlayer._0024dxD(num, out var _3);
				if (_3 == 3625)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool NeedShowUnchartedItemByActivity(int _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(_1);
		if (iLBOperationalActivityBase == null)
		{
			return false;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (currServerTime > iLBOperationalActivityBase._0024rIe())
		{
			return currServerTime < iLBOperationalActivityBase._0024SIe();
		}
		return false;
	}

	public static void ShowEntrustLevelInfo(EntrustInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.needShowDialog)
		{
			DialogUITask.StartDialogUITask(_1.dialogId, DialogCallType.Normal, delegate
			{
				EntrustReadyUITask.StartTask(_1);
			});
		}
		else
		{
			EntrustReadyUITask.StartTask(_1);
		}
	}

	public static bool IsActivityHasUnchartedButton(int _1)
	{
		return m_btnActivityIdList.Contains(_1);
	}

	public static bool IsNewPastActivity(int _1)
	{
		if (!OperateActivityUIUtil.IsPastActivity(_1))
		{
			return false;
		}
		if (OperateActivityUIUtil.GetActivityInfo(_1)._0024XIe())
		{
			return false;
		}
		if (!CheckPastActivityFuncOpen(_1))
		{
			return false;
		}
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_PreviousActivity, 999, out var _2);
		if (_2 == null)
		{
			_2 = new List<int>();
		}
		if (!_2.Contains(_1))
		{
			return true;
		}
		return false;
	}

	public static bool HasNewPastActivity()
	{
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_PreviousActivity, out var _))
		{
			return false;
		}
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_PreviousActivity, 999, out var _2);
		if (_2 == null)
		{
			_2 = new List<int>();
		}
		foreach (int pastActivity in OperateActivityUIUtil.GetPastActivityList())
		{
			if (CheckPastActivityFuncOpen(pastActivity) && !_2.Contains(pastActivity) && !OperateActivityUIUtil.GetActivityInfo(pastActivity)._0024XIe())
			{
				return true;
			}
		}
		return false;
	}

	public static void SetPastActivityReadRedPoint()
	{
		GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_PreviousActivity, 999);
		GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_PreviousActivity, 999, OperateActivityUIUtil.GetPastActivityList());
	}

	public static bool CheckPastActivityFuncOpen(int _1)
	{
		if (OperateActivityUIUtil.IsPastActivity(_1) && !UIUtility.CheckFunctionOpen(AdaptGameFunctionType(OperateActivityUIUtil.GetActivityInfo(_1)._0024qIe()), _1: false))
		{
			return false;
		}
		return true;
	}

	public static void SpiritLightSweep(int _1, ItemGetApproachData _1)
	{
		BattleResultDataCollection collection = new BattleResultDataCollection();
		collection.Init();
		collection.CollectFromGamePlayer();
		SweepSpiritLightNetTask netTask = new SweepSpiritLightNetTask(_1, 1);
		netTask.EventOnStop += delegate
		{
			if (netTask.Result != 0)
			{
				CommonUtility.ShowErroCodesStringInfoAndSpecial(netTask.Result);
			}
			else
			{
				collection.CollectFromTaskAfterReceive(netTask);
				SweepResultUITask.StartSweepTask(SweepResultUITask.ESweepType.SpiritLight, _1, collection, _1, null);
			}
		};
		netTask.Start();
	}
}
