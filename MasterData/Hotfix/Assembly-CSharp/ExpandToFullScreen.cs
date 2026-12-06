using UnityEngine;

public class ExpandToFullScreen : MonoBehaviour
{
	private RectTransform ECKKFNNPDFE;

	private RectTransform AJCPPGBMDJO
	{
		get
		{
			if (ECKKFNNPDFE == null)
			{
				ECKKFNNPDFE = transform as RectTransform;
			}
			return ECKKFNNPDFE;
		}
	}

	public ExpandToFullScreen()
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

	private void OnEnable()
	{
		Canvas componentInParent = GetComponentInParent<Canvas>();
		if (!(componentInParent == null))
		{
			componentInParent = componentInParent.rootCanvas;
			Rect rect = ((RectTransform)componentInParent.transform).rect;
			float width = rect.width;
			float height = rect.height;
			AJCPPGBMDJO.pivot = new Vector2(0.5f, 0.5f);
			AJCPPGBMDJO.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
			AJCPPGBMDJO.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
			AJCPPGBMDJO.position = componentInParent.transform.position;
		}
	}
}
