using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_PlayerKey : UIComponent_CustomKey
{
	private static readonly Vector3 BOX1_OFFSET_RIGHT = new Vector3(-293f, 0f, 0f);

	private static readonly Vector3 BOX2_OFFSET_RIGHT = new Vector3(129f, -53f, 0f);

	private static readonly Vector3 BOX1_OFFSET_LEFT = new Vector3(293f, 0f, 0f);

	private static readonly Vector3 BOX2_OFFSET_LEFT = new Vector3(-129f, -53f, 0f);

	public GameObject uiObj_rightHand;

	public GameObject uiObj_leftHand;

	public UI2DSprite[] arrSprite_leftMask;

	public UI2DSprite[] arrSprite_rightMask;

	private Vector2[] _points;

	private BoxCollider[] _boxColliders;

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
		arrSprite_mask = arrSprite_rightMask;
		_boxColliders = GetComponents<BoxCollider>();
		if (_boxColliders != null && _boxColliders.Length >= 2)
		{
			_boxColliders[0].center = BOX1_OFFSET_RIGHT;
			_boxColliders[1].center = BOX2_OFFSET_RIGHT;
		}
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

	public override void SetHandMode(int hand)
	{
		base.SetHandMode(hand);
		GLMisc.SetActive(uiObj_leftHand, hand == 0);
		GLMisc.SetActive(uiObj_rightHand, hand != 0);
		if (_boxColliders != null && _boxColliders.Length >= 2)
		{
			_boxColliders[0].center = ((hand == 0) ? BOX1_OFFSET_LEFT : BOX1_OFFSET_RIGHT);
			_boxColliders[1].center = ((hand == 0) ? BOX2_OFFSET_LEFT : BOX2_OFFSET_RIGHT);
		}
		if (uiTexture_box != null)
		{
			uiTexture_box.flip = ((hand == 0) ? UIBasicSprite.Flip.Horizontally : UIBasicSprite.Flip.Nothing);
		}
		arrSprite_mask = ((hand == 0) ? arrSprite_leftMask : arrSprite_rightMask);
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
