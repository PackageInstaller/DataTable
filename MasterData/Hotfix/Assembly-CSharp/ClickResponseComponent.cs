using UnityEngine;
using UnityEngine.UI;

public class ClickResponseComponent : Graphic, ICanvasRaycastFilter
{
	protected ClickResponseComponent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/!= 53)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		canvasRenderer.cullTransparentMesh = true;
		color = new Color(1f, 1f, 1f, 0f);
	}

	public virtual bool IsRaycastLocationValid(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, HOCCILHDMBC, PKONBMECNDM, out var _))
		{
			return false;
		}
		return true;
	}
}
