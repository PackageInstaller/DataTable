using System.Collections.Generic;
using UnityEngine;

namespace Flux;

public class TypeLoopPool<T> where T : Object
{
	public T prefab;

	public int Max = 5;

	public int curIndex;

	public int genCount;

	private List<T> totalList = new List<T>();

	public TypeLoopPool(T prefab, int Max)
	{
		this.prefab = prefab;
		this.Max = Max;
	}

	public T GetOne()
	{
		if (genCount < Max)
		{
			T val = Object.Instantiate(prefab);
			totalList.Add(val);
			genCount++;
			curIndex++;
			return val;
		}
		if (curIndex >= Max)
		{
			curIndex %= Max;
		}
		return totalList.get_Item(curIndex++);
	}
}
