using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(Image))]
[RequireComponent(typeof(RectTransform))]
public class DrawBezierCurve : MonoBehaviour
{
	public Image image;

	public RectTransform rectTransform;

	private Material GBHHJDCNCLH;

	private void OnEnable()
	{
		image = GetComponent<Image>();
		GBHHJDCNCLH = new Material(image.material);
		image.material = GBHHJDCNCLH;
		rectTransform = GetComponent<RectTransform>();
	}

	private void Update()
	{
		Vector2 vector = rectTransform.anchoredPosition + rectTransform.rect.min;
		Vector2 vector2 = rectTransform.anchoredPosition + rectTransform.rect.max;
		Vector4 value = new Vector4(vector.x, vector.y, vector2.x, vector2.y);
		GBHHJDCNCLH.SetVector("_AnchorPos", value);
	}

	public DrawBezierCurve()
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
