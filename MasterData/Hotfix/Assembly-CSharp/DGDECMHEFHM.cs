using System;
using System.Collections.Generic;

public class DGDECMHEFHM
{
	private Dictionary<Type, BJLBFAPINPC> DNDOKCJECJF = new Dictionary<Type, BJLBFAPINPC>();

	private global::NOOGDHFICFH<T> EKIFDOHFGPC<T>() where T : class, DBHGHBPDJLL, new()
	{
		Type typeFromHandle = typeof(T);
		if (!DNDOKCJECJF.ContainsKey(typeFromHandle))
		{
			global::NOOGDHFICFH<T> value = new global::NOOGDHFICFH<T>();
			DNDOKCJECJF.set_Item(typeFromHandle, (BJLBFAPINPC)value);
		}
		return (global::NOOGDHFICFH<T>)DNDOKCJECJF.get_Item(typeFromHandle);
	}

	public void NALMLFBHNBK<T>(T BPNAMLNEDMJ) where T : class, DBHGHBPDJLL, new()
	{
		Type typeFromHandle = typeof(T);
		if (DNDOKCJECJF.TryGetValue(typeFromHandle, out var value))
		{
			value.NALMLFBHNBK(BPNAMLNEDMJ);
		}
	}

	public T KIOMHMGBHLJ<T>() where T : class, DBHGHBPDJLL, new()
	{
		return EKIFDOHFGPC<T>().GMBACJEEACH();
	}

	public void NALMLFBHNBK(object BPNAMLNEDMJ)
	{
		Type type = BPNAMLNEDMJ.GetType();
		if (DNDOKCJECJF.TryGetValue(type, out var value))
		{
			value.NALMLFBHNBK(BPNAMLNEDMJ);
		}
	}

	public void FCPGOMPBDOK<T>() where T : class, DBHGHBPDJLL, new()
	{
		Type typeFromHandle = typeof(T);
		if (DNDOKCJECJF.TryGetValue(typeFromHandle, out var value))
		{
			value.GCOIBHGFMOC();
			DNDOKCJECJF.Remove(typeFromHandle);
		}
	}

	public void GCOIBHGFMOC()
	{
		foreach (KeyValuePair<Type, BJLBFAPINPC> item in DNDOKCJECJF)
		{
			item.Value.GCOIBHGFMOC();
		}
		DNDOKCJECJF.Clear();
	}
}
