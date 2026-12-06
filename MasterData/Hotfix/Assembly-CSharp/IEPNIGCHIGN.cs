using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class IEPNIGCHIGN<T> where T : MonoBehaviour
{
	private Dictionary<string, Stack<T>> NEOLMGECBGI = new Dictionary<string, Stack<T>>();

	private Dictionary<T, string> NHGALDPEBDD = new Dictionary<T, string>();

	private Transform NMMILDIJDLE;

	public IEPNIGCHIGN(Transform NMMILDIJDLE = null)
	{
		this.NMMILDIJDLE = NMMILDIJDLE;
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<T, string> item in NHGALDPEBDD)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Key.gameObject);
		}
		NEOLMGECBGI.Clear();
		NHGALDPEBDD.Clear();
	}

	public T FFIDBACBGBP(string AIAFJJENNMK)
	{
		if (NEOLMGECBGI.TryGetValue(AIAFJJENNMK, out var value) && value.Count > 0)
		{
			T val = value.Pop();
			val.KJKHOEOBEPE(JLDANEKNAAH: true);
			return val;
		}
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(AIAFJJENNMK);
		if (gameObject == null)
		{
			LoggerHelper.Error("不存在 " + AIAFJJENNMK + " 的资源！");
			return null;
		}
		if (NMMILDIJDLE != null)
		{
			gameObject.transform.SetParent(NMMILDIJDLE);
		}
		gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		T val2 = gameObject.GetComponent<T>() ?? gameObject.AddComponent<T>();
		NHGALDPEBDD.set_Item(val2, AIAFJJENNMK);
		return val2;
	}

	public void BCBFIPBDBGO(T BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		BPNAMLNEDMJ.transform.SetParent(NMMILDIJDLE);
		BPNAMLNEDMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (NHGALDPEBDD.TryGetValue(BPNAMLNEDMJ, out var value))
		{
			if (!NEOLMGECBGI.ContainsKey(value))
			{
				NEOLMGECBGI.Add(value, new Stack<T>());
			}
			NEOLMGECBGI.get_Item(value).Push(BPNAMLNEDMJ);
		}
		else
		{
			LoggerHelper.Error("objAssetPaths中没找到对应的assetPath");
		}
	}
}
