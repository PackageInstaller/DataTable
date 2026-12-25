using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TaiWuMapViewportComponent : TaiWuMapComponentBase
{
	public void SyncScrollContentSize()
	{
		if (Owner == null || Owner.MapScrollContent == null)
		{
			return;
		}
		TaiWuMapLoadedRuntime taiWuMapLoadedRuntime = Owner.GetMapComponent<TaiWuMapLoaderComponent>()?.GetLoadedRuntime(Owner.CurrentMapId);
		if (taiWuMapLoadedRuntime == null || taiWuMapLoadedRuntime.LoadedRect == null)
		{
			return;
		}
		Vector2 size = taiWuMapLoadedRuntime.LoadedRect.rect.size;
		if (!(size.x <= 0f) && !(size.y <= 0f))
		{
			if (Owner.MapScrollRect != null)
			{
				Owner.MapScrollRect.StopMovement();
			}
			Owner.MapScrollContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size.x);
			Owner.MapScrollContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size.y);
			LayoutRebuilder.ForceRebuildLayoutImmediate(Owner.MapScrollContent);
		}
	}

	public bool FocusGrid(int p1, int p2)
	{
		if (Owner == null)
		{
			return false;
		}
		TaiWuMapGridComponent mapComponent = Owner.GetMapComponent<TaiWuMapGridComponent>();
		if (mapComponent == null)
		{
			return false;
		}
		if (!mapComponent.TryGetGridWorldPosition(p1, p2, out var p3))
		{
			return false;
		}
		return FocusWorldPosition(p3);
	}

	public bool FocusWorldPosition(Vector3 p1)
	{
		if (Owner == null || Owner.MapScrollContent == null || Owner.MapScrollRect == null || Owner.MapViewport == null)
		{
			return false;
		}
		RectTransform mapViewport = Owner.MapViewport;
		Vector3 vector = mapViewport.InverseTransformPoint(p1);
		Vector2 vector2 = new Vector2(vector.x - mapViewport.rect.center.x, vector.y - mapViewport.rect.center.y);
		Vector2 p2 = Owner.MapScrollContent.anchoredPosition - vector2;
		Owner.MapScrollRect.StopMovement();
		Owner.MapScrollRect.velocity = Vector2.zero;
		Owner.MapScrollContent.anchoredPosition = ClampContentPosition(Owner.MapScrollContent, mapViewport, p2);
		return true;
	}

	public Vector2 MoveScrollContentBy(Vector2 p1)
	{
		if (Owner == null || Owner.MapScrollContent == null || Owner.MapViewport == null)
		{
			return Vector2.zero;
		}
		Vector2 anchoredPosition = Owner.MapScrollContent.anchoredPosition;
		Vector2 p2 = anchoredPosition + p1;
		Vector2 vector = ClampContentPosition(Owner.MapScrollContent, Owner.MapViewport, p2);
		Owner.MapScrollContent.anchoredPosition = vector;
		return vector - anchoredPosition;
	}

	public static Vector2 ClampContentPosition(RectTransform p1, RectTransform p2, Vector2 p3)
	{
		if (p1 == null || p2 == null)
		{
			return p3;
		}
		Rect rect = p2.rect;
		Rect rect2 = p1.rect;
		Vector2 vector = CalculateAnchorReferenceInParent(p1, p2);
		Vector2 result = p3;
		if (rect2.width > rect.width)
		{
			float min = rect.xMax - vector.x - rect2.xMax;
			float max = rect.xMin - vector.x - rect2.xMin;
			result.x = Mathf.Clamp(result.x, min, max);
		}
		if (rect2.height > rect.height)
		{
			float min2 = rect.yMax - vector.y - rect2.yMax;
			float max2 = rect.yMin - vector.y - rect2.yMin;
			result.y = Mathf.Clamp(result.y, min2, max2);
		}
		return result;
	}

	private static Vector2 CalculateAnchorReferenceInParent(RectTransform p1, RectTransform p2)
	{
		Rect rect = p2.rect;
		Vector2 vector = new Vector2(rect.xMin + rect.width * p1.anchorMin.x, rect.yMin + rect.height * p1.anchorMin.y);
		Vector2 vector2 = new Vector2(rect.xMin + rect.width * p1.anchorMax.x, rect.yMin + rect.height * p1.anchorMax.y);
		return new Vector2(Mathf.Lerp(vector.x, vector2.x, p1.pivot.x), Mathf.Lerp(vector.y, vector2.y, p1.pivot.y));
	}
}
