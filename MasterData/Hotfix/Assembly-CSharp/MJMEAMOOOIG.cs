using System;
using System.Collections.Generic;
using UnityEngine;

public class MJMEAMOOOIG<TKey>
{
	private Dictionary<TKey, Stack<GameObject>> BGIBAOCFLIH = new Dictionary<TKey, Stack<GameObject>>();

	private global::DBLDMAKHLAP<TKey> DONJFAGDOKH;

	public GameObject KIOMHMGBHLJ(TKey LJOKKHADJFE)
	{
		GameObject gameObject = null;
		Stack<GameObject> stack = EKIFDOHFGPC(LJOKKHADJFE);
		if (stack.Count > 0)
		{
			gameObject = stack.Pop();
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
		}
		else
		{
			gameObject = DONJFAGDOKH.OFAKLPKEPBD(LJOKKHADJFE);
		}
		return gameObject;
	}

	public void BGEOHDGJPOC()
	{
		foreach (KeyValuePair<TKey, Stack<GameObject>> item in BGIBAOCFLIH)
		{
			foreach (GameObject item2 in item.Value)
			{
				DONJFAGDOKH.GCCMABMJBBD(item2);
			}
			item.Value.Clear();
		}
		BGIBAOCFLIH.Clear();
	}

	public void PAGFAABHEIO(TKey LJOKKHADJFE, GameObject BPNAMLNEDMJ, bool NPAPDIMPIKI = true)
	{
		Stack<GameObject> stack = EKIFDOHFGPC(LJOKKHADJFE);
		if (NPAPDIMPIKI && BPNAMLNEDMJ.activeSelf)
		{
			BPNAMLNEDMJ.SetActive(value: false);
		}
		stack.Push(BPNAMLNEDMJ);
	}

	public MJMEAMOOOIG(global::DBLDMAKHLAP<TKey> PJNLDLICOFL)
	{
		DONJFAGDOKH = PJNLDLICOFL;
	}

	public void NNJLDKHDFBH()
	{
		foreach (KeyValuePair<TKey, Stack<GameObject>> item in BGIBAOCFLIH)
		{
			foreach (GameObject item2 in item.Value)
			{
				if (item2.activeSelf)
				{
					item2.SetActive(value: false);
				}
			}
		}
	}

	private Stack<GameObject> EKIFDOHFGPC(TKey LJOKKHADJFE)
	{
		if (!BGIBAOCFLIH.TryGetValue(LJOKKHADJFE, out var value))
		{
			value = new Stack<GameObject>();
			BGIBAOCFLIH.Add(LJOKKHADJFE, value);
		}
		return value;
	}

	private void JINIODJDKNB(TKey LJOKKHADJFE, Action<TKey, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null)
	{
		Stack<GameObject> stack = EKIFDOHFGPC(LJOKKHADJFE);
		if (stack.Count > 0)
		{
			GameObject gameObject = stack.Pop();
			if (!gameObject.activeSelf)
			{
				gameObject.SetActive(value: true);
			}
			JJKNCOLEFOO?.Invoke(LJOKKHADJFE, gameObject, LCHDHKPOFMB);
		}
		else
		{
			DONJFAGDOKH.IJKAHFLAHLG(LJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
		}
	}
}
