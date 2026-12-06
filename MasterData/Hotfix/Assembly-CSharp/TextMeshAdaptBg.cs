using TMPro;
using UnityEngine;

public class TextMeshAdaptBg : MonoBehaviour
{
	public TextMeshPro textMeshPro;

	public SpriteRenderer spriteRenderer;

	public Vector2 renderExpand;

	private RectTransform MJPLACMPPLL;

	private void OnDrawGizmos()
	{
	}

	public TextMeshAdaptBg()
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

	private void Update()
	{
		MHDPHDKEMPK();
	}

	private void MHDPHDKEMPK()
	{
		if (!(textMeshPro == null))
		{
			if (MJPLACMPPLL == null)
			{
				MJPLACMPPLL = textMeshPro.GetComponent<RectTransform>();
			}
			Vector2 renderedValues = textMeshPro.GetRenderedValues();
			spriteRenderer.size = renderedValues + renderExpand;
			float num = MJPLACMPPLL.transform.localPosition.y;
			if (textMeshPro.alignment == TextAlignmentOptions.Bottom)
			{
				num = num - MJPLACMPPLL.sizeDelta.y * 0.5f + renderedValues.y * 0.5f;
			}
			else if (textMeshPro.alignment == TextAlignmentOptions.Top)
			{
				num = num + MJPLACMPPLL.sizeDelta.y * 0.5f - renderedValues.y * 0.5f;
			}
			Vector3 localPosition = spriteRenderer.transform.localPosition;
			localPosition.y = num;
			spriteRenderer.transform.localPosition = localPosition;
		}
	}
}
