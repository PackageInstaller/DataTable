using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class AwakenNodeTouch : UserTouchSensor
{
	private static float ROTATE_ZERO = -1f;

	private static float ROTATE_MAX = 359f;

	private float _posY;

	private float _rotateMin = 330f;

	private void Start()
	{
		RegisterPressAction(() =>
		{
			_posY = UICamera.currentTouch.pos.y;
		});
		RegisterDragAction((Vector2 vec) =>
		{
			float y = UICamera.currentTouch.pos.y;
			float num = (_posY - y) / 10f;
			float z = transform.rotation.eulerAngles.z;
			num += z;
			SetRotation(num);
			_posY = y;
		});
	}

	public void UpdateRotateMin(float min)
	{
		_rotateMin = min;
	}

	public void PlayRotateOutAnim()
	{
		GLMisc.PlayAnimation(transform, "UIPop_CharacterAwaken_AwakenNode");
	}

	public void PlayRotateInAnim()
	{
		Quaternion rot = Quaternion.Euler(new Vector3(0f, 0f, -361f));
		TweenRotation.Begin(gameObject, 0.1f, rot);
	}

	public void ResetRotation()
	{
		Quaternion rot = Quaternion.Euler(new Vector3(0f, 0f, ROTATE_ZERO));
		TweenRotation.Begin(gameObject, 0.2f, rot);
	}

	public void RotateTo(int index, int max)
	{
		Quaternion rot = Quaternion.Euler(new Vector3(0f, 0f, GetRotation(index, max)));
		TweenRotation.Begin(gameObject, 0.2f, rot);
	}

	private void SetRotation(float rotate)
	{
		transform.localEulerAngles = new Vector3(0f, 0f, GetRotation(rotate));
	}

	private float GetRotation(float rotate)
	{
		if (rotate == ROTATE_ZERO)
		{
			rotate = ROTATE_ZERO;
		}
		else if (rotate <= _rotateMin)
		{
			rotate = _rotateMin;
		}
		else if (rotate >= ROTATE_MAX)
		{
			rotate = ROTATE_MAX;
		}
		return rotate;
	}

	private float GetRotation(int index, int max)
	{
		float rotate = ROTATE_ZERO;
		switch (index)
		{
		case 0:
			rotate = ((max != 2) ? ROTATE_ZERO : 345f);
			break;
		case 1:
			rotate = max switch
			{
				2 => 345f, 
				3 => 342f, 
				_ => ROTATE_ZERO, 
			};
			break;
		case 2:
			switch (max)
			{
			case 3:
				rotate = 342f;
				break;
			case 4:
				rotate = 335f;
				break;
			case 5:
				rotate = 352f;
				break;
			}
			break;
		case 3:
			rotate = max switch
			{
				6 => 348f, 
				4 => 335f, 
				_ => _rotateMin, 
			};
			break;
		case 4:
			rotate = _rotateMin;
			break;
		case 5:
			rotate = _rotateMin;
			break;
		}
		return GetRotation(rotate);
	}
}
