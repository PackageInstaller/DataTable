using GPUSkinInstancing;
using UnityEngine;

public class AnimatorSwitch : MonoBehaviour
{
	[SerializeField]
	private Animator m_Animator;

	[SerializeField]
	private GPUSkinInstancingPreview m_GPUSkinControl;

	[Range(0f, 0.9f)]
	public float animFadeTime;

	private bool m_IsGpuSkin;

	public void Switch()
	{
		m_IsGpuSkin = !m_IsGpuSkin;
		if (m_IsGpuSkin)
		{
			AnimatorStateInfo currentAnimatorStateInfo = m_Animator.GetCurrentAnimatorStateInfo(0);
			AnimatorStateInfo nextAnimatorStateInfo = m_Animator.GetNextAnimatorStateInfo(0);
			AnimatorClipInfo animatorClipInfo = m_Animator.GetCurrentAnimatorClipInfo(0)[0];
			AnimatorClipInfo[] nextAnimatorClipInfo = m_Animator.GetNextAnimatorClipInfo(0);
			string text = animatorClipInfo.clip.name;
			string text2 = "";
			if (nextAnimatorClipInfo != null && nextAnimatorClipInfo.Length != 0)
			{
				text2 = nextAnimatorClipInfo[0].clip.name;
			}
			m_GPUSkinControl.gameObject.SetActive(value: true);
			if (text2 == "")
			{
				m_GPUSkinControl.PlayAnimation(text, currentAnimatorStateInfo.normalizedTime);
			}
			else
			{
				AnimatorTransitionInfo animatorTransitionInfo = m_Animator.GetAnimatorTransitionInfo(0);
				m_GPUSkinControl.PlayAnimationFading(text, currentAnimatorStateInfo.normalizedTime, text2, nextAnimatorStateInfo.normalizedTime, animatorTransitionInfo.duration);
			}
			m_Animator.gameObject.SetActive(value: false);
		}
		else
		{
			m_Animator.gameObject.SetActive(value: true);
			m_GPUSkinControl.gameObject.SetActive(value: false);
			m_GPUSkinControl.GetAnimationProcess(out var animName, out var normalizeProcess);
			m_Animator.Play(animName, 0, normalizeProcess);
		}
	}

	public void Run()
	{
		if (m_IsGpuSkin)
		{
			m_GPUSkinControl.PlayAnimation("Run", 0f, animFadeTime);
		}
		else
		{
			m_Animator.Play("Run", 0);
		}
	}

	public void Break()
	{
		if (m_IsGpuSkin)
		{
			m_GPUSkinControl.PlayAnimation("Break", 0f, animFadeTime);
		}
		else
		{
			m_Animator.Play("Break", 0);
		}
	}

	public void Strike()
	{
		if (m_IsGpuSkin)
		{
			m_GPUSkinControl.PlayAnimation("Strike_Loop", 0f, animFadeTime);
		}
		else
		{
			m_Animator.Play("Strike_Loop", 0);
		}
	}
}
