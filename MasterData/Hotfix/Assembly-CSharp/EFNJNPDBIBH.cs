using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov;
using GF2.FixedMath;
using UnityEngine;

public class EFNJNPDBIBH
{
	private uint NEOLOOJGIHD;

	private uint? NMGEHDLCPEO;

	private DLLFLODBMKH PJLDLGIHAPE;

	private NEAAGALECHG DJLBLPOFOEJ;

	private fixV3? INNJFCHBJFP;

	private long BGLOMJMELHF;

	private long IGAEGINLJBI;

	private bool PBFAPJHNEFM;

	private bool IHDHANKKLLE;

	private long CCBILDHEHKF;

	[CompilerGenerated]
	private readonly List<uint> FIKFNNABFMJ__BackingField = new List<uint>();

	public const int ACFDCPIGBAM = 10;

	private readonly EPHKAFEINMI[] MOEHFKNPDHG = new EPHKAFEINMI[10];

	private int GABMILGPIDF;

	[CompilerGenerated]
	private PMLBKGEGJGL AKBMPLILBBG__BackingField;

	[CompilerGenerated]
	private uint? JHOLHDCPNHK__BackingField;

	[CompilerGenerated]
	private float HKMIGINJHPD__BackingField;

	[CompilerGenerated]
	private float CEIGNMBKGJM__BackingField;

	[CompilerGenerated]
	private float KOBOHCJOGFO__BackingField;

	[CompilerGenerated]
	private float PNKJJNJPLLM__BackingField;

	public DLLFLODBMKH MNDOEKOBMFO => PJLDLGIHAPE;

	public fixV3? MNPFHINKCLA => INNJFCHBJFP;

	public long FPOKIGHMKCE => CCBILDHEHKF;

	public long GGLELJBIICI => BGLOMJMELHF;

	public long LIOEMGJKKLP => IGAEGINLJBI;

	public bool EHGKELKHDGD => PBFAPJHNEFM;

	public bool HGDCMLJOIDP => IHDHANKKLLE;

	public uint? EADIPKHCNFB
	{
		get
		{
			return NMGEHDLCPEO;
		}
		private set
		{
			NMGEHDLCPEO = value;
		}
	}

	public List<uint> AGBCAJGKIDL
	{
		[CompilerGenerated]
		get
		{
			return FIKFNNABFMJ__BackingField;
		}
	}

	public int GKNGDCONDCL => GABMILGPIDF;

	public PMLBKGEGJGL MILBEPGFDCC
	{
		[CompilerGenerated]
		get
		{
			return AKBMPLILBBG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AKBMPLILBBG__BackingField = value;
		}
	}

	public uint? ABEEHFGPHHC
	{
		[CompilerGenerated]
		get
		{
			return JHOLHDCPNHK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JHOLHDCPNHK__BackingField = value;
		}
	}

	public float MPMLIIBCJBC
	{
		[CompilerGenerated]
		get
		{
			return HKMIGINJHPD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HKMIGINJHPD__BackingField = value;
		}
	}

	public float BDBHOAGNOED
	{
		[CompilerGenerated]
		get
		{
			return CEIGNMBKGJM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CEIGNMBKGJM__BackingField = value;
		}
	}

	public float MFAPGMBLOGE
	{
		[CompilerGenerated]
		get
		{
			return KOBOHCJOGFO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KOBOHCJOGFO__BackingField = value;
		}
	}

	public float LHALBAHDPMK
	{
		[CompilerGenerated]
		get
		{
			return PNKJJNJPLLM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PNKJJNJPLLM__BackingField = value;
		}
	}

	public bool FKDMIIIMPIC(int JFDBEBMJNEE, out EPHKAFEINMI HBPIDIGCCAA)
	{
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= GABMILGPIDF)
		{
			HBPIDIGCCAA = default;
			return false;
		}
		HBPIDIGCCAA = MOEHFKNPDHG[JFDBEBMJNEE];
		return true;
	}

	public bool BGIKAKPKLEE(uint FJLPDJOIEAI, out EPHKAFEINMI HBPIDIGCCAA)
	{
		for (int i = 0; i < GABMILGPIDF; i++)
		{
			if (MOEHFKNPDHG[i].EEKPIJAHOFK == FJLPDJOIEAI)
			{
				HBPIDIGCCAA = MOEHFKNPDHG[i];
				return true;
			}
		}
		HBPIDIGCCAA = default;
		return false;
	}

	internal void EHGNIKPLCEG()
	{
		if ((PJLDLGIHAPE & DLLFLODBMKH.FreezeCombatTarget) != 0)
		{
			return;
		}
		if (!NMGEHDLCPEO.HasValue)
		{
			DJLBLPOFOEJ = default;
			return;
		}
		uint value = NMGEHDLCPEO.Value;
		if (!IKMENOBKCGC(value) || !MEGBBABOMNI(value, out var OPADFCOKLIM))
		{
			LOONEPMFHOB(value);
		}
		else
		{
			DJLBLPOFOEJ = new NEAAGALECHG(AHENNGEPPEJ.LiveEntity, value, fixV3.MEKONCAOKFG(OPADFCOKLIM));
		}
	}

	internal void OHPPJENLIAN(uint FJLPDJOIEAI, long LMPKNNDBFFF, fixV3 OPADFCOKLIM)
	{
		if (FJLPDJOIEAI != 0 && (PJLDLGIHAPE & DLLFLODBMKH.SuppressVisionTargetUpdate) == 0 && IKMENOBKCGC(FJLPDJOIEAI))
		{
			int num = FFOFOBMODII(FJLPDJOIEAI);
			MOEHFKNPDHG[num].EEKPIJAHOFK = FJLPDJOIEAI;
			MOEHFKNPDHG[num].OEMPLGAOKIM = LMPKNNDBFFF;
			MOEHFKNPDHG[num].FEKDAKHIIKK = OPADFCOKLIM;
			MOEHFKNPDHG[num].IGPHADGBGBG = true;
			MOEHFKNPDHG[num].DADPCAOPKFH = true;
		}
	}

	public void GJDAFCGIEIG(DLLFLODBMKH BIHOOBHOMMJ)
	{
		bool flag = (PJLDLGIHAPE & DLLFLODBMKH.FreezeCombatTarget) != 0;
		bool flag2 = (BIHOOBHOMMJ & DLLFLODBMKH.FreezeCombatTarget) != 0;
		PJLDLGIHAPE = BIHOOBHOMMJ;
		if (!flag & flag2)
		{
			if (AJHLILKGHPP(out var IEELGIJIDAL))
			{
				Transform transform = (DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(IEELGIJIDAL.EAAJCAGDKEI))?.MNBPAODDDJG?.AEDJMLFFOEH;
				fixV3 fixV4 = IEELGIJIDAL.BMPKMJAHGJB;
				if (transform != null)
				{
					fixV4 = fixV3.MEKONCAOKFG(transform.position);
				}
				DJLBLPOFOEJ = new NEAAGALECHG(AHENNGEPPEJ.FrozenPosition, IEELGIJIDAL.EAAJCAGDKEI, fixV4);
				INNJFCHBJFP = fixV4;
			}
			else
			{
				DJLBLPOFOEJ = default;
				INNJFCHBJFP = null;
			}
			NMGEHDLCPEO = null;
			PAJHFIPEHCL();
		}
		else if (flag && !flag2)
		{
			DJLBLPOFOEJ = default;
			INNJFCHBJFP = null;
			NMGEHDLCPEO = null;
			AGBCAJGKIDL.Clear();
		}
	}

	internal void HFJEOMNJEON(long NPCCFMGCDCI, long JADFPLOGLPE, bool AGPLCMIDIGI)
	{
		if (LGPCHEGANHC(NPCCFMGCDCI))
		{
			IHDHANKKLLE |= AGPLCMIDIGI;
			return;
		}
		BGLOMJMELHF = JADFPLOGLPE;
		IHDHANKKLLE = AGPLCMIDIGI;
	}

	internal void DKENCLJBGHI()
	{
		BGLOMJMELHF = 0L;
		IGAEGINLJBI = 0L;
		PBFAPJHNEFM = false;
		IHDHANKKLLE = false;
	}

	internal void OLLGAEHNNID()
	{
		NMGEHDLCPEO = null;
		AGBCAJGKIDL.Clear();
		PAJHFIPEHCL();
	}

	public bool DECAJAJBNCA(out fixV3 OPADFCOKLIM)
	{
		if (MILBEPGFDCC != null && MILBEPGFDCC.EJFKOLNJNDA<PCPMIFKBIPG>(out var IMBDBDFDNLH))
		{
			OPADFCOKLIM = fixV3.MEKONCAOKFG(IMBDBDFDNLH.BMPKMJAHGJB);
			return true;
		}
		OPADFCOKLIM = default;
		return false;
	}

	internal bool AJHLILKGHPP(out NEAAGALECHG IEELGIJIDAL)
	{
		if (DJLBLPOFOEJ.FLLNDMIMMII && (!IKMENOBKCGC(DJLBLPOFOEJ.EAAJCAGDKEI) || !MEGBBABOMNI(DJLBLPOFOEJ.EAAJCAGDKEI, out var _)))
		{
			LOONEPMFHOB(DJLBLPOFOEJ.EAAJCAGDKEI);
			IEELGIJIDAL = default;
			return false;
		}
		if (DJLBLPOFOEJ.BFPDEPBEOAK != AHENNGEPPEJ.None)
		{
			IEELGIJIDAL = DJLBLPOFOEJ;
			return true;
		}
		DJLBLPOFOEJ = default;
		IEELGIJIDAL = default;
		return false;
	}

	internal void DKFFFHPLPEA(float PKKMGDBFCBK)
	{
		if (!DarKovMonsterGM.darKovCantAddAlert)
		{
			BDBHOAGNOED = Mathf.Clamp(PKKMGDBFCBK, 0f, 5f);
		}
		if (BDBHOAGNOED <= 0f)
		{
			MILBEPGFDCC = null;
		}
	}

	internal void KGMHJINBNED()
	{
		EADIPKHCNFB = null;
		AGBCAJGKIDL.Clear();
		Array.Clear(MOEHFKNPDHG, 0, MOEHFKNPDHG.Length);
		GABMILGPIDF = 0;
		MILBEPGFDCC = null;
		ABEEHFGPHHC = null;
		MPMLIIBCJBC = 0f;
		BDBHOAGNOED = 0f;
		MFAPGMBLOGE = 0f;
		LHALBAHDPMK = 0f;
		PJLDLGIHAPE = DLLFLODBMKH.None;
		DJLBLPOFOEJ = default;
		INNJFCHBJFP = null;
		BGLOMJMELHF = 0L;
		IGAEGINLJBI = 0L;
		PBFAPJHNEFM = false;
		IHDHANKKLLE = false;
		CCBILDHEHKF = 0L;
	}

	public EFNJNPDBIBH(uint BELEJMIPJMO, bool JEPCLIDMLEA)
	{
		NEOLOOJGIHD = BELEJMIPJMO;
	}

	internal void GKKFACOINFA(long NPCCFMGCDCI, long MBOJODIOCPI)
	{
		if (MBOJODIOCPI <= 0)
		{
			PBFAPJHNEFM = true;
			return;
		}
		long num = NPCCFMGCDCI + MBOJODIOCPI;
		if (num > IGAEGINLJBI)
		{
			IGAEGINLJBI = num;
		}
	}

	public bool LGPCHEGANHC(long NPCCFMGCDCI)
	{
		if (BGLOMJMELHF != 0L)
		{
			return NPCCFMGCDCI < BGLOMJMELHF;
		}
		return false;
	}

	internal void FLABODFILNM(PMLBKGEGJGL KIEJJIILIIG)
	{
		MILBEPGFDCC = KIEJJIILIIG;
	}

	private int FFOFOBMODII(uint FJLPDJOIEAI)
	{
		for (int i = 0; i < GABMILGPIDF; i++)
		{
			if (MOEHFKNPDHG[i].EEKPIJAHOFK == FJLPDJOIEAI)
			{
				return i;
			}
		}
		if (GABMILGPIDF < MOEHFKNPDHG.Length)
		{
			int gABMILGPIDF = GABMILGPIDF;
			MOEHFKNPDHG[gABMILGPIDF] = default;
			GABMILGPIDF++;
			return gABMILGPIDF;
		}
		int num = 0;
		long oEMPLGAOKIM = MOEHFKNPDHG[0].OEMPLGAOKIM;
		for (int j = 1; j < GABMILGPIDF; j++)
		{
			if (MOEHFKNPDHG[j].OEMPLGAOKIM < oEMPLGAOKIM)
			{
				oEMPLGAOKIM = MOEHFKNPDHG[j].OEMPLGAOKIM;
				num = j;
			}
		}
		MOEHFKNPDHG[num] = default;
		return num;
	}

	private static bool MEGBBABOMNI(uint? FJLPDJOIEAI, out Vector3 OPADFCOKLIM)
	{
		OPADFCOKLIM = Vector3.zero;
		if (!FJLPDJOIEAI.HasValue)
		{
			return false;
		}
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(FJLPDJOIEAI.Value);
		if (nOIBENINIII == null || !nOIBENINIII.IGIGMFBACPM)
		{
			return false;
		}
		OPADFCOKLIM = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		return true;
	}

	internal void PAJHFIPEHCL()
	{
		if (GABMILGPIDF != 0)
		{
			Array.Clear(MOEHFKNPDHG, 0, MOEHFKNPDHG.Length);
			GABMILGPIDF = 0;
		}
	}

	internal void DKDECHCIAFL(uint MDGKPNMCALN)
	{
		if (!AGBCAJGKIDL.Contains(MDGKPNMCALN))
		{
			AGBCAJGKIDL.Add(MDGKPNMCALN);
		}
	}

	internal void CAHPOICEFNI()
	{
		NMGEHDLCPEO = null;
		AGBCAJGKIDL.Clear();
		int num = 0;
		for (int i = 0; i < GABMILGPIDF; i++)
		{
			if (MOEHFKNPDHG[i].EPDHNNPLJMC)
			{
				if (num != i)
				{
					MOEHFKNPDHG[num] = MOEHFKNPDHG[i];
				}
				num++;
			}
		}
		if (num < GABMILGPIDF)
		{
			Array.Clear(MOEHFKNPDHG, num, GABMILGPIDF - num);
			GABMILGPIDF = num;
		}
	}

	internal void CICNAADOOPG(float LMPKNNDBFFF)
	{
		LHALBAHDPMK = LMPKNNDBFFF;
	}

	internal void BMOJDIIMPPM(uint FJLPDJOIEAI, long LMPKNNDBFFF, fix64 LOKMLJIFKIO)
	{
		if (FJLPDJOIEAI != 0)
		{
			if (LMPKNNDBFFF > CCBILDHEHKF)
			{
				CCBILDHEHKF = LMPKNNDBFFF;
			}
			int num = FFOFOBMODII(FJLPDJOIEAI);
			MOEHFKNPDHG[num].EEKPIJAHOFK = FJLPDJOIEAI;
			MOEHFKNPDHG[num].OEMPLGAOKIM = LMPKNNDBFFF;
			ref fix64 mPMLIIBCJBC = ref MOEHFKNPDHG[num].MPMLIIBCJBC;
			mPMLIIBCJBC = fix64.PFGINIDOEPH(mPMLIIBCJBC, LOKMLJIFKIO);
			MOEHFKNPDHG[num].EPDHNNPLJMC = true;
			if ((PJLDLGIHAPE & DLLFLODBMKH.SuppressDamagePosition) == 0 && MEGBBABOMNI(FJLPDJOIEAI, out var OPADFCOKLIM))
			{
				MOEHFKNPDHG[num].FEKDAKHIIKK = fixV3.MEKONCAOKFG(OPADFCOKLIM);
				MOEHFKNPDHG[num].IGPHADGBGBG = true;
				MOEHFKNPDHG[num].DADPCAOPKFH = true;
			}
		}
	}

	public bool PGOPMHNKMKF(long NPCCFMGCDCI)
	{
		if (!PBFAPJHNEFM || !LGPCHEGANHC(NPCCFMGCDCI))
		{
			if (IGAEGINLJBI != 0L)
			{
				return NPCCFMGCDCI < IGAEGINLJBI;
			}
			return false;
		}
		return true;
	}

	internal bool IKMENOBKCGC(uint MJLGNMONAGI)
	{
		if (BGIKAKPKLEE(MJLGNMONAGI, out var HBPIDIGCCAA) && HBPIDIGCCAA.EPDHNNPLJMC)
		{
			return true;
		}
		NOIBENINIII oLIOHPIGCIM = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(NEOLOOJGIHD);
		NOIBENINIII iEELGIJIDAL = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(MJLGNMONAGI);
		return HHGCIOGEHIJ.IKMENOBKCGC(oLIOHPIGCIM, iEELGIJIDAL);
	}

	internal float IPNFEHCOJPD()
	{
		float result = MFAPGMBLOGE;
		MFAPGMBLOGE = 0f;
		return result;
	}

	internal void JLGCOJEPMCA(uint? IEELGIJIDAL)
	{
		if ((PJLDLGIHAPE & DLLFLODBMKH.SuppressVisionTargetUpdate) == 0)
		{
			NMGEHDLCPEO = ((IEELGIJIDAL.HasValue && !IKMENOBKCGC(IEELGIJIDAL.Value)) ? ((uint?)null) : IEELGIJIDAL);
		}
	}

	internal void LJOOKPNOJKN()
	{
		BDBHOAGNOED = 0f;
		MFAPGMBLOGE = 0f;
		MILBEPGFDCC = null;
		LHALBAHDPMK = 0f;
	}

	internal void CHHKDCBDKFB()
	{
		AGBCAJGKIDL.Clear();
	}

	public bool KLDBBGALBJB(long NPCCFMGCDCI)
	{
		if (BGLOMJMELHF != 0L)
		{
			return NPCCFMGCDCI >= BGLOMJMELHF;
		}
		return false;
	}

	public bool OGDJMPJHPDN(uint MJLGNMONAGI, out NEAAGALECHG IEELGIJIDAL)
	{
		IEELGIJIDAL = default;
		if (MJLGNMONAGI == 0)
		{
			return false;
		}
		if ((PJLDLGIHAPE & DLLFLODBMKH.FreezeCombatTarget) != 0)
		{
			if (!DJLBLPOFOEJ.PFOLMIGKEDF || DJLBLPOFOEJ.EAAJCAGDKEI != MJLGNMONAGI)
			{
				return false;
			}
			IEELGIJIDAL = DJLBLPOFOEJ;
			return true;
		}
		if (!MEGBBABOMNI(MJLGNMONAGI, out var OPADFCOKLIM))
		{
			return false;
		}
		IEELGIJIDAL = new NEAAGALECHG(AHENNGEPPEJ.LiveEntity, MJLGNMONAGI, fixV3.MEKONCAOKFG(OPADFCOKLIM));
		return true;
	}

	public bool JKAKGMKNNDA(bool JAMNONLDAEO, long NPCCFMGCDCI)
	{
		if (PGOPMHNKMKF(NPCCFMGCDCI))
		{
			if (JAMNONLDAEO)
			{
				return IHDHANKKLLE;
			}
			return true;
		}
		return false;
	}

	internal void DCFOFJFFABM(uint? IEELGIJIDAL)
	{
		if ((PJLDLGIHAPE & DLLFLODBMKH.SuppressDamageRetarget) == 0)
		{
			NMGEHDLCPEO = IEELGIJIDAL;
		}
	}

	private void LOONEPMFHOB(uint AJOLOLLNHDK)
	{
		if (DJLBLPOFOEJ.FLLNDMIMMII && DJLBLPOFOEJ.EAAJCAGDKEI == AJOLOLLNHDK)
		{
			DJLBLPOFOEJ = default;
		}
		if (NMGEHDLCPEO == AJOLOLLNHDK)
		{
			NMGEHDLCPEO = null;
		}
	}

	internal void PICCDHIDHCG(uint? IMJEPJKHLDA, float LMPKNNDBFFF, float ADJPNLHAAGF)
	{
		ABEEHFGPHHC = IMJEPJKHLDA;
		MPMLIIBCJBC = ADJPNLHAAGF;
		CICNAADOOPG(LMPKNNDBFFF);
	}

	internal void DFIEGLMHJHB(float ADJPNLHAAGF)
	{
		MFAPGMBLOGE += Mathf.Max(0f, ADJPNLHAAGF);
	}

	internal void JJMNHAELGNE(uint MDGKPNMCALN)
	{
		AGBCAJGKIDL.Remove(MDGKPNMCALN);
	}
}
