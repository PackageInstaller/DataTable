using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class YunShanMap3DHeroController : YunShanMap3DNavAgentController
{
	private bool m_isManualMoving;

	public float HeroSpeed;

	public float MinSpeedFactor;

	public float stepSoundInterval = 0.3f;

	private float stepSoundAccTime;

	public bool HaveValidSpeed => m_moveSpeed.sqrMagnitude > MinSpeedFactor * MinSpeedFactor;

	public override bool IsMoving
	{
		get
		{
			if (!base.IsMoving)
			{
				if (m_isManualMoving)
				{
					return HaveValidSpeed;
				}
				return false;
			}
			return true;
		}
	}

	private void Awake()
	{
		Init(m_navMeshAgent);
		Speed = HeroSpeed;
	}

	private void Update()
	{
		if (m_isRunning && IsMoving)
		{
			stepSoundAccTime -= Time.unscaledDeltaTime;
			if (stepSoundAccTime < 0f)
			{
				stepSoundAccTime = stepSoundInterval;
				AudioPlayUtility.Play3DSound("UI_YunHeShan_Foot", gameObject);
			}
		}
	}

	protected new void FixedUpdate()
	{
		if (!m_isRunning)
		{
			return;
		}
		if (m_isManualMoving)
		{
			if (HaveValidSpeed)
			{
				m_navMeshAgent.Move(new Vector3(m_speed * m_moveSpeed.x, 0f, m_speed * m_moveSpeed.y) * Time.fixedUnscaledDeltaTime);
			}
		}
		else
		{
			UpdateNavigation();
		}
	}

	public void StopMove()
	{
		if (m_isManualMoving)
		{
			m_isManualMoving = false;
			stepSoundAccTime = 0f;
			UpdateActorAnim();
		}
	}

	public void StartMove(Vector2 p1)
	{
		if (m_isRunning)
		{
			if (IsNavigation)
			{
				m_navMeshAgent.isStopped = true;
			}
			m_isManualMoving = true;
			m_moveSpeed = p1;
			UpdateActorAnim();
		}
	}

	internal void SetPosition(Vector3 p1)
	{
		m_navMeshAgent.enabled = false;
		m_navMeshAgent.transform.position = p1;
		m_navMeshAgent.enabled = true;
	}

	protected override void OnPause()
	{
		StopMove();
		base.OnPause();
	}
}
