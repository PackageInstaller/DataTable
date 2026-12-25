using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaLiBaiNavgentAI : YunShanMap3DNavAgentController
{
	private float currentSmoothTime = 0.2f;

	private float m_currentAnimSpeed;

	private float m_moveInterval;

	public float m_minSpeed = 0.5f;

	public float m_maxSpeed = 2f;

	public int m_standMinTime = 2;

	public int m_standMaxTime = 8;

	public List<GameObject> m_wayPoints = new List<GameObject>();

	protected void Start()
	{
	}

	public void SetUpNavAgent()
	{
		if (null == m_navMeshAgent)
		{
			m_navMeshAgent = GetComponent<NavMeshAgent>();
		}
		Animator componentInChildren = transform.GetComponentInChildren<Animator>();
		if (null == m_navMeshAgent || null == componentInChildren)
		{
			Debug.LogError("UnRealSeaLiBaiNavgentAI Start error: no NavMeshAgent or Animator");
			return;
		}
		m_navMeshAgent.avoidancePriority = Random.Range(0, 90);
		m_navMeshAgent.angularSpeed = Random.Range(120f, 300f);
		m_navMeshAgent.stoppingDistance = 0.15f;
		Init(m_navMeshAgent);
		m_navMeshAgent.updateRotation = true;
		m_moveInterval = Random.Range(1, 5);
		SetActorRoot(componentInChildren.gameObject);
	}

	protected void Update()
	{
		if (m_wayPoints.Count != 0 && m_isRunning && !IsNavigation && !IsMoving)
		{
			if (m_moveInterval > 0f)
			{
				m_moveInterval -= Time.deltaTime;
				return;
			}
			m_moveInterval = Random.Range(m_standMinTime, m_standMaxTime);
			GameObject gameObject = m_wayPoints.get_Item(Random.Range(0, m_wayPoints.Count));
			Speed = Random.Range(m_minSpeed, m_maxSpeed);
			StartNavigation(gameObject.transform.position);
		}
	}

	protected override void UpdateActorAnim()
	{
		if (m_isRunning && m_actorAnimator != null && m_actorAnimator.isActiveAndEnabled)
		{
			if (IsMoving)
			{
				float currentVelocity = 0f;
				m_currentAnimSpeed = Mathf.SmoothDamp(m_currentAnimSpeed, m_navMeshAgent.velocity.magnitude, ref currentVelocity, currentSmoothTime);
			}
			else
			{
				m_currentAnimSpeed = 0f;
			}
			float num = m_currentAnimSpeed;
			if (num > 0.5f)
			{
				num *= 0.6f;
				num = Mathf.Clamp(num, 0.5f, 1f);
			}
			m_actorAnimator.SetFloat("Speed", num);
		}
	}
}
