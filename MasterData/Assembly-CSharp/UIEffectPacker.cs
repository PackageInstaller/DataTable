using UnityEngine;

public static class UIEffectPacker
{
	public static float ToFloat(float _1, float _1, float _1, float _1)
	{
		_1 = ((_1 < 0f) ? 0f : ((1f < _1) ? 1f : _1));
		_1 = ((_1 < 0f) ? 0f : ((1f < _1) ? 1f : _1));
		_1 = ((_1 < 0f) ? 0f : ((1f < _1) ? 1f : _1));
		_1 = ((_1 < 0f) ? 0f : ((1f < _1) ? 1f : _1));
		return (Mathf.FloorToInt(_1 * 63f) << 18) + (Mathf.FloorToInt(_1 * 63f) << 12) + (Mathf.FloorToInt(_1 * 63f) << 6) + Mathf.FloorToInt(_1 * 63f);
	}

	public static float ToFloat(Vector4 _1)
	{
		return ToFloat(Mathf.Clamp01(_1.x), Mathf.Clamp01(_1.y), Mathf.Clamp01(_1.z), Mathf.Clamp01(_1.w));
	}

	public static float ToFloat(float _1, float _1, float _1)
	{
		_1 = ((_1 < 0f) ? 0f : ((1f < _1) ? 1f : _1));
		_1 = ((_1 < 0f) ? 0f : ((1f < _1) ? 1f : _1));
		_1 = ((_1 < 0f) ? 0f : ((1f < _1) ? 1f : _1));
		return (Mathf.FloorToInt(_1 * 255f) << 16) + (Mathf.FloorToInt(_1 * 255f) << 8) + Mathf.FloorToInt(_1 * 255f);
	}

	public static float ToFloat(float _1, float _1)
	{
		_1 = ((_1 < 0f) ? 0f : ((1f < _1) ? 1f : _1));
		_1 = ((_1 < 0f) ? 0f : ((1f < _1) ? 1f : _1));
		return (Mathf.FloorToInt(_1 * 4095f) << 12) + Mathf.FloorToInt(_1 * 4095f);
	}
}
