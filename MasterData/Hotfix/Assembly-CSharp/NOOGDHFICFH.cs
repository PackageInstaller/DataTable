using System.Collections.Generic;
using UnityEngine;

public class NOOGDHFICFH<T> : BJLBFAPINPC where T : DBHGHBPDJLL, new()
{
	private readonly Stack<DBHGHBPDJLL> FPNGIMLPIBK = new Stack<DBHGHBPDJLL>();

	private readonly bool AOHIHPLCCAN = true;

	public T GMBACJEEACH()
	{
		if (FPNGIMLPIBK.Count == 0)
		{
			return new T();
		}
		return (T)FPNGIMLPIBK.Pop();
	}

	public void NALMLFBHNBK(T FEEFMPNHIOM)
	{
		if (FEEFMPNHIOM != null)
		{
			FEEFMPNHIOM.NALMLFBHNBK();
			FPNGIMLPIBK.Push(FEEFMPNHIOM);
		}
	}

	public NOOGDHFICFH(bool FEIOEFAAIEB = true)
	{
		AOHIHPLCCAN = FEIOEFAAIEB;
	}

	public void GCOIBHGFMOC()
	{
		foreach (DBHGHBPDJLL item in FPNGIMLPIBK)
		{
			item.GCOIBHGFMOC();
		}
		FPNGIMLPIBK.Clear();
	}

	public void NALMLFBHNBK(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null)
		{
			if (!(BPNAMLNEDMJ is T fEEFMPNHIOM))
			{
				Debug.LogError("ObjectPool: Release object that is not of type： " + typeof(T));
			}
			else
			{
				NALMLFBHNBK(fEEFMPNHIOM);
			}
		}
	}
}
