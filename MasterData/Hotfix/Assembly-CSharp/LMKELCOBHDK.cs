using UnityEngine;

internal static class LMKELCOBHDK
{
	public static T NMHHGLIINFJ<T>(this Object OCFPBMHKNFO) where T : class
	{
		T val = OCFPBMHKNFO as T;
		if (val != null)
		{
			return val;
		}
		GameObject gameObject = OCFPBMHKNFO as GameObject;
		if (gameObject != null)
		{
			val = gameObject.GetComponent<T>();
		}
		if (OCFPBMHKNFO != null)
		{
			_ = val;
		}
		return val;
	}

	public static Object JAGOHOALAKM<T>(this Object OCFPBMHKNFO) where T : class
	{
		bool flag = OCFPBMHKNFO.OHOBCMNOBPC<T>();
		if (OCFPBMHKNFO != null)
		{
		}
		if (!flag)
		{
			return null;
		}
		return OCFPBMHKNFO;
	}

	public static bool OHOBCMNOBPC<T>(this Object OCFPBMHKNFO)
	{
		if (OCFPBMHKNFO is T)
		{
			return true;
		}
		GameObject gameObject = OCFPBMHKNFO as GameObject;
		if (gameObject != null)
		{
			return gameObject.GetComponents<T>().Length != 0;
		}
		return false;
	}
}
