using UnityEngine;

internal class SequenceSpriteEffect : MonoBehaviour
{
	public Animator animator;

	public string animName;

	private void OnDestroy()
	{
		animator = null;
	}

	private void OnEnable()
	{
		if (animator != null && animator.runtimeAnimatorController != null)
		{
			animator.Play(animName);
		}
	}

	public void GDCPEHMNCNP()
	{
	}

	public SequenceSpriteEffect()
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
