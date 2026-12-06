using System;
using System.Collections.Generic;
using HT.Framework;
using LogEngine;
using UnityEngine;

public static class GEFOHDNPMNG
{
	private static Dictionary<Type, ABJAPFHONLN> AFKOLCBOEFD;

	public static IReadOnlyDictionary<Type, ABJAPFHONLN> BLBBOCBDHDO => AFKOLCBOEFD;

	public static void LAEHBHBOEEK<T>(bool EGANCKIGCDI = true) where T : DzMonoDebugBase
	{
		LAEHBHBOEEK(typeof(T), EGANCKIGCDI);
	}

	public static Transform NDCGOBKMNOM()
	{
		if (null == GameRoot.Instance.DebugRoot)
		{
			GameRoot.Instance.DebugRoot = new GameObject("Debug_Dynamic");
		}
		return GameRoot.Instance.DebugRoot.transform;
	}

	public static void AMDOPHHONNN<T>() where T : MonoBehaviour
	{
		if ((bool)GameRoot.Instance)
		{
			return;
		}
		if (!GameRoot.Instance.DebugRoot)
		{
			LoggerHelper.Error("添加Debug 功能组件失败");
			return;
		}
		T componentInChildren = GameRoot.Instance.DebugRoot.GetComponentInChildren<T>();
		if ((bool)componentInChildren)
		{
			GameObject gameObject = componentInChildren.gameObject;
			AFKOLCBOEFD?.Remove(typeof(T));
			LHNGKALMHLN.PEOMINCKAIK<T>(gameObject);
		}
	}

	public static void DLHGHIBKHBB()
	{
		try
		{
			AMDOPHHONNN<Gf2DebugManager>();
			LAEHBHBOEEK<Gf2DebugManager>(EGANCKIGCDI: false);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
		}
	}

	public static void IIHLCBECANG()
	{
		if (AFKOLCBOEFD != null)
		{
			List<Type> list = null;
			foreach (KeyValuePair<Type, ABJAPFHONLN> item in AFKOLCBOEFD)
			{
				if (item.Value is DarKovMonoDebugBase darKovMonoDebugBase)
				{
					if (list == null)
					{
						list = new List<Type>();
					}
					list.Add(item.Key);
					if (darKovMonoDebugBase != null)
					{
						UnityEngine.Object.Destroy(darKovMonoDebugBase.gameObject);
					}
				}
			}
			if (list != null)
			{
				foreach (Type item2 in list)
				{
					AFKOLCBOEFD.Remove(item2);
				}
			}
		}
		if (null != GameRoot.Instance && null != GameRoot.Instance.DebugRoot)
		{
			JMPIBOFMIAG.BJMOFBMFEGJ(GameRoot.Instance.DebugRoot.transform);
		}
	}

	public static void LAEHBHBOEEK(Type PAPJDGEPNMB, bool EGANCKIGCDI = true)
	{
		if ((EGANCKIGCDI && PPMJCNBLJDI(PAPJDGEPNMB)) || !typeof(ABJAPFHONLN).IsAssignableFrom(PAPJDGEPNMB))
		{
			return;
		}
		if (AFKOLCBOEFD == null)
		{
			AFKOLCBOEFD = new Dictionary<Type, ABJAPFHONLN>();
		}
		if (!GJGPDDAFGEK.JKLDDACAEPH())
		{
			return;
		}
		if (null == GameRoot.Instance.DebugRoot)
		{
			LoggerHelper.Error("添加Debug 功能组件失败");
			return;
		}
		Component[] componentsInChildren = GameRoot.Instance.DebugRoot.GetComponentsInChildren(PAPJDGEPNMB);
		if (componentsInChildren != null && componentsInChildren.Length != 0)
		{
			return;
		}
		GameObject gameObject = new GameObject();
		ABJAPFHONLN aBJAPFHONLN = (ABJAPFHONLN)gameObject.AddComponent(PAPJDGEPNMB);
		if (aBJAPFHONLN is MonoBehaviour)
		{
			if (!AFKOLCBOEFD.ContainsKey(aBJAPFHONLN.GetType()))
			{
				AFKOLCBOEFD.Add(aBJAPFHONLN.GetType(), aBJAPFHONLN);
			}
			gameObject.name = aBJAPFHONLN.NFOHNMBCPAM();
			Transform transform = GameRoot.Instance.DebugRoot.transform;
			if (aBJAPFHONLN is DarKovMonoDebugBase darKovMonoDebugBase)
			{
				transform = JMPIBOFMIAG.IMHLDLBCLFP(transform, darKovMonoDebugBase.DMEBMIFKMJC());
			}
			gameObject.transform.parent = transform;
		}
	}

	private static bool PPMJCNBLJDI(Type PAPJDGEPNMB)
	{
		string name = PAPJDGEPNMB.Name;
		if (name == "Gf2DebugManager")
		{
			return true;
		}
		return false;
	}

	public static T CNHHMFDDDEK<T>() where T : class, ABJAPFHONLN
	{
		Type typeFromHandle = typeof(T);
		if (AFKOLCBOEFD == null)
		{
			return null;
		}
		if (!AFKOLCBOEFD.TryGetValue(typeFromHandle, out var value))
		{
			return null;
		}
		return value as T;
	}
}
