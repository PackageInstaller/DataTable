using System.Collections.Generic;
using UnityEngine;

public sealed class OHFBFMLFCMK : EKECIPHMAMD, BNLDIHEGMIB, OEKIFGPLMFM
{
	private readonly List<BNLDIHEGMIB> OEPOEPJHHHI;

	public int PLOJGEPEHHL => OEPOEPJHHHI.Count;

	public static BNLDIHEGMIB CPHAJOBJLKL(IReadOnlyList<EEICMLOMBMA> FKEIBFINEJB, Vector3 PLBJLNMMDCI, Vector3 NLEPJEHDPIN)
	{
		if (FKEIBFINEJB == null || FKEIBFINEJB.Count == 0)
		{
			return null;
		}
		List<BNLDIHEGMIB> list = new List<BNLDIHEGMIB>(FKEIBFINEJB.Count);
		foreach (EEICMLOMBMA item in FKEIBFINEJB)
		{
			BNLDIHEGMIB bNLDIHEGMIB = KOGHHNJMGHO.FDPOFNJOGNF(item, PLBJLNMMDCI, NLEPJEHDPIN);
			if (bNLDIHEGMIB != null)
			{
				list.Add(bNLDIHEGMIB);
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		if (list.Count != 1)
		{
			return new OHFBFMLFCMK(list);
		}
		return list.get_Item(0);
	}

	public bool IFFPPDILBLP(NOIBENINIII DKCCIKDMMLJ)
	{
		return IIOKEAABGBL(DKCCIKDMMLJ) > 0;
	}

	public void ENGLIKKKHOB(Vector3 PLBJLNMMDCI)
	{
		foreach (BNLDIHEGMIB item in OEPOEPJHHHI)
		{
			item.ENGLIKKKHOB(PLBJLNMMDCI);
		}
	}

	public void IJBDMFAILJC(Vector3 PLBJLNMMDCI, Quaternion LLKOLAIIBDB)
	{
		foreach (BNLDIHEGMIB item in OEPOEPJHHHI)
		{
			if (item is EKECIPHMAMD eKECIPHMAMD)
			{
				eKECIPHMAMD.IJBDMFAILJC(PLBJLNMMDCI, LLKOLAIIBDB);
			}
			else
			{
				item.ENGLIKKKHOB(PLBJLNMMDCI);
			}
		}
	}

	public int IIOKEAABGBL(NOIBENINIII DKCCIKDMMLJ)
	{
		int num = 0;
		foreach (BNLDIHEGMIB item in OEPOEPJHHHI)
		{
			if (item.IFFPPDILBLP(DKCCIKDMMLJ))
			{
				num++;
			}
		}
		return num;
	}

	public OHFBFMLFCMK(List<BNLDIHEGMIB> DDKAEDKALOB)
	{
		OEPOEPJHHHI = DDKAEDKALOB ?? new List<BNLDIHEGMIB>();
	}

	public static BNLDIHEGMIB CPHAJOBJLKL(IReadOnlyList<EEICMLOMBMA> FKEIBFINEJB, Vector3 PLBJLNMMDCI)
	{
		return CPHAJOBJLKL(FKEIBFINEJB, PLBJLNMMDCI, Vector3.one);
	}
}
