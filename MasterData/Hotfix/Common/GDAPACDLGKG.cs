using System.Collections.Generic;

public static class GDAPACDLGKG
{
	public static bool FBHNJCOBOGD(FKFKDJLOKDK OLGBLDCKMBK, OPNAKAODHGI JECIAHJLPFB, List<uint> HHPKDCODFBN)
	{
		HHPKDCODFBN.Clear();
		if (JECIAHJLPFB == OPNAKAODHGI.None)
		{
			return false;
		}
		EBKDDIEBKNH dataById = LKPKEOCIFAI.JFAJFNOCONN.GetDataById((uint)JECIAHJLPFB, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		for (int i = 0; i < dataById.MAPIILMLBEH.Count; i++)
		{
			KKLGHHKAGDE kKLGHHKAGDE = dataById.MAPIILMLBEH.get_Item(i);
			if (DIICNLONCHC(OLGBLDCKMBK, (OPNAKAODHGI)kKLGHHKAGDE.GGAMPHNLHEM, kKLGHHKAGDE.ADELMOKECBL) && DIICNLONCHC(OLGBLDCKMBK, (OPNAKAODHGI)kKLGHHKAGDE.NBDJOPCFIKG, kKLGHHKAGDE.DOEPCNKAEAO))
			{
				HHPKDCODFBN.Add(dataById.BAJLNLJDCJC[i]);
			}
		}
		return HHPKDCODFBN.Count > 0;
	}

	public static bool FEOBIKKAJMG(FKFKDJLOKDK OLGBLDCKMBK)
	{
		OPNAKAODHGI[] eEJDOMEICDN = global::EHMGGOLKPLN<OPNAKAODHGI>.EEJDOMEICDN;
		foreach (OPNAKAODHGI oPNAKAODHGI in eEJDOMEICDN)
		{
			if (oPNAKAODHGI == OPNAKAODHGI.None)
			{
				continue;
			}
			EBKDDIEBKNH dataById = LKPKEOCIFAI.JFAJFNOCONN.GetDataById((uint)oPNAKAODHGI, ignoreEmpty: true);
			if (dataById == null)
			{
				continue;
			}
			for (int j = 0; j < dataById.MAPIILMLBEH.Count; j++)
			{
				KKLGHHKAGDE kKLGHHKAGDE = dataById.MAPIILMLBEH.get_Item(j);
				if (DIICNLONCHC(OLGBLDCKMBK, (OPNAKAODHGI)kKLGHHKAGDE.GGAMPHNLHEM, kKLGHHKAGDE.ADELMOKECBL) && DIICNLONCHC(OLGBLDCKMBK, (OPNAKAODHGI)kKLGHHKAGDE.NBDJOPCFIKG, kKLGHHKAGDE.DOEPCNKAEAO))
				{
					return true;
				}
			}
		}
		return true;
	}

	public static bool DIICNLONCHC(FKFKDJLOKDK OLGBLDCKMBK, OPNAKAODHGI CANCDAMJPBC, int? KBNBDIELNOC = null)
	{
		if (OLGBLDCKMBK == null)
		{
			return false;
		}
		if (OLGBLDCKMBK.KIPPKLFKIAP == null || OLGBLDCKMBK.KIPPKLFKIAP.Count == 0)
		{
			return false;
		}
		if (OLGBLDCKMBK.KIPPKLFKIAP.TryGetValue((uint)CANCDAMJPBC, out var value))
		{
			if (KBNBDIELNOC.HasValue)
			{
				return value >= KBNBDIELNOC;
			}
			EBKDDIEBKNH dataById = LKPKEOCIFAI.JFAJFNOCONN.GetDataById((uint)CANCDAMJPBC, ignoreEmpty: true);
			if (dataById != null)
			{
				for (int i = 0; i < dataById.LAGIPHBKAFL.Count; i++)
				{
					if (value >= dataById.LAGIPHBKAFL[i])
					{
						return true;
					}
				}
			}
		}
		return false;
	}
}
