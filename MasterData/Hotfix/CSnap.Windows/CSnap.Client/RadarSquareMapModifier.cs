using UnityEngine;

namespace CSnap.Client;

public class RadarSquareMapModifier : IMapModifier
{
	protected Vector2 _maxMaskSize;

	protected Vector2 _minMaskSize;

	protected Vector2 _maxDisplaySize;

	protected Vector2 _minDisplaySize;

	public void Init(Transform mask)
	{
		RectTransform component = mask.GetComponent<RectTransform>();
		_maxMaskSize = component.rect.max;
		_minMaskSize = component.rect.min;
		_maxDisplaySize = component.rect.max - Vector2.one * 10f;
		_minDisplaySize = component.rect.min + Vector2.one * 10f;
	}

	public void SetRoomSize(Vector2 roomSize)
	{
	}

	public bool CheckInBounds(Vector2 hudPosition, float radius = 0f)
	{
		Vector2 vector = hudPosition;
		hudPosition = Vector2.Min(hudPosition, _maxMaskSize);
		hudPosition = Vector2.Max(hudPosition, _minMaskSize);
		return vector == hudPosition;
	}

	public Vector2 KeepInBounds(Vector2 hudPosition, out bool outOfBounds)
	{
		Vector2 vector = hudPosition;
		hudPosition = Vector2.Min(hudPosition, _maxDisplaySize);
		hudPosition = Vector2.Max(hudPosition, _minDisplaySize);
		outOfBounds = vector != hudPosition;
		return hudPosition;
	}

	public void ModifierMapState(ref bool lockRotation, ref bool keepCenter)
	{
		lockRotation = true;
		keepCenter = true;
	}
}
