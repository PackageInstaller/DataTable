using UnityEngine;

public static class NCKMAJCNHLI
{
	private static bool LCDNLCDFMKG(uint BELEJMIPJMO, out Vector3 PLBJLNMMDCI)
	{
		PLBJLNMMDCI = Vector3.zero;
		if (BELEJMIPJMO == 0)
		{
			return false;
		}
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL == null || !gMHPHGGHCAL.DJMEEGOCCGL(BELEJMIPJMO, out var DKCCIKDMMLJ))
		{
			return false;
		}
		if (DKCCIKDMMLJ == null || DKCCIKDMMLJ.PCEENLDJAOB)
		{
			return false;
		}
		PLBJLNMMDCI = DKCCIKDMMLJ.FGFGFDDKLPC;
		return true;
	}

	public static bool OOCBHGKDJBC(in EHCDILGKJDE NFOHEPHCHGM, out Vector3 PLBJLNMMDCI)
	{
		if (!NFOHEPHCHGM.MIKILPPDFAO)
		{
			PLBJLNMMDCI = NFOHEPHCHGM.KCMEGAFMJGO;
			return true;
		}
		switch (NFOHEPHCHGM.HPJHGCMDJAB)
		{
		case JOAPFHOOMKB.Anchor:
			if (NFOHEPHCHGM.BIJDNGKHKAP == null)
			{
				PLBJLNMMDCI = NFOHEPHCHGM.KCMEGAFMJGO;
				return false;
			}
			PLBJLNMMDCI = NFOHEPHCHGM.BIJDNGKHKAP.position;
			return true;
		case JOAPFHOOMKB.Entity:
			if (!LCDNLCDFMKG(NFOHEPHCHGM.DECAHODEMEC, out PLBJLNMMDCI))
			{
				PLBJLNMMDCI = NFOHEPHCHGM.KCMEGAFMJGO;
				return false;
			}
			return true;
		case JOAPFHOOMKB.Player:
			if (!PJJNDGHMEDD(out PLBJLNMMDCI))
			{
				PLBJLNMMDCI = NFOHEPHCHGM.KCMEGAFMJGO;
				return false;
			}
			return true;
		default:
			PLBJLNMMDCI = NFOHEPHCHGM.KCMEGAFMJGO;
			return false;
		}
	}

	public static bool PDOAHGJJJAM(PMIHJNFOGCN LBAGFFMFJLC, in MGAIGMMGKLA IEELGIJIDAL, out EHCDILGKJDE NFOHEPHCHGM)
	{
		NFOHEPHCHGM = default;
		if (!IEELGIJIDAL.FHIOGJLKMNK)
		{
			return false;
		}
		switch (IEELGIJIDAL.HPJHGCMDJAB)
		{
		case JOAPFHOOMKB.Position:
			NFOHEPHCHGM = EHCDILGKJDE.JKFGLOJIBDF(IEELGIJIDAL.BMPKMJAHGJB);
			return true;
		case JOAPFHOOMKB.Anchor:
		{
			EFIHPCHBFAM eFIHPCHBFAM = LBAGFFMFJLC?.KGDEELJPNKK;
			if (eFIHPCHBFAM == null || !eFIHPCHBFAM.LJOPGANNILO(IEELGIJIDAL.MDLNJHNCODL, out var OPADFCOKLIM))
			{
				return false;
			}
			Transform pAHPBBBPIBC = eFIHPCHBFAM.GOOJGCFCKPK(IEELGIJIDAL.MDLNJHNCODL);
			NFOHEPHCHGM = new EHCDILGKJDE(JOAPFHOOMKB.Anchor, OPADFCOKLIM, pAHPBBBPIBC, 0u);
			return true;
		}
		case JOAPFHOOMKB.Entity:
		{
			if (!LCDNLCDFMKG(IEELGIJIDAL.DECAHODEMEC, out var PLBJLNMMDCI2))
			{
				return false;
			}
			NFOHEPHCHGM = new EHCDILGKJDE(JOAPFHOOMKB.Entity, PLBJLNMMDCI2, null, IEELGIJIDAL.DECAHODEMEC);
			return true;
		}
		case JOAPFHOOMKB.Player:
		{
			if (!PJJNDGHMEDD(out var PLBJLNMMDCI))
			{
				return false;
			}
			NFOHEPHCHGM = new EHCDILGKJDE(JOAPFHOOMKB.Player, PLBJLNMMDCI, null, 0u);
			return true;
		}
		default:
			return false;
		}
	}

	private static bool PJJNDGHMEDD(out Vector3 PLBJLNMMDCI)
	{
		PLBJLNMMDCI = Vector3.zero;
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		if (nOIBENINIII == null || nOIBENINIII.PCEENLDJAOB)
		{
			return false;
		}
		PLBJLNMMDCI = nOIBENINIII.FGFGFDDKLPC;
		return true;
	}
}
