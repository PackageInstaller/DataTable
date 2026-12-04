using UnityEngine;

namespace CSnap.Client;

public class UIRangeInfo
{
	public Vector2 Position;

	public Vector2 Size;

	public EBtnShapeType ButtonType;

	public bool InUIRange(Vector2 point)
	{
		if (Size == Vector2.zero)
		{
			return false;
		}
		if (ButtonType == EBtnShapeType.Circle)
		{
			if ((point - Position).magnitude * 2f <= Size.y)
			{
				return true;
			}
			return false;
		}
		if (ButtonType == EBtnShapeType.Box)
		{
			if (Mathf.Abs(point.x - Position.x) * 2f <= Size.x && Mathf.Abs(point.y - Position.y) * 2f <= Size.y)
			{
				return true;
			}
			return false;
		}
		return false;
	}
}
