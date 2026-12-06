using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class DHEJCBNJNOA
{
	[CompilerGenerated]
	private Dictionary<Type, HBFIIKAOBKH> ELLJNIMPOBL__BackingField = new Dictionary<Type, HBFIIKAOBKH>();

	[SerializeField]
	internal int Limit = 100;

	protected Dictionary<Type, HBFIIKAOBKH> LAJOAMCBFMB
	{
		[CompilerGenerated]
		get
		{
			return ELLJNIMPOBL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ELLJNIMPOBL__BackingField = value;
		}
	}

	public void LOGCFBDBEHB<T>(T[] DODPDDPLAEK) where T : class, FPFDELFLLNI, new()
	{
		if (DODPDDPLAEK != null)
		{
			Type typeFromHandle = typeof(T);
			if (!LAJOAMCBFMB.ContainsKey(typeFromHandle))
			{
				LAJOAMCBFMB.Add(typeFromHandle, new HBFIIKAOBKH(Limit));
			}
			for (int i = 0; i < DODPDDPLAEK.Length; i++)
			{
				LAJOAMCBFMB.get_Item(typeFromHandle).GCKELGPBNCK(DODPDDPLAEK[i]);
			}
		}
	}

	public FPFDELFLLNI JCOAMEFCCJG(Type PAPJDGEPNMB)
	{
		if (!LAJOAMCBFMB.ContainsKey(PAPJDGEPNMB))
		{
			LAJOAMCBFMB.Add(PAPJDGEPNMB, new HBFIIKAOBKH(Limit));
		}
		return LAJOAMCBFMB.get_Item(PAPJDGEPNMB).JCOAMEFCCJG(PAPJDGEPNMB);
	}

	public int BDCONIHFGFN<T>() where T : class, FPFDELFLLNI, new()
	{
		Type typeFromHandle = typeof(T);
		if (LAJOAMCBFMB.ContainsKey(typeFromHandle))
		{
			return LAJOAMCBFMB.get_Item(typeFromHandle).PLOJGEPEHHL;
		}
		return 0;
	}

	public void LOGCFBDBEHB<T>(List<T> DODPDDPLAEK) where T : class, FPFDELFLLNI, new()
	{
		if (DODPDDPLAEK != null)
		{
			Type typeFromHandle = typeof(T);
			if (!LAJOAMCBFMB.ContainsKey(typeFromHandle))
			{
				LAJOAMCBFMB.Add(typeFromHandle, new HBFIIKAOBKH(Limit));
			}
			for (int i = 0; i < DODPDDPLAEK.Count; i++)
			{
				LAJOAMCBFMB.get_Item(typeFromHandle).GCKELGPBNCK(DODPDDPLAEK.get_Item(i));
			}
			DODPDDPLAEK.Clear();
		}
	}

	public void KGMHJINBNED()
	{
		foreach (KeyValuePair<Type, HBFIIKAOBKH> item in LAJOAMCBFMB)
		{
			item.Value.NIJCKENBIHJ();
		}
	}

	public void NIJCKENBIHJ(Type PAPJDGEPNMB)
	{
		if (LAJOAMCBFMB.ContainsKey(PAPJDGEPNMB))
		{
			LAJOAMCBFMB.get_Item(PAPJDGEPNMB).NIJCKENBIHJ();
		}
	}

	public void GCKELGPBNCK(FPFDELFLLNI JABEBJILAHI)
	{
		if (JABEBJILAHI != null)
		{
			Type type = JABEBJILAHI.GetType();
			if (!LAJOAMCBFMB.ContainsKey(type))
			{
				LAJOAMCBFMB.Add(type, new HBFIIKAOBKH(Limit));
			}
			LAJOAMCBFMB.get_Item(type).GCKELGPBNCK(JABEBJILAHI);
		}
	}

	public T JCOAMEFCCJG<T>() where T : class, FPFDELFLLNI, new()
	{
		Type typeFromHandle = typeof(T);
		if (!LAJOAMCBFMB.ContainsKey(typeFromHandle))
		{
			LAJOAMCBFMB.Add(typeFromHandle, new HBFIIKAOBKH(Limit));
		}
		return LAJOAMCBFMB.get_Item(typeFromHandle).JCOAMEFCCJG<T>();
	}
}
