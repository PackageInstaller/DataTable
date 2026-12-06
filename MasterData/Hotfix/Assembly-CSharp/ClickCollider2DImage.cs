using UnityEngine;
using UnityEngine.UI;

public class ClickCollider2DImage : Image
{
	private PolygonCollider2D KDPBIMKKADL;

	private PolygonCollider2D PHBEHPPIOLE
	{
		get
		{
			if (KDPBIMKKADL == null)
			{
				KDPBIMKKADL = GetComponent<PolygonCollider2D>();
			}
			return KDPBIMKKADL;
		}
	}

	public override bool IsRaycastLocationValid(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (PHBEHPPIOLE != null)
		{
			RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransform, HOCCILHDMBC, PKONBMECNDM, out var worldPoint);
			return PHBEHPPIOLE.OverlapPoint(worldPoint);
		}
		return base.IsRaycastLocationValid(HOCCILHDMBC, PKONBMECNDM);
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		canvasRenderer.cullTransparentMesh = true;
		color = new Color(1f, 1f, 1f, 0f);
	}
}
