using UnityEngine;

public static class UIEffectPacker
{
	public static float ToFloat(float p1, float p2, float p3, float p4)
	{
		p1 = ((p1 < 0f) ? 0f : ((1f < p1) ? 1f : p1));
		p2 = ((p2 < 0f) ? 0f : ((1f < p2) ? 1f : p2));
		p3 = ((p3 < 0f) ? 0f : ((1f < p3) ? 1f : p3));
		p4 = ((p4 < 0f) ? 0f : ((1f < p4) ? 1f : p4));
		return (Mathf.FloorToInt(p4 * 63f) << 18) + (Mathf.FloorToInt(p3 * 63f) << 12) + (Mathf.FloorToInt(p2 * 63f) << 6) + Mathf.FloorToInt(p1 * 63f);
	}

	public static float ToFloat(Vector4 p1)
	{
		return ToFloat(Mathf.Clamp01(p1.x), Mathf.Clamp01(p1.y), Mathf.Clamp01(p1.z), Mathf.Clamp01(p1.w));
	}

	public static float ToFloat(float p1, float p2, float p3)
	{
		p1 = ((p1 < 0f) ? 0f : ((1f < p1) ? 1f : p1));
		p2 = ((p2 < 0f) ? 0f : ((1f < p2) ? 1f : p2));
		p3 = ((p3 < 0f) ? 0f : ((1f < p3) ? 1f : p3));
		return (Mathf.FloorToInt(p3 * 255f) << 16) + (Mathf.FloorToInt(p2 * 255f) << 8) + Mathf.FloorToInt(p1 * 255f);
	}

	public static float ToFloat(float p1, float p2)
	{
		p1 = ((p1 < 0f) ? 0f : ((1f < p1) ? 1f : p1));
		p2 = ((p2 < 0f) ? 0f : ((1f < p2) ? 1f : p2));
		return (Mathf.FloorToInt(p2 * 4095f) << 12) + Mathf.FloorToInt(p1 * 4095f);
	}
}
