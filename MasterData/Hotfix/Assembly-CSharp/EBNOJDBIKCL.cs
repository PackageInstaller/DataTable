using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class EBNOJDBIKCL
{
	private Dictionary<string, Queue<GameObject>> FIBIHEGNDFO = new Dictionary<string, Queue<GameObject>>();

	private Transform GLBFMEOGCKC;

	public void MKPIHHGMKLH(GameObject BPNAMLNEDMJ)
	{
		string name = BPNAMLNEDMJ.name;
		if (!FIBIHEGNDFO.ContainsKey(name))
		{
			FIBIHEGNDFO.Add(name, new Queue<GameObject>());
		}
		FIBIHEGNDFO.get_Item(name).Enqueue(BPNAMLNEDMJ);
		BPNAMLNEDMJ.SetActive(value: false);
	}

	public void GEMNPCKGAIA(string LPDEJPJJGNE, int CCFNJIAIHMB)
	{
		if (!FIBIHEGNDFO.TryGetValue(LPDEJPJJGNE, out var value))
		{
			value = new Queue<GameObject>(CCFNJIAIHMB);
			FIBIHEGNDFO.Add(LPDEJPJJGNE, value);
		}
		if (value.Count >= CCFNJIAIHMB)
		{
			return;
		}
		for (int i = value.Count; i < CCFNJIAIHMB; i++)
		{
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(FFHMEDHDOCG.MELMBNMOKGO(LPDEJPJJGNE));
			if (gameObject != null)
			{
				gameObject.name = LPDEJPJJGNE;
				gameObject.transform.SetParent(GLBFMEOGCKC);
				gameObject.SetActive(value: false);
				value.Enqueue(gameObject);
			}
			else
			{
				LoggerHelper.Error("预载相机预设失败:" + LPDEJPJJGNE);
			}
		}
	}

	public void FOKKKJPIAMN(Transform DAFGKDADOIJ)
	{
		GLBFMEOGCKC = DAFGKDADOIJ;
	}

	public GameObject MKJAGHBNNEC(string LPDEJPJJGNE, int KLJHBFBJJOE = 3)
	{
		if (FIBIHEGNDFO.TryGetValue(LPDEJPJJGNE, out var value) && value.Count > KLJHBFBJJOE)
		{
			GameObject gameObject = value.Dequeue();
			gameObject.SetActive(value: true);
			return gameObject;
		}
		GameObject gameObject2 = Singleton<JIHMNDGPNMF>.Instance.KMMGLNHOJDD(LPDEJPJJGNE);
		gameObject2.name = LPDEJPJJGNE;
		gameObject2.transform.SetParent(GLBFMEOGCKC);
		return gameObject2;
	}

	public void PHMHPHKHHJD()
	{
		foreach (KeyValuePair<string, Queue<GameObject>> item in FIBIHEGNDFO)
		{
			Queue<GameObject> value = item.Value;
			foreach (GameObject item2 in value)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2);
			}
			value.Clear();
		}
		FIBIHEGNDFO.Clear();
	}
}
