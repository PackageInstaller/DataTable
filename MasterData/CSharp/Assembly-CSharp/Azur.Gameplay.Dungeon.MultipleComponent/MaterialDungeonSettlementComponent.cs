using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.Dungeon.MultipleComponent;

public class MaterialDungeonSettlementComponent : IDungeonComponent, IClass
{
	private PageEntrustDungeonSettlementParams m_UIParams;

	private bool m_HasCameraBehavior;

	private bool m_CameraBehaviorApplied;

	private bool m_HasStateLocked;

	private bool m_IsTransferingPlayer;

	private float m_WaitTime;

	private IReadOnlyList<float> m_CamParams;

	private DungeonRewardStore m_RewardStore;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Stop();
	}

	public EDungeonComponentType GetComponentType()
	{
		return EDungeonComponentType.MaterialDungeonSettlement;
	}

	public void Init(IDungeonComponentData data)
	{
		m_RewardStore = StoreManager.GetStore<DungeonRewardStore>();
		m_RewardStore.Clear();
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnDungeonEntrustChestAcquire, OnDungeonEntrustChestAcquire);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnDungeonEntrustExtraChestAcquire, OnDungeonEntrustExtraChestAcquire);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnDungeonEntrustChestSettle, OnDungeonEntrustChestSettle);
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnTransmitStart, OnReStartTransferFlowStart);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.TransferSceneComplete, OnReStartTransferFlowFinished);
	}

	public void Execute(IDungeonComponentData data)
	{
	}

	public void Refresh(IDungeonComponentData data)
	{
	}

	public void Update(float deltaTime)
	{
		if (m_HasCameraBehavior && !m_CameraBehaviorApplied)
		{
			m_WaitTime -= deltaTime;
			if (m_WaitTime <= 0f)
			{
				ApplyCameraBehavior();
			}
		}
	}

	public void Stop()
	{
		m_RewardStore.Clear();
		ResetSettlementCloseUp();
		OnReStartTransferFlowFinished(EGameFlowEvent.TransferSceneComplete, null);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnDungeonEntrustChestAcquire, OnDungeonEntrustChestAcquire);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnDungeonEntrustExtraChestAcquire, OnDungeonEntrustExtraChestAcquire);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnDungeonEntrustChestSettle, OnDungeonEntrustChestSettle);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnTransmitStart, OnReStartTransferFlowStart);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.TransferSceneComplete, OnReStartTransferFlowFinished);
	}

	private void OnDungeonEntrustChestAcquire(EWorldEvent id, VarList args)
	{
		HandleReceiveReward(args, isExtra: false);
	}

	private void OnDungeonEntrustExtraChestAcquire(EWorldEvent id, VarList args)
	{
		HandleReceiveReward(args, isExtra: true);
	}

	private void HandleReceiveReward(VarList args, bool isExtra)
	{
		int num = 0;
		for (object obj = args.GetObject(num); obj != null; obj = args.GetObject(num))
		{
			if (obj is Rewards rewards)
			{
				m_RewardStore.HandleReceiveReward(rewards, isExtra);
			}
			else if (obj is LuaTable luaRewards)
			{
				m_RewardStore.HandleReceiveLuaReward(luaRewards, isExtra);
			}
			else if (obj is List<Protocal.Cs.CommonItem> commonItems)
			{
				m_RewardStore.HandleReceiveRewards(commonItems, isExtra);
			}
			num++;
		}
	}

	private void OnDungeonEntrustChestSettle(EWorldEvent id, VarList args)
	{
		UIManager.ShowOrHide("pageMainCity", showOrHide: false);
		if (m_UIParams == null)
		{
			m_UIParams = ClassManager.Get<PageEntrustDungeonSettlementParams>();
		}
		m_UIParams.OnReset();
		m_UIParams.dungeonClearTime = AzurWorld.MultipleDungeonMgr.GetDungeonPlayingManager().GetDungeonPassTime() / 1000;
		int dungeonStar = AzurWorld.MultipleDungeonMgr.GetDungeonPlayingManager().GetDungeonStar();
		m_UIParams.starAchievement = (EDungeonChallengeStarAchievement)dungeonStar;
		m_UIParams.starAchievementHis = GetChallengeStarData(dungeonStar);
		m_UIParams.OnPageClosed = ResetSettlementCloseUp;
		m_UIParams.OnRestartButtonClicked = OnSettlementRestart;
		if (m_RewardStore != null)
		{
			m_UIParams.Populate(m_RewardStore);
		}
		SettlementCompletedData settlementCompletedData = ClassManager.Get<SettlementCompletedData>();
		InputManager.ForbidInput(fobid: false, InputManager.EForbidInputReason.OpenChest, EInputMapType.MainInputMap);
		InputManager.SetInputmap(EInputMapType.MainInputMap, enableUI: true);
		settlementCompletedData.OnClose = () =>
		{
			UIManager.Open("pageEntrustDungeonSettlement", m_UIParams);
		};
		UIManager.Open("PageSettlementCompleted", settlementCompletedData);
	}

	private EDungeonChallengeStarAchievement GetChallengeStarData(int star)
	{
		int dungeonID = AzurWorld.MultipleDungeonMgr.GetDungeonID();
		int multiCampaignStarInfo = AzurWorld.DungeonEntrustManager.GetMultiCampaignStarInfo(dungeonID);
		return (EDungeonChallengeStarAchievement)(star | multiCampaignStarInfo);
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

	private void OnSettlementRestart(int entrustId)
	{
		if (!AzurWorld.DungeonMgr.GetIsReqReEnterDungeon && !m_IsTransferingPlayer && !AzurWorld.DungeonMgr.GetIsReqExitDungeon)
		{
			AzurWorld.DungeonMgr.ReqMultiCampaignRestart();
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
}
