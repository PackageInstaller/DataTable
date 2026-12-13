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

	public bool FocusGrid(int _1, int _1)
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
		if (!mapComponent.TryGetGridWorldPosition(_1, _1, out var _2))
		{
			return false;
		}
		return FocusWorldPosition(_2);
	}

	public bool FocusWorldPosition(Vector3 _1)
	{
		if (Owner == null || Owner.MapScrollContent == null || Owner.MapScrollRect == null || Owner.MapViewport == null)
		{
			return false;
		}
		RectTransform mapViewport = Owner.MapViewport;
		Vector3 vector = mapViewport.InverseTransformPoint(_1);
		Vector2 vector2 = new Vector2(vector.x - mapViewport.rect.center.x, vector.y - mapViewport.rect.center.y);
		Vector2 vector3 = Owner.MapScrollContent.anchoredPosition - vector2;
		Owner.MapScrollRect.StopMovement();
		Owner.MapScrollRect.velocity = Vector2.zero;
		Owner.MapScrollContent.anchoredPosition = ClampContentPosition(Owner.MapScrollContent, mapViewport, vector3);
		return true;
	}

	public Vector2 MoveScrollContentBy(Vector2 _1)
	{
		if (Owner == null || Owner.MapScrollContent == null || Owner.MapViewport == null)
		{
			return Vector2.zero;
		}
		Vector2 anchoredPosition = Owner.MapScrollContent.anchoredPosition;
		Vector2 vector = anchoredPosition + _1;
		Vector2 vector2 = ClampContentPosition(Owner.MapScrollContent, Owner.MapViewport, vector);
		Owner.MapScrollContent.anchoredPosition = vector2;
		return vector2 - anchoredPosition;
	}

	public static Vector2 ClampContentPosition(RectTransform _1, RectTransform _1, Vector2 _1)
	{
		if (_1 == null || _1 == null)
		{
			return _1;
		}
		Rect rect = _1.rect;
		Rect rect2 = _1.rect;
		Vector2 vector = CalculateAnchorReferenceInParent(_1, _1);
		Vector2 result = _1;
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

	private static Vector2 CalculateAnchorReferenceInParent(RectTransform _1, RectTransform _1)
	{
		Rect rect = _1.rect;
		Vector2 vector = new Vector2(rect.xMin + rect.width * _1.anchorMin.x, rect.yMin + rect.height * _1.anchorMin.y);
		Vector2 vector2 = new Vector2(rect.xMin + rect.width * _1.anchorMax.x, rect.yMin + rect.height * _1.anchorMax.y);
		return new Vector2(Mathf.Lerp(vector.x, vector2.x, _1.pivot.x), Mathf.Lerp(vector.y, vector2.y, _1.pivot.y));
	}
}
