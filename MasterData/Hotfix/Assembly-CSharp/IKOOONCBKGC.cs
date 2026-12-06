using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class IKOOONCBKGC : NNMDFGDHBIO
{
	private struct EKFJOJONKKH(float LDDKADDHLNC, int OFEAMDIDEMG)
	{
		public float IKNMNCMPEJI = LDDKADDHLNC;

		public int GMMDDKGEFAI = OFEAMDIDEMG;
	}

	public delegate void KOMJECIPALC(uint NNEKCKPCFOL, Vector3 OPADFCOKLIM, float BHCGKACPHII, LCBEFNEMONC PAPJDGEPNMB, PMLBKGEGJGL KIEJJIILIIG = null);

	public delegate void JDONPAGMJGK(uint DNBMKIKFBHF, uint MJLGNMONAGI, float LOKMLJIFKIO, Vector3 KDOGBLGEPFJ);

	[CompilerGenerated]
	private sealed class INDDIAONKLJ
	{
		public uint agentId;

		internal bool GKMLCEJODNB(AGGEBKLHHBE a)
		{
			return a.DECAHODEMEC == agentId;
		}

		public INDDIAONKLJ()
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

	public const float KBNHBEBNFLM = 1f;

	private Dictionary<uint, AGGEBKLHHBE> NCKJMAKMMNG = new Dictionary<uint, AGGEBKLHHBE>();

	private List<AGGEBKLHHBE> DGOCBOCOEIF = new List<AGGEBKLHHBE>();

	private bool FDGBJILOBHD;

	private readonly Dictionary<uint, EKFJOJONKKH> MADOINBGCLA = new Dictionary<uint, EKFJOJONKKH>();

	public const int AOPLAEAAAEF = 10;

	public const int PKBKAHCNPKA = 2;

	public const long FLFBFNNPIIG = 5000L;

	public const long KMPHMFPGEPL = 2000L;

	public const float IBNOIIGAOKI = 20f;

	private const long DMPOCPKNBHD = 15000L;

	private const long NKIIGNPFMLL = 500L;

	private bool HBNPLHHNNFN;

	private bool LOHPHJNPGNF;

	private long LDAOHMKFHGJ;

	private long EOLOAMOIEMB;

	private const int GAAKHDEFONF = 64;

	private readonly List<OMEHGPONIBP> HCGHJKGDCJI = new List<OMEHGPONIBP>();

	[CompilerGenerated]
	private bool ALGOFIJBLLO__BackingField;

	private GABDGHEAFOO NKNNONHPNNM;

	public bool NICLFLMFEAH => HBNPLHHNNFN;

	public long JNOHAILLOBH => EOLOAMOIEMB;

	public bool ALJKMEEBECK
	{
		[CompilerGenerated]
		get
		{
			return ALGOFIJBLLO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ALGOFIJBLLO__BackingField = value;
		}
	}

	public IReadOnlyList<OMEHGPONIBP> KMHKPCNKPFB => HCGHJKGDCJI;

	public GABDGHEAFOO OKILJJOJFJN => NKNNONHPNNM;

	public event KOMJECIPALC CBCJHKNDNAG;

	public event JDONPAGMJGK JNMLKGGBAMP;

	public static bool EJPGENABMLN(NOIBENINIII IGHOKCLHMJE)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public override void HFDIIEGCJFF()
	{
		NIJCKENBIHJ();
		NKNNONHPNNM = null;
	}

	public void ECAIKOFIFCM(AGGEBKLHHBE KJLGPFLMMBP)
	{
		if (!NCKJMAKMMNG.ContainsKey(KJLGPFLMMBP.DECAHODEMEC))
		{
			NCKJMAKMMNG.Add(KJLGPFLMMBP.DECAHODEMEC, KJLGPFLMMBP);
			DGOCBOCOEIF.Add(KJLGPFLMMBP);
		}
	}

	public void NIJCKENBIHJ()
	{
		NCKJMAKMMNG.Clear();
		DGOCBOCOEIF.Clear();
		MADOINBGCLA.Clear();
		FDGBJILOBHD = false;
	}

	public override void DMACILDKJIL()
	{
	}

	public void AJLMKBHAEJB(bool DOPNDNCHIAB)
	{
		ALJKMEEBECK = DOPNDNCHIAB;
	}

	public static bool FHPMGHMDCHE(NCKPFMJOBJH HEPBDCAFMOL)
	{
		if (BBKMJOEJEMP.DIGJDBHGEDO(HEPBDCAFMOL))
		{
			return BBKMJOEJEMP.HACDKFALHOD(HEPBDCAFMOL);
		}
		return false;
	}

	private void FHMGAOBDNHE(NOIBENINIII IGHOKCLHMJE)
	{
		OMEHGPONIBP oMEHGPONIBP = IGHOKCLHMJE?.BLLNJPPEOKF?.GMLKLKAPGJJ;
		if (oMEHGPONIBP != null)
		{
			oMEHGPONIBP.NNPNENIHHOD(IGHOKCLHMJE.IGIGMFBACPM ? "unregistered (left AOI / despawned)" : "unregistered (dead)");
			HCGHJKGDCJI.Add(oMEHGPONIBP);
			if (HCGHJKGDCJI.Count > 64)
			{
				HCGHJKGDCJI.RemoveAt(0);
			}
		}
	}

	public bool LDDMPPIBOHG(uint MJLGNMONAGI)
	{
		if (!FDGBJILOBHD)
		{
			return true;
		}
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII != null)
		{
			return nOIBENINIII.DECAHODEMEC != MJLGNMONAGI;
		}
		return true;
	}

	public void GPPJJMEFEJO(uint NAOPAJELEDP)
	{
		INDDIAONKLJ CS_0024_003C_003E8__locals5 = new INDDIAONKLJ();
		CS_0024_003C_003E8__locals5.agentId = NAOPAJELEDP;
		if (NCKJMAKMMNG.TryGetValue(CS_0024_003C_003E8__locals5.agentId, out var value))
		{
			FHMGAOBDNHE(value as NOIBENINIII);
			NCKJMAKMMNG.Remove(CS_0024_003C_003E8__locals5.agentId);
			DGOCBOCOEIF.RemoveAll((AGGEBKLHHBE a) => a.DECAHODEMEC == CS_0024_003C_003E8__locals5.agentId);
		}
		MADOINBGCLA.Remove(CS_0024_003C_003E8__locals5.agentId);
	}

	public override void BIAFEHHDHEF()
	{
		NIJCKENBIHJ();
		NKNNONHPNNM = new GABDGHEAFOO();
	}

	private static bool KAPHEGCPGEM(AGGEBKLHHBE BCEIOAPBEGC, out NOIBENINIII IGHOKCLHMJE)
	{
		IGHOKCLHMJE = BCEIOAPBEGC as NOIBENINIII;
		if (IGHOKCLHMJE != null && IGHOKCLHMJE.EOOGFICNNAN == GAOIAFMJJNA.EnemyEntity)
		{
			return IGHOKCLHMJE.IGIGMFBACPM;
		}
		return false;
	}

	public void LOFDICOAPFI(uint NNEKCKPCFOL, Vector3 OPADFCOKLIM, float BHCGKACPHII, LCBEFNEMONC PAPJDGEPNMB)
	{
		if (!(BHCGKACPHII <= 0f) && !NCNIAJHINHL(NNEKCKPCFOL, PAPJDGEPNMB))
		{
			MADOINBGCLA.set_Item(NNEKCKPCFOL, new EKFJOJONKKH(OMHIICNDGBA.FJGEBJEBPJG, KCFABOCKKOC(PAPJDGEPNMB)));
			CBCJHKNDNAG?.Invoke(NNEKCKPCFOL, OPADFCOKLIM, BHCGKACPHII, PAPJDGEPNMB);
		}
	}

	public void FAGBGLGGMFN(long NPCCFMGCDCI)
	{
		if (HBNPLHHNNFN && NPCCFMGCDCI >= LDAOHMKFHGJ)
		{
			ECHFAPICFEC(NPCCFMGCDCI);
		}
	}

	private void ECHFAPICFEC(long NPCCFMGCDCI)
	{
		long num = OMHIICNDGBA.OGFJJJNPFAM;
		if (num <= 0)
		{
			return;
		}
		int num2 = 0;
		for (int i = 0; i < DGOCBOCOEIF.Count; i++)
		{
			if (KAPHEGCPGEM(DGOCBOCOEIF.get_Item(i), out var IGHOKCLHMJE) && FHPMGHMDCHE(IGHOKCLHMJE.BLLNJPPEOKF))
			{
				num2++;
			}
		}
		int num3 = ((HBNPLHHNNFN || num2 > 10) ? 8 : int.MaxValue);
		if (num2 <= num3)
		{
			HBNPLHHNNFN = false;
			LOHPHJNPGNF = false;
			return;
		}
		HBNPLHHNNFN = true;
		if (NPCCFMGCDCI < EOLOAMOIEMB)
		{
			LDAOHMKFHGJ = EOLOAMOIEMB;
			return;
		}
		NCKPFMJOBJH nCKPFMJOBJH = ADBDENENILJ(NPCCFMGCDCI, 5000 * num / 1000);
		if (nCKPFMJOBJH == null)
		{
			if (!LOHPHJNPGNF)
			{
				LOHPHJNPGNF = true;
				BBKMJOEJEMP.OOIOCDECABA(null, $"combat cap: {num2} engaged, nobody idle for {5000L}ms, recheck later");
			}
			LDAOHMKFHGJ = NPCCFMGCDCI + 500 * num / 1000;
			return;
		}
		BBKMJOEJEMP.OOIOCDECABA(nCKPFMJOBJH.IPDNKGEFHAN(), $"combat cap: {num2} engaged, release (idle {(NPCCFMGCDCI - nCKPFMJOBJH.EMLEEPBFOMN) * 1000 / num}ms)");
		BBKMJOEJEMP.PAIDBGBKJCA(nCKPFMJOBJH, 15000L, AGPLCMIDIGI: true, 0L);
		LOHPHJNPGNF = false;
		EOLOAMOIEMB = NPCCFMGCDCI + 2000 * num / 1000;
		LDAOHMKFHGJ = EOLOAMOIEMB;
		if (num2 - 1 <= num3)
		{
			HBNPLHHNNFN = false;
		}
	}

	private NCKPFMJOBJH ADBDENENILJ(long NPCCFMGCDCI, long EDPFGJOJOBO)
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		NCKPFMJOBJH nCKPFMJOBJH = null;
		float iJEHAIBBNDO = 0f;
		for (int i = 0; i < DGOCBOCOEIF.Count; i++)
		{
			if (KAPHEGCPGEM(DGOCBOCOEIF.get_Item(i), out var IGHOKCLHMJE) && BNLNIJHLGKL(IGHOKCLHMJE, NPCCFMGCDCI, EDPFGJOJOBO))
			{
				NCKPFMJOBJH bLLNJPPEOKF = IGHOKCLHMJE.BLLNJPPEOKF;
				float num = ((nOIBENINIII != null) ? Vector3.Distance(IGHOKCLHMJE.COAJIAIFHLN.NNIKPDKALCI, nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI) : 0f);
				if (nCKPFMJOBJH == null || FKNMKBMALMK(num, bLLNJPPEOKF, iJEHAIBBNDO, nCKPFMJOBJH))
				{
					nCKPFMJOBJH = bLLNJPPEOKF;
					iJEHAIBBNDO = num;
				}
			}
		}
		return nCKPFMJOBJH;
	}

	public void BIFKMGLOIJB(long NPCCFMGCDCI)
	{
		ECHFAPICFEC(NPCCFMGCDCI);
	}

	public void DCIAKMFHADI()
	{
		HCGHJKGDCJI.Clear();
		for (int i = 0; i < DGOCBOCOEIF.Count; i++)
		{
			(DGOCBOCOEIF.get_Item(i) as NOIBENINIII)?.BLLNJPPEOKF?.GMAIHGMEMPF();
		}
	}

	public static bool FKNMKBMALMK(float BNGMCPJOAFE, NCKPFMJOBJH AHDNMPCLDBC, float IJEHAIBBNDO, NCKPFMJOBJH NECBFGMOMEM)
	{
		bool flag = BNGMCPJOAFE > 20f;
		bool flag2 = IJEHAIBBNDO > 20f;
		if (flag != flag2)
		{
			return flag;
		}
		if (BNGMCPJOAFE != IJEHAIBBNDO)
		{
			return BNGMCPJOAFE > IJEHAIBBNDO;
		}
		return AHDNMPCLDBC.IDCMBNHPMLP < NECBFGMOMEM.IDCMBNHPMLP;
	}

	private static int KCFABOCKKOC(LCBEFNEMONC PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case LCBEFNEMONC.Explosion:
			return 5;
		case LCBEFNEMONC.Gunshot:
			return 4;
		case LCBEFNEMONC.Skill:
			return 3;
		case LCBEFNEMONC.Runstep:
			return 2;
		case LCBEFNEMONC.Footstep:
		case LCBEFNEMONC.Voice:
			return 1;
		default:
			return 0;
		}
	}

	private bool NCNIAJHINHL(uint NNEKCKPCFOL, LCBEFNEMONC PAPJDGEPNMB)
	{
		if (!MADOINBGCLA.TryGetValue(NNEKCKPCFOL, out var value))
		{
			return false;
		}
		if (OMHIICNDGBA.FJGEBJEBPJG - value.IKNMNCMPEJI >= 1f)
		{
			return false;
		}
		return KCFABOCKKOC(PAPJDGEPNMB) <= value.GMMDDKGEFAI;
	}

	public void GHONEPLJCNH(uint DNBMKIKFBHF, uint MJLGNMONAGI, float LOKMLJIFKIO, Vector3 KDOGBLGEPFJ)
	{
		JNMLKGGBAMP?.Invoke(DNBMKIKFBHF, MJLGNMONAGI, LOKMLJIFKIO, KDOGBLGEPFJ);
	}

	public static bool BNLNIJHLGKL(NOIBENINIII IGHOKCLHMJE, long NPCCFMGCDCI, long EDPFGJOJOBO)
	{
		if (EJPGENABMLN(IGHOKCLHMJE))
		{
			return false;
		}
		NCKPFMJOBJH bLLNJPPEOKF = IGHOKCLHMJE.BLLNJPPEOKF;
		if (bLLNJPPEOKF != null && bLLNJPPEOKF.IHJCGKDLLNK && BBKMJOEJEMP.OPPPCKPHBKM(bLLNJPPEOKF, out var _) && FHPMGHMDCHE(bLLNJPPEOKF))
		{
			return NPCCFMGCDCI - bLLNJPPEOKF.EMLEEPBFOMN >= EDPFGJOJOBO;
		}
		return false;
	}

	public void KNOKJMKGCIC(bool CCNEBECGFIL)
	{
		if (FDGBJILOBHD == CCNEBECGFIL)
		{
			return;
		}
		FDGBJILOBHD = CCNEBECGFIL;
		if (!CCNEBECGFIL)
		{
			return;
		}
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			return;
		}
		for (int i = 0; i < DGOCBOCOEIF.Count; i++)
		{
			if (KAPHEGCPGEM(DGOCBOCOEIF.get_Item(i), out var IGHOKCLHMJE))
			{
				EFNJNPDBIBH eFNJNPDBIBH = IGHOKCLHMJE.BLLNJPPEOKF?.FFEMOGKDGLP();
				if (eFNJNPDBIBH?.EADIPKHCNFB == nOIBENINIII.DECAHODEMEC)
				{
					eFNJNPDBIBH.OLLGAEHNNID();
				}
			}
		}
	}

	public IReadOnlyList<AGGEBKLHHBE> DINOAIELMGP()
	{
		return DGOCBOCOEIF;
	}

	public bool IAMFLCHLEGI(NOIBENINIII FOKCCMBPPMC, float JHEMHIPNCMC, float LBNOGCEEPPF)
	{
		if (FOKCCMBPPMC == null || !FOKCCMBPPMC.IGIGMFBACPM)
		{
			return false;
		}
		if (JHEMHIPNCMC > 0f)
		{
			for (int i = 0; i < DGOCBOCOEIF.Count; i++)
			{
				if (KAPHEGCPGEM(DGOCBOCOEIF.get_Item(i), out var IGHOKCLHMJE) && (IGHOKCLHMJE.FGFGFDDKLPC - FOKCCMBPPMC.FGFGFDDKLPC).sqrMagnitude <= JHEMHIPNCMC * JHEMHIPNCMC)
				{
					return false;
				}
			}
		}
		for (int j = 0; j < DGOCBOCOEIF.Count; j++)
		{
			if (KAPHEGCPGEM(DGOCBOCOEIF.get_Item(j), out var IGHOKCLHMJE2))
			{
				EFNJNPDBIBH eFNJNPDBIBH = IGHOKCLHMJE2.BLLNJPPEOKF?.FFEMOGKDGLP();
				if (eFNJNPDBIBH == null || eFNJNPDBIBH.BDBHOAGNOED >= LBNOGCEEPPF)
				{
					return false;
				}
			}
		}
		for (int k = 0; k < DGOCBOCOEIF.Count; k++)
		{
			if (KAPHEGCPGEM(DGOCBOCOEIF.get_Item(k), out var IGHOKCLHMJE3))
			{
				EFNJNPDBIBH eFNJNPDBIBH2 = IGHOKCLHMJE3.BLLNJPPEOKF?.FFEMOGKDGLP();
				if (eFNJNPDBIBH2 == null || eFNJNPDBIBH2.EADIPKHCNFB == FOKCCMBPPMC.DECAHODEMEC)
				{
					return false;
				}
			}
		}
		return true;
	}
}
