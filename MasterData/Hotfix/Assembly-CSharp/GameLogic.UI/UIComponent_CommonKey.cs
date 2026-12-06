using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_CommonKey : UIComponent_CustomKey
{
	private Vector2[] _points;

	public override Vector2[] CheckPoint
	{
		get
		{
			Vector2 zero = Vector2.zero;
			for (int i = 0; i < arrSprite_mask.Length; i++)
			{
				Vector2 vector = arrSprite_mask[i].gameObject.transform.localPosition + transform.localPosition;
				zero.x = vector.x - (float)(arrSprite_mask[i].width / 2);
				zero.y = vector.y + (float)(arrSprite_mask[i].height / 2);
				_points[i * UIComponent_CustomKey.CHECK_POINT_RECT_NUMBER] = zero;
				zero.x = vector.x + (float)(arrSprite_mask[i].width / 2);
				zero.y = vector.y + (float)(arrSprite_mask[i].height / 2);
				_points[i * UIComponent_CustomKey.CHECK_POINT_RECT_NUMBER + 1] = zero;
				zero.x = vector.x + (float)(arrSprite_mask[i].width / 2);
				zero.y = vector.y - (float)(arrSprite_mask[i].height / 2);
				_points[i * UIComponent_CustomKey.CHECK_POINT_RECT_NUMBER + 2] = zero;
				zero.x = vector.x - (float)(arrSprite_mask[i].width / 2);
				zero.y = vector.y - (float)(arrSprite_mask[i].height / 2);
				_points[i * UIComponent_CustomKey.CHECK_POINT_RECT_NUMBER + 3] = zero;
				_points[i * UIComponent_CustomKey.CHECK_POINT_RECT_NUMBER + 4] = vector;
			}
			return _points;
		}
	}

	public override void Init(int index, KeyState state)
	{
		base.Init(index, state);
		_points = new Vector2[arrSprite_mask.Length * 5];
	}

	public override bool InArea(in Vector2[] point)
	{
		bool result = false;
		if (point != null)
		{
			for (int i = 0; i < point.Length; i++)
			{
				if (Check(in point[i]))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	private bool Check(in Vector2 point)
	{
		Vector2 vector = point - (Vector2)transform.localPosition;
		bool result = false;
		for (int i = 0; i < arrSprite_mask.Length; i++)
		{
			Vector3 localPosition = arrSprite_mask[i].gameObject.transform.localPosition;
			if (vector.x >= localPosition.x - (float)(arrSprite_mask[i].width / 2) && vector.x <= localPosition.x + (float)(arrSprite_mask[i].width / 2) && vector.y >= localPosition.y - (float)(arrSprite_mask[i].height / 2) && vector.y <= localPosition.y + (float)(arrSprite_mask[i].height / 2))
			{
				result = true;
				break;
			}
		}
		return result;
	}
}
