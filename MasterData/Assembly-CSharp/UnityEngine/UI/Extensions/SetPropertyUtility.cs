namespace UnityEngine.UI.Extensions;

internal static class SetPropertyUtility
{
	public static bool SetColor(ref Color _1, Color _1)
	{
		if (_1.r == _1.r && _1.g == _1.g && _1.b == _1.b && _1.a == _1.a)
		{
			return false;
		}
		_1 = _1;
		return true;
	}

	public static bool SetStruct<T>(ref T _1, T _1) where T : struct
	{
		if (_1.Equals(_1))
		{
			return false;
		}
		_1 = _1;
		return true;
	}

	public static bool SetClass<T>(ref T _1, T _1) where T : class
	{
		if ((_1 == null && _1 == null) || (_1 != null && _1.Equals(_1)))
		{
			return false;
		}
		_1 = _1;
		return true;
	}
}
