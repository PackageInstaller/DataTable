using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class FJLLGMIJKHI
{
	private Dictionary<string, Stack<GameObject>> NEOLMGECBGI = new Dictionary<string, Stack<GameObject>>();

	private Dictionary<GameObject, string> NHGALDPEBDD = new Dictionary<GameObject, string>();

	private Transform NMMILDIJDLE;

	public GameObject FFIDBACBGBP(string AIAFJJENNMK)
	{
		if (NEOLMGECBGI.TryGetValue(AIAFJJENNMK, out var value) && value.Count > 0)
		{
			GameObject gameObject = value.Pop();
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			return gameObject;
		}
		GameObject gameObject2 = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(AIAFJJENNMK);
		if (gameObject2 == null)
		{
			LoggerHelper.Error("不存在 " + AIAFJJENNMK + " 的资源！");
			return null;
		}
		if (NMMILDIJDLE != null)
		{
			gameObject2.transform.SetParent(NMMILDIJDLE);
		}
		NHGALDPEBDD.set_Item(gameObject2, AIAFJJENNMK);
		gameObject2.KJKHOEOBEPE(JLDANEKNAAH: true);
		return gameObject2;
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<GameObject, string> item in NHGALDPEBDD)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Key.gameObject);
		}
		NEOLMGECBGI.Clear();
		NHGALDPEBDD.Clear();
	}

	public void BCBFIPBDBGO(GameObject BPNAMLNEDMJ)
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
				NEOLMGECBGI.Add(value, new Stack<GameObject>());
			}
			NEOLMGECBGI.get_Item(value).Push(BPNAMLNEDMJ);
		}
		else
		{
			LoggerHelper.Error("objAssetPaths中没找到对应的assetPath");
		}
	}

	public FJLLGMIJKHI(Transform NMMILDIJDLE = null)
	{
		this.NMMILDIJDLE = NMMILDIJDLE;
	}
}
