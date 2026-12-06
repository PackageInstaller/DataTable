using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class FadeInOutImage : MonoBehaviour
{
	[Range(0f, 10f)]
	public float fadein = 1f;

	[Range(0f, 10f)]
	public float fadeout = 1f;

	[Range(0f, 1f)]
	public float startAlpha;

	[Range(0f, 1f)]
	public float endAlpha;

	[Range(0f, 1f)]
	public float maxAlpha = 1f;

	public AnimationCurve curveFadeIn;

	public AnimationCurve curveFadeOut;

	private Image IDDEGFINOOH;

	public void Start()
	{
		IDDEGFINOOH = GetComponent<Image>();
		if (IDDEGFINOOH == null)
		{
			IDDEGFINOOH = gameObject.AddComponent<Image>();
		}
		if (curveFadeIn == null)
		{
			curveFadeIn = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
		}
		if (curveFadeOut == null)
		{
			curveFadeOut = curveFadeIn;
		}
		EKPALGJNNIE();
	}

	private void GINEBGBCENI()
	{
		JFDGPGHLCKL();
	}

	private void JFDGPGHLCKL()
	{
		IDDEGFINOOH.DOFade(endAlpha, fadein).SetEase(curveFadeOut).OnComplete(FIKNKBPHNMI);
	}

	private void EKPALGJNNIE()
	{
		Color color = IDDEGFINOOH.color;
		color.a = startAlpha;
		IDDEGFINOOH.color = color;
		IDDEGFINOOH.DOFade(maxAlpha, fadeout).SetEase(curveFadeIn).OnComplete(GINEBGBCENI);
	}

	private void FIKNKBPHNMI()
	{
		//IL_0003: Invalid comparison between Unknown and F8
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ <= ((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ > (int)(byte)/*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}
}
