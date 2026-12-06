using UnityEngine;

public class AnimationKeyFrameEvent : MonoBehaviour
{
	public delegate void CAOFEJOKEMM(string ACCGGGPIHAM);

	public CAOFEJOKEMM onAnimationEvent;

	private Animator IOLNINABNNA;

	public Animator JODIKCJCEIP
	{
		get
		{
			if (IOLNINABNNA == null)
			{
				IOLNINABNNA = gameObject.GetComponent<Animator>();
			}
			return IOLNINABNNA;
		}
	}

	public void OnKeyFrameEvent(string key)
	{
		if (onAnimationEvent != null)
		{
			onAnimationEvent(key);
		}
	}

	public AnimationKeyFrameEvent()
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
