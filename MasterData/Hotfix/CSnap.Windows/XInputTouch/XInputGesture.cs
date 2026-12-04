using System.Collections.Generic;
using UnityEngine;

namespace XInputTouch;

public static class XInputGesture
{
	public static Vector2 GetScreenCenter()
	{
		return GetScreenCenter(XInputTouchManager.Touches);
	}

	public static Vector2 GetScreenCenter(List<XTouchInfo> touches)
	{
		Vector2 center = default;
		TryGetScreenCenter(touches, ref center);
		return center;
	}

	public static bool TryGetScreenCenter(List<XTouchInfo> touches, ref Vector2 center)
	{
		if (touches != null)
		{
			Vector2 zero = Vector2.zero;
			int num = 0;
			for (int num2 = touches.Count - 1; num2 >= 0; num2--)
			{
				XTouchInfo xTouchInfo = touches.get_Item(num2);
				if (xTouchInfo != null)
				{
					zero += xTouchInfo.ScreenPosition;
					num++;
				}
			}
			if (num > 0)
			{
				center = zero / num;
				return true;
			}
		}
		return false;
	}

	public static Vector2 GetLastScreenCenter()
	{
		return GetLastScreenCenter(XInputTouchManager.Touches);
	}

	public static Vector2 GetLastScreenCenter(List<XTouchInfo> touches)
	{
		Vector2 center = default;
		TryGetLastScreenCenter(touches, ref center);
		return center;
	}

	public static bool TryGetLastScreenCenter(List<XTouchInfo> touches, ref Vector2 center)
	{
		if (touches != null)
		{
			Vector2 zero = Vector2.zero;
			int num = 0;
			for (int num2 = touches.Count - 1; num2 >= 0; num2--)
			{
				XTouchInfo xTouchInfo = touches.get_Item(num2);
				if (xTouchInfo != null)
				{
					zero += xTouchInfo.LastScreenPosition;
					num++;
				}
			}
			if (num > 0)
			{
				center = zero / num;
				return true;
			}
		}
		return false;
	}

	public static Vector2 GetStartScreenCenter()
	{
		return GetStartScreenCenter(XInputTouchManager.Touches);
	}

	public static Vector2 GetStartScreenCenter(List<XTouchInfo> touches)
	{
		Vector2 center = default;
		TryGetStartScreenCenter(touches, ref center);
		return center;
	}

	public static bool TryGetStartScreenCenter(List<XTouchInfo> touches, ref Vector2 center)
	{
		if (touches != null)
		{
			Vector2 zero = Vector2.zero;
			int num = 0;
			for (int num2 = touches.Count - 1; num2 >= 0; num2--)
			{
				XTouchInfo xTouchInfo = touches.get_Item(num2);
				if (xTouchInfo != null)
				{
					zero += xTouchInfo.StartScreenPosition;
					num++;
				}
			}
			if (num > 0)
			{
				center = zero / num;
				return true;
			}
		}
		return false;
	}

	public static Vector2 GetScreenDelta()
	{
		return GetScreenDelta(XInputTouchManager.Touches);
	}

	public static Vector2 GetScreenDelta(List<XTouchInfo> touches)
	{
		Vector2 delta = default;
		TryGetScreenDelta(touches, ref delta);
		return delta;
	}

	public static bool TryGetScreenDelta(List<XTouchInfo> touches, ref Vector2 delta)
	{
		if (touches != null)
		{
			Vector2 zero = Vector2.zero;
			int num = 0;
			for (int num2 = touches.Count - 1; num2 >= 0; num2--)
			{
				XTouchInfo xTouchInfo = touches.get_Item(num2);
				if (xTouchInfo != null)
				{
					zero += xTouchInfo.ScreenDelta;
					num++;
				}
			}
			if (num > 0)
			{
				delta = zero / num;
				return true;
			}
		}
		return false;
	}

	public static Vector2 GetScaledDelta()
	{
		return GetScreenDelta() * XInputTouchManager.ScalingFactor;
	}

	public static Vector2 GetScaledDelta(List<XTouchInfo> touches)
	{
		return GetScreenDelta(touches) * XInputTouchManager.ScalingFactor;
	}

	public static bool TryGetScaledDelta(List<XTouchInfo> touches, ref Vector2 delta)
	{
		if (TryGetScreenDelta(touches, ref delta))
		{
			delta *= XInputTouchManager.ScalingFactor;
			return true;
		}
		return false;
	}

	public static Vector3 GetWorldDelta(float distance, Camera camera = null)
	{
		return GetWorldDelta(XInputTouchManager.Touches, distance, camera);
	}

	public static Vector3 GetWorldDelta(List<XTouchInfo> touches, float distance, Camera camera = null)
	{
		Vector3 delta = default;
		TryGetWorldDelta(touches, distance, ref delta, camera);
		return delta;
	}

	public static bool TryGetWorldDelta(List<XTouchInfo> touches, float distance, ref Vector3 delta, Camera camera = null)
	{
		if (touches != null)
		{
			Vector3 zero = Vector3.zero;
			int num = 0;
			for (int num2 = touches.Count - 1; num2 >= 0; num2--)
			{
				XTouchInfo xTouchInfo = touches.get_Item(num2);
				if (xTouchInfo != null)
				{
					zero += xTouchInfo.GetWorldDelta(distance, camera);
					num++;
				}
			}
			if (num > 0)
			{
				delta = zero / num;
				return true;
			}
		}
		return false;
	}

	public static float GetScreenDistance()
	{
		return GetScreenDistance(XInputTouchManager.Touches);
	}

	public static float GetScreenDistance(List<XTouchInfo> touches)
	{
		float distance = 0f;
		Vector2 center = default;
		if (TryGetScreenCenter(touches, ref center))
		{
			TryGetScreenDistance(touches, center, ref distance);
		}
		return distance;
	}

	public static float GetScreenDistance(List<XTouchInfo> touches, Vector2 center)
	{
		float distance = 0f;
		TryGetScreenDistance(touches, center, ref distance);
		return distance;
	}

	public static bool TryGetScreenDistance(List<XTouchInfo> touches, Vector2 center, ref float distance)
	{
		if (touches != null)
		{
			float num = 0f;
			int num2 = 0;
			for (int num3 = touches.Count - 1; num3 >= 0; num3--)
			{
				XTouchInfo xTouchInfo = touches.get_Item(num3);
				if (xTouchInfo != null)
				{
					num += xTouchInfo.GetScreenDistance(center);
					num2++;
				}
			}
			if (num2 > 0)
			{
				distance = num / (float)num2;
				return true;
			}
		}
		return false;
	}

	public static float GetScaledDistance()
	{
		return GetScreenDistance() * XInputTouchManager.ScalingFactor;
	}

	public static float GetScaledDistance(List<XTouchInfo> touches)
	{
		return GetScreenDistance(touches) * XInputTouchManager.ScalingFactor;
	}

	public static float GetScaledDistance(List<XTouchInfo> touches, Vector2 center)
	{
		return GetScreenDistance(touches, center) * XInputTouchManager.ScalingFactor;
	}

	public static bool TryGetScaledDistance(List<XTouchInfo> touches, Vector2 center, ref float distance)
	{
		if (TryGetScreenDistance(touches, center, ref distance))
		{
			distance *= XInputTouchManager.ScalingFactor;
			return true;
		}
		return false;
	}

	public static float GetLastScreenDistance()
	{
		return GetLastScreenDistance(XInputTouchManager.Touches);
	}

	public static float GetLastScreenDistance(List<XTouchInfo> touches)
	{
		float distance = 0f;
		Vector2 center = default;
		if (TryGetLastScreenCenter(touches, ref center))
		{
			TryGetLastScreenDistance(touches, center, ref distance);
		}
		return distance;
	}

	public static float GetLastScreenDistance(List<XTouchInfo> touches, Vector2 center)
	{
		float distance = 0f;
		TryGetLastScreenDistance(touches, center, ref distance);
		return distance;
	}

	public static bool TryGetLastScreenDistance(List<XTouchInfo> touches, Vector2 center, ref float distance)
	{
		if (touches != null)
		{
			float num = 0f;
			int num2 = 0;
			for (int num3 = touches.Count - 1; num3 >= 0; num3--)
			{
				XTouchInfo xTouchInfo = touches.get_Item(num3);
				if (xTouchInfo != null)
				{
					num += xTouchInfo.GetLastScreenDistance(center);
					num2++;
				}
			}
			if (num2 > 0)
			{
				distance = num / (float)num2;
				return true;
			}
		}
		return false;
	}

	public static float GetLastScaledDistance()
	{
		return GetLastScreenDistance() * XInputTouchManager.ScalingFactor;
	}

	public static float GetLastScaledDistance(List<XTouchInfo> touches)
	{
		return GetLastScreenDistance(touches) * XInputTouchManager.ScalingFactor;
	}

	public static float GetLastScaledDistance(List<XTouchInfo> touches, Vector2 center)
	{
		return GetLastScreenDistance(touches, center) * XInputTouchManager.ScalingFactor;
	}

	public static bool TryGetLastScaledDistance(List<XTouchInfo> touches, Vector2 center, ref float distance)
	{
		if (TryGetLastScreenDistance(touches, center, ref distance))
		{
			distance *= XInputTouchManager.ScalingFactor;
			return true;
		}
		return false;
	}

	public static float GetStartScreenDistance()
	{
		return GetStartScreenDistance(XInputTouchManager.Touches);
	}

	public static float GetStartScreenDistance(List<XTouchInfo> touches)
	{
		float distance = 0f;
		Vector2 center = default;
		if (TryGetStartScreenCenter(touches, ref center))
		{
			TryGetStartScreenDistance(touches, center, ref distance);
		}
		return distance;
	}

	public static float GetStartScreenDistance(List<XTouchInfo> touches, Vector2 center)
	{
		float distance = 0f;
		TryGetStartScreenDistance(touches, center, ref distance);
		return distance;
	}

	public static bool TryGetStartScreenDistance(List<XTouchInfo> touches, Vector2 center, ref float distance)
	{
		if (touches != null)
		{
			float num = 0f;
			int num2 = 0;
			for (int num3 = touches.Count - 1; num3 >= 0; num3--)
			{
				XTouchInfo xTouchInfo = touches.get_Item(num3);
				if (xTouchInfo != null)
				{
					num += xTouchInfo.GetStartScreenDistance(center);
					num2++;
				}
			}
			if (num2 > 0)
			{
				distance = num / (float)num2;
				return true;
			}
		}
		return false;
	}

	public static float GetStartScaledDistance()
	{
		return GetStartScreenDistance() * XInputTouchManager.ScalingFactor;
	}

	public static float GetStartScaledDistance(List<XTouchInfo> touches)
	{
		return GetStartScreenDistance(touches) * XInputTouchManager.ScalingFactor;
	}

	public static float GetStartScaledDistance(List<XTouchInfo> touches, Vector2 center)
	{
		return GetStartScreenDistance(touches, center) * XInputTouchManager.ScalingFactor;
	}

	public static bool TryGetStartScaledDistance(List<XTouchInfo> touches, Vector2 center, ref float distance)
	{
		if (TryGetStartScreenDistance(touches, center, ref distance))
		{
			distance *= XInputTouchManager.ScalingFactor;
			return true;
		}
		return false;
	}

	public static float GetPinchScale(float wheelSensitivity = 0f)
	{
		return GetPinchScale(XInputTouchManager.Touches, wheelSensitivity);
	}

	public static float GetPinchScale(List<XTouchInfo> touches, float wheelSensitivity = 0f)
	{
		float scale = 1f;
		Vector2 screenCenter = GetScreenCenter(touches);
		Vector2 lastScreenCenter = GetLastScreenCenter(touches);
		TryGetPinchScale(touches, screenCenter, lastScreenCenter, ref scale, wheelSensitivity);
		return scale;
	}

	public static bool TryGetPinchScale(List<XTouchInfo> touches, Vector2 center, Vector2 lastCenter, ref float scale, float wheelSensitivity = 0f)
	{
		float screenDistance = GetScreenDistance(touches, center);
		float lastScreenDistance = GetLastScreenDistance(touches, lastCenter);
		if (lastScreenDistance > 0f)
		{
			scale = screenDistance / lastScreenDistance;
			return true;
		}
		if (wheelSensitivity != 0f)
		{
			float y = Input.mouseScrollDelta.y;
			if (y > 0f)
			{
				scale = 1f - wheelSensitivity;
				return true;
			}
			if (y < 0f)
			{
				scale = 1f + wheelSensitivity;
				return true;
			}
		}
		return false;
	}

	public static float GetPinchRatio(float wheelSensitivity = 0f)
	{
		return GetPinchRatio(XInputTouchManager.Touches, wheelSensitivity);
	}

	public static float GetPinchRatio(List<XTouchInfo> touches, float wheelSensitivity = 0f)
	{
		float ratio = 1f;
		Vector2 screenCenter = GetScreenCenter(touches);
		Vector2 lastScreenCenter = GetLastScreenCenter(touches);
		TryGetPinchRatio(touches, screenCenter, lastScreenCenter, ref ratio, wheelSensitivity);
		return ratio;
	}

	public static bool TryGetPinchRatio(List<XTouchInfo> touches, Vector2 center, Vector2 lastCenter, ref float ratio, float wheelSensitivity = 0f)
	{
		float screenDistance = GetScreenDistance(touches, center);
		float lastScreenDistance = GetLastScreenDistance(touches, lastCenter);
		if (screenDistance > 0f)
		{
			ratio = lastScreenDistance / screenDistance;
			return true;
		}
		if (wheelSensitivity != 0f)
		{
			float y = Input.mouseScrollDelta.y;
			if (y > 0f)
			{
				ratio = 1f + wheelSensitivity;
				return true;
			}
			if (y < 0f)
			{
				ratio = 1f - wheelSensitivity;
				return true;
			}
		}
		return false;
	}

	public static float GetTwistDegrees()
	{
		return GetTwistDegrees(XInputTouchManager.Touches);
	}

	public static float GetTwistDegrees(List<XTouchInfo> touches)
	{
		return GetTwistRadians(touches) * 57.29578f;
	}

	public static float GetTwistDegrees(List<XTouchInfo> touches, Vector2 center, Vector2 lastCenter)
	{
		return GetTwistRadians(touches, center, lastCenter) * 57.29578f;
	}

	public static bool TryGetTwistDegrees(List<XTouchInfo> touches, Vector2 center, Vector2 lastCenter, ref float degrees)
	{
		if (TryGetTwistRadians(touches, center, lastCenter, ref degrees))
		{
			degrees *= 57.29578f;
			return true;
		}
		return false;
	}

	public static float GetTwistRadians()
	{
		return GetTwistRadians(XInputTouchManager.Touches);
	}

	public static float GetTwistRadians(List<XTouchInfo> touches)
	{
		Vector2 screenCenter = GetScreenCenter(touches);
		Vector2 lastScreenCenter = GetLastScreenCenter(touches);
		return GetTwistRadians(touches, screenCenter, lastScreenCenter);
	}

	public static float GetTwistRadians(List<XTouchInfo> touches, Vector2 center, Vector2 lastCenter)
	{
		float radians = 0f;
		TryGetTwistRadians(touches, center, lastCenter, ref radians);
		return radians;
	}

	public static bool TryGetTwistRadians(List<XTouchInfo> touches, Vector2 center, Vector2 lastCenter, ref float radians)
	{
		if (touches != null)
		{
			float num = 0f;
			int num2 = 0;
			for (int num3 = touches.Count - 1; num3 >= 0; num3--)
			{
				XTouchInfo xTouchInfo = touches.get_Item(num3);
				if (xTouchInfo != null)
				{
					num += xTouchInfo.GetDeltaRadians(center, lastCenter);
					num2++;
				}
			}
			if (num2 > 0)
			{
				radians = num / (float)num2;
				return true;
			}
		}
		return false;
	}
}
