using UnityEngine;
using UnityEngine.AI;

namespace BlackJack.ProjectU.UI;

public class YunShanMap2DNavAgentController : YunShanMapNavAgentController
{
	private static class DirectionIndex
	{
		public const int Down = 0;

		public const int Up = 1;

		public const int LeftUp = 2;

		public const int RightUp = 3;

		public const int Left = 4;

		public const int Right = 5;

		public const int LeftDown = 6;

		public const int RightDown = 7;
	}

	private static readonly int[] IdleStateNameHash = new int[8]
	{
		Animator.StringToHash("idle_down"),
		Animator.StringToHash("idle_up"),
		Animator.StringToHash("idle_left_up"),
		Animator.StringToHash("idle_right_up"),
		Animator.StringToHash("idle_left"),
		Animator.StringToHash("idle_right"),
		Animator.StringToHash("idle_left_down"),
		Animator.StringToHash("idle_right_down")
	};

	private static readonly int[] MoveStateNameHash = new int[8]
	{
		Animator.StringToHash("move_down"),
		Animator.StringToHash("move_up"),
		Animator.StringToHash("move_left_up"),
		Animator.StringToHash("move_right_up"),
		Animator.StringToHash("move_left"),
		Animator.StringToHash("move_right"),
		Animator.StringToHash("move_left_down"),
		Animator.StringToHash("move_right_down")
	};

	public Animator m_actorAnimator;

	public static YunShanMap2DNavAgentController CreateActorController(NavMeshAgent p1)
	{
		YunShanMap2DNavAgentController orAddComponent = p1.gameObject.GetOrAddComponent<YunShanMap2DNavAgentController>();
		orAddComponent.Init(p1);
		return orAddComponent;
	}

	public void SetActorAnimator(Animator p1)
	{
		m_actorAnimator = p1;
	}

	protected override void OnInit()
	{
		if (m_actorAnimator != null)
		{
			m_actorAnimator.updateMode = AnimatorUpdateMode.UnscaledTime;
		}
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
		if (m_isRunning && !(m_actorAnimator == null) && m_actorAnimator.isActiveAndEnabled)
		{
			int num = 0;
			float num2 = Vector2.Angle(Vector2.up, m_moveSpeed);
			if (num2 <= 22.5f)
			{
				num = 1;
			}
			else if (num2 < 67.5f)
			{
				num = ((m_moveSpeed.x < 0f) ? 2 : 3);
			}
			else if (num2 <= 112.5f)
			{
				num = ((m_moveSpeed.x < 0f) ? 4 : 5);
			}
			else if (num2 < 157.5f)
			{
				num = ((m_moveSpeed.x < 0f) ? 6 : 7);
			}
			m_actorAnimator.Play(IsMoving ? MoveStateNameHash[num] : IdleStateNameHash[num]);
		}
	}
}
