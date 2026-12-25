using UnityEngine;
using UnityEngine.AI;

namespace BlackJack.ProjectU.UI;

public class YunShanMap3DNavAgentController : YunShanMapNavAgentController
{
	protected Transform m_rotateRoot;

	protected GameObject m_actorRoot;

	protected Animator m_actorAnimator;

	public static YunShanMap3DNavAgentController CreateActorController(NavMeshAgent p1)
	{
		YunShanMap3DNavAgentController orAddComponent = p1.gameObject.GetOrAddComponent<YunShanMap3DNavAgentController>();
		orAddComponent.Init(p1);
		return orAddComponent;
	}

	public void SetActorRoot(GameObject p1)
	{
		m_actorRoot = p1;
		if (!(p1 == null))
		{
			if (m_rotateRoot == null)
			{
				GameObject gameObject = new GameObject("RotateRoot");
				m_rotateRoot = gameObject.transform;
				m_rotateRoot.SetParent(p1.transform.parent, worldPositionStays: false);
				m_rotateRoot.localScale = Vector3.one;
				m_rotateRoot.localPosition = Vector3.zero;
			}
			m_actorRoot.transform.SetParent(m_rotateRoot, worldPositionStays: false);
			m_actorAnimator = p1.GetComponent<Animator>();
			if (m_actorAnimator != null)
			{
				m_actorAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
			}
			UpdateActorAnim();
		}
	}

	protected override void OnInit()
	{
	}

	protected override void OnPause()
	{
		base.OnPause();
		if (m_actorAnimator != null)
		{
			m_actorAnimator.enabled = false;
		}
	}

	protected override void OnResume()
	{
		if (m_actorAnimator != null)
		{
			m_actorAnimator.enabled = true;
		}
		base.OnResume();
	}

	protected override void UpdateActorAnim()
	{
		if (!m_isRunning)
		{
			return;
		}
		if (m_rotateRoot != null)
		{
			float num = Vector2.Angle(Vector2.down, m_moveSpeed);
			m_rotateRoot.localRotation = Quaternion.Euler(0f, num * (float)((!(m_moveSpeed.x > 0f)) ? 1 : (-1)), 0f);
		}
		if (m_actorAnimator != null && m_actorAnimator.isActiveAndEnabled)
		{
			if (IsMoving)
			{
				m_actorAnimator.SetBool("IsMoving", value: true);
				m_actorAnimator.SetFloat("SpeedFactor", Mathf.Lerp(0f, 0.8f, m_moveSpeed.magnitude));
			}
			else
			{
				m_actorAnimator.SetBool("IsMoving", value: false);
			}
		}
	}
}
