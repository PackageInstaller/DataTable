using System.Collections.Generic;
using UnityEngine;

public static class EHDOBHMNDDB
{
	public static List<Transform> KOBFMKENBEE(this Transform BPNAMLNEDMJ, List<Transform> MKBIHGNJEKO = null)
	{
		if (MKBIHGNJEKO == null)
		{
			MKBIHGNJEKO = new List<Transform>();
		}
		MKBIHGNJEKO.AddRange(BPNAMLNEDMJ.GetComponentsInChildren<Transform>(includeInactive: true));
		BPNAMLNEDMJ.GetComponentsInChildren<Transform>();
		return MKBIHGNJEKO;
	}

	public static T PLEEIGGKEIJ<T>(this Transform OFMMBJAKPIN) where T : Component
	{
		T val = OFMMBJAKPIN.GetComponent<T>();
		if (val == null)
		{
			val = OFMMBJAKPIN.gameObject.AddComponent<T>();
		}
		return val;
	}

	public static T PLEEIGGKEIJ<T>(this GameObject PJIBLJBPEAO) where T : Component
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0009: Not a type handle*/;
	}

	public static GameObject OBBANAJKCJK(this Transform OFMMBJAKPIN, string LOFOELMBDBM)
	{
		Transform transform = OFMMBJAKPIN.Find(LOFOELMBDBM);
		if (transform == null)
		{
			GameObject gameObject = new GameObject(LOFOELMBDBM);
			gameObject.transform.SetParent(OFMMBJAKPIN);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localScale = Vector3.one;
			transform = gameObject.transform;
		}
		return transform.gameObject;
	}

	public static List<T> NCABPDCMOAC<T>(this Transform BPNAMLNEDMJ, List<T> MKBIHGNJEKO = null, int PHHJKGDEIFB = 0) where T : Component
	{
		if (MKBIHGNJEKO == null)
		{
			MKBIHGNJEKO = new List<T>();
		}
		MKBIHGNJEKO.AddRange(BPNAMLNEDMJ.GetComponentsInChildren<T>(includeInactive: true));
		BPNAMLNEDMJ.GetComponentsInChildren<Transform>();
		return MKBIHGNJEKO;
	}

	public static Transform NAGJNDMIAFA(this GameObject OCFPBMHKNFO, string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			return null;
		}
		string text = LOFOELMBDBM.ToLower();
		Transform result = null;
		Transform[] componentsInChildren = OCFPBMHKNFO.GetComponentsInChildren<Transform>(includeInactive: true);
		int i = 0;
		for (int num = componentsInChildren.Length; i < num; i++)
		{
			Transform transform = componentsInChildren[i];
			if (transform.name.ToLower() == text)
			{
				result = transform;
				break;
			}
		}
		return result;
	}
}
