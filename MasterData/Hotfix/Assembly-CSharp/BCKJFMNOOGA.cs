using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class BCKJFMNOOGA<T>
{
	private const int COCFCHHAAGP = 512;

	public const int JCLKPEGJPFH = 64;

	protected List<T> JPBAIFDJLKK;

	protected Stack<T> IAKMOPAGOIF;

	protected int EHENEIKEEOM;

	private Func<T> NJNNEHDPCGC;

	protected virtual void ONEHGGIODLF(T GIANBBJADPH)
	{
	}

	protected virtual void GDPEOOJLBDO(T GIANBBJADPH)
	{
	}

	public virtual void GCOIBHGFMOC(T GIANBBJADPH)
	{
		IAKMOPAGOIF.Push(GIANBBJADPH);
	}

	public T KIOMHMGBHLJ()
	{
		T val = default;
		if (IAKMOPAGOIF.Count == 0)
		{
			if (JPBAIFDJLKK.Count < JPBAIFDJLKK.Capacity)
			{
				val = EELHDEPOPMM();
				JPBAIFDJLKK.Add(val);
			}
			else if (JPBAIFDJLKK.Capacity < EHENEIKEEOM)
			{
				List<T> list = new List<T>(Mathf.Min(JPBAIFDJLKK.Capacity + Mathf.Min(JPBAIFDJLKK.Capacity, 64), EHENEIKEEOM));
				list.AddRange(JPBAIFDJLKK);
				JPBAIFDJLKK.Clear();
				JPBAIFDJLKK = list;
				val = EELHDEPOPMM();
				JPBAIFDJLKK.Add(val);
			}
			else if (JPBAIFDJLKK.Capacity < 512)
			{
				ICGIBJMKKJL.JDBICMFCDPD("Pool capacity out of mMaxEmptyCapacity");
				List<T> list2 = new List<T>(Mathf.Min(JPBAIFDJLKK.Capacity + 64, 512));
				list2.AddRange(JPBAIFDJLKK);
				JPBAIFDJLKK.Clear();
				JPBAIFDJLKK = list2;
				val = EELHDEPOPMM();
				JPBAIFDJLKK.Add(val);
			}
			else
			{
				ICGIBJMKKJL.HCACLDKOOCC("Pool is full, can't acquire object");
			}
		}
		else
		{
			val = IAKMOPAGOIF.Pop();
		}
		return val;
	}

	private T EELHDEPOPMM()
	{
		T val = NJNNEHDPCGC();
		ONEHGGIODLF(val);
		return val;
	}

	protected virtual void JDFEKNLEHBK()
	{
	}

	public void FCPGOMPBDOK()
	{
		JDFEKNLEHBK();
		IAKMOPAGOIF.Clear();
		JPBAIFDJLKK.Clear();
		JPBAIFDJLKK = null;
	}

	public BCKJFMNOOGA(Func<T> NJNNEHDPCGC, int OKIHDECNDKB, int AOMCFPFOEJK)
	{
		this.NJNNEHDPCGC = NJNNEHDPCGC;
		EHENEIKEEOM = Mathf.Min(AOMCFPFOEJK, 512);
		JPBAIFDJLKK = new List<T>(OKIHDECNDKB);
		IAKMOPAGOIF = new Stack<T>(OKIHDECNDKB);
	}

	public bool GHOPOMMHCNM()
	{
		if (IAKMOPAGOIF.Count > 0 || JPBAIFDJLKK.Count < JPBAIFDJLKK.Capacity || JPBAIFDJLKK.Capacity < EHENEIKEEOM)
		{
			return true;
		}
		return false;
	}

	public void LPGHBBNLIFA()
	{
		for (int i = 0; i < JPBAIFDJLKK.Capacity; i++)
		{
			T item = EELHDEPOPMM();
			JPBAIFDJLKK.Add(item);
			IAKMOPAGOIF.Push(item);
		}
	}
}
