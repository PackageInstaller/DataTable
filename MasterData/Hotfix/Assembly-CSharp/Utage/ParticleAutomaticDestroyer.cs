using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/Effect/ParticleAutomaticDestroyer")]
public class ParticleAutomaticDestroyer : MonoBehaviour
{
	private bool isPlalyed;

	private void Update()
	{
		if (CheckPlaying())
		{
			isPlalyed = true;
		}
		else if (isPlalyed)
		{
			Object.Destroy(gameObject);
		}
	}

	private bool CheckPlaying()
	{
		ParticleSystem[] componentsInChildren = GetComponentsInChildren<ParticleSystem>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].isPlaying)
			{
				return true;
			}
		}
		Animator[] componentsInChildren2 = GetComponentsInChildren<Animator>(includeInactive: true);
		foreach (Animator animator in componentsInChildren2)
		{
			if (IsAnimatorPlaying(animator))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsAnimatorPlaying(Animator animator)
	{
		if (animator == null || !animator.isActiveAndEnabled || animator.runtimeAnimatorController == null)
		{
			return false;
		}
		for (int i = 0; i < animator.layerCount; i++)
		{
			if (animator.IsInTransition(i))
			{
				return true;
			}
			AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(i);
			if (currentAnimatorStateInfo.loop)
			{
				return true;
			}
			if (currentAnimatorStateInfo.normalizedTime < 1f)
			{
				return true;
			}
		}
		return false;
	}

	public ParticleAutomaticDestroyer()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
