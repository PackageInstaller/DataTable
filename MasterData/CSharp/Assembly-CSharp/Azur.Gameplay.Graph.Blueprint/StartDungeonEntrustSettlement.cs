using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Dungeon;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Cinemachine;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("进入委托副本结算", 0)]
[Category("世界/副本")]
[Description("委托副本进入结算，显示UI，播放动作")]
public class StartDungeonEntrustSettlement : WorldUpdatableFlowNode
{
	private ChallengeOperateHandle m_ChallengeHandle;

	private FlowOutput m_Out;

	private ValueInput<long> m_DungeonClearTime;

	private ValueInput<EDungeonChallengeStarAchievement> m_starAchievement;

	private PageEntrustDungeonSettlementParams m_UIParams;

	private CinemachineVirtualCamera m_vCam;

	private bool m_HasCameraBehavior;

	private bool m_CameraBehaviorApplied;

	private bool m_HasStateLocked;

	private bool m_IsTransferingPlayer;

	private float m_WaitTime;

	private IReadOnlyList<float> m_CamParams;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", StartSettlement);
		m_Out = AddFlowOutput("Out");
		m_DungeonClearTime = AddValueInput<long>("dungeonClearTime");
		m_starAchievement = AddValueInput<EDungeonChallengeStarAchievement>("starAchievement");
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_HasCameraBehavior || m_CameraBehaviorApplied)
		{
			StopUpdateRunning();
			return;
		}
		m_WaitTime -= deltaTime;
		if (m_WaitTime <= 0f)
		{
			ApplyCameraBehavior();
		}
	}

	private void StartSettlement(Flow f)
	{
		ShowSettlementUI();
		m_Out.Call(f);
	}

	private void ShowSettlementUI()
	{
		UIManager.ShowOrHide("pageMainCity", showOrHide: false);
		SettlementCompletedData settlementCompletedData = ClassManager.Get<SettlementCompletedData>();
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.OpenChest, EInputMapType.MainInputMap);
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		int num = 0;
		if (AzurWorld.proxyCenter.curProxy.proxyType == EWorldType.Dungeon)
		{
			TDDungeon data = TDBaseTable<TDDungeonTable, TDDungeon, int>.GetData(AzurWorld.DungeonMgr.GetServerDungeonInfo().dungeonId);
			if (data != null)
			{
				num = data.dungeonType;
			}
		}
		if (num == 10)
		{
			if (m_UIParams == null)
			{
				m_UIParams = ClassManager.Get<PageEntrustDungeonSettlementParams>();
			}
			m_UIParams.OnReset();
			m_UIParams.dungeonClearTime = m_DungeonClearTime.value;
			m_UIParams.starAchievement = m_starAchievement.value;
			m_UIParams.starAchievementHis = GetChallengeStarData();
			m_UIParams.OnPageClosed = ResetSettlementCloseUp;
			m_UIParams.OnRestartButtonClicked = RestartGameActReDungeon;
			m_UIParams.CheckCanChallengeNextEntrust = CheckCanChallengeNextGameActReDungeon;
			m_UIParams.OnNextEntrustButtonClicked = ChallengeNextGameActReDungeon;
			DungeonRewardStore store = StoreManager.GetStore<DungeonRewardStore>();
			if (store != null)
			{
				m_UIParams.Populate(store);
			}
			settlementCompletedData.OnClose = () =>
			{
				UIManager.Open<PageGameActRedungeonSettlement>(m_UIParams);
			};
		}
		else
		{
			if (m_UIParams == null)
			{
				m_UIParams = ClassManager.Get<PageEntrustDungeonSettlementParams>();
			}
			m_UIParams.OnReset();
			m_UIParams.dungeonClearTime = m_DungeonClearTime.value;
			m_UIParams.starAchievement = m_starAchievement.value;
			m_UIParams.starAchievementHis = GetChallengeStarData();
			m_UIParams.OnPageClosed = ResetSettlementCloseUp;
			m_UIParams.OnRestartButtonClicked = RestartEntrustDungeon;
			m_UIParams.CheckCanChallengeNextEntrust = CheckCanChallengeNextEntrust;
			m_UIParams.OnNextEntrustButtonClicked = ChallengeNextEntrustDungeon;
			DungeonRewardStore store2 = StoreManager.GetStore<DungeonRewardStore>();
			if (store2 != null)
			{
				m_UIParams.Populate(store2);
			}
			settlementCompletedData.OnClose = () =>
			{
				UIManager.Open("pageEntrustDungeonSettlement", m_UIParams);
			};
		}
		UIManager.Open("PageSettlementCompleted", settlementCompletedData);
	}

	private EDungeonChallengeStarAchievement GetChallengeStarData()
	{
		EDungeonChallengeStarAchievement eDungeonChallengeStarAchievement = EDungeonChallengeStarAchievement.None;
		ChallengeMutexKey sourceKey = ChallengeHelper.GetSourceKey(graph.graphTarget?.GetTarget<PlayableUnit>(), graph.GetInstanceID());
		m_ChallengeHandle = AzurWorld.ChallengeMgr.GetOperateHandle(sourceKey);
		ChallengeOperateHandle challengeHandle = m_ChallengeHandle;
		IReadOnlyList<ChallengeItem> allItem = challengeHandle.GetAllItem();
		int num = 0;
		if (allItem != null)
		{
			for (int i = 0; i < allItem.Count; i++)
			{
				if (allItem.get_Item(i).itemGroup == EItemGroup.Subordinate && allItem.get_Item(i).IsComplete())
				{
					eDungeonChallengeStarAchievement = (EDungeonChallengeStarAchievement)((int)eDungeonChallengeStarAchievement | (1 << i));
					num++;
				}
			}
		}
		return eDungeonChallengeStarAchievement;
	}

	private void PlaySettlementCloseUp()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || controllingHeroEntity.entity == null || !(controllingHeroEntity.entity is HeroEntity heroEntity))
		{
			return;
		}
		bool flag = heroEntity.currentStateType != EAnimationType.Idle || heroEntity.data.skillSyncInfo.skillState != ESkillStateType.None;
		Fsm state = heroEntity.state;
		if (state != null)
		{
			state.ForceChangeState(EFsmStateType.Idle);
			heroEntity.Play("Personal1");
			m_HasStateLocked = true;
			state.lockState = true;
			flag |= state.currentFsmStateType != EFsmStateType.Idle;
		}
		SkillStopTransmitArgs skillStopTransmitArgs = ClassManager.Get<SkillStopTransmitArgs>();
		heroEntity.Transmit(ETransmitType.SkillStop, skillStopTransmitArgs);
		skillStopTransmitArgs.Free();
		if (!(CameraManager.GetTactics(ECameraType.NewWorld) is NewBigWorldCameraTacticsManager))
		{
			return;
		}
		m_CamParams = TDGameTable.GetData("DUNGEON_ENTRUST_SETTLEMENT_CAM_SETTING").floatListVal();
		if (m_CamParams == null || m_CamParams.Count < 6)
		{
			MJLog.LogError("检查Game表中是否设置委托任务结算镜头参数！");
			m_CamParams = null;
			return;
		}
		m_HasCameraBehavior = true;
		CameraManager.SetControlCameraWithMouse(value: false);
		m_CameraBehaviorApplied = false;
		if (flag)
		{
			StartUpdateRunning();
			m_WaitTime = 0.15f;
		}
		else
		{
			ApplyCameraBehavior();
		}
	}

	private void ApplyCameraBehavior()
	{
		m_CameraBehaviorApplied = true;
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (CameraManager.GetTactics(ECameraType.NewWorld) is NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager && m_CamParams != null && m_CamParams.Count >= 6 && controllingHeroEntity.entity is HeroEntity heroEntity)
		{
			float time = m_CamParams.get_Item(0);
			float target = heroEntity.transform.rotation.eulerAngles.y - m_CamParams.get_Item(1);
			Vector3 target2 = new Vector3(m_CamParams.get_Item(2), m_CamParams.get_Item(3), m_CamParams.get_Item(4));
			float target3 = m_CamParams.get_Item(5);
			newBigWorldCameraTacticsManager.ResetBehavior(CameraBehaviorComponent.BehaviorEnum.EDis, MyCurve.liner, time, unscaleTime: false);
			newBigWorldCameraTacticsManager.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateX, isAbsolute: true, target, MyCurve.liner, time, unscaleTime: false);
			newBigWorldCameraTacticsManager.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateY, isAbsolute: true, 0f, MyCurve.liner, time, unscaleTime: false);
			newBigWorldCameraTacticsManager.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EOffset, isAbsolute: false, target2, MyCurve.liner, time, unscaleTime: false);
			newBigWorldCameraTacticsManager.PlayBehavior(CameraBehaviorComponent.BehaviorEnum.EFOV, isAbsolute: true, target3, MyCurve.liner, time, unscaleTime: false);
		}
	}

	private void ResetSettlementCloseUp()
	{
		if (m_HasStateLocked)
		{
			EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
			if (controllingHeroEntity != null && controllingHeroEntity.entity != null && controllingHeroEntity.entity is HeroEntity { state: var state } heroEntity)
			{
				if (state != null)
				{
					state.lockState = false;
				}
				heroEntity.Play("Idle");
			}
			m_HasStateLocked = false;
		}
		if (!m_HasCameraBehavior)
		{
			return;
		}
		m_HasCameraBehavior = false;
		CameraManager.SetControlCameraWithMouse(value: true);
		if (isRunning)
		{
			StopUpdateRunning();
		}
		if (m_CameraBehaviorApplied)
		{
			m_CameraBehaviorApplied = false;
			if (CameraManager.GetTactics(ECameraType.NewWorld) is NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager)
			{
				newBigWorldCameraTacticsManager.ResetBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateX, MyCurve.liner, 0f, unscaleTime: false);
				newBigWorldCameraTacticsManager.ResetBehavior(CameraBehaviorComponent.BehaviorEnum.ERotateY, MyCurve.liner, 0f, unscaleTime: false);
				newBigWorldCameraTacticsManager.ResetBehavior(CameraBehaviorComponent.BehaviorEnum.EOffset, MyCurve.liner, 0f, unscaleTime: false);
				newBigWorldCameraTacticsManager.ResetBehavior(CameraBehaviorComponent.BehaviorEnum.EFOV, MyCurve.liner, 0f, unscaleTime: false);
			}
		}
	}

	private void SetForbidsWhileRestart(bool isForbid)
	{
		InputManager.ForbidInput(isForbid, InputManager.EForbidInputReason.ReEnterDungeon);
		if (isForbid)
		{
			WorldHelper.AddForbidBattleSourceType(EForbidBattleSourceType.ReEnterDungeon);
		}
		else
		{
			WorldHelper.RemoveForbidBattleSourceType(EForbidBattleSourceType.ReEnterDungeon);
		}
	}

	private void RestartEntrustDungeon(int entrustId)
	{
		if (!AzurWorld.DungeonMgr.GetIsReqReEnterDungeon && !m_IsTransferingPlayer && !AzurWorld.DungeonMgr.GetIsReqExitDungeon)
		{
			AzurWorld.DungeonMgr.ReqReEnterEntrust(entrustId);
		}
	}

	private void OnReStartTransferFlowStart(EWorldEvent id, VarList args)
	{
		if (id == EWorldEvent.OnTransmitStart && AzurWorld.DungeonMgr.GetIsReqReEnterDungeon)
		{
			m_IsTransferingPlayer = true;
			SetForbidsWhileRestart(isForbid: true);
		}
	}

	private void OnReStartTransferFlowFinished(EGameFlowEvent id, VarList args)
	{
		if (id == EGameFlowEvent.TransferSceneComplete && m_IsTransferingPlayer)
		{
			AzurWorld.playerMgr.myPlayerData.SetUnbelievableTime();
			if (CameraManager.GetTactics(ECameraType.NewWorld) is NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager)
			{
				newBigWorldCameraTacticsManager.ResetCameraDirectionToCharacterOrientation();
			}
			SetForbidsWhileRestart(isForbid: false);
			m_IsTransferingPlayer = false;
		}
	}

	private bool CheckCanChallengeNextEntrust(int entrustId)
	{
		if (entrustId <= 0)
		{
			return false;
		}
		if (!TDDungeonEntrustTable.TryGetNextEntrustId(entrustId, out var nextEntrustId))
		{
			return false;
		}
		TDDungeonEntrust data = TDBaseTable<TDDungeonEntrustTable, TDDungeonEntrust, int>.GetData(nextEntrustId);
		if (data == null)
		{
			return false;
		}
		int count = data.taskUnlock.Count;
		for (int i = 0; i < count; i++)
		{
			if (!AzurWorld.ConditionMgr.CheckCond(data.taskUnlock.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	private void ChallengeNextEntrustDungeon(int entrustId)
	{
		if (!AzurWorld.DungeonMgr.GetIsReqReEnterDungeon && !m_IsTransferingPlayer && TDDungeonEntrustTable.TryGetNextEntrustId(entrustId, out var nextEntrustId))
		{
			AzurWorld.DungeonMgr.ReqEnterEntrust(nextEntrustId);
		}
	}

	protected override void OnStart()
	{
		m_ChallengeHandle = default;
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnTransmitStart, OnReStartTransferFlowStart);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneComplete, OnReStartTransferFlowFinished);
	}

	protected override void OnStop()
	{
		ResetSettlementCloseUp();
		OnReStartTransferFlowFinished(EGameFlowEvent.TransferSceneComplete, null);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnTransmitStart, OnReStartTransferFlowStart);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneComplete, OnReStartTransferFlowFinished);
	}

	private bool CheckCanChallengeNextGameActReDungeon(int levelId)
	{
		if (levelId <= 0)
		{
			return false;
		}
		GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
		if (!store.IsCurChallengeLevelPass())
		{
			int chapterNextLevelId = store.GetChapterNextLevelId(levelId);
			if (chapterNextLevelId > 0 && store.IsUnLockLevel(chapterNextLevelId))
			{
				return true;
			}
		}
		return false;
	}

	private void ChallengeNextGameActReDungeon(int levelId)
	{
		if (!AzurWorld.DungeonMgr.GetIsReqReEnterDungeon && !m_IsTransferingPlayer)
		{
			GameActReDungeonStore store = StoreManager.GetStore<GameActReDungeonStore>();
			int chapterNextLevelId = store.GetChapterNextLevelId(levelId);
			if (chapterNextLevelId <= 0 || store.IsUnLockLevel(chapterNextLevelId))
			{
				AzurWorld.DungeonMgr.ReqEnterLevelDungeon(chapterNextLevelId);
			}
		}
	}

	private void RestartGameActReDungeon(int levelId)
	{
		if (!AzurWorld.DungeonMgr.GetIsReqReEnterDungeon && !m_IsTransferingPlayer && !AzurWorld.DungeonMgr.GetIsReqExitDungeon)
		{
			AzurWorld.DungeonMgr.ReqRepeatEventReEnterLevel(levelId);
		}
	}
}
