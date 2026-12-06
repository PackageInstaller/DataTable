using UnityEngine;

namespace SkillTimeline;

public class EffectAnimatorCtrl : MonoBehaviour
{
	public Animator[] Animators;

	public EffectAnimatorCtrl()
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

	public void COOOPGPBEHD()
	{
		if (Animators != null)
		{
			Animator[] animators = Animators;
			for (int i = 0; i < animators.Length; i++)
			{
				animators[i].Update(0f);
			}
		}
	}

	public void OHNDIJGGFKB()
	{
		Animators = GetComponentsInChildren<Animator>();
	}
}
