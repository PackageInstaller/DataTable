using CSnap.Gameplay;
using CustomGamePlay;
using KinematicCharacterController;
using UnityEngine;
using UnityEngine.AI;

namespace CSnap.Core;

public class NavMeshCharacterKCC : MonoBehaviour
{
	private KinematicCharacterMotor m_KCMotor;

	private NavMeshAgent m_Agent;

	private static NavMeshPath m_Path;

	private TPSBasePawnEntityActor m_EntityActor;

	private INavigationAgent m_navigation;

	private bool IsKccNavMeshTickable { get; set; }

	public NavMeshAgent Agent => m_Agent;

	public KinematicCharacterMotor KCMotor => m_KCMotor;

	public void SetKccNavMeshTickable(bool tickable)
	{
		if (IsKccNavMeshTickable != tickable)
		{
			IsKccNavMeshTickable = tickable;
		}
	}

	private void Awake()
	{
		CacheComponents();
		if (m_Path == null)
		{
			m_Path = new NavMeshPath();
		}
	}

	public virtual bool MoveToDestination(Vector3 destination, Vector3 gravityDirection, NavMeshPathStatus targetStatus = NavMeshPathStatus.PathComplete)
	{
		Vector3 planeNormal = -gravityDirection;
		Vector3 vector = Vector3.ProjectOnPlane(destination - Agent.transform.position, planeNormal);
		bool flag = false;
		if (vector.sqrMagnitude > Agent.stoppingDistance * Agent.stoppingDistance)
		{
			flag = Agent.SetDestination(destination);
			flag = Agent.CalculatePath(destination, m_Path);
			_ = m_Path.status;
			flag = m_Path.status == NavMeshPathStatus.PathComplete || m_Path.status == targetStatus;
			if (flag)
			{
				Agent.SetPath(m_Path);
			}
		}
		return flag;
	}

	protected virtual void CacheComponents()
	{
		m_Agent = GetComponent<NavMeshAgent>();
		m_KCMotor = GetComponent<KinematicCharacterMotor>();
		m_EntityActor = GetComponent<TPSBasePawnEntityActor>();
		m_navigation = m_EntityActor as INavigationAgent;
	}

	private void LateUpdate()
	{
		SyncNavMeshAgent();
	}

	protected virtual void SyncNavMeshAgent()
	{
		Vector3 position = transform.position;
		position.y = Agent.nextPosition.y;
		Agent.nextPosition = position;
		Vector3 vector = position - Agent.nextPosition;
		vector.y = 0f;
		if (vector.sqrMagnitude > 0.25f && m_navigation != null && m_navigation.SamplePosition(position.ToFloat3(), out var samplePosition))
		{
			m_navigation.WarpHorizontal(samplePosition);
		}
	}
}
