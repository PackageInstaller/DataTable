using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.MoveSystem;

public class DynamicChangeDirBehavior : SteeringBehavior
{
	private float m_CurStuckTime;

	private float m_StuckMaxTime = 1f;

	private Vector2 m_StuckMaxTimeRange = new Vector2(1f, 4f);

	private float[] s_ChangeDirAngleArray = new float[3] { -90f, 90f, 180f };

	private float m_ChangeAngleSpeed = 40f;

	private Vector3 m_TargetChangeDir;

	private Vector3 m_StartChangeDir;

	private float m_CheckStuckInternal = 2f;

	private float m_CurCheckTime;

	private Vector3 m_CheckStartPos;

	private Vector3 m_CheckStartDir;

	private float m_DefaultCheckStuckPosDistance = 0.3f;

	private float m_CheckStuckDirDot = 0.8f;

	private float m_MaxDistanceDuringCheckStuck;

	private bool m_IsInStuck;

	private Vector3 m_LastStuckPos;

	private float m_RepeatStuckCheckDistance = 0.3f;

	private int m_PhysicsToken;

	private RaycastHit[] m_PhysicsHits = new RaycastHit[4];

	public override void Init(EntityHandle entity, DoMoveSystem _system)
	{
		base.Init(entity, _system);
		Priority = 1000;
	}

	public override void Decorate(DoMoveState state)
	{
		if (CheckStuck(state))
		{
			UpdateStuck(state);
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		UnRegisterStuckToken();
		m_TargetChangeDir = Vector3.zero;
		m_IsInStuck = false;
		m_CurCheckTime = 0f;
		m_CurStuckTime = 0f;
		m_LastStuckPos = Vector3.zero;
		m_MaxDistanceDuringCheckStuck = 0f;
	}

	private void UpdateStuck(DoMoveState state)
	{
		if (!(m_TargetChangeDir == Vector3.zero) || TryFindTargetDir())
		{
			state.NeedPhysic = true;
			state.TargetDirection = m_TargetChangeDir;
			state.TargetVelocity = m_TargetChangeDir * state.TargetSpeed;
			Vector3 rootTransformOffset = m_entity.GetEntity<AliveEntity>().characterMovement.rootTransformOffset;
			if (rootTransformOffset.x != 0f || rootTransformOffset.z != 0f)
			{
				state.NeedRotateWithRootOffset = true;
			}
		}
	}

	private bool CheckStuck(DoMoveState state)
	{
		float deltaTimeFrame = m_entity.GetEntity<AliveEntity>().deltaTimeFrame;
		if (m_IsInStuck)
		{
			m_CurStuckTime += deltaTimeFrame;
			if (m_CurStuckTime > m_StuckMaxTime)
			{
				m_CurStuckTime = 0f;
				m_IsInStuck = false;
				UnRegisterStuckToken();
			}
		}
		else if (m_CurCheckTime == 0f)
		{
			m_CurCheckTime += deltaTimeFrame;
			m_CheckStartPos = m_entity.GetEntity<AliveEntity>().data.GetPosition();
			m_CheckStartDir = state.TargetDirection;
			m_MaxDistanceDuringCheckStuck = state.TargetSpeed * deltaTimeFrame;
		}
		else
		{
			m_MaxDistanceDuringCheckStuck += state.TargetSpeed * deltaTimeFrame;
			m_CurCheckTime += deltaTimeFrame;
			if (m_CurCheckTime > m_CheckStuckInternal)
			{
				float sqrMagnitude = (m_entity.GetEntity<AliveEntity>().data.GetPosition() - m_CheckStartPos).sqrMagnitude;
				Vector3 targetDirection = state.TargetDirection;
				float checkStuckDistance = GetCheckStuckDistance(m_MaxDistanceDuringCheckStuck);
				if (sqrMagnitude < checkStuckDistance * checkStuckDistance && Vector3.Dot(m_CheckStartDir, targetDirection) > m_CheckStuckDirDot)
				{
					m_IsInStuck = true;
					RegisterStuckToken();
					m_StartChangeDir = targetDirection;
					m_TargetChangeDir = Vector3.zero;
					RefreshStuckMaxTime();
				}
				m_CurCheckTime = 0f;
			}
		}
		return m_IsInStuck;
	}

	private float GetCheckStuckDistance(float maxDistance)
	{
		float num = Mathf.Min(1f, maxDistance * 0.1f);
		return m_DefaultCheckStuckPosDistance * num;
	}

	private void RandomChangDir(Vector3 curDir)
	{
		int num = Random.Range(0, s_ChangeDirAngleArray.Length);
		float y = s_ChangeDirAngleArray[num];
		Quaternion quaternion = Quaternion.Euler(0f, y, 0f);
		m_TargetChangeDir = quaternion * curDir;
	}

	private void RefreshStuckMaxTime()
	{
		Vector3 position = m_entity.GetEntity<AliveEntity>().transform.position;
		if (m_LastStuckPos == Vector3.zero)
		{
			m_StuckMaxTime = m_StuckMaxTimeRange.x;
		}
		else if ((position - m_LastStuckPos).sqrMagnitude < m_RepeatStuckCheckDistance)
		{
			m_StuckMaxTime = Mathf.Clamp(m_StuckMaxTime + 1f, m_StuckMaxTimeRange.x, m_StuckMaxTimeRange.y);
		}
		else
		{
			m_StuckMaxTime = m_StuckMaxTimeRange.x;
		}
		m_LastStuckPos = position;
	}

	private void RegisterStuckToken()
	{
		if (m_PhysicsToken == 0)
		{
			m_PhysicsToken = AzurWorld.RVOMgr.RegisterToken();
		}
	}

	private void UnRegisterStuckToken()
	{
		if (m_PhysicsToken != 0)
		{
			AzurWorld.RVOMgr.UnRegisterToken(m_PhysicsToken);
			m_PhysicsToken = 0;
		}
	}

	private bool TryFindTargetDir()
	{
		if (m_PhysicsToken == 0)
		{
			RegisterStuckToken();
		}
		if (AzurWorld.RVOMgr.TryUseToken(m_PhysicsToken))
		{
			Vector3 origin = m_entity.GetEntity<AliveEntity>().data.GetPosition() + Vector3.up * 0.5f;
			int num = Random.Range(0, s_ChangeDirAngleArray.Length);
			for (int i = 0; i < s_ChangeDirAngleArray.Length; i++)
			{
				int num2 = (num + i) % s_ChangeDirAngleArray.Length;
				float y = s_ChangeDirAngleArray[num2];
				Vector3 vector = Quaternion.Euler(0f, y, 0f) * m_StartChangeDir;
				LayerMask collisionLayers = m_entity.GetEntity<AliveEntity>().characterMovement.collisionLayers;
				if (Physics.RaycastNonAlloc(new Ray(origin, vector), m_PhysicsHits, 3f, collisionLayers) == 0)
				{
					m_TargetChangeDir = vector;
					return true;
				}
			}
		}
		if (m_CurStuckTime > m_StuckMaxTime * 0.5f)
		{
			RandomChangDir(m_StartChangeDir);
			return true;
		}
		return false;
	}
}
