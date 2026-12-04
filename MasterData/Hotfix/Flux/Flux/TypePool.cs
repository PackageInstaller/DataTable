using System;
using System.Collections.Generic;
using UnityEngine;

namespace Flux;

public class TypePool<T> where T : Behaviour
{
	public T prefab;

	public Action<T> RecyleAction;

	private Queue<T> unUseQue = new Queue<T>();

	public TypePool(T prefab, Action<T> recyleAction)
	{
		RecyleAction = recyleAction;
		this.prefab = prefab;
	}

	public T GetOne()
	{
		if (unUseQue.Count > 0)
		{
			return unUseQue.Dequeue();
		}
		return UnityEngine.Object.Instantiate(prefab);
	}

	public void Recyle(T rec)
	{
		unUseQue.Enqueue(rec);
		RecyleAction?.Invoke(rec);
	}
}
