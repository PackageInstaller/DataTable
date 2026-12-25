using UnityEngine;

public class TestAC : MonoBehaviour
{
	public AnimationClip m_animationClip1;

	public AnimationClip m_animationClip2;

	protected Animator m_animator;

	protected AnimatorOverrideController m_animatorOverrideController;

	protected string m_currentClipName;

	protected void Start()
	{
		m_animator = GetComponent<Animator>();
		m_animatorOverrideController = new AnimatorOverrideController(m_animator.runtimeAnimatorController);
		m_animator.runtimeAnimatorController = m_animatorOverrideController;
	}

	protected void Update()
	{
		if (Input.GetKeyDown(KeyCode.Q))
		{
			m_animatorOverrideController.set_Item("OnTestHit", m_animationClip1);
			m_animator.Play("AOC_Idle", 0, 0f);
		}
		if (Input.GetKeyDown(KeyCode.A))
		{
			m_animatorOverrideController.set_Item("OnTestHit", m_animationClip2);
			m_animator.Play("AOC_Idle", 0, 0f);
		}
		if (Input.GetKeyDown(KeyCode.S))
		{
			m_animator.SetBool("Death", !m_animator.GetBool("Death"));
		}
	}
}
