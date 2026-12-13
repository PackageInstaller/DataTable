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

	protected override void OnStartLoad(object[] _1)
	{
		MonoSingleton<TimelineManager>.Instance.StopTimeline();
		BattleSceneActorManager.Instance.ClearDeadList();
		BattleSceneActorManager.Instance.RemoveAllSceneActor();
		BattleActorInfoManager.Instance.RemoveAllBattleActorInfo();
		Singleton<BattleSceneGridManager>.Instance.AbsolutelyShowOrHideGridEffect(_1: true);
		BattlePerformUITask.Instance.ShowOrHideSceneBloodWithBattleEvent(true);
		BattleCamp battleCamp = BattleCamp.Invalid;
		if (BattleStaticVar.isOnlineBattle && BattleHelper._0024iUb())
		{
			battleCamp = ((BattleStaticVar.hostTeamCamp == BattleCamp.Attack) ? BattleCamp.Defend : BattleCamp.Attack);
		}
		BattleActorInfoManager.Instance.InitBattleActorInfos(m_battleState.battleInstance, battleCamp);
		BattleSceneActorManager.Instance.Initialize(m_battleState.battleInstance, battleCamp);
		FormationChallengeNewHardActor();
		if (!BattleLocalManager.Instance.needSkipPerform)
		{
			Singleton<BattleSceneManager>.Instance.UpdateBattleSceneCamera(m_battleState.battleInstance, _1: true);
		}
		Singleton<BattleSceneManager>.Instance.ShowOrHideAllTreasureBox(_1: true);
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

	private bool CheckIsFormationGrid(List<ConfActorPose> _1, Grid2D _1)
	{
		foreach (ConfActorPose item in _1)
		{
			if (item.X == _1.m_x && item.Y == _1.m_y)
			{
				return true;
			}
		}
		return false;
	}

	private void FormationChallengeNewHardActor()
	{
		if (BattleStaticVar.battleType != BattleType.BattleType_AbysslChallengeNewHard || BattleHelper._0024vUb() || !LocalUserConfig.Instance.Data.ChallengeNewHardFormationRecord.TryGetValue(BattleStaticVar.battleSceneId, out var value))
		{
			return;
		}
		BattleBase mainBattle = BattleStaticVar.mainBattle;
		ControllerId controllerId = BattleStaticVar.hostTeam._0024rHA();
		BattleTeamBase battleTeamBase = mainBattle._0024IqC(controllerId);
		List<BattleActorBase> list = battleTeamBase._0024MHA();
		List<ConfActorPose> list2 = mainBattle._0024ftC(controllerId);
		foreach (BattleActorBase item in list)
		{
			if (item._0024rbC() || item._0024ebC() != BattleActorType.Player)
			{
				continue;
			}
			BattleActorChar actorChar = item as BattleActorChar;
			if (actorChar != null)
			{
				ChallengeNewHardFormationRecord challengeNewHardFormationRecord = value.Find((ChallengeNewHardFormationRecord challengeNewHardFormationRecord2) => challengeNewHardFormationRecord2.characterId == actorChar._0024QeC());
				if (challengeNewHardFormationRecord.characterId != 0 && CheckIsFormationGrid(list2, challengeNewHardFormationRecord.pos) && !mainBattle._0024JtC(battleTeamBase, actorChar._0024EbC(), challengeNewHardFormationRecord.pos, out var ))
				{
					Debug.LogError($"无法自动调整位置 ${BattleStaticVar.battleSceneId} ${challengeNewHardFormationRecord.characterId} ${challengeNewHardFormationRecord.pos} 调整报错 errorCode=${}");
					break;
				}
			}
		}
	}

	protected override void OnStartUnload(object[] _1)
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
			Singleton<EventManager>.Instance._0024MNb(EventID.Formation_SceneActorLoadEnd, OnSceneActorLoadEnd);
		}
		else
		{
			OnUnloadEnd();
		}
	}

	private void TryUpdateOpponentTeamSceneActor()
	{
		if (BattleStaticVar.isOnlineBattle && BattleHelper._0024iUb() && BattleStaticVar.hostTeam != null)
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
		if (DeviceInfoRatingHelper._0024INb() || !Singleton<BattleWithdrawManager>.Instance.IsInWithDrawChangeTurn)
		{
			BattleSceneActorManager.Instance.ClearUnusedActorPool();
		}
		UnloadEnd();
	}

	protected override void OnUninit()
	{
		Singleton<EventManager>.Instance._0024pNb(EventID.Formation_SceneActorLoadEnd, OnSceneActorLoadEnd);
	}

	private void OnSceneActorLoadEnd()
	{
		Debug.Log("[PrepareLoader] RemoveListener Formation_SceneActorLoadEnd");
		Singleton<EventManager>.Instance._0024pNb(EventID.Formation_SceneActorLoadEnd, OnSceneActorLoadEnd);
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
		List<ConfActorPose> list2 = m_battleState.battleInstance._0024ftC(hostTeamControllerId);
		List<Grid2D>  = new List<Grid2D>();
		BattleFogVisualFieldRuleType battleFogVisualFieldRuleType = ((BattleStaticVar.battleSceneConfig.PveWarFogConfig.Count <= 0) ? BattleFogVisualFieldRuleType.FixByCareerType : ((BattleFogVisualFieldRuleType)BattleStaticVar.battleSceneConfig.PveWarFogConfig.get_Item(0)));
		foreach (ConfActorPose item in list2)
		{
			.Clear();
			BFS(item.X, item.Y, (battleFogVisualFieldRuleType == BattleFogVisualFieldRuleType.ModifyByBuf) ? 1 : 3, ref );
			list.AddRange();
		}
		Singleton<BattleSceneManager>.Instance.UpdateFogOfWarWithGrid2D(list, _1: true);
		BattleActorInfoManager.Instance.UpdateBattleActorVisibleState(list);
		ShowFogVisibleSceneActor(list);
	}

	private void ShowFogVisibleSceneActor(List<Grid2D> _1)
	{
		foreach (Grid2D item in SceneFogOfWarHandler.RemoveRepeatGrid(_1))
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

	private void BFS(int _1, int _1, int _1, ref List<Grid2D> _1)
	{
		Queue<Grid2D> queue = new Queue<Grid2D>();
		queue.Enqueue(new Grid2D(_1, _1));
		List<Grid2D> list = new List<Grid2D>();
		while (_1 >= 0)
		{
			list.Clear();
			while (!queue.IsNullOrEmpty())
			{
				Grid2D item = queue.Dequeue();
				_1.Add(item);
				if (_1 - 1 < 0)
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
					if (!_1.Contains(item2) && !list.Contains(item2))
					{
						list.Add(item2);
					}
				}
			}
			foreach (Grid2D item3 in list)
			{
				if (!_1.Contains(item3))
				{
					queue.Enqueue(item3);
				}
			}
			_1--;
		}
	}

	public void ShowFormationStageUI()
	{
		if (!BattleCardGameHelper.IsCardGame() && !Singleton<BattleWithdrawManager>.Instance.isWithdrawing)
		{
			BattleFormationUITask.StartUITask(null);
		}
	}

	public override void OnTick(float _1)
	{
		base.OnTick(_1);
		if (loadState == ELoadState.LoadEnd && !m_hasShowFormationStageUI)
		{
			m_hasShowFormationStageUI = true;
			ShowFormationStageUI();
			Singleton<EventManager>.Instance._0024RNb(EventID.Reset_BattleBgm);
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
