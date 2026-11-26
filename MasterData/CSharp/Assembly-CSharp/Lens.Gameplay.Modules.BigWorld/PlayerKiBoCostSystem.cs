using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Cysharp.Threading.Tasks;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayerKiBoCostSystem : BaseManualUpdateSystem
{
	private struct CostInfo
	{
		public long battleTime;
	}

	private enum ECostState
	{
		None,
		Init,
		RecoverCost,
		MaxCost
	}

	private PlayerData m_playerData;

	private EntityHandle m_playerEntity;

	private CostInfo m_costInfo;

	private ECostState m_costState;

	private bool isCameraSet;

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public override string className { get; set; } = "PlayerKiBoCostSystem";

	public override bool isUpdateFrameAble { get; }

	public new bool staticBeforeUpdateCondition => false;

	public new bool staticLateUpdateCondition => false;

	public override void OnReset()
	{
		m_costInfo.battleTime = 0L;
		m_playerData.aliveProperty.costChangeEvent?.Remove(OnCostChangeEvent);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.BattleStateChange, OnBattleChange);
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.KiBoBattleInitPlayerTower, OnBattleKiBoInit);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldComplete, OnFlowComplete);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.TransferSceneComplete, OnFlowComplete);
		SwitchCostState(ECostState.None);
		base.OnReset();
	}

	public override async UniTask Initialize(EntityHandle entity)
	{
		m_playerEntity = entity;
		m_playerData = m_playerEntity.GetEntity<PlayerEntity>().data;
		m_playerData.aliveProperty.costChangeEvent?.Add(OnCostChangeEvent);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.BattleStateChange, OnBattleChange);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.KiBoBattleInitPlayerTower, OnBattleKiBoInit);
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldComplete, OnFlowComplete);
		GameFlow.flowEvent.Listen(EGameFlowEvent.TransferSceneComplete, OnFlowComplete);
	}

	private void OnBattleKiBoInit(EBattleEvents id, VarList args)
	{
		if (id == EBattleEvents.KiBoBattleInitPlayerTower)
		{
			SwitchCostState(ECostState.Init);
		}
	}

	private void OnCostChangeEvent(AliveProperty.CostChange obj)
	{
		float cost = m_playerData.aliveProperty.cost;
		float maxCost = m_playerData.aliveProperty.maxCost;
		SwitchCostState((cost < maxCost) ? ECostState.RecoverCost : ECostState.MaxCost);
		if (m_playerData.campType == KiboDuelDefine.SelfCamp)
		{
			KiBoVersusCostNoticeArgs kiBoVersusCostNoticeArgs = ClassManager.Get<KiBoVersusCostNoticeArgs>();
			kiBoVersusCostNoticeArgs.entityId = m_playerData.entityId;
			kiBoVersusCostNoticeArgs.curCost = obj.curCost;
			kiBoVersusCostNoticeArgs.changeCost = obj.changeCost;
			kiBoVersusCostNoticeArgs.maxCost = obj.maxCost;
			m_playerEntity.entity.DispatchUIEvent(EUIEventType.KiBoVersusCostChange, kiBoVersusCostNoticeArgs);
		}
		KiBoService.AddCostChangeData(m_playerData.campType, obj.curCost);
	}

	private void OnFlowComplete(EGameFlowEvent id, VarList args)
	{
		if (BattleManager.IsInKiBoBattle())
		{
			isCameraSet = true;
			NewBigWorldCameraTacticsManager obj = CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager;
			obj.fixFollow.distanceMax = BattleConfigManager.Data.kiboBattleCameraDistance;
			obj.SetCameraFov(BattleConfigManager.Data.kiboBattleCameraFov);
			obj.SetCameraDis(BattleConfigManager.Data.kiboBattleCameraDistance);
			obj.SetCameraPOVVertical(BattleConfigManager.Data.kiboBattleCameraVertical);
		}
		else
		{
			isCameraSet = false;
		}
	}

	private void OnBattleChange(EBattleEvents id, VarList args)
	{
		EBattleFieldState eBattleFieldState = (EBattleFieldState)args.GetInt(1);
		EBattleFieldType eBattleFieldType = (EBattleFieldType)args.GetInt(3);
		if (id != EBattleEvents.BattleStateChange || eBattleFieldType != EBattleFieldType.PetFightBatle)
		{
			return;
		}
		switch (eBattleFieldState)
		{
		case EBattleFieldState.EnterState:
			if (!isCameraSet)
			{
				NewBigWorldCameraTacticsManager obj2 = CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager;
				obj2.fixFollow.distanceMax = BattleConfigManager.Data.kiboBattleCameraDistance;
				obj2.SetCameraFov(BattleConfigManager.Data.kiboBattleCameraFov);
				obj2.SetCameraDis(BattleConfigManager.Data.kiboBattleCameraDistance);
				obj2.SetCameraPOVVertical(BattleConfigManager.Data.kiboBattleCameraVertical);
			}
			break;
		case EBattleFieldState.StartState:
			if (m_playerData.campType == ECampType.Red && !Macro.IsKiboRingSimulator)
			{
				KiboDuelSceneData mapData = KiboDuelAPI.GetMapData();
				if (mapData != null)
				{
					m_playerData.aliveProperty.InitKiBoCardList(mapData);
				}
			}
			SwitchCostState(ECostState.RecoverCost);
			break;
		case EBattleFieldState.ExitState:
		case EBattleFieldState.InterruptExitState:
		{
			SwitchCostState(ECostState.None);
			NewBigWorldCameraTacticsManager obj = CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager;
			obj.SetCameraFov(60f);
			obj.SetCameraDis(3.5f);
			obj.fixFollow.distanceMax = BattleConfigManager.Data.worldCameraMaxDistance;
			break;
		}
		}
	}

	public new void OnBeforeUpdate()
	{
	}

	public override bool CheckDirty()
	{
		return BattleManager.IsInKiBoBattle();
	}

	public override void OnManualUpdate(float deltaTime)
	{
		OnUpdateDeltaTime(deltaTime);
	}

	public override void OnUpdateDeltaTime(float deltaTime)
	{
		if (m_costState != ECostState.None && m_costState == ECostState.RecoverCost && BattleManager.kiBoFieldEntity != null)
		{
			RecoverKiBoCost();
		}
	}

	private void SwitchCostState(ECostState state)
	{
		if (m_costState != state)
		{
			m_costState = state;
			m_playerEntity.GetEntity<PlayerEntity>().data.kiBoCostRecoverState = (int)state;
			m_playerData.kiBoCostRecoverPer = 0f;
			if (m_costState == ECostState.Init)
			{
				m_costInfo.battleTime = (long)GetBattleTimeStamp();
				SetCostProperty();
			}
			if (m_costState == ECostState.RecoverCost)
			{
				m_costInfo.battleTime = (long)GetBattleTimeStamp();
			}
		}
	}

	private float GetBattleTimeStamp()
	{
		return BattleManager.kiBoFieldEntity?.GetEntity<KiBoFieldEntity>().data.kiBoPveProperty.battleTimeStamp ?? 0f;
	}

	private void RecoverKiBoCost()
	{
		float battlePropertyCurrentValue = m_playerData.aliveProperty.GetBattlePropertyCurrentValue(305);
		if (m_playerData.aliveProperty.cost >= battlePropertyCurrentValue)
		{
			return;
		}
		float battleTimeStamp = GetBattleTimeStamp();
		UpdateRecoverSpeed(battleTimeStamp);
		if (KiboDuelAPI.GetMapData() == null)
		{
			return;
		}
		float battlePropertyCurrentValue2 = m_playerData.aliveProperty.GetBattlePropertyCurrentValue(306);
		float num = battleTimeStamp - (float)m_costInfo.battleTime;
		m_playerEntity.GetEntity<PlayerEntity>().data.kiBoCostRecoverPer = Mathf.Clamp(num / battlePropertyCurrentValue2, 0f, 1f);
		if (num > battlePropertyCurrentValue2)
		{
			int num2 = (int)(num / battlePropertyCurrentValue2);
			m_costInfo.battleTime = (long)battleTimeStamp;
			m_playerData.kiBoCostRecoverPer = 0f;
			m_playerData.aliveProperty.ChangeCost(num2);
			if (m_playerData.aliveProperty.cost >= battlePropertyCurrentValue)
			{
				SwitchCostState(ECostState.MaxCost);
			}
		}
	}

	private void UpdateRecoverSpeed(float curTime)
	{
		List<List<float>> costTime = KiboDuelAPI.GetMapData().GetCostTime();
		if (costTime == null || costTime.Count <= 0)
		{
			return;
		}
		float num = -1f;
		foreach (List<float> item in costTime)
		{
			if (curTime > item.get_Item(0))
			{
				num = item.get_Item(1);
			}
		}
		if (num > 0f)
		{
			BattlePropertyData battlePropertyData = m_playerData.aliveProperty.GetBattlePropertyData(306);
			if (battlePropertyData.baseValue != num)
			{
				battlePropertyData.SetExternalBaseProperty(num);
			}
		}
	}

	public new void OnLateUpdate()
	{
	}

	private void SetCostProperty()
	{
		KiboDuelSceneData mapData = KiboDuelAPI.GetMapData();
		if (mapData == null)
		{
			return;
		}
		foreach (KeyValuePair<int, float> item in mapData.GetCost())
		{
			m_playerData.aliveProperty.SetBaseAttribute(item.Key, item.Value);
		}
		m_playerData.aliveProperty.InitCost();
		if (m_playerData.campType == KiboDuelDefine.SelfCamp)
		{
			KiBoVersusCostNoticeArgs kiBoVersusCostNoticeArgs = ClassManager.Get<KiBoVersusCostNoticeArgs>();
			kiBoVersusCostNoticeArgs.entityId = m_playerData.entityId;
			kiBoVersusCostNoticeArgs.curCost = (int)m_playerData.aliveProperty.cost;
			kiBoVersusCostNoticeArgs.changeCost = 0f;
			kiBoVersusCostNoticeArgs.maxCost = m_playerData.aliveProperty.maxCost;
			m_playerEntity.entity.DispatchUIEvent(EUIEventType.KiBoVersusCostChange, kiBoVersusCostNoticeArgs);
		}
	}
}
