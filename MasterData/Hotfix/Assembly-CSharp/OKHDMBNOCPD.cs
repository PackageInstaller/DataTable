using System;
using System.Collections.Generic;
using CommonFrameWork;

public class OKHDMBNOCPD
{
	private readonly Dictionary<uint, List<AADMMJGCHJK>> EGLEBODGGFM = new Dictionary<uint, List<AADMMJGCHJK>>();

	public static OKHDMBNOCPD PCIDICPNBJD()
	{
		return new OKHDMBNOCPD();
	}

	public void CLKGDNFMIEO()
	{
		foreach (KeyValuePair<uint, List<AADMMJGCHJK>> item in EGLEBODGGFM)
		{
			uint key = item.Key;
			foreach (AADMMJGCHJK item2 in item.Value)
			{
				Singleton<NNKOFPFBJIP>.Instance.MODICEEOPPK(key, item2);
			}
		}
		EGLEBODGGFM.Clear();
	}

	public void BKLNOBHICGJ<T>(T PAPJDGEPNMB, AADMMJGCHJK IAAGNCCAAII) where T : Enum
	{
		int hashCode = PAPJDGEPNMB.GetHashCode();
		BKLNOBHICGJ((uint)hashCode, IAAGNCCAAII);
	}

	public void BKLNOBHICGJ(uint EBIKBKEKOHI, AADMMJGCHJK IAAGNCCAAII)
	{
		if (!EGLEBODGGFM.ContainsKey(EBIKBKEKOHI))
		{
			List<AADMMJGCHJK> value = new List<AADMMJGCHJK>();
			EGLEBODGGFM.Add(EBIKBKEKOHI, value);
		}
		EGLEBODGGFM.get_Item(EBIKBKEKOHI).Add(IAAGNCCAAII);
		Singleton<NNKOFPFBJIP>.Instance.BKLNOBHICGJ(EBIKBKEKOHI, IAAGNCCAAII);
	}

	private OKHDMBNOCPD()
	{
	}
}
