using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;

namespace Azur.Gameplay.Units.World.UnitMove;

public class UnitMoveBehaviour : BaseSteeringBehaviour
{
	public const float TEMP_RUN_SPEED = 5f;

	public const float TEMP_WALK_SPEED = 1.1f;

	private EWorldMoveSpeedType m_SpeedType;

	private float m_SpeedValue;

	private bool m_HaveInitSpeed;

	private float m_TargetSpeed;

	protected override void OnInit(VarList varList = null)
	{
		m_SpeedType = (EWorldMoveSpeedType)varList.GetInt(0);
		m_SpeedValue = varList.GetFloat(1);
	}

	protected override void OnUpdate(UnitMoveState moveState, float deltaTime)
	{
		moveState.TargetSpeed = m_TargetSpeed;
		if (m_SpeedType == EWorldMoveSpeedType.Custom)
		{
			moveState.MoveSpeedType = ((!(m_TargetSpeed <= 1.1f)) ? EWorldMoveSpeedType.Run : EWorldMoveSpeedType.Walk);
		}
		else
		{
			moveState.MoveSpeedType = m_SpeedType;
		}
	}

	protected override void OnStart()
	{
		if (m_Owner is WorldNpc owner)
		{
			InitSpeedForNpc(owner);
		}
		else
		{
			InitSpeed();
		}
	}

	protected override void OnStop()
	{
		m_HaveInitSpeed = false;
		m_TargetSpeed = 0f;
	}

	private void InitSpeed()
	{
		if (!m_HaveInitSpeed)
		{
			m_HaveInitSpeed = true;
			if (m_SpeedType == EWorldMoveSpeedType.Run)
			{
				m_TargetSpeed = 5f;
			}
			else if (m_SpeedType == EWorldMoveSpeedType.Walk)
			{
				m_TargetSpeed = 1.1f;
			}
			else
			{
				m_TargetSpeed = m_SpeedValue;
			}
		}
	}

	private void InitSpeedForNpc(WorldNpc owner)
	{
		if (!m_HaveInitSpeed)
		{
			m_HaveInitSpeed = true;
			float num = 1f;
			if (owner.TryGetScale(out var scale))
			{
				num = scale.x;
			}
			if (m_SpeedType == EWorldMoveSpeedType.Run)
			{
				m_TargetSpeed = owner.RunSpeed * num;
			}
			else if (m_SpeedType == EWorldMoveSpeedType.Walk)
			{
				m_TargetSpeed = owner.WalkSpeed * num;
			}
			else
			{
				m_TargetSpeed = m_SpeedValue;
			}
		}
	}
}
