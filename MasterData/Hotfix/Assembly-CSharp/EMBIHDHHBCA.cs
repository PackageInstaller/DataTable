using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.FixedMath;

public class EMBIHDHHBCA
{
	[CompilerGenerated]
	private int DNDCMEKCJGL__BackingField;

	[CompilerGenerated]
	private List<POJIACKEABB> IGFKDELELJL__BackingField;

	private HashSet<POJIACKEABB> PKIHJFAMHFK;

	public int AEHPFPEMMDI
	{
		[CompilerGenerated]
		get
		{
			return DNDCMEKCJGL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DNDCMEKCJGL__BackingField = value;
		}
	}

	public List<POJIACKEABB> MIGLFNBOMAJ
	{
		[CompilerGenerated]
		get
		{
			return IGFKDELELJL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGFKDELELJL__BackingField = value;
		}
	}

	public bool FAGOKMANKME(POJIACKEABB MGBBGFCFODI)
	{
		if (!PKIHJFAMHFK.Remove(MGBBGFCFODI))
		{
			return false;
		}
		if (!MGBBGFCFODI.BEGJPGPFCCG)
		{
			return false;
		}
		POJIACKEABB pOJIACKEABB = null;
		foreach (POJIACKEABB item in PKIHJFAMHFK)
		{
			if (item.BEGJPGPFCCG && !MIGLFNBOMAJ.Contains(item))
			{
				if (pOJIACKEABB == null)
				{
					pOJIACKEABB = item;
				}
				else if (fix64.GJFPPBMKEJA(pOJIACKEABB.BBEMADFJCNO, item.BBEMADFJCNO))
				{
					pOJIACKEABB = item;
				}
			}
		}
		MIGLFNBOMAJ.Remove(MGBBGFCFODI);
		if (pOJIACKEABB != null)
		{
			MIGLFNBOMAJ.Add(pOJIACKEABB);
		}
		return true;
	}

	public EMBIHDHHBCA(int CJEDKBEIGCM)
	{
		AEHPFPEMMDI = CJEDKBEIGCM;
		MIGLFNBOMAJ = new List<POJIACKEABB>(AEHPFPEMMDI);
		PKIHJFAMHFK = new HashSet<POJIACKEABB>();
	}

	public void GGMBBFPLMHH()
	{
		MIGLFNBOMAJ.Clear();
		PKIHJFAMHFK.Clear();
	}

	public bool MGENFCLAJHM(POJIACKEABB MGBBGFCFODI)
	{
		if (!PKIHJFAMHFK.Add(MGBBGFCFODI))
		{
			return false;
		}
		if (!MGBBGFCFODI.BEGJPGPFCCG)
		{
			return false;
		}
		if (MIGLFNBOMAJ.Count < AEHPFPEMMDI)
		{
			MIGLFNBOMAJ.Add(MGBBGFCFODI);
		}
		else
		{
			MIGLFNBOMAJ.RemoveAt(0);
			MIGLFNBOMAJ.Add(MGBBGFCFODI);
		}
		return true;
	}
}
