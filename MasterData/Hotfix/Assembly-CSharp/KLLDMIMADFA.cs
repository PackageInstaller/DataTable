using System.Collections.Generic;
using System.Linq;
using LogEngine;

public class KLLDMIMADFA
{
	private readonly Dictionary<uint, JIJHKILGEJC> GMNGCAHKNJK = new Dictionary<uint, JIJHKILGEJC>();

	private static readonly List<uint> MDFNPNIOCNO = new List<uint>();

	public bool EGHPPCJIHKA(uint KAGFIEPFBMG, uint AINPKHLOLNM)
	{
		if (INBCCJFFEMA(KAGFIEPFBMG, AINPKHLOLNM))
		{
			LoggerHelper.Error($"[LobbyOwnershipGraph] Cycle detected: cannot attach {KAGFIEPFBMG} under {AINPKHLOLNM} — {AINPKHLOLNM} is already an ancestor of {KAGFIEPFBMG}");
			return false;
		}
		if (!GMNGCAHKNJK.TryGetValue(AINPKHLOLNM, out var value))
		{
			value = new JIJHKILGEJC
			{
				FGCKOBMEKBH = AINPKHLOLNM
			};
			GMNGCAHKNJK.set_Item(AINPKHLOLNM, value);
		}
		if (!GMNGCAHKNJK.TryGetValue(KAGFIEPFBMG, out var value2))
		{
			value2 = new JIJHKILGEJC
			{
				FGCKOBMEKBH = KAGFIEPFBMG
			};
			GMNGCAHKNJK.set_Item(KAGFIEPFBMG, value2);
		}
		if (value2.MDCJADGDMAD != 0 && GMNGCAHKNJK.TryGetValue(value2.MDCJADGDMAD, out var value3))
		{
			value3.HGBPLFLCJFI.Remove(KAGFIEPFBMG);
		}
		value2.MDCJADGDMAD = AINPKHLOLNM;
		if (!value.HGBPLFLCJFI.Contains(KAGFIEPFBMG))
		{
			value.HGBPLFLCJFI.Add(KAGFIEPFBMG);
		}
		return true;
	}

	public void BPHECINOEEH(uint FGCKOBMEKBH)
	{
		if (!GMNGCAHKNJK.TryGetValue(FGCKOBMEKBH, out var value))
		{
			return;
		}
		MHMNHHGDGPL(FGCKOBMEKBH);
		foreach (uint item in value.HGBPLFLCJFI.ToList())
		{
			MHMNHHGDGPL(item);
		}
		GMNGCAHKNJK.Remove(FGCKOBMEKBH);
	}

	public bool ICPMAAEJCEC(uint FGCKOBMEKBH)
	{
		return GMNGCAHKNJK.ContainsKey(FGCKOBMEKBH);
	}

	public uint ANJBFLLPEDB(uint FGCKOBMEKBH)
	{
		if (GMNGCAHKNJK.TryGetValue(FGCKOBMEKBH, out var value))
		{
			return value.MDCJADGDMAD;
		}
		return 0u;
	}

	public void NIJCKENBIHJ()
	{
		GMNGCAHKNJK.Clear();
	}

	private bool INBCCJFFEMA(uint LCOENBNFJBE, uint BAANBOAFHPB)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		Stack<uint> stack = new Stack<uint>();
		stack.Push(LCOENBNFJBE);
		while (stack.Count > 0)
		{
			uint num = stack.Pop();
			if (!hashSet.Add(num) || !GMNGCAHKNJK.TryGetValue(num, out var value))
			{
				continue;
			}
			foreach (uint item in value.HGBPLFLCJFI)
			{
				if (item == BAANBOAFHPB)
				{
					return true;
				}
				if (!hashSet.Contains(item))
				{
					stack.Push(item);
				}
			}
		}
		return false;
	}

	public HashSet<uint> CBAGHKMLOBO(uint FGCKOBMEKBH)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		NGBIJJNHGHL(FGCKOBMEKBH, hashSet);
		ADJBALIPDAF(FGCKOBMEKBH, hashSet);
		return hashSet;
	}

	private void NGBIJJNHGHL(uint FGCKOBMEKBH, HashSet<uint> PLDNADKNAIA)
	{
		PLDNADKNAIA.Add(FGCKOBMEKBH);
		if (!GMNGCAHKNJK.TryGetValue(FGCKOBMEKBH, out var value))
		{
			return;
		}
		foreach (uint item in value.HGBPLFLCJFI)
		{
			if (!PLDNADKNAIA.Contains(item))
			{
				NGBIJJNHGHL(item, PLDNADKNAIA);
			}
		}
	}

	public HashSet<uint> NEBOHADLHOC(uint FGCKOBMEKBH)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		NGBIJJNHGHL(FGCKOBMEKBH, hashSet);
		return hashSet;
	}

	public HashSet<uint> MAGDPHJNLHB(List<uint> ANNCNDEAFEB)
	{
		HashSet<uint> hashSet = new HashSet<uint>();
		HashSet<uint> hashSet2 = new HashSet<uint>(ANNCNDEAFEB);
		foreach (JIJHKILGEJC value in GMNGCAHKNJK.Values)
		{
			if (value.MDCJADGDMAD == 0 || hashSet2.Contains(value.MDCJADGDMAD))
			{
				continue;
			}
			hashSet.Add(value.FGCKOBMEKBH);
			foreach (uint item in NEBOHADLHOC(value.FGCKOBMEKBH))
			{
				hashSet.Add(item);
			}
		}
		return hashSet;
	}

	public List<uint> AHMJCJFPLKE(uint FGCKOBMEKBH)
	{
		if (GMNGCAHKNJK.TryGetValue(FGCKOBMEKBH, out var value))
		{
			return value.HGBPLFLCJFI;
		}
		return MDFNPNIOCNO;
	}

	public void MHMNHHGDGPL(uint KAGFIEPFBMG)
	{
		if (GMNGCAHKNJK.TryGetValue(KAGFIEPFBMG, out var value))
		{
			uint mDCJADGDMAD = value.MDCJADGDMAD;
			if (mDCJADGDMAD != 0 && GMNGCAHKNJK.TryGetValue(mDCJADGDMAD, out var value2))
			{
				value2.HGBPLFLCJFI.Remove(KAGFIEPFBMG);
			}
			value.MDCJADGDMAD = 0u;
		}
	}

	private void ADJBALIPDAF(uint FGCKOBMEKBH, HashSet<uint> PLDNADKNAIA)
	{
		if (GMNGCAHKNJK.TryGetValue(FGCKOBMEKBH, out var value) && value.MDCJADGDMAD != 0 && !PLDNADKNAIA.Contains(value.MDCJADGDMAD))
		{
			PLDNADKNAIA.Add(value.MDCJADGDMAD);
			ADJBALIPDAF(value.MDCJADGDMAD, PLDNADKNAIA);
		}
	}
}
