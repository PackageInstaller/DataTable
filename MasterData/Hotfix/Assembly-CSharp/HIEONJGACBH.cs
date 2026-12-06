using System;
using System.Collections.Generic;

public class HIEONJGACBH
{
	private Dictionary<Type, LDLCHBMNCCJ> ELPCHDDGFPI;

	public HIEONJGACBH()
	{
		ELPCHDDGFPI = new Dictionary<Type, LDLCHBMNCCJ>(10);
	}

	public T GMBACJEEACH<T>() where T : LDLCHBMNCCJ, new()
	{
		Type typeFromHandle = typeof(T);
		LDLCHBMNCCJ value = null;
		if (!ELPCHDDGFPI.TryGetValue(typeFromHandle, out value))
		{
			value = OBGJONIGANO<T>();
		}
		return value as T;
	}

	public T OBGJONIGANO<T>() where T : LDLCHBMNCCJ, new()
	{
		Type typeFromHandle = typeof(T);
		LDLCHBMNCCJ lDLCHBMNCCJ = null;
		lDLCHBMNCCJ = new T();
		ELPCHDDGFPI.Add(typeFromHandle, lDLCHBMNCCJ);
		lDLCHBMNCCJ.PEFEECLIDJG();
		return lDLCHBMNCCJ as T;
	}

	public void AJADEGGCNOK()
	{
		foreach (KeyValuePair<Type, LDLCHBMNCCJ> item in ELPCHDDGFPI)
		{
			item.Value?.AJADEGGCNOK();
		}
	}

	public void BGEOHDGJPOC()
	{
		foreach (KeyValuePair<Type, LDLCHBMNCCJ> item in ELPCHDDGFPI)
		{
			item.Value?.BGEOHDGJPOC();
		}
	}

	public void PEFEECLIDJG()
	{
		foreach (KeyValuePair<Type, LDLCHBMNCCJ> item in ELPCHDDGFPI)
		{
			item.Value?.PEFEECLIDJG();
		}
	}
}
