using System.Collections.Generic;
using UnityEngine;

public class GBECKOHCKLL<T> where T : FLDHBPKBEDM, new()
{
	protected Stack<T> NOCDPDPMOEI = new Stack<T>();

	public void EDLJJHODPGI(T OIAPNLFMIFI, Transform HIEMEMMPBIM)
	{
		NOCDPDPMOEI.Push(OIAPNLFMIFI);
		OIAPNLFMIFI.NIJCKENBIHJ(HIEMEMMPBIM);
	}

	public T EEHDNOKMDPB(Transform NMMILDIJDLE)
	{
		if (NOCDPDPMOEI.Count == 0)
		{
			T result = new T();
			result.LPGHBBNLIFA(NMMILDIJDLE);
			return result;
		}
		T result2 = NOCDPDPMOEI.Pop();
		result2.GGMBBFPLMHH(NMMILDIJDLE);
		return result2;
	}

	public void NIJCKENBIHJ()
	{
		foreach (T item in NOCDPDPMOEI)
		{
			item.GCOIBHGFMOC();
		}
		NOCDPDPMOEI.Clear();
	}
}
