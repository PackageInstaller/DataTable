using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MPPGADNOCKO
{
	public static void MBKJMCHIMMD(FNNKOKPPBLC OIAPNLFMIFI, NGINMECFILL DMLAAAJAFLL)
	{
		BAKDEEOMEOF dataById = LKPKEOCIFAI.GJMONLLDCOE.GetDataById(DMLAAAJAFLL.PAPJDGEPNMB);
		Sprite iFECOKPIPNB = APCFNMEIDEM.LGJEJJEGPKH(dataById.DBCFOPGIJNN);
		OIAPNLFMIFI.HACMGHNIMIE(iFECOKPIPNB);
		OIAPNLFMIFI.MHCBHMHCEJC(JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM));
		OIAPNLFMIFI.CBHNBBGNINH(DMLAAAJAFLL.INBEPFFJIJG);
	}

	public static List<NGINMECFILL> GHMPEKMPECH(IList<uint> HFNJCCGIJNB)
	{
		Dictionary<uint, NGINMECFILL> dictionary = new Dictionary<uint, NGINMECFILL>();
		foreach (uint item in HFNJCCGIJNB)
		{
			uint iNBEPFFJIJG = 1u;
			uint num = LKPKEOCIFAI.IOMBBGNFJHC.GetDataById(item).PAPJDGEPNMB;
			if (!dictionary.TryGetValue(num, out var value))
			{
				value = new NGINMECFILL(num, iNBEPFFJIJG);
				dictionary.Add(num, value);
			}
			else
			{
				value.EIGBAEMEKHK(iNBEPFFJIJG);
			}
		}
		return dictionary.Values.ToList();
	}

	public MPPGADNOCKO()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
