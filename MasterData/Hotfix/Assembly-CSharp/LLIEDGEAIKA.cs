using System;
using System.Collections.Generic;
using System.Text;
using DarKov.UI;

public sealed class LLIEDGEAIKA
{
	private const MBEJKDHHKPO AJDLGIOCJCH = MBEJKDHHKPO.ForbiddenRunAndRoll;

	private static readonly MBEJKDHHKPO[] JHLMCAPFAKD = new MBEJKDHHKPO[0];

	private const MBEJKDHHKPO CPHOFANFIJF = MBEJKDHHKPO.ForbiddenMove;

	private static readonly MBEJKDHHKPO[] HLPIMBICJCP = new MBEJKDHHKPO[2]
	{
		MBEJKDHHKPO.ForbiddenAttack,
		MBEJKDHHKPO.ForbiddenRunAndRoll
	};

	private const MBEJKDHHKPO NEPBEGBPFOM = MBEJKDHHKPO.ForbiddenAttack;

	private static readonly MBEJKDHHKPO[] KBHMMDKFJOL = new MBEJKDHHKPO[1] { MBEJKDHHKPO.ForbiddenRunAndRoll };

	private readonly Dictionary<NOIBENINIII, FICEDDMANLN> GHEEEFOONFL = new Dictionary<NOIBENINIII, FICEDDMANLN>();

	private readonly List<NOIBENINIII> PPPLAJIGEAP = new List<NOIBENINIII>();

	private readonly StringBuilder FIMGJFKPPOO = new StringBuilder(96);

	private readonly BNFNAFPNNOK PJDFOMIIDJM;

	private OFPAGOCENBP ACLFEBOPBII;

	private HEEMEPAHHNC GPJLCMNMCOE;

	private NAGHLKCCBNL LLNLJGBADMH;

	private bool MKLBOFHINLP;

	private bool CIEHJIBKMEP;

	private bool GLHEMIGFKCA;

	private bool AIHDCPLDPBA;

	private bool DDKCFLEHFGC;

	private int IBABCKLHCNL;

	private int CEBHJBMKFHN;

	private int EBLEGKLJBDA;

	public OFPAGOCENBP MJNEOFBKBFH => ACLFEBOPBII;

	public int NGLDMHBFJIJ => GHEEEFOONFL.Count;

	public bool AGOJLAOJMLE => MKLBOFHINLP;

	public bool HINMHAAPANN => GLHEMIGFKCA;

	public bool MNOCEOJEIAE => AIHDCPLDPBA;

	public HEEMEPAHHNC EEKPIOIJAAI => GPJLCMNMCOE;

	public DNBJPELLDBG PPOHPMKOJOO
	{
		get
		{
			if (GPJLCMNMCOE == null)
			{
				return DNBJPELLDBG.None;
			}
			return GPJLCMNMCOE.MKFKIGOPDGB;
		}
	}

	public bool GOBIJDENHJC => DDKCFLEHFGC;

	public NAGHLKCCBNL EDBIONKGLLA => LLNLJGBADMH;

	public int ENACPPNLLPD => EBLEGKLJBDA;

	public bool JABMCOHBCGC
	{
		get
		{
			if (GHEEEFOONFL.Count <= 0 && !MKLBOFHINLP && !GLHEMIGFKCA && !AIHDCPLDPBA && !DDKCFLEHFGC && !CIEHJIBKMEP)
			{
				return ACLFEBOPBII != OFPAGOCENBP.None;
			}
			return true;
		}
	}

	public static NOJHACCONIO OOLMAFMOHCH
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private void FIEGMHAGMAK(bool GKKHOOBOOFO)
	{
		if (PJDFOMIIDJM != null && GKKHOOBOOFO != GLHEMIGFKCA)
		{
			if (GKKHOOBOOFO)
			{
				PJDFOMIIDJM.KNENHEMPCIB(this);
				GLHEMIGFKCA = true;
			}
			else
			{
				PJDFOMIIDJM.GCOIBHGFMOC(this);
				GLHEMIGFKCA = false;
			}
		}
	}

	private static void LLDGDONDDKF(NOIBENINIII DKCCIKDMMLJ, in FICEDDMANLN GDOKHMHOCKH)
	{
		PLEOBOCBDMP pLEOBOCBDMP = DKCCIKDMMLJ?.LJLGPNJMHOH;
		if (pLEOBOCBDMP == null)
		{
			return;
		}
		try
		{
			pLEOBOCBDMP.MEPGPMCLDPI(HLAMDMJJOBJ(in GDOKHMHOCKH), HFJCMGAACBB(in GDOKHMHOCKH));
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} remove state flag failed: {1}", "[DarKovGuide]", arg));
		}
	}

	private static MBEJKDHHKPO[] HFJCMGAACBB(in FICEDDMANLN GDOKHMHOCKH)
	{
		if (GDOKHMHOCKH.AHHEGJHDLCE == OFPAGOCENBP.Partial)
		{
			return JHLMCAPFAKD;
		}
		if (!GDOKHMHOCKH.PHIJMHHIAPJ)
		{
			return HLPIMBICJCP;
		}
		return KBHMMDKFJOL;
	}

	public string KBDOGMLBANG()
	{
		FIMGJFKPPOO.Clear();
		FIMGJFKPPOO.Append("profile=").Append(NBNOMKPAFCN(ACLFEBOPBII));
		FIMGJFKPPOO.Append(" flagged=").Append(GHEEEFOONFL.Count);
		FIMGJFKPPOO.Append(" cursor=").Append(MKLBOFHINLP);
		FIMGJFKPPOO.Append(" inputGate=").Append(CIEHJIBKMEP);
		FIMGJFKPPOO.Append(" timeStop=").Append(GLHEMIGFKCA);
		FIMGJFKPPOO.Append(" hud=").Append(AIHDCPLDPBA ? JLJOHKJLELI.GIJKEOCDPIN(PPOHPMKOJOO) : "无");
		FIMGJFKPPOO.Append(" keyBlocked=").Append((DMAIBPDOCDD.LCCKJLDEKND != null) ? DMAIBPDOCDD.LCCKJLDEKND.GEBPKIFPDIA : 0);
		FIMGJFKPPOO.Append(" rebuild=").Append(IBABCKLHCNL);
		FIMGJFKPPOO.Append(" fail=").Append(CEBHJBMKFHN);
		FIMGJFKPPOO.Append(" leak=").Append(EBLEGKLJBDA);
		return FIMGJFKPPOO.ToString();
	}

	public void CNKIICCNIPA(OFPAGOCENBP EMFHHFBJIBH, bool JOCIICGIHCO, HEEMEPAHHNC APANMOBJMMA, NAGHLKCCBNL LJPPCHPGGJF, bool GLNHDBCKAIB)
	{
		IBABCKLHCNL++;
		ACLFEBOPBII = EMFHHFBJIBH;
		FICEDDMANLN GDOKHMHOCKH = new FICEDDMANLN(EMFHHFBJIBH, GLNHDBCKAIB);
		try
		{
			IDDHKNANFCJ(in GDOKHMHOCKH);
		}
		catch (Exception arg)
		{
			CEBHJBMKFHN++;
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} rebuild flags failed: {1}", "[DarKovGuide]", arg));
		}
		try
		{
			DPBLCOKDBMN(GDOKHMHOCKH.PHIJMHHIAPJ);
		}
		catch (Exception arg2)
		{
			CEBHJBMKFHN++;
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} rebuild input gate failed: {1}", "[DarKovGuide]", arg2));
		}
		try
		{
			NGLJJHPBDJM(EMFHHFBJIBH == OFPAGOCENBP.Blocking);
		}
		catch (Exception arg3)
		{
			CEBHJBMKFHN++;
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} rebuild cursor failed: {1}", "[DarKovGuide]", arg3));
		}
		try
		{
			bool gKKHOOBOOFO = JOCIICGIHCO && (EMFHHFBJIBH == OFPAGOCENBP.Blocking || EMFHHFBJIBH == OFPAGOCENBP.Cinematic);
			FIEGMHAGMAK(gKKHOOBOOFO);
		}
		catch (Exception arg4)
		{
			CEBHJBMKFHN++;
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} rebuild timestop failed: {1}", "[DarKovGuide]", arg4));
		}
		try
		{
			NHKCBPNFHFB(APANMOBJMMA);
		}
		catch (Exception arg5)
		{
			CEBHJBMKFHN++;
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} rebuild hud failed: {1}", "[DarKovGuide]", arg5));
		}
		try
		{
			HOMFIHOJFGM(LJPPCHPGGJF);
		}
		catch (Exception arg6)
		{
			CEBHJBMKFHN++;
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} rebuild key filter failed: {1}", "[DarKovGuide]", arg6));
		}
	}

	private void DPBLCOKDBMN(bool GKKHOOBOOFO)
	{
		if (GKKHOOBOOFO == CIEHJIBKMEP)
		{
			return;
		}
		PMGFNCDEIDC pMGFNCDEIDC = EPCBHMENBJA();
		if (GKKHOOBOOFO)
		{
			if (pMGFNCDEIDC == null)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] input gate not applied(主面板不在,本次没闸住玩家输入)");
				return;
			}
			pMGFNCDEIDC.HPJINMPKBEM(NMBFAHLNFFF: false);
			CIEHJIBKMEP = true;
		}
		else
		{
			CIEHJIBKMEP = false;
			if (pMGFNCDEIDC == null)
			{
				ICGIBJMKKJL.JDBICMFCDPD("[DarKovGuide] input gate released without panel(主面板已不在,只清账;输入由主面板重建时自行写回)");
			}
			else
			{
				pMGFNCDEIDC.HPJINMPKBEM(pMGFNCDEIDC.NHINJBKIHMN);
			}
		}
	}

	public static void PIFPIDNBHIF()
	{
		LGMDKHFJDCH.FODCMOIIMGF(PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL, "[DarKovGuide]");
	}

	public void CNKIICCNIPA(OFPAGOCENBP EMFHHFBJIBH, bool JOCIICGIHCO)
	{
		CNKIICCNIPA(EMFHHFBJIBH, JOCIICGIHCO, null, null);
	}

	public bool DOCBLJPFFLF()
	{
		if (!JABMCOHBCGC)
		{
			return false;
		}
		EBLEGKLJBDA++;
		ICGIBJMKKJL.HCACLDKOOCC("[DarKovGuide] idle takeover leak profile=" + NBNOMKPAFCN(ACLFEBOPBII) + $" flagged={GHEEEFOONFL.Count} cursor={MKLBOFHINLP} timeStop={GLHEMIGFKCA} hud={AIHDCPLDPBA}" + $" inputGate={CIEHJIBKMEP}" + $" keys={DDKCFLEHFGC} leak={EBLEGKLJBDA}");
		CLGIGBJFFBF();
		return true;
	}

	public void CNKIICCNIPA(OFPAGOCENBP EMFHHFBJIBH, bool JOCIICGIHCO, HEEMEPAHHNC APANMOBJMMA)
	{
		CNKIICCNIPA(EMFHHFBJIBH, JOCIICGIHCO, APANMOBJMMA, null);
	}

	public static string NBNOMKPAFCN(OFPAGOCENBP EMFHHFBJIBH)
	{
		return EMFHHFBJIBH switch
		{
			OFPAGOCENBP.None => "None", 
			OFPAGOCENBP.Partial => "Partial", 
			OFPAGOCENBP.Blocking => "Blocking", 
			OFPAGOCENBP.Cinematic => "Cinematic", 
			_ => "Unknown", 
		};
	}

	private static MBEJKDHHKPO HLAMDMJJOBJ(in FICEDDMANLN GDOKHMHOCKH)
	{
		if (GDOKHMHOCKH.AHHEGJHDLCE == OFPAGOCENBP.Partial)
		{
			return MBEJKDHHKPO.ForbiddenRunAndRoll;
		}
		if (!GDOKHMHOCKH.PHIJMHHIAPJ)
		{
			return MBEJKDHHKPO.ForbiddenMove;
		}
		return MBEJKDHHKPO.ForbiddenAttack;
	}

	private static void PNFHBBGJCFH(IEFEMBDAAII NJLELAOLJLP, string AGFOOEIJDHF, AMGPMBCLBIO[] LJPPCHPGGJF, bool DGDIOEGPNOP)
	{
		if (LJPPCHPGGJF == null)
		{
			NJLELAOLJLP.KBDIDMBGECK(AGFOOEIJDHF);
		}
		else
		{
			NJLELAOLJLP.OCGOJPKHKCH(AGFOOEIJDHF, LJPPCHPGGJF, DGDIOEGPNOP);
		}
	}

	public void CLGIGBJFFBF()
	{
		CNKIICCNIPA(OFPAGOCENBP.None, JOCIICGIHCO: false, null, null);
	}

	public void JDOAMOBKKBP(List<NOIBENINIII> PLDNADKNAIA)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		foreach (KeyValuePair<NOIBENINIII, FICEDDMANLN> item in GHEEEFOONFL)
		{
			PLDNADKNAIA.Add(item.Key);
		}
	}

	private void IDDHKNANFCJ(in FICEDDMANLN GDOKHMHOCKH)
	{
		NOIBENINIII nOIBENINIII = PHLALMOHEID.NJDAHKKCOKB?.AGKLHECLKBL;
		bool flag = GDOKHMHOCKH.AHHEGJHDLCE != OFPAGOCENBP.None && nOIBENINIII != null;
		PPPLAJIGEAP.Clear();
		foreach (KeyValuePair<NOIBENINIII, FICEDDMANLN> item in GHEEEFOONFL)
		{
			if (!flag || item.Key != nOIBENINIII || !item.Value.AANOMJOAADJ(in GDOKHMHOCKH))
			{
				PPPLAJIGEAP.Add(item.Key);
			}
		}
		for (int i = 0; i < PPPLAJIGEAP.Count; i++)
		{
			NOIBENINIII nOIBENINIII2 = PPPLAJIGEAP.get_Item(i);
			if (GHEEEFOONFL.TryGetValue(nOIBENINIII2, out var value))
			{
				LLDGDONDDKF(nOIBENINIII2, in value);
				GHEEEFOONFL.Remove(nOIBENINIII2);
			}
		}
		PPPLAJIGEAP.Clear();
		if (flag && !GHEEEFOONFL.ContainsKey(nOIBENINIII) && GBHGGKAAIPN(nOIBENINIII, in GDOKHMHOCKH))
		{
			GHEEEFOONFL.Add(nOIBENINIII, GDOKHMHOCKH);
		}
	}

	public LLIEDGEAIKA(BNFNAFPNNOK EEAPANEFIJB)
	{
		PJDFOMIIDJM = EEAPANEFIJB;
	}

	private void HOMFIHOJFGM(NAGHLKCCBNL CKDEHPPKOEB)
	{
		LLNLJGBADMH = ((CKDEHPPKOEB != null && !CKDEHPPKOEB.ACICCCDGLIF) ? CKDEHPPKOEB : null);
		IEFEMBDAAII iEFEMBDAAII = DMAIBPDOCDD.LCCKJLDEKND;
		if (iEFEMBDAAII == null)
		{
			DDKCFLEHFGC = false;
			return;
		}
		bool flag = LLNLJGBADMH != null && (LLNLJGBADMH.DGKDPGBGEJL || (LLNLJGBADMH.HGPDMFGKHNC != null && LLNLJGBADMH.HGPDMFGKHNC.Length != 0));
		bool flag2 = LLNLJGBADMH != null && LLNLJGBADMH.GKJPMNAEEOP != null && LLNLJGBADMH.GKJPMNAEEOP.Length != 0;
		PNFHBBGJCFH(iEFEMBDAAII, "DarKovGuideKeyAllow", flag ? (LLNLJGBADMH.HGPDMFGKHNC ?? NAGHLKCCBNL.BCEMFCMGAGN) : null, DGDIOEGPNOP: true);
		PNFHBBGJCFH(iEFEMBDAAII, "DarKovGuideKeyDeny", flag2 ? LLNLJGBADMH.GKJPMNAEEOP : null, DGDIOEGPNOP: false);
		DDKCFLEHFGC = flag | flag2;
	}

	public static bool BCGNBLFFFLI(OFPAGOCENBP EMFHHFBJIBH)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ >= 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 5;
		/*Error near IL_0009: Read out of bounds.*/;
	}

	public static NOJHACCONIO LNLJGJNIHLM(OFPAGOCENBP EMFHHFBJIBH)
	{
		if (EMFHHFBJIBH == OFPAGOCENBP.None)
		{
			return NOJHACCONIO.None;
		}
		FICEDDMANLN GDOKHMHOCKH = new FICEDDMANLN(EMFHHFBJIBH, GLNHDBCKAIB: false);
		return CJNHLLEDMDG(HLAMDMJJOBJ(in GDOKHMHOCKH), HFJCMGAACBB(in GDOKHMHOCKH));
	}

	public void CNKIICCNIPA(OFPAGOCENBP EMFHHFBJIBH, bool JOCIICGIHCO, HEEMEPAHHNC APANMOBJMMA, NAGHLKCCBNL LJPPCHPGGJF)
	{
		CNKIICCNIPA(EMFHHFBJIBH, JOCIICGIHCO, APANMOBJMMA, LJPPCHPGGJF, GLNHDBCKAIB: false);
	}

	private static void JBKEEOAEMPA(NOIBENINIII DKCCIKDMMLJ, in FICEDDMANLN GDOKHMHOCKH)
	{
		uint num = PGMAJLPDEOK(in GDOKHMHOCKH);
		if (num == 0)
		{
			return;
		}
		try
		{
			DKCCIKDMMLJ.HPMHAMDGPII?.EKECCBHMBDD?.DOPLPBBKJNN(num);
			if (HLAMDMJJOBJ(in GDOKHMHOCKH) == MBEJKDHHKPO.ForbiddenMove || GDOKHMHOCKH.PHIJMHHIAPJ)
			{
				DKCCIKDMMLJ.JCOLNIOJDID?.LMLJCKHHONP<GEBJIEOECGK>(default);
			}
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} settle actions on takeover failed: {1}", "[DarKovGuide]", arg));
		}
	}

	private static NOJHACCONIO PFNAHMOGBHB(MBEJKDHHKPO LIGNEHLDCCF)
	{
		return LIGNEHLDCCF switch
		{
			MBEJKDHHKPO.ForbiddenMove => NOJHACCONIO.Move, 
			MBEJKDHHKPO.ForbiddenAttack => NOJHACCONIO.Attack, 
			MBEJKDHHKPO.ForbiddenRunAndRoll => NOJHACCONIO.RunAndRoll, 
			MBEJKDHHKPO.ForbiddenCure => NOJHACCONIO.Cure, 
			_ => NOJHACCONIO.None, 
		};
	}

	public bool MGGPENNDKCI(NOIBENINIII DKCCIKDMMLJ, out OFPAGOCENBP EMFHHFBJIBH)
	{
		EMFHHFBJIBH = OFPAGOCENBP.None;
		if (DKCCIKDMMLJ == null)
		{
			return false;
		}
		if (!GHEEEFOONFL.TryGetValue(DKCCIKDMMLJ, out var value))
		{
			return false;
		}
		EMFHHFBJIBH = value.AHHEGJHDLCE;
		return true;
	}

	private static NOJHACCONIO CJNHLLEDMDG(MBEJKDHHKPO LFCANNJJHDF, MBEJKDHHKPO[] LGOIJLLEAIE)
	{
		NOJHACCONIO nOJHACCONIO = PFNAHMOGBHB(LFCANNJJHDF);
		for (int i = 0; i < LGOIJLLEAIE.Length; i++)
		{
			nOJHACCONIO |= PFNAHMOGBHB(LGOIJLLEAIE[i]);
		}
		return nOJHACCONIO;
	}

	private void NGLJJHPBDJM(bool GKKHOOBOOFO)
	{
		if (GKKHOOBOOFO != MKLBOFHINLP)
		{
			if (GKKHOOBOOFO)
			{
				DarKovCursor.OCFCFLOIGBC(this, HKELMGOHKCH.UI);
				MKLBOFHINLP = true;
			}
			else
			{
				DarKovCursor.DPFEIGDGFFM(this);
				MKLBOFHINLP = false;
				PIFPIDNBHIF();
			}
		}
	}

	private void NHKCBPNFHFB(HEEMEPAHHNC CKDEHPPKOEB)
	{
		GPJLCMNMCOE = ((CKDEHPPKOEB != null && !CKDEHPPKOEB.ACICCCDGLIF) ? CKDEHPPKOEB : null);
		PEKGHIGIIFC.IFJHGCHNGMF(this, 100, GPJLCMNMCOE);
		AIHDCPLDPBA = GPJLCMNMCOE != null;
	}

	private static uint PGMAJLPDEOK(in FICEDDMANLN GDOKHMHOCKH)
	{
		NOJHACCONIO nOJHACCONIO = LNLJGJNIHLM(GDOKHMHOCKH.AHHEGJHDLCE);
		uint num = 0u;
		if ((nOJHACCONIO & NOJHACCONIO.Move) != 0 && !GDOKHMHOCKH.PHIJMHHIAPJ)
		{
			num |= 8;
		}
		if ((nOJHACCONIO & NOJHACCONIO.RunAndRoll) != 0)
		{
			num |= 0x10;
			num |= 0x20;
		}
		if ((nOJHACCONIO & NOJHACCONIO.Attack) != 0)
		{
			num |= 0x80;
			num |= 0x200;
		}
		if ((nOJHACCONIO & NOJHACCONIO.Cure) != 0)
		{
			num |= 0x400;
		}
		return num;
	}

	private static bool GBHGGKAAIPN(NOIBENINIII DKCCIKDMMLJ, in FICEDDMANLN GDOKHMHOCKH)
	{
		PLEOBOCBDMP pLEOBOCBDMP = DKCCIKDMMLJ?.LJLGPNJMHOH;
		if (pLEOBOCBDMP == null)
		{
			return false;
		}
		pLEOBOCBDMP.IBNNNEKFGEB(HLAMDMJJOBJ(in GDOKHMHOCKH), HFJCMGAACBB(in GDOKHMHOCKH));
		JBKEEOAEMPA(DKCCIKDMMLJ, in GDOKHMHOCKH);
		return true;
	}

	private static PMGFNCDEIDC EPCBHMENBJA()
	{
		DHGFHPBEKHN dHGFHPBEKHN = DMAIBPDOCDD.FGBACJJCFIB;
		if (dHGFHPBEKHN == null)
		{
			return null;
		}
		return dHGFHPBEKHN.AODCMHPPFDK(DCILKJOMDEC.ESMainMobilePanel) ?? dHGFHPBEKHN.AODCMHPPFDK(DCILKJOMDEC.ESMainPCPanel);
	}
}
