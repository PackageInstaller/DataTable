using Azur.Gameplay.FunctionModuleForbid;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Args;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class AirWallRepatriateSystem : ISystem, IClass, IUpdate, ITransmit
{
	private EntityHandle m_entity;

	private AliveData m_data;

	private bool m_isRepatriate;

	private float m_duration;

	private bool m_originWalk;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public string className { get; set; }

	public bool isUpdateFrameAble { get; }

	public bool staticBeforeUpdateCondition { get; }

	public bool staticLateUpdateCondition { get; }

	public void OnReset()
	{
		m_entity = null;
		m_data = null;
		m_isRepatriate = false;
		m_duration = 0f;
		m_originWalk = false;
	}

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entity = entity;
		m_data = entity.GetData<AliveData>();
	}

	public void OnBeforeUpdate()
	{
	}

	public void OnUpdateDeltaTime(float deltaTime)
	{
		if (!m_isRepatriate)
		{
			return;
		}
		if (!IsAlive())
		{
			StopAirWallRepatriate(null);
			return;
		}
		m_duration -= deltaTime;
		if (m_duration <= 0f)
		{
			StopAirWallRepatriate(null);
		}
		else
		{
			EntityManager.GetPlayer(m_entity.GetData<AliveData>().playerId).GetEntity<PlayerEntity>().data.SetPlayerMoveAxis(new Vector2(0f, 1f));
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.AirWallRepatriate:
			DoAirWallRepatriate(args);
			break;
		case ETransmitType.StopAirWallRepatriate:
			StopAirWallRepatriate(args);
			break;
		}
	}

	private void DoAirWallRepatriate(ITransmitArgs args)
	{
		if (!m_isRepatriate && args is AirWallRepatriateArgs airWallRepatriateArgs && IsAlive())
		{
			m_isRepatriate = true;
			m_duration = airWallRepatriateArgs.duration;
			if (m_data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground)
			{
				m_originWalk = m_data.onWalk;
				m_data.animator.SetBool(AnimParamHash.Walk, value: true);
			}
			SetControlProperty(active: false);
			m_entity.entity.Transmit(ETransmitType.SkillStop, null);
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			AirWallRepatriateFsmArgs airWallRepatriateFsmArgs = ClassManager.Get<AirWallRepatriateFsmArgs>();
			airWallRepatriateFsmArgs.targetDir = airWallRepatriateArgs.targetDir;
			airWallRepatriateFsmArgs.duration = airWallRepatriateArgs.duration;
			airWallRepatriateFsmArgs.callback = null;
			airWallRepatriateFsmArgs.failCallback = null;
			entity.state.globalData.SetAirWallRepatriateFsmArgs(airWallRepatriateFsmArgs);
			ClassManager.Free(airWallRepatriateFsmArgs);
		}
	}

	private void StopAirWallRepatriate(ITransmitArgs args)
	{
		if (!m_isRepatriate)
		{
			return;
		}
		m_isRepatriate = false;
		if (m_data.controlProperty.currentMoveType == ControlProperty.EMoveType.Ground)
		{
			m_data.animator.SetBool(AnimParamHash.Walk, m_originWalk);
		}
		if (IsAlive())
		{
			switch (m_data.controlProperty.currentMoveType)
			{
			case ControlProperty.EMoveType.Ground:
				m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.Idle);
				break;
			case ControlProperty.EMoveType.Air:
				m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.FlyIdle);
				break;
			case ControlProperty.EMoveType.HookAir:
				m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.HookFlyIdle);
				break;
			case ControlProperty.EMoveType.Glide:
				m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.GlideIdle);
				break;
			case ControlProperty.EMoveType.WaterSurface:
			case ControlProperty.EMoveType.WaterUnder:
				m_entity.GetEntity<AliveEntity>().state.ChangeState(EFsmStateType.IdleWater);
				break;
			}
		}
		SetControlProperty(active: true);
	}

	private bool IsAlive()
	{
		if (m_data != null && m_data.aliveState == EEntityAliveState.Alive)
		{
			return m_data.aliveProperty.hp > 0f;
		}
		return false;
	}

	private void SetControlProperty(bool active)
	{
		m_data.controlProperty.SetCanSkill(active);
		m_data.controlProperty.SetCanAttack(active);
		m_data.controlProperty.SetCanSkillMove(active);
		m_data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, active);
		m_data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.Evade, active);
		m_data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.EvadeBack, active);
		m_data.controlProperty.SetFreezeSkillSlot(ESkillSlotType.AerialAttack, active);
		if (!active)
		{
			InputManager.OnUITriggerAxis(InputManager.EInputAxisType.EMainMoveMent, Vector2.zero);
			PlayerEntity entity = EntityManager.MainPlayer.GetEntity<PlayerEntity>();
			if (entity != null && entity.IsValid())
			{
				entity.Transmit(ETransmitType.ResetMountAutoMove, null);
			}
			AzurWorld.FunctionModuleForbidMgr.Forbid(EForbidModuleType.SwitchHero);
		}
		else
		{
			AzurWorld.FunctionModuleForbidMgr.EndForbid(EForbidModuleType.SwitchHero);
		}
		InputManager.ForbidInput(!active, InputManager.EForbidInputReason.AirWall);
		JoystickManager.IsBanJoystick(!active);
		EMovementDirectionType movementDirectionType = (active ? EMovementDirectionType.Rocker : EMovementDirectionType.LocalControlled);
		m_data.controlProperty.SetMovementDirectionType(movementDirectionType);
	}
}
