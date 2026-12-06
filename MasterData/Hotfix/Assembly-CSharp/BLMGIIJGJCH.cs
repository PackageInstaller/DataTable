using System.Collections.Generic;
using LogEngine;
using UnityEngine;

public class BLMGIIJGJCH<T> where T : MonoBehaviour
{
	private Dictionary<GameObject, Stack<T>> NEOLMGECBGI = new Dictionary<GameObject, Stack<T>>();

	private Dictionary<T, GameObject> JKGJJNKBHCJ = new Dictionary<T, GameObject>();

	private Transform NMMILDIJDLE;

	public T FFIDBACBGBP(GameObject JOKHGFMKLHL)
	{
		if (JOKHGFMKLHL == null)
		{
			LoggerHelper.Error("prefab is null！");
			return null;
		}
		if (NEOLMGECBGI.TryGetValue(JOKHGFMKLHL, out var value) && value.Count > 0)
		{
			T val = value.Pop();
			val.KJKHOEOBEPE(JLDANEKNAAH: true);
			return val;
		}
		GameObject gameObject = Object.Instantiate(JOKHGFMKLHL);
		if (NMMILDIJDLE != null)
		{
			gameObject.transform.SetParent(NMMILDIJDLE);
		}
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		T val2 = gameObject.GetComponent<T>() ?? gameObject.AddComponent<T>();
		JKGJJNKBHCJ.set_Item(val2, JOKHGFMKLHL);
		return val2;
	}

	public BLMGIIJGJCH(Transform NMMILDIJDLE = null)
	{
		this.NMMILDIJDLE = NMMILDIJDLE;
	}

	public void BCBFIPBDBGO(T BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		BPNAMLNEDMJ.transform.SetParent(NMMILDIJDLE);
		BPNAMLNEDMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (JKGJJNKBHCJ.TryGetValue(BPNAMLNEDMJ, out var value))
		{
			if (!NEOLMGECBGI.ContainsKey(value))
			{
				NEOLMGECBGI.Add(value, new Stack<T>());
			}
			NEOLMGECBGI.get_Item(value).Push(BPNAMLNEDMJ);
		}
		else
		{
			LoggerHelper.Error("objAssetPrefabs中没找到对应的prefab");
		}
	}
}
