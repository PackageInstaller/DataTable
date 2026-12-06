using System;
using System.Collections.Generic;
using CommonFrameWork;

public class FOIODEOPAEC : Singleton<FOIODEOPAEC>
{
	private Dictionary<Type, HHALNMCNFFP> GMAKIEFOBKL = new Dictionary<Type, HHALNMCNFFP>();

	public void KGMHJINBNED()
	{
		foreach (KeyValuePair<Type, HHALNMCNFFP> item in GMAKIEFOBKL)
		{
			item.Value.KGMHJINBNED();
		}
		GMAKIEFOBKL.Clear();
	}

	public T GMBACJEEACH<T>() where T : class, IFAGNBBCIOJ
	{
		Type typeFromHandle = typeof(T);
		if (!GMAKIEFOBKL.TryGetValue(typeFromHandle, out var value))
		{
			value = new HHALNMCNFFP(typeFromHandle);
			GMAKIEFOBKL.Add(typeFromHandle, value);
		}
		return value.GMBACJEEACH() as T;
	}

	public void GBCNPCHKCBF(IFAGNBBCIOJ IEELGIJIDAL)
	{
		if (IEELGIJIDAL != null)
		{
			Type type = IEELGIJIDAL.GetType();
			if (GMAKIEFOBKL.TryGetValue(type, out var value))
			{
				value.GBCNPCHKCBF(IEELGIJIDAL);
			}
		}
	}
}
