using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class LogicSetter
{
	private EntityHandle m_entity;

	private AliveData m_data;

	private bool m_check;

	private bool m_CanDo;

	private const string Engage_Idle = "Engage_Idle";

	private const string EngageToIdle = "EngageToIdle";

	private const string IdleToEngage = "IdleToEngage";

	private const string Engage = "Engage";

	private const string RunBattle = "Run";

	private const string RunWorld = "Run_World";

	private const string Walk = "Walk";

	private const string RunWBattle = "Run_Water";

	private const string RunWWorld = "Run_Water_World";

	private const string EngageW = "Engage_Water";

	private const string Engage_IdleW = "Engage_Idle_Water";

	private const string RunFBattle = "Run_Air";

	private const string RunFWorld = "Run_Air_World";

	private const string EngageF = "Engage_Air";

	private const string Engage_IdleF = "Engage_Idle_Air";

	private const string IdleMount = "Idle_Mount";

	private const string RunMount = "Run_Mount";

	public void Init(EntityHandle _entity)
	{
		m_entity = _entity;
		m_data = m_entity.GetEntity<AliveEntity>().data;
	}

	public void UnInit()
	{
		m_entity = null;
		m_data = null;
	}

	public void ClearData()
	{
		m_check = false;
	}

	public static bool StateMachinesCanDo(AliveEntity aliveEntity)
	{
		EFsmStateType currentStateType = aliveEntity.state.GetCurrentStateType();
		if (currentStateType == EFsmStateType.Engage || currentStateType == EFsmStateType.Run || currentStateType == EFsmStateType.EngageWater || currentStateType == EFsmStateType.RunWater || currentStateType == EFsmStateType.EngageAir || currentStateType == EFsmStateType.RunAir || currentStateType == EFsmStateType.MoveToPoint || !aliveEntity.data.controlProperty.background)
		{
			string currentStateName = aliveEntity.data.animator.GetCurrentStateName(0);
			if (string.IsNullOrEmpty(currentStateName))
			{
				return false;
			}
			if ((!currentStateName.Equals("Engage_Idle") && !currentStateName.Equals("Engage_Idle_Water") && !currentStateName.Equals("Engage_Idle_Air") && !currentStateName.Equals("EngageToIdle") && !currentStateName.Equals("IdleToEngage") && (currentStateName.Contains("Engage") || currentStateName.Equals("Engage_Water") || currentStateName.Equals("Engage_Air"))) || currentStateName.Equals("Run") || currentStateName.Equals("Run_World") || currentStateName.Contains("Walk") || currentStateName.Contains("Run_Water") || currentStateName.Contains("Run_Water_World") || currentStateName.Contains("Run_Air") || currentStateName.Contains("Run_Air_World") || currentStateName.Contains("Idle_Mount") || currentStateName.Contains("Run_Mount"))
			{
				return true;
			}
		}
		return false;
	}

	public bool CanDo()
	{
		if (m_check || m_entity == null || m_entity.GetEntity<AliveEntity>().state == null)
		{
			return m_CanDo;
		}
		m_check = true;
		if (m_data is PetData petData)
		{
			bool flag = m_data.skillSyncInfo.skillState == ESkillStateType.None || m_entity.GetEntity<AliveEntity>().data.controlProperty.canMoveInSkilling;
			if ((petData.IsFloatGun() & flag) && !m_entity.GetEntity<AliveEntity>().data.controlProperty.background)
			{
				m_CanDo = true;
				return true;
			}
		}
		return m_CanDo = StateMachinesCanDo(m_entity.GetEntity<AliveEntity>());
	}

	public void SetPosition(DoMoveState m_state, float deltaTime)
	{
		if (m_state.CurrentVelocity != Vector3.zero && CanDo() && m_entity.GetEntity<AliveEntity>().state.currentState.calculationVelocityType == EFsmCharacterVelocityType.Translate)
		{
			m_entity.GetEntity<AliveEntity>().Translate(m_state.CurrentVelocity, deltaTime, accumulatedVelocity: false);
		}
	}

	public void SetRotation(DoMoveState m_state)
	{
		if (CanDo() && (m_entity.GetEntity<AliveEntity>().state.currentState.calculationVelocityType == EFsmCharacterVelocityType.Translate || m_entity.GetEntity<AliveEntity>().state.currentState.rotationModeType == EFsmRotationModeType.Custom))
		{
			m_entity.GetEntity<AliveEntity>().SetRotation(m_state.CurrentRotation);
		}
	}
}
