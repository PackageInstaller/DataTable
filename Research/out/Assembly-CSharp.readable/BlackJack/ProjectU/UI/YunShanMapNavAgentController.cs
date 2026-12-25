using UnityEngine;
using UnityEngine.AI;

namespace BlackJack.ProjectU.UI;

public abstract class YunShanMapNavAgentController : MonoBehaviour
{
	public NavMeshAgent m_navMeshAgent;

	protected Vector2 m_moveSpeed;

	protected bool m_isNavigationMoving;

	private Vector3 m_navigationTarget;

	protected float m_speed = 1f;

	protected bool m_isRunning;

	public Vector3 Position => m_navMeshAgent.transform.position;

	public float Speed
	{
		set
		{
			m_speed = value;
		}
	}

	public bool IsNavigation
	{
		get
		{
			if (m_navMeshAgent.hasPath)
			{
				return !m_navMeshAgent.isStopped;
			}
			return false;
		}
	}

	public virtual bool IsMoving => m_isNavigationMoving;

	protected void Init(NavMeshAgent p1)
	{
		m_navMeshAgent = p1;
		if (m_navMeshAgent != null)
		{
			m_navMeshAgent.autoBraking = true;
			m_navMeshAgent.updateRotation = false;
			if (m_navMeshAgent.isActiveAndEnabled)
			{
				m_navMeshAgent.isStopped = true;
			}
		}
		OnInit();
		m_isRunning = true;
	}

	protected abstract void OnInit();

	protected void FixedUpdate()
	{
		if (m_isRunning)
		{
			UpdateNavigation();
		}
	}

	protected void UpdateNavigation()
	{
		if (IsNavigation)
		{
			m_isNavigationMoving = IsNavigation;
			Vector3 normalized = (m_navMeshAgent.steeringTarget - m_navMeshAgent.transform.position).normalized;
			m_moveSpeed.x = normalized.x;
			m_moveSpeed.y = normalized.z;
			UpdateActorAnim();
		}
		else if (m_isNavigationMoving)
		{
			m_isNavigationMoving = false;
			Vector3 vector = m_navigationTarget - m_navMeshAgent.destination;
			vector.y = 0f;
			if ((double)vector.sqrMagnitude > 1E-06)
			{
				m_moveSpeed.x = vector.x;
				m_moveSpeed.y = vector.z;
			}
			UpdateActorAnim();
		}
	}

	public void StartNavigation(Vector3 p1)
	{
		if (!(m_navMeshAgent == null))
		{
			m_navigationTarget = p1;
			m_navMeshAgent.speed = m_speed / Time.timeScale;
			m_navMeshAgent.SetDestination(m_navigationTarget);
			m_navMeshAgent.isStopped = false;
		}
	}

	public void StopNavigation()
	{
		if (!(m_navMeshAgent == null))
		{
			m_navMeshAgent.isStopped = true;
			UpdateActorAnim();
		}
	}

	public void Pause()
	{
		if (m_isRunning)
		{
			m_isRunning = false;
			OnPause();
		}
	}

	public void Resume()
	{
		if (!m_isRunning)
		{
			m_isRunning = true;
			OnResume();
		}
	}

	protected virtual void OnPause()
	{
		StopNavigation();
	}

	protected virtual void OnResume()
	{
		UpdateActorAnim();
	}

	protected abstract void UpdateActorAnim();
}
