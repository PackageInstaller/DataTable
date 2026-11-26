using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SwimSystem : ISystem, IClass, IUpdate, ITransmit
{
	private enum InWaterLevel
	{
		None,
		ShallowWater,
		DeepWater,
		InWater
	}

	private enum SwimEffectType
	{
		None,
		Idle,
		SwimMove,
		DeepWaterMove
	}

	private int swimEffectMoveId;

	private int swimEffectIdleId;

	private int swimEffectDeepMoveId;

	private int swimEffectDeepMoveShuiHuaId;

	private EntityHandle m_entityHandle;

	private InWaterLevel m_inWaterLevel;

	private AliveEntity m_entity => m_entityHandle.GetEntity<AliveEntity>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; } = "SwimSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
		m_inWaterLevel = InWaterLevel.None;
	}

	public void OnReset()
	{
		ClearEffect(SwimEffectType.None);
	}

	private void ClearEffect(SwimEffectType swimEffectType)
	{
		if (swimEffectType != SwimEffectType.Idle)
		{
			ClearSwimEffectIdle();
		}
		if (swimEffectType != SwimEffectType.SwimMove)
		{
			ClearSwimEffectMove();
		}
		if (swimEffectType != SwimEffectType.DeepWaterMove)
		{
			ClearSwimEffectDeepMove();
			ClearSwimEffectDeepMoveShuiHua();
		}
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (m_entity == null || m_entity.data.controlProperty.background)
		{
			return;
		}
		InWaterLevel inWaterLevel = InWaterLevel.None;
		if (m_entity.data.characterControlProperty.IsInWater())
		{
			inWaterLevel = ((m_entity.data.characterControlProperty.waterDepth < m_entity.data.characterControlProperty.shallowWaterDepthRatio * m_entity.characterMovement.height) ? InWaterLevel.ShallowWater : ((m_entity.state == null || !m_entity.state.IsSwimming()) ? InWaterLevel.DeepWater : InWaterLevel.InWater));
		}
		Vector3 velocity = m_entity.characterMovement.velocity;
		SwimEffectType swimEffectType = SwimEffectType.None;
		switch (inWaterLevel)
		{
		case InWaterLevel.ShallowWater:
		case InWaterLevel.DeepWater:
			velocity.y = 0f;
			swimEffectType = ((velocity.sqrMagnitude > 1f) ? SwimEffectType.DeepWaterMove : SwimEffectType.None);
			break;
		case InWaterLevel.InWater:
			velocity.y = 0f;
			swimEffectType = ((!(velocity.sqrMagnitude > 1f)) ? SwimEffectType.Idle : SwimEffectType.SwimMove);
			break;
		}
		ClearEffect(swimEffectType);
		switch (swimEffectType)
		{
		case SwimEffectType.Idle:
			if (swimEffectIdleId == 0)
			{
				List<string> swimEffect2 = m_entity.data.unitConfig.GetSwimEffect();
				if (swimEffect2 != null && swimEffect2.Count >= 2)
				{
					swimEffectIdleId = MediaPackUtility.MediaPackPlay(swimEffect2.get_Item(1), m_entity.BindHandle, -1f);
				}
			}
			break;
		case SwimEffectType.DeepWaterMove:
		{
			if (swimEffectDeepMoveId == 0)
			{
				swimEffectDeepMoveId = MediaPackUtility.MediaPackPlay("pre_player_swiming_run", m_entity.BindHandle, -1f);
			}
			Fsm state = m_entity.state;
			if (state == null || state.currentFsmStateType != EFsmStateType.Run)
			{
				Fsm state2 = m_entity.state;
				if (state2 == null || state2.currentFsmStateType != EFsmStateType.FastRun)
				{
					ClearSwimEffectDeepMoveShuiHua();
					break;
				}
			}
			if (m_entity.data.onWalk)
			{
				ClearSwimEffectDeepMoveShuiHua();
			}
			else if (swimEffectDeepMoveShuiHuaId == 0)
			{
				swimEffectDeepMoveShuiHuaId = MediaPackUtility.MediaPackPlay("pre_player_swiming_run_shuihua", m_entity.BindHandle, -1f);
			}
			break;
		}
		case SwimEffectType.SwimMove:
			if (swimEffectMoveId == 0)
			{
				List<string> swimEffect = m_entity.data.unitConfig.GetSwimEffect();
				if (swimEffect != null && swimEffect.Count >= 1)
				{
					swimEffectMoveId = MediaPackUtility.MediaPackPlay(swimEffect.get_Item(0), m_entity.BindHandle, -1f);
				}
			}
			break;
		}
		m_inWaterLevel = inWaterLevel;
		RefreshEffect();
	}

	private void RefreshEffect()
	{
		RefreshEffect(swimEffectMoveId);
		RefreshEffect(swimEffectIdleId);
		RefreshEffect(swimEffectDeepMoveId);
		RefreshEffect(swimEffectDeepMoveShuiHuaId);
	}

	private void RefreshEffect(int effectId)
	{
		if (effectId != 0)
		{
			Vector3 waterNormal = m_entity.data.characterControlProperty.waterNormal;
			Vector3 normalized = Vector3.ProjectOnPlane(m_entity.transform.forward, waterNormal).normalized;
			EffectTransmitArgs effectTransmitArgs = ClassManager.Get<EffectTransmitArgs>();
			effectTransmitArgs.id = effectId;
			effectTransmitArgs.euler = Quaternion.LookRotation(normalized).eulerAngles;
			Vector3 position = m_entity.data.transform.position;
			position.y = m_entity.data.characterControlProperty.waterLevel;
			effectTransmitArgs.offset = position;
			m_entity.Transmit(ETransmitType.FreshEffect, effectTransmitArgs);
			effectTransmitArgs.Free();
		}
	}

	private void ClearSwimEffectIdle()
	{
		if (swimEffectIdleId != 0)
		{
			MediaPackUtility.MediaPackExit(m_entity.BindHandle, swimEffectIdleId);
			MediaPackUtility.MediaPackRemove(m_entity.BindHandle, swimEffectIdleId);
			swimEffectIdleId = 0;
		}
	}

	private void ClearSwimEffectDeepMoveShuiHua()
	{
		if (swimEffectDeepMoveShuiHuaId != 0)
		{
			MediaPackUtility.MediaPackExit(m_entity.BindHandle, swimEffectDeepMoveShuiHuaId);
			MediaPackUtility.MediaPackRemove(m_entity.BindHandle, swimEffectDeepMoveShuiHuaId);
			swimEffectDeepMoveShuiHuaId = 0;
		}
	}

	private void ClearSwimEffectDeepMove()
	{
		if (swimEffectDeepMoveId != 0)
		{
			MediaPackUtility.MediaPackExit(m_entity.BindHandle, swimEffectDeepMoveId);
			MediaPackUtility.MediaPackRemove(m_entity.BindHandle, swimEffectDeepMoveId);
			swimEffectDeepMoveId = 0;
		}
	}

	private void ClearSwimEffectMove()
	{
		if (swimEffectMoveId != 0)
		{
			MediaPackUtility.MediaPackExit(m_entity.BindHandle, swimEffectMoveId);
			MediaPackUtility.MediaPackRemove(m_entity.BindHandle, swimEffectMoveId);
			swimEffectMoveId = 0;
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		if (type == ETransmitType.SwitchHeroStart)
		{
			ClearEffect(SwimEffectType.None);
		}
	}
}
