using System;
using System.Collections.Generic;
using Azur.Gameplay.WorldPlayable.CoolRunning;
using Azur.Gameplay.WorldPlayable.FlightChase;
using Azur.Gameplay.WorldPlayable.TeleportGate;
using Cysharp.Threading.Tasks;
using Gameplay.Tools.RailEditor;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class RailMoveSystem : ISystem, IClass, IUpdate, ITransmit
{
	private EntityHandle m_entity;

	private Dictionary<int, RuntimeRail> m_runtimeRails = new Dictionary<int, RuntimeRail>();

	private int m_currentRailId;

	private bool m_startMove;

	private bool m_hasForcedFlightTravelModUpdatePriority;

	private EModUpdatePriority m_previousFlightTravelModUpdatePriority = EModUpdatePriority.MAX;

	private EModUpdatePriority m_previousFlightTravelForceModUpdatePriority = EModUpdatePriority.MAX;

	private Action<int, int> m_onChangeControlCallback;

	private Action<int> m_onCompletedCallback;

	private RailConfig m_railConfig;

	private EntityHandle m_followEntity;

	private Vector3 m_LastFramePos;

	private Quaternion m_LastFrameRot;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "RailMoveSystem";

	public bool isUpdateFrameAble { get; }

	public bool staticBeforeUpdateCondition { get; }

	public bool staticLateUpdateCondition { get; } = true;

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_onChangeControlCallback = OnChangeControl;
		m_onCompletedCallback = OnCompleted;
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnUpdate()
	{
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
		if (!m_startMove || !m_runtimeRails.TryGetValue(m_currentRailId, out var value))
		{
			return;
		}
		if (value.mainRailId != -1)
		{
			UpdateSubRailSync(value, deltaTime);
			return;
		}
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		EFsmUpdateMode updateMode = entity.state.updateMode;
		if ((value.updateState && updateMode == EFsmUpdateMode.EntityUpdate && entity.data.entityType == EEntityType.Mount && entity.data.isMainControl && Macro.OPEN_ENTITY_MANUAL_UPDATE && Macro._OPEN_MANUALUPDATE) || updateMode != EFsmUpdateMode.EntityUpdate)
		{
			return;
		}
		if (entity.data.entityType == EEntityType.Mount)
		{
			if (entity.state.GetCurrentState().fsmStateTag == EFsmStateTagType.Flying)
			{
				value.UpdateTime(deltaTime, m_entity.GetEntity<AliveEntity>().data.moveProperty.railOffset, m_entity.GetEntity<AliveEntity>().data.aliveProperty.SpeedReviseRatio);
			}
			else if (entity.state.GetCurrentState().fsmStateTag == EFsmStateTagType.Swimming)
			{
				value.UpdateTime(deltaTime, m_entity.GetEntity<AliveEntity>().data.moveProperty.railOffset, m_entity.GetEntity<AliveEntity>().data.aliveProperty.SpeedReviseRatio);
			}
			else if (entity.state.GetCurrentState().fsmStateTag == EFsmStateTagType.CoolRunning)
			{
				value.UpdateTime(deltaTime, m_entity.GetEntity<AliveEntity>().data.moveProperty.railOffset, m_entity.GetEntity<AliveEntity>().data.aliveProperty.SpeedReviseRatio);
			}
			else
			{
				value.UpdateTime(deltaTime, m_entity.GetEntity<AliveEntity>().data.moveProperty.railOffset, m_entity.GetEntity<AliveEntity>().data.aliveProperty.SpeedReviseRatio);
			}
		}
		else if (entity.data.entityType == EEntityType.Pet)
		{
			value.UpdateTime(deltaTime, m_entity.GetEntity<AliveEntity>().data.moveProperty.railOffset, m_entity.GetEntity<AliveEntity>().data.aliveProperty.SpeedReviseRatio);
		}
		else if (entity.data.entityType == EEntityType.Hero)
		{
			Vector3 railOffset = entity.data.moveProperty.railOffset;
			_ = entity.data.aliveProperty.SpeedReviseRatio;
			_ = entity.transform.position;
			Quaternion rotation = entity.transform.rotation;
			Vector3 currentPosition = value.GetCurrentPosition();
			Quaternion currentRotation = value.GetCurrentRotation();
			entity.transform.position = currentPosition;
			entity.transform.rotation = currentRotation;
			value.UpdateTime(deltaTime, railOffset, 1f);
			m_LastFramePos = currentPosition;
			m_LastFrameRot = currentRotation;
			float y = rotation.eulerAngles.y;
			float y2 = currentRotation.eulerAngles.y;
			Mathf.Abs(Mathf.DeltaAngle(y, y2));
			_ = 30f;
		}
	}

	public void OnLateUpdate()
	{
		if (m_startMove && m_runtimeRails.TryGetValue(m_currentRailId, out var value) && value.mainRailId == -1)
		{
			value.ResetUpdateState();
		}
	}

	private void UpdateSubRailSync(RuntimeRail currentRail, float deltaTime)
	{
		AliveEntity entity = m_followEntity.GetEntity<AliveEntity>();
		RuntimeRail railControl = entity.data.moveProperty.railControl;
		if (railControl.raidId == currentRail.mainRailId)
		{
			railControl.GetProgress(currentRail.mainControlIds, deltaTime, entity.data.aliveProperty.SpeedReviseRatio, out var controlLeftIndex, out var fade);
			float fromStartDistance = currentRail.GetFromStartDistance(currentRail.subControlIds.get_Item(controlLeftIndex));
			float fromStartDistance2 = currentRail.GetFromStartDistance(currentRail.subControlIds.get_Item(controlLeftIndex + 1));
			float distance = fromStartDistance + fade * (fromStartDistance2 - fromStartDistance);
			currentRail.SyncDistance(distance);
			AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
			if (entity2.data.entityType == EEntityType.Monster && entity.data.entityType == EEntityType.Mount && entity.data.isMainControl)
			{
				entity2.SetWorldPosition(currentRail.GetCurrentPosition(entity2.data.moveProperty.railOffset));
			}
		}
	}

	private void OnChangeControl(int railId, int controlId)
	{
		m_entity.GetEntity<AliveEntity>().handler.railMoveChangeControlHandler?.Invoke(m_railConfig.railGroups.ID, railId, controlId);
	}

	private void OnCompleted(int railId)
	{
		m_entity.GetEntity<AliveEntity>().handler.railMoveCompletedHandler.Invoke(railId);
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.FlightTravelStart:
			OnFlightTravelStart((FlightChaseTransmitArgs)args);
			break;
		case ETransmitType.SwitchRail:
			OnSwitchRail((SwitchRailTransmitArgs)args);
			break;
		case ETransmitType.PauseRailMove:
			m_startMove = false;
			break;
		case ETransmitType.ResumeRailMove:
		{
			if (args is SwitchRailTransmitArgs transmitArgs)
			{
				OnResumeRail(transmitArgs);
				break;
			}
			m_startMove = true;
			if (m_runtimeRails.TryGetValue(m_currentRailId, out var value) && value.mainRailId != -1)
			{
				UpdateSubRailSync(value, 0f);
			}
			break;
		}
		case ETransmitType.FlightTravelReset:
			OnFlightTravelReset((FlightChaseTransmitArgs)args);
			break;
		case ETransmitType.FlightTravelFinish:
			RestoreFlightTravelModUpdatePriority();
			m_startMove = false;
			break;
		case ETransmitType.CoolRunningStart:
			OnCoolRunningStart((CoolRunningTransmitArgs)args);
			break;
		case ETransmitType.CoolRunningReset:
			OnCoolRunningReset();
			break;
		case ETransmitType.TeleportGateStart:
			OnTeleportGateStart((TeleportGateTransmitArgs)args);
			break;
		case ETransmitType.TeleportGateFinish:
			OnTeleportGateFinish();
			break;
		case ETransmitType.FleeseNpcChasingStart:
			OnFleeseNpcChasingStart((FlightChaseTransmitArgs)args);
			break;
		case ETransmitType.FleeseNpcChasingFinish:
			OnFleeseNpcChasingFinish();
			break;
		case ETransmitType.FleeseMainControlChasingStart:
			OnFleeseNpcChasingStart((FlightChaseTransmitArgs)args);
			break;
		case ETransmitType.FleeseMainControlChasingFinish:
			OnFleeseNpcChasingFinish();
			break;
		}
	}

	private void OnCoolRunningStart(CoolRunningTransmitArgs transmitArgs)
	{
		m_railConfig = transmitArgs.railConfig;
		InitializeRails(transmitArgs.railConfig);
		m_currentRailId = transmitArgs.railId;
		m_runtimeRails.get_Item(m_currentRailId).Start();
		SetFollowEntity(transmitArgs.followEntityId);
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.moveProperty.SetRailControl(m_runtimeRails.get_Item(m_currentRailId));
		entity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rail);
		entity.state.ForceChangeState(EFsmStateType.CoolRunningMove);
		entity.SetWorldPosition(m_runtimeRails.get_Item(m_currentRailId).GetCurrentPosition());
		entity.SetRotation(m_runtimeRails.get_Item(m_currentRailId).GetCurrentRotation());
		m_entity.GetEntity<AliveEntity>().CrossFadeInFixedTime("CoolRunningMove", 0.25f);
		m_startMove = false;
	}

	private void OnFlightTravelStart(FlightChaseTransmitArgs transmitArgs)
	{
		m_railConfig = transmitArgs.railConfig;
		InitializeRails(transmitArgs.railConfig);
		m_currentRailId = transmitArgs.railId;
		m_runtimeRails.get_Item(m_currentRailId).Start();
		SetFollowEntity(transmitArgs.followEntityId);
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.moveProperty.SetRailControl(m_runtimeRails.get_Item(m_currentRailId));
		entity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rail);
		ForceFlightTravelSubRailModUpdatePriority(entity, m_runtimeRails.get_Item(m_currentRailId));
		entity.state.ForceChangeState(EFsmStateType.FlightTravelMove);
		entity.transform.position = m_runtimeRails.get_Item(m_currentRailId).GetCurrentPosition();
		if (entity is MonsterEntity monsterEntity)
		{
			monsterEntity.CutToFlightGameplay();
		}
		m_entity.GetEntity<AliveEntity>().CrossFadeInFixedTime("FlightTravelMove", 0.25f);
		m_startMove = true;
	}

	private void InitializeRails(RailConfig railConfig)
	{
		List<Rail> rails = railConfig.railGroups.rails;
		for (int i = 0; i < rails.Count; i++)
		{
			Rail rail = rails.get_Item(i);
			RuntimeRail runtimeRail = new RuntimeRail();
			runtimeRail.SetConfig(rail, railConfig.railGroups.position, railConfig.railGroups.rotation);
			runtimeRail.onCompleted.Add(m_onCompletedCallback);
			runtimeRail.onChangeControl.Add(m_onChangeControlCallback);
			m_runtimeRails.Add(rail.ID, runtimeRail);
		}
	}

	private void SetFollowEntity(int followEntityId)
	{
		if (m_runtimeRails.get_Item(m_currentRailId).mainRailId != -1)
		{
			m_followEntity = EntityManager.GetEntity(followEntityId);
			m_entity.GetEntity<AliveEntity>().data.moveProperty.SetFollowEntity(m_followEntity);
		}
	}

	private void ForceFlightTravelSubRailModUpdatePriority(AliveEntity aliveEntity, RuntimeRail currentRail)
	{
		if (!m_hasForcedFlightTravelModUpdatePriority && aliveEntity != null && aliveEntity.data.entityType == EEntityType.Monster && currentRail.mainRailId != -1)
		{
			m_previousFlightTravelModUpdatePriority = aliveEntity.modUpdatePriority;
			m_previousFlightTravelForceModUpdatePriority = aliveEntity.forceModUpdatePriority;
			m_hasForcedFlightTravelModUpdatePriority = true;
			aliveEntity.forceModUpdatePriority = EModUpdatePriority.High;
			if (Macro.OPEN_ModEntity > 0)
			{
				aliveEntity.modUpdatePriority = EModUpdatePriority.High;
			}
		}
	}

	private void RestoreFlightTravelModUpdatePriority()
	{
		if (!m_hasForcedFlightTravelModUpdatePriority)
		{
			return;
		}
		AliveEntity aliveEntity = m_entity?.GetEntity<AliveEntity>();
		if (aliveEntity != null)
		{
			aliveEntity.forceModUpdatePriority = m_previousFlightTravelForceModUpdatePriority;
			if (Macro.OPEN_ModEntity > 0 && (m_previousFlightTravelForceModUpdatePriority == EModUpdatePriority.MAX || m_previousFlightTravelModUpdatePriority == m_previousFlightTravelForceModUpdatePriority))
			{
				aliveEntity.modUpdatePriority = m_previousFlightTravelModUpdatePriority;
			}
		}
		m_hasForcedFlightTravelModUpdatePriority = false;
		m_previousFlightTravelModUpdatePriority = EModUpdatePriority.MAX;
		m_previousFlightTravelForceModUpdatePriority = EModUpdatePriority.MAX;
	}

	private void OnSwitchRail(SwitchRailTransmitArgs transmitArgs)
	{
		if (m_runtimeRails.TryGetValue(m_currentRailId, out var value))
		{
			value.Stop();
		}
		m_currentRailId = transmitArgs.switchRailId;
		if (m_runtimeRails.TryGetValue(m_currentRailId, out var value2))
		{
			value2.Start();
			m_entity.GetEntity<AliveEntity>().data.moveProperty.SetRailControl(value2);
		}
	}

	private void OnResumeRail(SwitchRailTransmitArgs transmitArgs)
	{
		m_startMove = true;
		if (m_runtimeRails.TryGetValue(m_currentRailId, out var value))
		{
			value.Stop();
		}
		if (transmitArgs.switchRailId >= 0)
		{
			m_currentRailId = transmitArgs.switchRailId;
		}
		if (m_runtimeRails.TryGetValue(m_currentRailId, out var value2))
		{
			float progress = 0f;
			if (transmitArgs.switchPointId >= 0)
			{
				float fromStartDistance = value2.GetFromStartDistance(transmitArgs.switchPointId);
				progress = value2.GetProgress(fromStartDistance);
			}
			value2.Start(progress);
			m_entity.GetEntity<AliveEntity>().state.ForceChangeState(EFsmStateType.FlightTravelMove);
			m_entity.GetEntity<AliveEntity>().data.moveProperty.SetRailControl(value2);
		}
	}

	private void OnFlightTravelReset(FlightChaseTransmitArgs transmitArgs)
	{
		if (m_runtimeRails.TryGetValue(m_currentRailId, out var value))
		{
			value.Stop();
		}
		if (!(m_railConfig == null))
		{
			m_currentRailId = transmitArgs.railId;
			if (m_runtimeRails.TryGetValue(m_currentRailId, out var value2))
			{
				value2.Start();
				AliveEntity entity = m_entity.GetEntity<AliveEntity>();
				entity.data.moveProperty.SetRailControl(m_runtimeRails.get_Item(m_currentRailId));
				entity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rail);
				entity.state.ForceChangeState(EFsmStateType.FlightTravelMove);
				entity.transform.position = m_runtimeRails.get_Item(m_currentRailId).GetCurrentPosition();
				m_entity.GetEntity<AliveEntity>().CrossFadeInFixedTime("FlightTravelMove", 0.25f);
				m_startMove = true;
			}
		}
	}

	private void OnCoolRunningReset()
	{
		if (m_runtimeRails.TryGetValue(m_currentRailId, out var value))
		{
			value.Stop();
		}
		if (!(m_railConfig == null))
		{
			m_currentRailId = m_railConfig.railGroups.rails.get_Item(0).ID;
			if (m_runtimeRails.TryGetValue(m_currentRailId, out var value2))
			{
				value2.Start();
				AliveEntity entity = m_entity.GetEntity<AliveEntity>();
				entity.data.moveProperty.SetRailControl(m_runtimeRails.get_Item(m_currentRailId));
				entity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rail);
				entity.state.ForceChangeState(EFsmStateType.CoolRunningMove);
				entity.SetWorldPosition(m_runtimeRails.get_Item(m_currentRailId).GetCurrentPosition());
				entity.SetRotation(m_runtimeRails.get_Item(m_currentRailId).GetCurrentRotation());
				m_entity.GetEntity<AliveEntity>().CrossFadeInFixedTime("CoolRunningMove", 0.25f);
				m_startMove = false;
			}
		}
	}

	private void OnTeleportGateStart(TeleportGateTransmitArgs transmitArgs)
	{
		m_railConfig = transmitArgs.railConfig;
		InitializeRails(transmitArgs.railConfig);
		m_currentRailId = transmitArgs.railId;
		m_runtimeRails.get_Item(m_currentRailId).Start();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.moveProperty.SetRailControl(m_runtimeRails.get_Item(m_currentRailId));
		entity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rail);
		entity.state.ForceChangeState(EFsmStateType.CoolRunningMove);
		entity.transform.position = m_runtimeRails.get_Item(m_currentRailId).GetCurrentPosition();
		m_startMove = true;
	}

	private void OnTeleportGateFinish()
	{
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		if (entity != null && entity.data.entityType == EEntityType.Hero)
		{
			entity.data.moveProperty.SetRailControl(null);
			entity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rocker);
		}
		foreach (RuntimeRail value in m_runtimeRails.Values)
		{
			value.Stop();
		}
		m_runtimeRails.Clear();
		m_currentRailId = 0;
		m_railConfig = null;
		m_startMove = false;
	}

	private void OnFleeseNpcChasingStart(FlightChaseTransmitArgs transmitArgs)
	{
		m_railConfig = transmitArgs.railConfig;
		InitializeRails(transmitArgs.railConfig);
		m_currentRailId = transmitArgs.railId;
		m_runtimeRails.get_Item(m_currentRailId).Start();
		AliveEntity entity = m_entity.GetEntity<AliveEntity>();
		entity.data.moveProperty.SetRailControl(m_runtimeRails.get_Item(m_currentRailId));
		entity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.Rail);
		entity.state.ForceChangeState(EFsmStateType.FlightTravelMove);
		entity.transform.position = m_runtimeRails.get_Item(m_currentRailId).GetCurrentPosition();
		m_entity.GetEntity<AliveEntity>().CrossFadeInFixedTime("Story_Glide_Start", 0.25f);
		m_startMove = true;
	}

	private void OnFleeseNpcChasingFinish()
	{
		if (m_runtimeRails.TryGetValue(m_currentRailId, out var value))
		{
			value.Stop();
		}
		if (!(m_railConfig == null))
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			entity.data.moveProperty.SetRailControl(null);
			entity.state.ForceChangeState(EFsmStateType.Idle);
			entity.data.controlProperty.SetMovementDirectionType(EMovementDirectionType.NavAgent);
			m_entity.GetEntity<AliveEntity>().CrossFadeInFixedTime("Idle", 0.25f);
			m_runtimeRails.Clear();
			m_currentRailId = 0;
			m_railConfig = null;
			m_startMove = false;
		}
	}

	public void OnReset()
	{
		RestoreFlightTravelModUpdatePriority();
		foreach (RuntimeRail value in m_runtimeRails.Values)
		{
			value.Stop();
		}
		m_runtimeRails.Clear();
		m_currentRailId = 0;
		m_entity = null;
		m_followEntity = null;
		m_railConfig = null;
		m_startMove = false;
	}
}
