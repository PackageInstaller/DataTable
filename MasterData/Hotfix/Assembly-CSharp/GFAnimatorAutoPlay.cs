using UnityEngine;

[RequireComponent(typeof(Animator))]
public class GFAnimatorAutoPlay : MonoBehaviour
{
	public string AutoPlayClipOnEnable;

	private static int CHHPJELHABB;

	private Animator IOLNINABNNA;

	private void Awake()
	{
		IOLNINABNNA = gameObject.GetComponent<Animator>();
		CHHPJELHABB = Animator.StringToHash(AutoPlayClipOnEnable);
	}

	private void OnEnable()
	{
		AnimatorControllerParameter[] parameters = IOLNINABNNA.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			if (animatorControllerParameter.name.Equals(AutoPlayClipOnEnable))
			{
				switch (animatorControllerParameter.type)
				{
				case AnimatorControllerParameterType.Trigger:
					IOLNINABNNA.ResetTrigger(CHHPJELHABB);
					IOLNINABNNA.SetTrigger(CHHPJELHABB);
					break;
				}
				IOLNINABNNA.Play(0, -1, 0f);
				break;
			}
		}
	}

	public GFAnimatorAutoPlay()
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
