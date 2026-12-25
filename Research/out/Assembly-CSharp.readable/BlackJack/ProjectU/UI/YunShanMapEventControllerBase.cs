using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.AI;

namespace BlackJack.ProjectU.UI;

public abstract class YunShanMapEventControllerBase : MonoBehaviour
{
	private const float ChaseStopDistance = 1f;

	private const float RestartChaseDistance = 2f;

	private const float NavigateToTargetInterval = 0.5f;

	private const float ChangeWayPointDistance = 0.1f;

	protected const float BubbleShowBufferDistance = 1f;

	protected const float ActorShowBufferDistance = 1f;

	protected const float EventShowBufferDistance = 1f;

	protected YunShanMapEventDescBase m_desc;

	protected YunShanMapNavAgentController m_navAgentCtrl;

	private int m_wayPointIndex;

	private Transform m_chasingTarget;

	private float m_lastToTargetTime;

	private CommonUIStateController m_bubbleStateCtrl;

	protected float m_actorShowRange;

	public bool IsRunning { get; private set; }

	public bool IsActive { get; set; }

	public bool IsEnable { get; private set; }

	public bool IsBubbleEnable { get; private set; }

	public int EventId => m_desc.ConfigId;

	public bool IsAutoTrigger => m_desc.IsAutoTrigger;

	public float AutoTriggerCooldown => m_desc.AutoTriggerCooldown;

	public bool IsChasing => m_chasingTarget != null;

	public Vector3 Position
	{
		get
		{
			if (!(m_navAgentCtrl != null))
			{
				if (!m_desc.m_showActorRoot)
				{
					return transform.position;
				}
				return m_desc.m_showActorRoot.position;
			}
			return m_navAgentCtrl.Position;
		}
	}

	private Vector3 TargetPosition
	{
		get
		{
			if (!(m_chasingTarget != null))
			{
				return WayPointPosition;
			}
			return m_chasingTarget.position;
		}
	}

	private Vector3 WayPointPosition => m_desc.WayPointArray.get_Item((m_wayPointIndex < 0) ? (-m_wayPointIndex) : m_wayPointIndex).position;

	protected void Init(YunShanMapEventDescBase p1)
	{
		m_desc = p1;
		if (m_desc.IsMovable && p1.m_navAgent != null)
		{
			if (m_desc.WayPointArray.Count == 0)
			{
				GameObject gameObject = new GameObject("StayPoint");
				gameObject.transform.SetParent(p1.m_navAgent.transform.parent);
				gameObject.transform.localPosition = p1.m_navAgent.transform.localPosition;
				m_desc.WayPointArray.Add(gameObject.transform);
			}
			m_navAgentCtrl = CreateNavAgentController();
			m_navAgentCtrl.Speed = m_desc.Speed;
			p1.m_navAgent.obstacleAvoidanceType = ObstacleAvoidanceType.LowQualityObstacleAvoidance;
		}
		EnableEvent(p1: false, p2: true);
		IsRunning = true;
		OnInit();
		m_bubbleStateCtrl = null;
		if (m_desc.m_bubbleDummy != null)
		{
			m_bubbleStateCtrl = m_desc.m_bubbleDummy.GetComponentInChildren<CommonUIStateController>(includeInactive: true);
		}
		if (m_bubbleStateCtrl != null && m_bubbleStateCtrl.AnimationController != null)
		{
			m_bubbleStateCtrl.AnimationController.updateMode = AnimatorUpdateMode.UnscaledTime;
		}
		m_actorShowRange = GetActorShowRange();
	}

	protected abstract void OnInit();

	protected abstract YunShanMapNavAgentController CreateNavAgentController();

	public void Tick()
	{
		if (m_navAgentCtrl != null && IsRunning && m_navAgentCtrl.isActiveAndEnabled)
		{
			Vector3 targetPosition = TargetPosition;
			float num = YunShanUIUtility.Distance(targetPosition, m_navAgentCtrl.Position);
			if (m_chasingTarget != null)
			{
				if (m_navAgentCtrl.IsNavigation)
				{
					if (num < 1f)
					{
						m_navAgentCtrl.StopNavigation();
					}
					else if (num > m_desc.LostRange)
					{
						StopChase();
					}
					else
					{
						NavigateToTarget(p1: false);
					}
				}
				else if (num > 2f)
				{
					NavigateToTarget(p1: false);
				}
			}
			else if (num < 0.1f)
			{
				GotoNextWayPoint();
			}
			else if (!m_navAgentCtrl.IsMoving)
			{
				m_navAgentCtrl.StartNavigation(targetPosition);
			}
		}
		OnTick();
	}

	protected virtual void OnTick()
	{
	}

	public bool TryChaseTarget(Transform p1)
	{
		if (!IsRunning)
		{
			return false;
		}
		if (m_chasingTarget != null)
		{
			return false;
		}
		if (YunShanUIUtility.Distance(p1.position, Position) > m_desc.ChaseRange)
		{
			return false;
		}
		ChaseTarget(p1);
		return true;
	}

	public void TryEnableEvent(Transform p1)
	{
		float num = YunShanUIUtility.Distance(p1.position, Position);
		EnableEvent(num < m_actorShowRange);
		if (IsEnable)
		{
			if (m_bubbleStateCtrl != null)
			{
				if (num < m_desc.BubbleShowRange)
				{
					EnableBubble(p1: true);
				}
				else if (num > m_desc.BubbleShowRange + 1f)
				{
					EnableBubble(p1: false);
				}
			}
			float num2 = m_desc.ActorShowRange + 1f - num;
			SetActorAlpha(Mathf.Clamp01(num2 / 1f));
		}
		OnCheckForDistance(num);
	}

	protected virtual void OnCheckForDistance(float p1)
	{
	}

	protected virtual float GetActorShowRange()
	{
		return Mathf.Max(m_desc.BubbleShowRange + 1f, m_desc.ActorShowRange + 1f) + 1f;
	}

	public void UpdateActive()
	{
		IsActive = CheckIsActive();
	}

	public abstract bool CheckIsActive();

	public void Pause()
	{
		if (IsRunning)
		{
			IsRunning = false;
			if (m_navAgentCtrl != null)
			{
				m_navAgentCtrl.Pause();
			}
		}
	}

	public void Resume()
	{
		if (!IsRunning)
		{
			IsRunning = true;
			if (m_navAgentCtrl != null)
			{
				m_navAgentCtrl.Resume();
			}
		}
	}

	public bool CheckHeroIsInAutoTriggerCollider(Vector3 p1)
	{
		if (m_desc == null || m_desc.AutoTriggerCollider == null)
		{
			return false;
		}
		return m_desc.AutoTriggerCollider.ClosestPoint(p1) == p1;
	}

	private void GotoNextWayPoint()
	{
		if (m_desc.WayPointArray.Count == 1)
		{
			m_navAgentCtrl.StopNavigation();
			return;
		}
		m_wayPointIndex++;
		if (m_wayPointIndex >= m_desc.WayPointArray.Count)
		{
			if (m_desc.Type == EventActorType.PingPong)
			{
				m_wayPointIndex = 2 - m_desc.WayPointArray.Count;
			}
			else
			{
				m_wayPointIndex %= m_desc.WayPointArray.Count;
			}
		}
		m_navAgentCtrl.StartNavigation(TargetPosition);
	}

	private void ChaseTarget(Transform p1)
	{
		if (!(m_navAgentCtrl == null))
		{
			m_chasingTarget = p1;
			NavigateToTarget(p1: true);
			m_lastToTargetTime = Time.realtimeSinceStartup;
			m_navAgentCtrl.StartNavigation(TargetPosition);
		}
	}

	private void StopChase()
	{
		if (!(m_navAgentCtrl == null))
		{
			m_chasingTarget = null;
			m_navAgentCtrl.StartNavigation(TargetPosition);
		}
	}

	private void NavigateToTarget(bool p1)
	{
		if (p1 || !(m_lastToTargetTime + 0.5f > Time.realtimeSinceStartup))
		{
			m_lastToTargetTime = Time.realtimeSinceStartup;
			m_navAgentCtrl.StartNavigation(TargetPosition);
		}
	}

	private void EnableBubble(bool p1, bool p2 = false)
	{
		if (IsBubbleEnable != p1 || p2)
		{
			IsBubbleEnable = p1;
			if (m_bubbleStateCtrl != null)
			{
				m_bubbleStateCtrl.SetToUIStateExtra(IsBubbleEnable ? "Show" : "Close");
			}
		}
	}

	protected virtual void SetActorAlpha(float p1)
	{
		if (m_desc.SpriteRendererArray == null)
		{
			return;
		}
		foreach (SpriteRenderer item in m_desc.SpriteRendererArray)
		{
			if (!(item == null))
			{
				Color color = item.color;
				color.a = p1;
				item.color = color;
			}
		}
	}

	private void EnableEvent(bool p1, bool p2 = false)
	{
		if (IsEnable != p1 || p2)
		{
			IsEnable = p1;
			if (!(m_desc.m_showActorRoot == null))
			{
				m_desc.m_showActorRoot.SetActiveSafely(IsEnable);
				m_bubbleStateCtrl.SetActiveSafely(p2: false);
			}
		}
	}
}
