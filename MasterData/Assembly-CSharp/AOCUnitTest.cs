using UnityEngine;

public class AOCUnitTest : MonoBehaviour
{
	protected Animator m_animator;

	protected AnimatorOverrideController m_animatorOverrideController;

	public AnimationClip[] m_onHitAnimationClips;

	public AnimationClip[] m_onHitBlockAnimationClips;

	protected void Start()
	{
		m_animator = GetComponent<Animator>();
		m_animatorOverrideController = new AnimatorOverrideController(m_animator.runtimeAnimatorController);
		m_animator.runtimeAnimatorController = m_animatorOverrideController;
	}

	protected void Update()
	{
		if (Input.GetKeyDown(KeyCode.H))
		{
			m_animatorOverrideController.set_Item("DummyCombatOnHit", m_onHitAnimationClips[0]);
			m_animator.Play("Combat_OnHit", 0, 0f);
		}
		if (Input.GetKeyDown(KeyCode.D))
		{
			m_animatorOverrideController.set_Item("DummyCombatOnHitBlock", m_onHitBlockAnimationClips[0]);
			m_animator.Play("Combat_OnHitBlock", 0, 0f);
		}
	}
}
