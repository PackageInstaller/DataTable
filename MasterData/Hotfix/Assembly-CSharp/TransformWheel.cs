using UnityEngine;

public class TransformWheel : MonoBehaviour
{
	public enum EnumWheelState
	{
		Stopped,
		Rolling,
		BounceBack
	}

	private static readonly int _NUMBER_WHEEL_STOP_SLOT = 8;

	public float _MIN_BEGIN_ROLLING_DRAG_X = 6f;

	public float _DRAG_SPEED_FACTOR = -1f;

	public float _SUM_BEFORE_SLOW_FACTOR = 0.2f;

	public float _MAX_ROLLING_SPEED = 360f;

	public float _MIN_ROLLING_SPEED = 30f;

	public float _ROLLING_SPEED_DECREASE = 1f;

	public float _DRAG_ROTATE_FACTOR = -0.2f;

	public float _BOUNCE_BACK_SPEED = 60f;

	public float _TIME_DRAG_EXPIRE = 0.2f;

	private EnumWheelState _state;

	private float _lastDragX;

	private float _lastDragTime;

	private float _rollSpeed;

	private float _rollAngleSumBeforeSlow;

	private float _rollAngleSum;

	private float _lastTime;

	public EnumWheelState State => _state;

	private void Update()
	{
		if (_lastTime == 0f)
		{
			_lastTime = Time.realtimeSinceStartup;
			return;
		}
		float in_timeDelta = Time.realtimeSinceStartup - _lastTime;
		_lastTime = Time.realtimeSinceStartup;
		if (_state == EnumWheelState.Rolling)
		{
			updateRolling(in_timeDelta);
		}
		else if (_state == EnumWheelState.BounceBack)
		{
			updateBounceBack(in_timeDelta);
		}
	}

	private void OnPress(bool isPressed)
	{
		if (isPressed)
		{
			_state = EnumWheelState.Stopped;
			_lastDragX = 0f;
			_lastDragTime = 0f;
		}
		else if (Time.realtimeSinceStartup - _lastDragTime > _TIME_DRAG_EXPIRE || Mathf.Abs(_lastDragX) < _MIN_BEGIN_ROLLING_DRAG_X)
		{
			if (IsNowAtSlot())
			{
				_state = EnumWheelState.Stopped;
				stopAtNearestSlot();
			}
			else
			{
				_state = EnumWheelState.BounceBack;
				_rollSpeed = getBounceBackSpeed();
			}
		}
		else
		{
			_state = EnumWheelState.Rolling;
			_rollSpeed = getRollingSpeed(_lastDragX * _DRAG_SPEED_FACTOR);
			_rollAngleSumBeforeSlow = Mathf.Abs(_rollSpeed) * _SUM_BEFORE_SLOW_FACTOR;
			_rollAngleSum = 0f;
		}
	}

	private void OnDrag(Vector2 delta)
	{
		_lastDragX = delta.x;
		_lastDragTime = Time.realtimeSinceStartup;
		setAngle(getNowAngle() + _lastDragX * _DRAG_ROTATE_FACTOR);
	}

	public bool IsNowAtSlot()
	{
		return getNowAngle() % (360f / (float)_NUMBER_WHEEL_STOP_SLOT) < 0.1f;
	}

	private void updateRolling(float in_timeDelta)
	{
		float nowAngle = getNowAngle();
		float num = _rollSpeed * in_timeDelta;
		float num2 = nowAngle + num;
		_rollAngleSum += Mathf.Abs(num);
		if (_rollAngleSum > _rollAngleSumBeforeSlow)
		{
			_rollSpeed = getRollingSpeed((_rollSpeed > 0f) ? (_rollSpeed - _ROLLING_SPEED_DECREASE) : (_rollSpeed + _ROLLING_SPEED_DECREASE));
		}
		if (Mathf.Abs(Mathf.Abs(_rollSpeed) - _MIN_ROLLING_SPEED) < 1f && _getCrossSlotIndex(nowAngle, num2) != -1)
		{
			_state = EnumWheelState.Stopped;
			stopAtNearestSlot();
		}
		else
		{
			setAngle(num2);
		}
	}

	private void updateBounceBack(float in_timeDelta)
	{
		int nowNearestSlotIndex = getNowNearestSlotIndex();
		float nowAngle = getNowAngle();
		float num = _rollSpeed * in_timeDelta;
		float num2 = nowAngle + num;
		if (isAngleCrossSlot(nowAngle, num2, nowNearestSlotIndex))
		{
			_state = EnumWheelState.Stopped;
			stopAtNearestSlot();
		}
		else
		{
			setAngle(num2);
		}
	}

	private int getNowNearestSlotIndex()
	{
		int result = 0;
		float num = float.MaxValue;
		float nowAngle = getNowAngle();
		for (int i = 0; i < _NUMBER_WHEEL_STOP_SLOT; i++)
		{
			float num2 = Mathf.Abs(nowAngle - getAngleOfSlot(i));
			if (num2 < num)
			{
				num = num2;
				result = i;
			}
		}
		return result;
	}

	private int _getCrossSlotIndex(float in_angleFrom, float in_angleTo)
	{
		for (int i = 0; i < _NUMBER_WHEEL_STOP_SLOT; i++)
		{
			if (isAngleCrossSlot(in_angleFrom, in_angleTo, i))
			{
				return i;
			}
		}
		return -1;
	}

	private bool isAngleCrossSlot(float in_angleFrom, float in_angleTo, int in_slotIndex)
	{
		if (in_slotIndex == 0)
		{
			if (in_angleTo > in_angleFrom)
			{
				if (in_angleFrom <= 360f && in_angleTo > 360f)
				{
					return true;
				}
			}
			else if (in_angleFrom >= 0f && in_angleTo < 0f)
			{
				return true;
			}
		}
		else
		{
			float angleOfSlot = getAngleOfSlot(in_slotIndex);
			if ((angleOfSlot - in_angleFrom) * (angleOfSlot - in_angleTo) < 0f)
			{
				return true;
			}
		}
		return false;
	}

	private float getAngleOfSlot(int in_index)
	{
		int num = Mathf.Max(0, Mathf.Min(_NUMBER_WHEEL_STOP_SLOT - 1, in_index));
		return 360f / (float)_NUMBER_WHEEL_STOP_SLOT * (float)num;
	}

	private float getNowAngle()
	{
		float num = 0f;
		num = transform.localEulerAngles.y;
		formatAngle(num);
		return num;
	}

	private void setAngle(float in_angle)
	{
		transform.localEulerAngles = new Vector3(transform.localEulerAngles.x, formatAngle(in_angle), transform.localEulerAngles.z);
	}

	private float formatAngle(float in_angle)
	{
		float num;
		for (num = in_angle; num < 0f; num += 360f)
		{
		}
		while (num > 360f)
		{
			num -= 360f;
		}
		return num;
	}

	private void stopAtNearestSlot()
	{
		setAngle(getAngleOfSlot(getNowNearestSlotIndex()));
	}

	private float getBounceBackSpeed()
	{
		float angleOfSlot = getAngleOfSlot(getNowNearestSlotIndex());
		if (getNowAngle() > angleOfSlot)
		{
			return -1f * _BOUNCE_BACK_SPEED;
		}
		return _BOUNCE_BACK_SPEED;
	}

	private float getRollingSpeed(float in_speed)
	{
		float num = in_speed;
		num = ((num < 0f) ? (-1f * Mathf.Min(Mathf.Abs(num), _MAX_ROLLING_SPEED)) : Mathf.Min(Mathf.Abs(num), _MAX_ROLLING_SPEED));
		return (num < 0f) ? (-1f * Mathf.Max(Mathf.Abs(num), _MIN_ROLLING_SPEED)) : Mathf.Max(Mathf.Abs(num), _MIN_ROLLING_SPEED);
	}
}
