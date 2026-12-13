namespace UnityEngine;

public static class UnityExtension
{
	public static Vector3 ScreenToViewportPointByScreenSize(this Camera _1, Vector3 _1)
	{
		Vector3 result = _1.ScreenToViewportPoint(_1);
		result.x = _1.x / (float)Screen.width;
		result.y = _1.y / (float)Screen.height;
		return result;
	}

	public static Vector3 WorldToScreenPointByScreenSize(this Camera _1, Vector3 _1)
	{
		Vector3 result = _1.WorldToScreenPoint(_1);
		result.x = result.x / (float)_1.pixelWidth * (float)Screen.width;
		result.y = result.y / (float)_1.pixelHeight * (float)Screen.height;
		return result;
	}
}
