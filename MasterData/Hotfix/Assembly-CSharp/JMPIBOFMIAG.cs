using System;
using UnityEngine;

public static class JMPIBOFMIAG
{
	public static Transform IMHLDLBCLFP(Transform EIEFFIMPNMO, FBBHDKMEKOM NLNIODAMACF)
	{
		string text = NLNIODAMACF.ToString();
		Transform transform = EIEFFIMPNMO.Find(text);
		if (transform != null)
		{
			return transform;
		}
		transform = new GameObject(text).transform;
		transform.parent = EIEFFIMPNMO;
		int num = (int)NLNIODAMACF;
		for (int i = 0; i < EIEFFIMPNMO.childCount; i++)
		{
			Transform child = EIEFFIMPNMO.GetChild(i);
			if (child != transform && CANANCBGLIJ(child.name) > num)
			{
				transform.SetSiblingIndex(i);
				break;
			}
		}
		return transform;
	}

	private static int CANANCBGLIJ(string IDCDGIOHPGO)
	{
		if (!Enum.TryParse<FBBHDKMEKOM>(IDCDGIOHPGO, out var result))
		{
			return int.MaxValue;
		}
		return (int)result;
	}

	public static void BJMOFBMFEGJ(Transform EIEFFIMPNMO)
	{
		if (EIEFFIMPNMO == null)
		{
			return;
		}
		for (int num = EIEFFIMPNMO.childCount - 1; num >= 0; num--)
		{
			Transform child = EIEFFIMPNMO.GetChild(num);
			if (Enum.TryParse<FBBHDKMEKOM>(child.name, out var _))
			{
				UnityEngine.Object.Destroy(child.gameObject);
			}
		}
	}
}
