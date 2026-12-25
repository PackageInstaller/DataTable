namespace UnityEngine;

public static class UnityExtension
{
	public static Vector3 ScreenToViewportPointByScreenSize(this Camera p1, Vector3 p2)
	{
		Vector3 result = p1.ScreenToViewportPoint(p2);
		result.x = p2.x / (float)Screen.width;
		result.y = p2.y / (float)Screen.height;
		return result;
	}

	public static Vector3 WorldToScreenPointByScreenSize(this Camera p1, Vector3 p2)
	{
		Vector3 result = p1.WorldToScreenPoint(p2);
		result.x = result.x / (float)p1.pixelWidth * (float)Screen.width;
		result.y = result.y / (float)p1.pixelHeight * (float)Screen.height;
		return result;
	}
}
