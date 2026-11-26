using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

public class LPolyHitArea : Image
{
	private PolygonCollider2D _polygon;

	private PolygonCollider2D Polygon
	{
		get
		{
			if (_polygon == null)
			{
				_polygon = GetComponent<PolygonCollider2D>();
			}
			return _polygon;
		}
	}

	public override bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
	{
		RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransform, screenPoint, eventCamera, out var worldPoint);
		return Polygon.OverlapPoint(worldPoint);
	}
}
