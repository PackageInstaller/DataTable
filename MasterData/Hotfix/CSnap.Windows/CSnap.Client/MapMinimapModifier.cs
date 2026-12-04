using UnityEngine;

namespace CSnap.Client;

public class MapMinimapModifier : IMapModifier
{
	protected RectTransform rectTrans;

	protected Vector2 _maxMaskSize;

	protected Vector2 _minMaskSize;

	protected Vector2 _curSize = Vector2.one;

	protected Vector2 limitMin;

	protected Vector2 limitMax;

	public void Init(Transform mask)
	{
		rectTrans = mask.GetComponent<RectTransform>();
	}

	public void SetRoomSize(Vector2 roomSize)
	{
		_curSize = roomSize;
		limitMin = _minMaskSize / _curSize;
		limitMax = _maxMaskSize / _curSize;
		_maxMaskSize = rectTrans.rect.max / _curSize;
		_minMaskSize = rectTrans.rect.min / _curSize;
	}

	public bool CheckInBounds(Vector2 hudPosition, float radius = 0f)
	{
		if (rectTrans.rect.Contains(hudPosition))
		{
			return true;
		}
		float num = Mathf.Max(rectTrans.rect.xMin - hudPosition.x, 0f, hudPosition.x - rectTrans.rect.xMax);
		float num2 = Mathf.Max(rectTrans.rect.yMin - hudPosition.y, 0f, hudPosition.y - rectTrans.rect.yMax);
		if (num == 0f && num2 == 0f)
		{
			return true;
		}
		return num * num + num2 * num2 <= radius * radius;
	}

	public Vector2 KeepInBounds(Vector2 hudPosition, out bool outOfBounds)
	{
		outOfBounds = false;
		Vector2 vector = hudPosition;
		hudPosition = Vector2.Min(hudPosition, _maxMaskSize);
		hudPosition = Vector2.Max(hudPosition, _minMaskSize);
		outOfBounds = vector != hudPosition;
		return hudPosition;
	}

	public void ModifierMapState(ref bool lockRotation, ref bool keepCenter)
	{
		lockRotation = false;
		keepCenter = false;
	}
}
