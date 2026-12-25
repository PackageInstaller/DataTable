namespace UnityEngine.UI.Extensions;

internal static class SetPropertyUtility
{
	public static bool SetColor(ref Color p1, Color p2)
	{
		if (p1.r == p2.r && p1.g == p2.g && p1.b == p2.b && p1.a == p2.a)
		{
			return false;
		}
		p1 = p2;
		return true;
	}

	public static bool SetStruct<T>(ref T p1, T p2) where T : struct
	{
		if (p1.Equals(p2))
		{
			return false;
		}
		p1 = p2;
		return true;
	}

	public static bool SetClass<T>(ref T p1, T p2) where T : class
	{
		if ((p1 == null && p2 == null) || (p1 != null && p1.Equals(p2)))
		{
			return false;
		}
		p1 = p2;
		return true;
	}
}
