using System;
using System.Collections.Generic;
using UnityEngine.Rendering;

public class BHHDGENKCJH
{
	private Dictionary<Type, object> DNDOKCJECJF = new Dictionary<Type, object>();

	public ObjectPool<T> EKIFDOHFGPC<T>() where T : class, JDLFPCJFJHK, new()
	{
		Type typeFromHandle = typeof(T);
		if (!DNDOKCJECJF.ContainsKey(typeFromHandle))
		{
			ObjectPool<T> value = new ObjectPool<T>(null, (T x) =>
			{
				x.NALMLFBHNBK();
			}, collectionCheck: true, (T x) =>
			{
				x.GCOIBHGFMOC();
			});
			DNDOKCJECJF.set_Item(typeFromHandle, (object)value);
		}
		return (ObjectPool<T>)DNDOKCJECJF.get_Item(typeFromHandle);
	}

	public void FCPGOMPBDOK<T>()
	{
		Type typeFromHandle = typeof(T);
		if (DNDOKCJECJF.TryGetValue(typeFromHandle, out var value))
		{
			typeof(ObjectPool<>).MakeGenericType(typeFromHandle).GetMethod("Destroy")?.Invoke(value, null);
			DNDOKCJECJF.Remove(typeFromHandle);
		}
	}

	public void NALMLFBHNBK<T>(T BPNAMLNEDMJ) where T : class, JDLFPCJFJHK, new()
	{
		Type typeFromHandle = typeof(T);
		if (DNDOKCJECJF.TryGetValue(typeFromHandle, out var value) && value is ObjectPool<T> objectPool)
		{
			objectPool.Release(BPNAMLNEDMJ);
		}
	}

	public T KIOMHMGBHLJ<T>() where T : class, JDLFPCJFJHK, new()
	{
		return EKIFDOHFGPC<T>().Get();
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<Type, object> item in DNDOKCJECJF)
		{
			typeof(ObjectPool<>).MakeGenericType(item.Key).GetMethod("Destroy")?.Invoke(item.Value, null);
		}
		DNDOKCJECJF.Clear();
	}

	public void PBDGFGDCOEO<T>() where T : class, JDLFPCJFJHK, new()
	{
		EKIFDOHFGPC<T>()?.Destroy();
	}
}
