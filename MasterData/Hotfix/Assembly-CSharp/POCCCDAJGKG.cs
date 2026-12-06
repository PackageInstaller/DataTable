using System;
using System.Collections.Generic;

public sealed class POCCCDAJGKG
{
	private readonly uint[] PEBHGNIHGHJ;

	private readonly HashSet<uint> AECINKNFLNH;

	private readonly Dictionary<uint, uint> GDPMCMFHHDJ;

	public IReadOnlyList<uint> ACMKDNJAOPM => PEBHGNIHGHJ;

	public int OIONPMGFGGK => PEBHGNIHGHJ.Length;

	public int LCBAEAOCNBB => GDPMCMFHHDJ.Count;

	public uint FALDEJNLHKM()
	{
		for (int i = 0; i < PEBHGNIHGHJ.Length; i++)
		{
			if (!GDPMCMFHHDJ.ContainsKey(PEBHGNIHGHJ[i]))
			{
				return PEBHGNIHGHJ[i];
			}
		}
		return 0u;
	}

	internal uint[] IFGHPHANGHH()
	{
		return (uint[])PEBHGNIHGHJ.Clone();
	}

	private void IEOJPHIFHBF(uint CBJNDIILHBB)
	{
		if (CBJNDIILHBB == 0 || !AECINKNFLNH.Contains(CBJNDIILHBB))
		{
			throw new ArgumentOutOfRangeException("slotId");
		}
	}

	public IReadOnlyList<MDLIGFFKGIA> KDJHGPCBHLB()
	{
		List<MDLIGFFKGIA> list = new List<MDLIGFFKGIA>(LCBAEAOCNBB);
		for (int i = 0; i < PEBHGNIHGHJ.Length; i++)
		{
			uint num = PEBHGNIHGHJ[i];
			if (GDPMCMFHHDJ.TryGetValue(num, out var value))
			{
				list.Add(new MDLIGFFKGIA(num, value));
			}
		}
		return list;
	}

	public bool KBOKGHGIICP(POCCCDAJGKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null || OIONPMGFGGK != FAGMGGJEEDO.OIONPMGFGGK)
		{
			return false;
		}
		for (int i = 0; i < PEBHGNIHGHJ.Length; i++)
		{
			if (!FAGMGGJEEDO.AECINKNFLNH.Contains(PEBHGNIHGHJ[i]))
			{
				return false;
			}
		}
		return true;
	}

	private POCCCDAJGKG(uint[] LAOFHLLPFFC, Dictionary<uint, uint> PGKLMDMKLIC)
	{
		PEBHGNIHGHJ = LAOFHLLPFFC;
		AECINKNFLNH = new HashSet<uint>(LAOFHLLPFFC);
		GDPMCMFHHDJ = PGKLMDMKLIC;
	}

	public bool PLLPKMHPMNO(POCCCDAJGKG FAGMGGJEEDO)
	{
		if (!KBOKGHGIICP(FAGMGGJEEDO))
		{
			return false;
		}
		for (int i = 0; i < PEBHGNIHGHJ.Length; i++)
		{
			if (DINABJJDKJM(PEBHGNIHGHJ[i]) != FAGMGGJEEDO.DINABJJDKJM(PEBHGNIHGHJ[i]))
			{
				return false;
			}
		}
		return true;
	}

	internal Dictionary<uint, uint> FDIFJALEBNA()
	{
		return new Dictionary<uint, uint>(GDPMCMFHHDJ);
	}

	public BAOKGOCAALM CGFAJKMLKDE()
	{
		return new BAOKGOCAALM(this);
	}

	internal static POCCCDAJGKG HPBALHJKEFM(IEnumerable<uint> LAOFHLLPFFC, IEnumerable<KeyValuePair<uint, uint>> PGKLMDMKLIC)
	{
		POCCCDAJGKG pOCCCDAJGKG = LFEJBIAGOFG(LAOFHLLPFFC);
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (KeyValuePair<uint, uint> item in PGKLMDMKLIC)
		{
			dictionary.set_Item(item.Key, item.Value);
		}
		return new POCCCDAJGKG(pOCCCDAJGKG.IFGHPHANGHH(), dictionary);
	}

	public static bool HLCMLHODOEA(IEnumerable<uint> LAOFHLLPFFC, IEnumerable<MDLIGFFKGIA> MHIBAOFGPKA, out POCCCDAJGKG MJCKAFAFJCH, out string PGJKIKKCAPJ)
	{
		MJCKAFAFJCH = null;
		PGJKIKKCAPJ = null;
		if (LAOFHLLPFFC == null)
		{
			PGJKIKKCAPJ = "Slot ids cannot be null.";
			return false;
		}
		List<uint> list = new List<uint>();
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (uint item in LAOFHLLPFFC)
		{
			if (item == 0)
			{
				PGJKIKKCAPJ = "A slot id must be greater than zero.";
				return false;
			}
			if (!hashSet.Add(item))
			{
				PGJKIKKCAPJ = $"Slot id {item} is duplicated.";
				return false;
			}
			list.Add(item);
		}
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		HashSet<uint> hashSet2 = new HashSet<uint>();
		if (MHIBAOFGPKA != null)
		{
			foreach (MDLIGFFKGIA item2 in MHIBAOFGPKA)
			{
				if (item2.HFECNFHCGGM == 0)
				{
					PGJKIKKCAPJ = "A placement contains an empty item id.";
					return false;
				}
				if (!hashSet.Contains(item2.DCPIPPLDOFG))
				{
					PGJKIKKCAPJ = $"Slot id {item2.DCPIPPLDOFG} is not configured.";
					return false;
				}
				if (dictionary.ContainsKey(item2.DCPIPPLDOFG))
				{
					PGJKIKKCAPJ = $"Slot id {item2.DCPIPPLDOFG} is duplicated.";
					return false;
				}
				if (!hashSet2.Add(item2.HFECNFHCGGM))
				{
					PGJKIKKCAPJ = $"Item id {item2.HFECNFHCGGM} is duplicated.";
					return false;
				}
				dictionary.Add(item2.DCPIPPLDOFG, item2.HFECNFHCGGM);
			}
		}
		MJCKAFAFJCH = new POCCCDAJGKG(list.ToArray(), dictionary);
		return true;
	}

	public uint DINABJJDKJM(uint CBJNDIILHBB)
	{
		IEOJPHIFHBF(CBJNDIILHBB);
		if (!GDPMCMFHHDJ.TryGetValue(CBJNDIILHBB, out var value))
		{
			return 0u;
		}
		return value;
	}

	public static POCCCDAJGKG LFEJBIAGOFG(IEnumerable<uint> LAOFHLLPFFC)
	{
		if (!HLCMLHODOEA(LAOFHLLPFFC, null, out var MJCKAFAFJCH, out var PGJKIKKCAPJ))
		{
			throw new ArgumentException(PGJKIKKCAPJ, "slotIds");
		}
		return MJCKAFAFJCH;
	}

	public bool OJAMAMJGGOG(uint KOKKEMABOMA, out uint CBJNDIILHBB)
	{
		CBJNDIILHBB = 0u;
		if (KOKKEMABOMA == 0)
		{
			return false;
		}
		for (int i = 0; i < PEBHGNIHGHJ.Length; i++)
		{
			uint num = PEBHGNIHGHJ[i];
			if (GDPMCMFHHDJ.TryGetValue(num, out var value) && value == KOKKEMABOMA)
			{
				CBJNDIILHBB = num;
				return true;
			}
		}
		return false;
	}
}
