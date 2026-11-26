using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;

namespace Azur.Gameplay.WorldPlayable.HanyouyouChase;

public class WaypointAirFlightHelper
{
	private EntityHandle m_EntityHandle;

	private int m_MoveId;

	private Action<bool> m_OnComplete;

	private float m_Speed;

	private float m_OriginalMaxFlySpeed;

	private bool m_SpeedOverridden;

	public bool IsFlying { get; private set; }

	public void Start(EntityHandle entityHandle, List<PolyLinePoint> waypoints, Action<bool> onComplete, float speed = 0f)
	{
		if (IsFlying)
		{
			Stop();
		}
		if (entityHandle.entity == null)
		{
			MJLog.LogError("【WaypointAirFlight】Start 失败,entity 为空", ELogModule.Playable);
			onComplete?.Invoke(obj: false);
			return;
		}
		m_EntityHandle = entityHandle;
		m_OnComplete = onComplete;
		m_Speed = speed;
		entityHandle.entity.GetAddSystem<WorldItemMoveSystem>();
		ApplyFlightConstraints(enableFlight: true);
		CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue(ItemMoveConst.IS_MAIN, value: true);
		commonArgs.SetValue(ItemMoveConst.NAVIGATOR_TYPE, ItemMoveConst.EMoveNavigatorType.PolyLine);
		commonArgs.SetValue(ItemMoveConst.NAVIGATOR_DATA, new PolyLineNavigatorInitData
		{
			WayPointList = waypoints
		});
		commonArgs.SetValue(ItemMoveConst.ENGINE_TYPE, ItemMoveConst.EItemMoveEngineType.Simulate);
		object obj;
		if (!(m_Speed > 0f))
		{
			obj = null;
		}
		else
		{
			MoveEngineInitData moveEngineInitData = new SimulateMoveEngineInitData
			{
				speed = m_Speed
			};
			obj = moveEngineInitData;
		}
		MoveEngineInitData value = (MoveEngineInitData)obj;
		commonArgs.SetValue(ItemMoveConst.ENGINE_DATA, value);
		commonArgs.SetValue<Action<bool>>(ItemMoveConst.MOVE_DONE_CB, OnMoveDone);
		entityHandle.entity.Transmit(ETransmitType.WorldItemStartMove, commonArgs);
		m_MoveId = commonArgs.GetValue<int>(ItemMoveConst.MOVE_ID);
		commonArgs.Free();
		IsFlying = true;
	}

	public void Stop()
	{
		if (IsFlying)
		{
			ApplyFlightConstraints(enableFlight: false);
			if (m_EntityHandle.entity != null)
			{
				CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
				commonArgs.SetValue(ItemMoveConst.MOVE_ID, m_MoveId);
				m_EntityHandle.entity.Transmit(ETransmitType.WorldItemStopMove, commonArgs);
				commonArgs.Free();
			}
			IsFlying = false;
			Action<bool> onComplete = m_OnComplete;
			m_OnComplete = null;
			onComplete?.Invoke(obj: false);
		}
	}

	public void Dispose()
	{
		m_OnComplete = null;
		Stop();
		m_EntityHandle = null;
		m_Speed = 0f;
	}

	private void OnMoveDone(bool success)
	{
		if (IsFlying)
		{
			ApplyFlightConstraints(enableFlight: false);
			IsFlying = false;
			Action<bool> onComplete = m_OnComplete;
			m_OnComplete = null;
			onComplete?.Invoke(success);
		}
	}

	private void ApplyFlightConstraints(bool enableFlight)
	{
		Macro.IsAirTravel = enableFlight;
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.RefreshForbidFlyArea);
		if (!(m_EntityHandle.entity is AliveEntity aliveEntity))
		{
			return;
		}
		aliveEntity.state.globalData.limitInputPlanar = !enableFlight;
		aliveEntity.characterMovement.constrainToGround = !enableFlight;
		if (enableFlight)
		{
			aliveEntity.characterMovement.PauseGroundConstraint();
			if (aliveEntity.data.controlProperty.useGravity)
			{
				aliveEntity.data.controlProperty.SetCanUseGravity(canUseGravity: false);
			}
			ApplySpeedOverride(aliveEntity, enable: true);
		}
		else
		{
			if (!aliveEntity.data.controlProperty.useGravity)
			{
				aliveEntity.data.controlProperty.SetCanUseGravity(canUseGravity: true);
			}
			ApplySpeedOverride(aliveEntity, enable: false);
		}
	}

	private void ApplySpeedOverride(AliveEntity entity, bool enable)
	{
		if (m_Speed <= 0f)
		{
			return;
		}
		CharacterMovement characterMovement = entity.characterMovement;
		if (characterMovement == null)
		{
			return;
		}
		Character component = characterMovement.GetComponent<Character>();
		if (!(component == null))
		{
			if (enable && !m_SpeedOverridden)
			{
				m_OriginalMaxFlySpeed = component.maxFlySpeed;
				component.maxFlySpeed = m_Speed;
				m_SpeedOverridden = true;
			}
			else if (!enable && m_SpeedOverridden)
			{
				component.maxFlySpeed = m_OriginalMaxFlySpeed;
				m_SpeedOverridden = false;
			}
		}
	}
}
