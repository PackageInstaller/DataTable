using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.Battle;

public class PrepareLoader : BattleStateLoader
{
	private bool m_hasShowFormationStageUI;

	private bool m_hasShowCardFirstHandUI;

	protected override void OnStartLoad(object[] p1)
	{
		MonoSingleton<TimelineManager>.Instance.StopTimeline();
		BattleSceneActorManager.Instance.ClearDeadList();
		BattleSceneActorManager.Instance.RemoveAllSceneActor();
		BattleActorInfoManager.Instance.RemoveAllBattleActorInfo();
		Singleton<BattleSceneGridManager>.Instance.AbsolutelyShowOrHideGridEffect(p1: true);
		BattlePerformUITask.Instance.ShowOrHideSceneBloodWithBattleEvent(p1: true);
		BattleCamp p2 = BattleCamp.Invalid;
		if (BattleStaticVar.isOnlineBattle && BattleHelper._0024uvb())
		{
			p2 = ((BattleStaticVar.hostTeamCamp == BattleCamp.Attack) ? BattleCamp.Defend : BattleCamp.Attack);
		}
		BattleActorInfoManager.Instance.InitBattleActorInfos(m_battleState.battleInstance, p2);
		BattleSceneActorManager.Instance.Initialize(m_battleState.battleInstance, p2);
		FormationChallengeNewHardActor();
		if (!BattleLocalManager.Instance.needSkipPerform)
		{
			Singleton<BattleSceneManager>.Instance.UpdateBattleSceneCamera(m_battleState.battleInstance, p2: true);
		}
		Singleton<BattleSceneManager>.Instance.ShowOrHideAllTreasureBox(p1: true);
		if (BattleSceneTask.Instance != null)
		{
			BattleSceneTask.Instance.ResetAllSceneObjs();
			if (BattleSceneTask.Instance.SceneOverlay != null)
			{
				BattleSceneTask.Instance.SceneOverlay.ResetLightDir();
			}
		}
		UpdateFogOfWar();
		LoadEnd();
	}

	private bool CheckIsFormationGrid(List<ConfActorPose> p1, Grid2D p2)
	{
		foreach (ConfActorPose item in p1)
		{
			if (item.X == p2.m_x && item.Y == p2.m_y)
			{
				return true;
			}
		}
		return false;
	}

	private void FormationChallengeNewHardActor()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_AbysslChallengeNewHard || BattleHelper._0024hVb() || !LocalUserConfig.Instance.Data.ChallengeNewHardFormationRecord.TryGetValue(BattleStaticVar.battleSceneId, out var value))
		{
			return;
		}
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		ControllerId p = BattleStaticVar.hostTeam._0024CiA();
		BattleTeamBase battleTeamBase = mainBattle._0024LVC(p);
		List<BattleActorBase> list = battleTeamBase._0024yHA();
		List<ConfActorPose> p2 = mainBattle._0024iYC(p);
		foreach (BattleActorBase item in list)
		{
			if (item._0024IGC() || item._0024VgC() != BattleActorType.Player)
			{
				continue;
			}
			BattleActorChar actorChar = item as BattleActorChar;
			if (actorChar != null)
			{
				ChallengeNewHardFormationRecord challengeNewHardFormationRecord = value.Find((ChallengeNewHardFormationRecord challengeNewHardFormationRecord2) => challengeNewHardFormationRecord2.characterId == actorChar._0024IJC());
				if (challengeNewHardFormationRecord.characterId != 0 && CheckIsFormationGrid(p2, challengeNewHardFormationRecord.pos) && !mainBattle._0024MYC(battleTeamBase, actorChar._0024wgC(), challengeNewHardFormationRecord.pos, out var p3))
				{
					Debug.LogError($"无法自动调整位置 ${BattleStaticVar.battleSceneId} ${challengeNewHardFormationRecord.characterId} ${challengeNewHardFormationRecord.pos} 调整报错 errorCode=${p3}");
					break;
				}
			}
		}
	}

	protected override void OnStartUnload(object[] p1)
	{
		if (!Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			BattleFormationUITask.StopUITask();
			BattleFirstHandUITask.StopUITask();
		}
		TryUpdateOpponentTeamSceneActor();
		TryUpdateOwnerTeamSceneActor();
		if (Singleton<SceneActorLoadTask>.HasInstance && Singleton<SceneActorLoadTask>.Instance.IsLoadingCharacter)
		{
			Debug.Log("[PrepareLoader] RegisterListener Formation_SceneActorLoadEnd");
			Singleton<EventManager>.Instance._0024wob(EventID.Formation_SceneActorLoadEnd, OnSceneActorLoadEnd);
		}
		else
		{
			OnUnloadEnd();
		}
	}

	private void TryUpdateOpponentTeamSceneActor()
	{
		if (BattleStaticVar.isOnlineBattle && BattleHelper._0024uvb() && BattleStaticVar.hostTeam != null)
		{
			if (BattleStaticVar.hostTeamCamp == BattleCamp.Attack)
			{
				BattleActorInfoManager.Instance.InitBattleActorInfosWithBattleCamp(m_battleState.battleInstance, BattleCamp.Defend);
				BattleSceneActorManager.Instance.InitializeBattleSceneActorWithBattleCamp(m_battleState.battleInstance, BattleCamp.Defend);
			}
			else if (BattleStaticVar.hostTeamCamp == BattleCamp.Defend)
			{
				BattleActorInfoManager.Instance.InitBattleActorInfosWithBattleCamp(m_battleState.battleInstance, BattleCamp.Attack);
				BattleSceneActorManager.Instance.InitializeBattleSceneActorWithBattleCamp(m_battleState.battleInstance, BattleCamp.Attack);
			}
		}
	}

	private void TryUpdateOwnerTeamSceneActor()
	{
		if (BattleStaticVar.hostTeam == null)
		{
			return;
		}
		foreach (BattleActorInfo item in BattleActorInfoManager.Instance.GetAllActorByTeam(BattleStaticVar.hostTeam))
		{
			if (BattleSceneActorManager.Instance.GetSceneActor(item.ActorId) == null)
			{
				BattleSceneActorManager.Instance.AddSceneActor(item);
			}
		}
	}

	private void OnUnloadEnd()
	{
		Debug.Log("[PrepareLoader] UnloadEnd");
		if (DeviceInfoRatingHelper._0024sob() || !Singleton<BattleWithdrawManager>.Instance.IsInWithDrawChangeTurn)
		{
			BattleSceneActorManager.Instance.ClearUnusedActorPool();
		}
		UnloadEnd();
	}

	protected override void OnUninit()
	{
		Singleton<EventManager>.Instance._0024Yob(EventID.Formation_SceneActorLoadEnd, OnSceneActorLoadEnd);
	}

	private void OnSceneActorLoadEnd()
	{
		Debug.Log("[PrepareLoader] RemoveListener Formation_SceneActorLoadEnd");
		Singleton<EventManager>.Instance._0024Yob(EventID.Formation_SceneActorLoadEnd, OnSceneActorLoadEnd);
		OnUnloadEnd();
	}

	private void UpdateFogOfWar()
	{
		if (Singleton<BattleWithdrawManager>.Instance.isWithdrawing || !BattleStaticVar.HasPveWarFog)
		{
			return;
		}
		List<Grid2D> list = new List<Grid2D>();
		ControllerId hostTeamControllerId = BattleStaticVar.hostTeamControllerId;
		List<ConfActorPose> list2 = m_battleState.battleInstance._0024iYC(hostTeamControllerId);
		List<Grid2D> p = new List<Grid2D>();
		BattleFogVisualFieldRuleType battleFogVisualFieldRuleType = ((BattleStaticVar.battleSceneConfig.PveWarFogConfig.Count <= 0) ? BattleFogVisualFieldRuleType.FixByCareerType : ((BattleFogVisualFieldRuleType)BattleStaticVar.battleSceneConfig.PveWarFogConfig.get_Item(0)));
		foreach (ConfActorPose item in list2)
		{
			p.Clear();
			BFS(item.X, item.Y, (battleFogVisualFieldRuleType == BattleFogVisualFieldRuleType.ModifyByBuf) ? 1 : 3, ref p);
			list.AddRange(p);
		}
		Singleton<BattleSceneManager>.Instance.UpdateFogOfWarWithGrid2D(list, p2: true);
		BattleActorInfoManager.Instance.UpdateBattleActorVisibleState(list);
		ShowFogVisibleSceneActor(list);
	}

	private void ShowFogVisibleSceneActor(List<Grid2D> p1)
	{
		foreach (Grid2D item in SceneFogOfWarHandler.RemoveRepeatGrid(p1))
		{
			SceneActorBase sceneActor = BattleSceneActorManager.Instance.GetSceneActor(item, ActorType.Actor);
			if (sceneActor != null)
			{
				sceneActor.SceneActorMaterialHandle.InFogState = SceneActorMaterialHandle.FogState.ImmediatelyOutFog;
			}
			SceneActorBase sceneActor2 = BattleSceneActorManager.Instance.GetSceneActor(item, ActorType.Facilitie);
			if (sceneActor2 != null)
			{
				sceneActor2.SceneActorMaterialHandle.InFogState = SceneActorMaterialHandle.FogState.ImmediatelyOutFog;
			}
		}
	}

	private void BFS(int p1, int p2, int p3, ref List<Grid2D> p4)
	{
		Queue<Grid2D> queue = new Queue<Grid2D>();
		queue.Enqueue(new Grid2D(p1, p2));
		List<Grid2D> list = new List<Grid2D>();
		while (p3 >= 0)
		{
			list.Clear();
			while (!queue.IsNullOrEmpty())
			{
				Grid2D item = queue.Dequeue();
				p4.Add(item);
				if (p3 - 1 < 0)
				{
					continue;
				}
				Grid2D[] array = new Grid2D[4]
				{
					new Grid2D(item.m_x + 1, item.m_y),
					new Grid2D(item.m_x, item.m_y + 1),
					new Grid2D(item.m_x - 1, item.m_y),
					new Grid2D(item.m_x, item.m_y - 1)
				};
				foreach (Grid2D item2 in array)
				{
					if (!p4.Contains(item2) && !list.Contains(item2))
					{
						list.Add(item2);
					}
				}
			}
			foreach (Grid2D item3 in list)
			{
				if (!p4.Contains(item3))
				{
					queue.Enqueue(item3);
				}
			}
			p3--;
		}
	}

	public void ShowFormationStageUI()
	{
		if (!BattleCardGameHelper.IsCardGame() && !Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			BattleFormationUITask.StartUITask(null);
		}
	}

	public override void OnTick(float p1)
	{
		base.OnTick(p1);
		if (loadState == ELoadState.LoadEnd && !m_hasShowFormationStageUI)
		{
			m_hasShowFormationStageUI = true;
			ShowFormationStageUI();
			Singleton<EventManager>.Instance._0024bOb(EventID.Reset_BattleBgm);
			if (m_battleState.battleSceneConfig != null && !Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
			{
				AudioPlayUtility.PlayBackGroundMusic(m_battleState.battleSceneConfig.FormationBGM);
			}
		}
		if (loadState == ELoadState.LoadEnd && BattleCardGameHelper.IsCardGame() && !m_hasShowCardFirstHandUI && !Singleton<BattleWithdrawManager>.Instance.isWithdrawing && Singleton<BattleManager>.HasInstance && !Singleton<BattleManager>.Instance.isReportReplay && !BattleStaticVar.isSkippingBattlePerformance)
		{
			m_hasShowCardFirstHandUI = true;
			Singleton<SouShenBattleClientManager>.Instance.SetActiveHandCardController(BattleStaticVar.hostTeamControllerId);
			BattleFirstHandUITask.StartTask(null);
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		m_hasShowFormationStageUI = false;
		m_hasShowCardFirstHandUI = false;
	}
}
