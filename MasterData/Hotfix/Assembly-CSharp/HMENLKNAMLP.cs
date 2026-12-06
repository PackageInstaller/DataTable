using System;
using System.Collections.Generic;
using GF2.FixedMath;
using UnityEngine;
using UnityEngine.AI;

public sealed class HMENLKNAMLP : EECGILIAIAN, JHADLBLOOPJ, AJOPLPDHBDL, GFOOAIJHDCH, CLGJNDHLCKK, LPGJJHJMCIK, CJGNFFJNBEG, OGKBCNFIECJ, DJECFNNICHE, BOIDCKJHPOI, IPFJFMHMHID, OEJIHHFFANL, LBPGGDLOKHO, AFDCDKANCIB, OKLDFHFPKHN, PJMHFPLHJJE
{
	private readonly NCKPFMJOBJH KKNMGMLPEPH;

	private readonly CEONIIPFBDN GINMAGKEEKK;

	private readonly FBMLLKBMMGM BPOGKNEMPGH;

	private readonly DPIGCMJGEHJ LOLIDEDKMBF;

	private uint POBBECMPCMH;

	private List<NOIBENINIII> FKHFJIIBCAJ = new List<NOIBENINIII>();

	private List<NOIBENINIII> FKNFLEFPELC = new List<NOIBENINIII>();

	private const float FHDIHLDJPII = 3f;

	private const float CGALPFPAKLG = 1.5f;

	private const int HKPJIOJNLFL = 30;

	private const float LDENPDMECOJ = 0.75f;

	private List<NOIBENINIII> AJJDPEPDKIA = new List<NOIBENINIII>();

	private List<NOIBENINIII> NMDGJMJLEGD = new List<NOIBENINIII>();

	private const float NFMOCCPMPFK = 10f;

	private NOIBENINIII GIHKAGKCKEL => KKNMGMLPEPH?.IPDNKGEFHAN();

	private JMMHGOAOKJJ MFNIMLPMJMJ => GIHKAGKCKEL?.KOFHIBEDIJO;

	public uint DECAHODEMEC => GIHKAGKCKEL?.DECAHODEMEC ?? 0;

	public fixV3 BMPKMJAHGJB
	{
		get
		{
			if (GIHKAGKCKEL == null)
			{
				return fixV3.zero;
			}
			return fixV3.MEKONCAOKFG(GIHKAGKCKEL.COAJIAIFHLN.NNIKPDKALCI);
		}
	}

	public bool LADOMFNPHAO => GIHKAGKCKEL?.EFNIKCHMADF?.LADOMFNPHAO ?? true;

	public bool DGDFPPNAJGN => BBKMJOEJEMP.DGDFPPNAJGN(GIHKAGKCKEL);

	public bool COIGPJENKMA => BBKMJOEJEMP.ILKFHIFMGAJ(KKNMGMLPEPH);

	public bool DKKNCFHELCP
	{
		get
		{
			NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
			EDHFCOHKPGO eDHFCOHKPGO = nOIBENINIII?.LCJGEJKPIFD;
			if (eDHFCOHKPGO != null && eDHFCOHKPGO.DGDFPPNAJGN())
			{
				return eDHFCOHKPGO.GAGKJMPHHDF() == nOIBENINIII.DECAHODEMEC;
			}
			return false;
		}
	}

	public fix64 BALBOPDPDHC => fix64.MEKONCAOKFG(GIHKAGKCKEL?.PJFDLBJENCE?.JPCLNNINKCI ?? 0f);

	public fix64 KBFDMDANLKF => fix64.MEKONCAOKFG(GIHKAGKCKEL?.PJFDLBJENCE?.EEEGAFGJNGD ?? 0f);

	public fix64 BMFGNGLLINL => fix64.MEKONCAOKFG(GIHKAGKCKEL?.PJFDLBJENCE?.PPJOCEJLFON ?? 0f);

	public fix64 MACOBFALGDB => fix64.MEKONCAOKFG((float)(GIHKAGKCKEL?.LCJGEJKPIFD?.AKFBPHIKGDJ?.DKODFAKBGIM ?? 0) / 100f);

	public bool CGGDHAAGOGC
	{
		get
		{
			NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
			if (nOIBENINIII?.JCFHJMFBIBO != null)
			{
				return nOIBENINIII.JCFHJMFBIBO.HBIFFFMGIHI().Count > 0;
			}
			return false;
		}
	}

	public bool LHCFKNEOEBI
	{
		get
		{
			if (GIHKAGKCKEL?.OONPPDDLLNL != null)
			{
				return GIHKAGKCKEL.OONPPDDLLNL.LHCFKNEOEBI;
			}
			return false;
		}
	}

	public bool EAPJILCKAHO
	{
		get
		{
			NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
			if (nOIBENINIII == null || nOIBENINIII.AAPDEIGHAPB?.PMKEJAGAGAG != true)
			{
				NOIBENINIII nOIBENINIII2 = GIHKAGKCKEL;
				if (nOIBENINIII2 == null || nOIBENINIII2.MNBPAODDDJG?.GNNGNFPEMPB.IJPBNGKKNBN(GNAMGJEJLCM.UseStandRotate) != true)
				{
					return GINMAGKEEKK.EAPJILCKAHO;
				}
			}
			return true;
		}
	}

	public bool FPGEHIBNPAD => GIHKAGKCKEL?.HPMHAMDGPII?.JMPFMEIHELG?.HMJGALHBBFB("IsRoll") ?? false;

	public int DNJJCIADABN
	{
		get
		{
			if (GIHKAGKCKEL == null)
			{
				return 0;
			}
			return GIHKAGKCKEL.MFIOGNJJLCB.JOKJKBCBJAG(7004);
		}
	}

	public int BHKLLOJDGPJ
	{
		get
		{
			if (GIHKAGKCKEL == null)
			{
				return 0;
			}
			return (int)GIHKAGKCKEL.GOOJKACKHMK.NBMIGHOOAMB.EJDPDLJHBNN;
		}
	}

	public bool JHALHJAIKAG => GIHKAGKCKEL?.HBGBMHBDPGK?.JHALHJAIKAG ?? false;

	public bool KMAPOEGNPOD => GINMAGKEEKK.GKNMFLDLBMC;

	public bool OHGLMLLKAEC()
	{
		return KKNMGMLPEPH?.FFEMOGKDGLP()?.KLDBBGALBJB(KKNMGMLPEPH.CNFHLMJFGAJ()) ?? false;
	}

	public bool HDHKJHCOCFN()
	{
		return (GIHKAGKCKEL?.HPMHAMDGPII?.JMPFMEIHELG)?.HMJGALHBBFB("TacStateKey") ?? false;
	}

	public int JNGBDALCJLD(NEAAGALECHG HEECKGALFKH, fix64 DIBPDOKAJCM, long LEKBPCLLOJE)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		float num = fix64.KPIDMNAKHIJ(DIBPDOKAJCM) / 100f;
		if (nOIBENINIII == null || num <= 0f || !HEECKGALFKH.FLLNDMIMMII)
		{
			return 0;
		}
		NOIBENINIII nOIBENINIII2 = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(HEECKGALFKH.EAAJCAGDKEI);
		if (nOIBENINIII2 == null || !nOIBENINIII2.IGIGMFBACPM)
		{
			return 0;
		}
		long num2 = OMHIICNDGBA.PBPGNMMNBNC;
		DNGICGIPFCF dNGICGIPFCF = KKNMGMLPEPH?.EMHAJOBFCCA;
		if (dNGICGIPFCF == null || !dNGICGIPFCF.EJFKOLNJNDA("tar_list", out var IMBDBDFDNLH) || !(IMBDBDFDNLH is IICMEALJOAC iICMEALJOAC) || !iICMEALJOAC.POILCJBCFOC(HEECKGALFKH.EAAJCAGDKEI, out var CBJNHMPKKCN) || CBJNHMPKKCN.CFMAPPHAECO <= 0 || num2 > CBJNHMPKKCN.CFMAPPHAECO)
		{
			return 0;
		}
		NMDGJMJLEGD.Clear();
		if (DMAIBPDOCDD.DDIEJIKCEEN == null || !DMAIBPDOCDD.DDIEJIKCEEN.LKOGPJGLDIF(GAOIAFMJJNA.EnemyEntity, ref NMDGJMJLEGD, new FPHGDKJCODL(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI, Vector3.zero, num)))
		{
			return 0;
		}
		long num3 = Math.Max(0L, LEKBPCLLOJE) * OMHIICNDGBA.OGFJJJNPFAM / 1000;
		long num4 = num2 + num3;
		fixV3 fixV4 = HEECKGALFKH.BMPKMJAHGJB;
		int num5 = 0;
		for (int i = 0; i < NMDGJMJLEGD.Count; i++)
		{
			NOIBENINIII nOIBENINIII3 = NMDGJMJLEGD.get_Item(i);
			if (!BOIFPNHJNLK(nOIBENINIII, nOIBENINIII3))
			{
				continue;
			}
			DNGICGIPFCF dNGICGIPFCF2 = nOIBENINIII3.BLLNJPPEOKF?.EMHAJOBFCCA;
			if (dNGICGIPFCF2 != null)
			{
				IICMEALJOAC iICMEALJOAC2;
				if (!dNGICGIPFCF2.EJFKOLNJNDA("tar_list", out var IMBDBDFDNLH2) || (iICMEALJOAC2 = IMBDBDFDNLH2 as IICMEALJOAC) == null)
				{
					iICMEALJOAC2 = new IICMEALJOAC(10);
					dNGICGIPFCF2.FEFCMDCNIAL("tar_list", iICMEALJOAC2);
				}
				iICMEALJOAC2.POILCJBCFOC(HEECKGALFKH.EAAJCAGDKEI, out var CBJNHMPKKCN2);
				if (CBJNHMPKKCN2.GOOBACAAFPH != 0 || HHGCIOGEHIJ.MJDIDOOOJMG(nOIBENINIII3, nOIBENINIII2))
				{
					BBKMJOEJEMP.NLHEFGPAAPP(nOIBENINIII3.BLLNJPPEOKF, "share", string.Format("friendly share (in range) from #{0}: {1} target #{2}, rec_tar overwritten", nOIBENINIII.DECAHODEMEC, (CBJNHMPKKCN2.GOOBACAAFPH == 0) ? "new" : "refresh", HEECKGALFKH.EAAJCAGDKEI));
					CBJNHMPKKCN2.GOOBACAAFPH = HEECKGALFKH.EAAJCAGDKEI;
					CBJNHMPKKCN2.ILMHHMIHCFL = GKLICMGGPHN.Hostile;
					CBJNHMPKKCN2.EOOGFICNNAN = nOIBENINIII2.EOOGFICNNAN;
					CBJNHMPKKCN2.BEGGJMADLDC = fixV4;
					CBJNHMPKKCN2.GCHNNENGMBC = num4;
					CBJNHMPKKCN2.LHHNLIMKJJO = num2;
					CBJNHMPKKCN2.ELNGANCCGEM = true;
					iICMEALJOAC2.Update(CBJNHMPKKCN2);
					dNGICGIPFCF2.FEFCMDCNIAL("tls", num2);
					dNGICGIPFCF2.FEFCMDCNIAL("rec_tar", HEECKGALFKH.EAAJCAGDKEI);
					dNGICGIPFCF2.FEFCMDCNIAL("rec_tar_omni_time", num4);
					dNGICGIPFCF2.FEFCMDCNIAL("rec_tar_omni_add_ms", LEKBPCLLOJE);
					dNGICGIPFCF2.FEFCMDCNIAL("lkp", fixV4);
					num5++;
				}
			}
		}
		return num5;
	}

	public void EEPFPHIIOBG(int HIDEPFFIEEE, bool KJLKGBJNGLC)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII == null)
		{
			return;
		}
		IKGIAKKDHIC iKGIAKKDHIC = nOIBENINIII.HPMHAMDGPII?.JMPFMEIHELG;
		if (iKGIAKKDHIC != null)
		{
			iKGIAKKDHIC.JLMFMPLFJFL("SkillSlot", HIDEPFFIEEE);
			if (KJLKGBJNGLC)
			{
				iKGIAKKDHIC.HOFNHGOGACB("IsSkill", IMBDBDFDNLH: true);
			}
			else
			{
				iKGIAKKDHIC.HOFNHGOGACB("IsHalfSkill", IMBDBDFDNLH: true);
			}
		}
		else
		{
			NLAHACDPEJB nLAHACDPEJB = (NLAHACDPEJB)HIDEPFFIEEE;
			string lOFOELMBDBM = nLAHACDPEJB.ToString();
			nOIBENINIII.DIMLPEDMIBI?.NNGDJJABHDA?.PADJHECFOCO(lOFOELMBDBM, 0, 0f, null);
		}
	}

	public void COGBCHDNIFL()
	{
		MFNIMLPMJMJ?.COGBCHDNIFL();
	}

	public void HCNJGHGAOAL(KHLBDCGIDLB MBICEBBJEGC)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		int num = nOIBENINIII?.LCJGEJKPIFD?.AKFBPHIKGDJ?.GMEKGLNKGPI ?? 0;
		if (nOIBENINIII == null || num <= 0)
		{
			return;
		}
		AKLAGOLEIHA dataById = LKPKEOCIFAI.OPKPEDKEHAF.GetDataById(num, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		uint num2;
		switch (MBICEBBJEGC)
		{
		default:
			return;
		case KHLBDCGIDLB.AlertSound:
			num2 = dataById.HGMIMMEAJFN;
			break;
		case KHLBDCGIDLB.EncounterSound:
			num2 = dataById.ODLJOOJNHME;
			break;
		case KHLBDCGIDLB.DeadSound:
			num2 = dataById.FEKNLMGLIBG;
			break;
		}
		if (num2 != 0)
		{
			if (POBBECMPCMH != 0)
			{
				CGBMGEDJEOK.GNLCJEHFIOO((int)POBBECMPCMH, nOIBENINIII.NKGLAKNLJJM?.DIMLPEDMIBI?.PECNJHLPLBO);
			}
			nOIBENINIII.AMKNLFKIFDO.KPOBJBNKLJP(num2);
			POBBECMPCMH = num2;
		}
	}

	public void IFKGJNFHECE()
	{
		KKNMGMLPEPH?.FFEMOGKDGLP()?.FLABODFILNM(null);
	}

	private static float GIHLEIOIJFI(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		FEJNILNCPEL.y = 0f;
		BHPNAHLMIHE.y = 0f;
		return Vector3.Distance(FEJNILNCPEL, BHPNAHLMIHE);
	}

	private static bool GHMPKAPHKBJ(Vector3 IEELGIJIDAL, Vector3 OCFPBMHKNFO, Vector3 LCAIJIDFMKP, Vector3 PLBJLNMMDCI, float LGAFANGDPKH, float MIOBHBFJFGC, float MGGBJPHMOOK)
	{
		float num = GIHLEIOIJFI(LCAIJIDFMKP, IEELGIJIDAL);
		float num2 = GIHLEIOIJFI(PLBJLNMMDCI, IEELGIJIDAL);
		float num3 = GIHLEIOIJFI(OCFPBMHKNFO, IEELGIJIDAL);
		if (num2 < Mathf.Min(LGAFANGDPKH, num3) - 0.05f || num2 > Mathf.Max(MIOBHBFJFGC, num3) + 0.05f)
		{
			return false;
		}
		if (num > num3 + 0.05f && num2 < num3 - 0.05f)
		{
			return false;
		}
		if (num < num3 - 0.05f && num2 > num3 + 0.05f)
		{
			return false;
		}
		if ((num2 < LGAFANGDPKH - 0.05f && num2 <= num3 + 0.05f) || (num2 > MIOBHBFJFGC + 0.05f && num2 >= num3 - 0.05f))
		{
			return false;
		}
		if (GIHLEIOIJFI(OCFPBMHKNFO, PLBJLNMMDCI) > 0.1f)
		{
			if (!(MGGBJPHMOOK <= 0f))
			{
				return Vector3.Distance(OCFPBMHKNFO, PLBJLNMMDCI) <= MGGBJPHMOOK + 0.05f;
			}
			return true;
		}
		return false;
	}

	public bool DPFJCALGDOL(NEAAGALECHG BOJNCAJNPFG, out fixV3 HIBJHKBGELE)
	{
		HIBJHKBGELE = fixV3.zero;
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII == null || BOJNCAJNPFG.BFPDEPBEOAK == AHENNGEPPEJ.None)
		{
			return false;
		}
		Vector3 vector = GFPPEJDHLID(BOJNCAJNPFG.BMPKMJAHGJB);
		float num = nOIBENINIII.PJFDLBJENCE.JPCLNNINKCI;
		float value = nOIBENINIII.PJFDLBJENCE.EEEGAFGJNGD;
		AJJDPEPDKIA.Clear();
		DMAIBPDOCDD.DDIEJIKCEEN.LKOGPJGLDIF(GAOIAFMJJNA.EnemyEntity, ref AJJDPEPDKIA, new FPHGDKJCODL(vector, Vector3.zero, num));
		if (BOJNCAJNPFG.FLLNDMIMMII)
		{
			NOIBENINIII nOIBENINIII2 = DMAIBPDOCDD.DDIEJIKCEEN.EGBCBDMBDLM(BOJNCAJNPFG.EAAJCAGDKEI);
			if (nOIBENINIII2 != null)
			{
				AJJDPEPDKIA.Add(nOIBENINIII2);
			}
		}
		float num2 = float.MinValue;
		Vector3 iGPEAMDAAAF = Vector3.zero;
		Vector3 pIGOJIEBAAF = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		float num3 = Mathf.Clamp(value, 0f, Mathf.Max(0f, num - 0.1f));
		float gHDNCGMKIAO = Mathf.Max(0f, Mathf.Min(1.5f, 3f));
		float jIILEHGLGBP = Mathf.Max(1.5f, 3f);
		for (int i = 0; i < 30; i++)
		{
			if (!PLGFFFBACNP(pIGOJIEBAAF, gHDNCGMKIAO, jIILEHGLGBP, out var BFGPGDPBLCG))
			{
				continue;
			}
			float num4 = GIHLEIOIJFI(BFGPGDPBLCG, vector);
			if (!(num4 > num) && !(num4 < num3))
			{
				float num5 = FAJHKPMFKAJ(nOIBENINIII, BFGPGDPBLCG, vector, num, num3);
				if (!(num5 <= num2))
				{
					num2 = num5;
					iGPEAMDAAAF = BFGPGDPBLCG;
				}
			}
		}
		if (num2 > float.MinValue)
		{
			HIBJHKBGELE = fixV3.MEKONCAOKFG(iGPEAMDAAAF);
			return true;
		}
		return false;
	}

	public bool LJKEKGLPGFJ(fixV3 OEKBDIEELED, fix64 LGAFANGDPKH, fix64 MIOBHBFJFGC, out fixV3 HIBJHKBGELE)
	{
		HIBJHKBGELE = fixV3.zero;
		Vector3 vector = GFPPEJDHLID(OEKBDIEELED);
		float num = fix64.KPIDMNAKHIJ(LGAFANGDPKH);
		float num2 = fix64.KPIDMNAKHIJ(MIOBHBFJFGC);
		for (int i = 0; i < 30; i++)
		{
			float f = UnityEngine.Random.Range(0f, 360f) * ((float)Math.PI / 180f);
			float num3 = Mathf.Sqrt(UnityEngine.Random.Range(num * num, num2 * num2));
			if (NavMesh.SamplePosition(vector + new Vector3(Mathf.Cos(f) * num3, 0f, Mathf.Sin(f) * num3), out var hit, 1f, -1))
			{
				HIBJHKBGELE = fixV3.MEKONCAOKFG(hit.position);
				return true;
			}
		}
		return false;
	}

	public void LJOOKPNOJKN()
	{
		KKNMGMLPEPH?.FFEMOGKDGLP()?.LJOOKPNOJKN();
	}

	public bool OOOJMKOBKCP()
	{
		IKGIAKKDHIC iKGIAKKDHIC = GIHKAGKCKEL?.HPMHAMDGPII?.JMPFMEIHELG;
		if (iKGIAKKDHIC == null)
		{
			return false;
		}
		if (!iKGIAKKDHIC.HMJGALHBBFB("IsSkill"))
		{
			return iKGIAKKDHIC.HMJGALHBBFB("IsHalfSkill");
		}
		return true;
	}

	public bool GNNGCDDHJEC(string JJHIEGJDPCP, long IMBDBDFDNLH)
	{
		return BBKMJOEJEMP.FMEFIHNDGDO(KKNMGMLPEPH?.EMHAJOBFCCA, JJHIEGJDPCP, IMBDBDFDNLH);
	}

	public void BHKMFBKCPPK(bool CDMOPNHABEN, long FIHPLOLFMNI)
	{
		BBKMJOEJEMP.BHKMFBKCPPK(KKNMGMLPEPH, CDMOPNHABEN, FIHPLOLFMNI, AGPLCMIDIGI: false);
	}

	public bool CNAIAGBKHFN()
	{
		return GINMAGKEEKK.OKLKJLAPMGP();
	}

	public void IJFFIBJDNFK(bool FLNPDDMFBEO)
	{
		JMMHGOAOKJJ jMMHGOAOKJJ = MFNIMLPMJMJ;
		if (jMMHGOAOKJJ != null)
		{
			bool flag = GIHKAGKCKEL.HPMHAMDGPII?.JMPFMEIHELG.HMJGALHBBFB("IsRun") ?? false;
			if (FLNPDDMFBEO)
			{
				jMMHGOAOKJJ.LNKGGAMBIDN(!flag);
			}
			else
			{
				jMMHGOAOKJJ.PODPJLKEOIK();
			}
		}
	}

	public void OAEOOCICFFD(long EAFLHPHKJIA)
	{
		EFNJNPDBIBH eFNJNPDBIBH = KKNMGMLPEPH?.FFEMOGKDGLP();
		if (eFNJNPDBIBH == null)
		{
			return;
		}
		long num = (long)Math.Round(eFNJNPDBIBH.BDBHOAGNOED);
		if (num < EAFLHPHKJIA || !BBKMJOEJEMP.BNEIJIPLEDM(null, KKNMGMLPEPH, out var _, out var HAGMMFDBFLI))
		{
			return;
		}
		long val = 0L;
		if (HAGMMFDBFLI != null && HAGMMFDBFLI.EJFKOLNJNDA("alert_score", out var IMBDBDFDNLH) && IMBDBDFDNLH != null)
		{
			try
			{
				val = Math.Max(0L, Convert.ToInt64(IMBDBDFDNLH));
			}
			catch
			{
				val = 0L;
			}
		}
		HAGMMFDBFLI.FEFCMDCNIAL("alert_score", Math.Max(val, num));
	}

	public bool DPKBEKPDJHJ(out uint FJLPDJOIEAI)
	{
		FJLPDJOIEAI = 0u;
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		if (nOIBENINIII == null)
		{
			return false;
		}
		FJLPDJOIEAI = nOIBENINIII.DECAHODEMEC;
		return true;
	}

	private static float LGOMMNGIKGL(Vector3 BFGPGDPBLCG, Vector3 AFEANGCIHIP, float KKJHPMHOBDG, float IHDIKKIEBKL)
	{
		float num = GIHLEIOIJFI(BFGPGDPBLCG, AFEANGCIHIP);
		float num2 = Mathf.Max(0.1f, KKJHPMHOBDG - IHDIKKIEBKL);
		return Mathf.Clamp01((num - IHDIKKIEBKL) / num2) * KKJHPMHOBDG;
	}

	public bool MBNKLIJFCGH(fixV3 GJJFBIJAIKD, out fixV3 PLDNADKNAIA)
	{
		PLDNADKNAIA = GJJFBIJAIKD;
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII == null)
		{
			return false;
		}
		EEPFACLAADJ eEPFACLAADJ = nOIBENINIII.DIMLPEDMIBI?.KCIBLBOIOAI;
		if (eEPFACLAADJ == null)
		{
			return true;
		}
		if (!eEPFACLAADJ.MBNKLIJFCGH(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI, GFPPEJDHLID(GJJFBIJAIKD), out var PLDNADKNAIA2))
		{
			return false;
		}
		PLDNADKNAIA = fixV3.MEKONCAOKFG(PLDNADKNAIA2);
		return true;
	}

	public void MCMPMAMOIII()
	{
		MFNIMLPMJMJ?.MCMPMAMOIII();
	}

	public void CKHLBOMHBPH()
	{
		if (KKNMGMLPEPH == null || !BBKMJOEJEMP.LEAIBGFDNKK(KKNMGMLPEPH.EMHAJOBFCCA, out var HBKCHDNPHIN))
		{
			return;
		}
		foreach (uint item in HBKCHDNPHIN)
		{
			DMAIBPDOCDD.DDIEJIKCEEN.FCADPJACLIC(item)?.BLLNJPPEOKF?.FFEMOGKDGLP().FLABODFILNM(KKNMGMLPEPH.FFEMOGKDGLP()?.MILBEPGFDCC);
		}
	}

	public bool EBBPBEEMODC(ENDHLKKDEPG JDNMKPCKAOB, long LEKBPCLLOJE, long MHDFPFCPGGM)
	{
		return LOLIDEDKMBF.OKLKJLAPMGP(JDNMKPCKAOB, LEKBPCLLOJE, MHDFPFCPGGM);
	}

	public void OKHHPCNMIAC()
	{
		MFNIMLPMJMJ?.OKHHPCNMIAC();
	}

	public void BFGIPHDEJPH()
	{
		BBKMJOEJEMP.BFGIPHDEJPH(KKNMGMLPEPH);
	}

	private static bool BOIFPNHJNLK(NOIBENINIII AGFOOEIJDHF, NOIBENINIII GEEIOAEFEIG)
	{
		if (AGFOOEIJDHF == null || GEEIOAEFEIG == null || GEEIOAEFEIG.DECAHODEMEC == AGFOOEIJDHF.DECAHODEMEC || !GEEIOAEFEIG.IGIGMFBACPM)
		{
			return false;
		}
		if (GEEIOAEFEIG.BLLNJPPEOKF == null)
		{
			return false;
		}
		EFNJNPDBIBH eFNJNPDBIBH = GEEIOAEFEIG.BLLNJPPEOKF.FFEMOGKDGLP();
		if (eFNJNPDBIBH != null && eFNJNPDBIBH.JKAKGMKNNDA(JAMNONLDAEO: false, OMHIICNDGBA.PBPGNMMNBNC))
		{
			return false;
		}
		if (DMAIBPDOCDD.GAFFGBIKDFN != null)
		{
			return DMAIBPDOCDD.GAFFGBIKDFN.KJEDELDAEMA((uint)AGFOOEIJDHF.DNBIKKEBMFE, (uint)GEEIOAEFEIG.DNBIKKEBMFE) == GKLICMGGPHN.Friendly;
		}
		return AGFOOEIJDHF.DNBIKKEBMFE == GEEIOAEFEIG.DNBIKKEBMFE;
	}

	public bool KINOJJOCFGE(fixV3 AFEANGCIHIP, float LECOFGDHFIA)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII == null)
		{
			return false;
		}
		GEGBEOJGOOD gEGBEOJGOOD = nOIBENINIII.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client);
		float f = LAAJGIMJFAC.GIPPKKLFPLN(gEGBEOJGOOD.KJHBGFCCFCE, gEGBEOJGOOD.NNIKPDKALCI, GFPPEJDHLID(AFEANGCIHIP));
		COAILNHLMOA aAPDEIGHAPB = nOIBENINIII.AAPDEIGHAPB;
		bool num = aAPDEIGHAPB?.PMKEJAGAGAG ?? false;
		bool flag = aAPDEIGHAPB?.OJICPHLICCN ?? false;
		float num2 = Mathf.Clamp(LECOFGDHFIA, 10f, 180f);
		if (!num)
		{
			if (!flag)
			{
				return Mathf.Abs(f) <= num2;
			}
			return true;
		}
		return false;
	}

	public bool MIIINMLFPAH()
	{
		IKGIAKKDHIC iKGIAKKDHIC = GIHKAGKCKEL?.HPMHAMDGPII?.JMPFMEIHELG;
		if (iKGIAKKDHIC == null)
		{
			return false;
		}
		if (iKGIAKKDHIC.HMJGALHBBFB("IsMove") || iKGIAKKDHIC.HMJGALHBBFB("IsRun"))
		{
			return false;
		}
		return (GIHKAGKCKEL.COAJIAIFHLN.NMKKOHAHIJE * GIHKAGKCKEL.JOHAFKBDFPB.OFBFKJNBMNL(OKFKHHKNNLK: false)).sqrMagnitude < 0.01f;
	}

	public bool LIALFFGMDJG(fixV3 AFEANGCIHIP)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII == null)
		{
			return false;
		}
		Vector3 vector = GFPPEJDHLID(AFEANGCIHIP);
		EEPFACLAADJ eEPFACLAADJ = nOIBENINIII.DIMLPEDMIBI?.KCIBLBOIOAI;
		if (eEPFACLAADJ != null && eEPFACLAADJ.CDEMCGHJOPL(vector, out var MOJBGNCBFKB))
		{
			vector = MOJBGNCBFKB;
		}
		return nOIBENINIII.FLOFFJEJKGL.ACBFEMGOBOP(vector, HHDAJADNEMG: false, EPFGMBGFDMK: false);
	}

	public bool MIJHLPJPHMO(fixV3 AFEANGCIHIP)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII == null)
		{
			return false;
		}
		GEGBEOJGOOD gEGBEOJGOOD = nOIBENINIII.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client);
		float f = LAAJGIMJFAC.GIPPKKLFPLN(gEGBEOJGOOD.KJHBGFCCFCE, gEGBEOJGOOD.NNIKPDKALCI, GFPPEJDHLID(AFEANGCIHIP));
		COAILNHLMOA aAPDEIGHAPB = nOIBENINIII.AAPDEIGHAPB;
		if (aAPDEIGHAPB == null || !aAPDEIGHAPB.PMKEJAGAGAG)
		{
			return Mathf.Abs(f) <= 10f;
		}
		return false;
	}

	public void MHHEOEKFHAB()
	{
		BBKMJOEJEMP.MHHEOEKFHAB(GIHKAGKCKEL, MFNIMLPMJMJ);
	}

	public void BCPBHEECINH(fixV3 AFEANGCIHIP)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII != null)
		{
			Vector3 vector = GFPPEJDHLID(AFEANGCIHIP) - nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
			if (!(vector.sqrMagnitude <= 0.0001f))
			{
				vector = vector.normalized;
				nOIBENINIII.OONPPDDLLNL.LAJJFAHLDBI(vector, BEDJEKGHIAN.AiTarget, GFPPEJDHLID(AFEANGCIHIP));
			}
		}
	}

	public bool HCDHNKEKEDC(fixV3 HIBJHKBGELE, bool EPFGMBGFDMK = true)
	{
		return GIHKAGKCKEL?.FLOFFJEJKGL.ACBFEMGOBOP(GFPPEJDHLID(HIBJHKBGELE), HHDAJADNEMG: false, EPFGMBGFDMK) ?? false;
	}

	public void EBPMDEMCLCP(fixV3 OPADFCOKLIM)
	{
		GIHKAGKCKEL?.OONPPDDLLNL?.EBPMDEMCLCP(GFPPEJDHLID(OPADFCOKLIM));
	}

	public void BJINMKCFDNM()
	{
		MFNIMLPMJMJ?.BJINMKCFDNM();
	}

	public void KIEMJALFEBJ(uint MJLGNMONAGI)
	{
		GIHKAGKCKEL?.OONPPDDLLNL?.KIEMJALFEBJ(MJLGNMONAGI);
	}

	public fixV3 NLNJHCABLKN()
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII == null)
		{
			return fixV3.zero;
		}
		return fixV3.MEKONCAOKFG(nOIBENINIII.FLOFFJEJKGL.NLNJHCABLKN());
	}

	public bool JPDCLNANMIH()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool JOPEEDPPPAF(uint FCNKFBNHCLH)
	{
		return true;
	}

	public bool DILAKKJBCFN()
	{
		NOIBENINIII nOIBENINIII = KKNMGMLPEPH.IPDNKGEFHAN();
		if (nOIBENINIII.LJLGPNJMHOH != null && nOIBENINIII.LJLGPNJMHOH.EGGGHJBPPBC(MBEJKDHHKPO.ForbiddenAttack))
		{
			return false;
		}
		return nOIBENINIII.HBGBMHBDPGK.GLOMHAMKELC() == EFFCMIEDMJA.Success;
	}

	public void CHKMOHHFOBP(float KCKGNFIIHFI, float OJEKNJNJCPG, fixV3? AIKBEILBMJH)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII == null)
		{
			return;
		}
		float min = Mathf.Clamp(Mathf.Min(KCKGNFIIHFI, OJEKNJNJCPG), 0f, 180f);
		float max = Mathf.Clamp(Mathf.Max(KCKGNFIIHFI, OJEKNJNJCPG), 0f, 180f);
		GEGBEOJGOOD gEGBEOJGOOD = nOIBENINIII.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client);
		Vector3 vector = gEGBEOJGOOD.NNIKPDKALCI;
		Vector3 vector2 = ((!AIKBEILBMJH.HasValue) ? gEGBEOJGOOD.KJHBGFCCFCE : (GFPPEJDHLID(AIKBEILBMJH.Value) - vector));
		vector2.y = 0f;
		if (vector2.sqrMagnitude < 0.0001f)
		{
			vector2 = gEGBEOJGOOD.KJHBGFCCFCE;
			vector2.y = 0f;
			if (vector2.sqrMagnitude < 0.0001f)
			{
				vector2 = Vector3.forward;
			}
		}
		vector2 = vector2.normalized;
		Vector3 vector3 = Quaternion.AngleAxis(((UnityEngine.Random.value < 0.5f) ? (-1f) : 1f) * UnityEngine.Random.Range(min, max), Vector3.up) * vector2;
		vector3.y = 0f;
		vector3 = vector3.normalized;
		Vector2 iMBDBDFDNLH = new Vector2(vector3.x, vector3.z);
		IKGIAKKDHIC iKGIAKKDHIC = nOIBENINIII.HPMHAMDGPII.JMPFMEIHELG;
		iKGIAKKDHIC.NDAOGGFFPGD("InputForwardKey", iMBDBDFDNLH);
		iKGIAKKDHIC.NDAOGGFFPGD("MoveDirectionKey", iMBDBDFDNLH);
		MFNIMLPMJMJ?.DALGFFBNBCC();
	}

	public void FPHAEMKMKIA(float NLEPJEHDPIN)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII?.JOHAFKBDFPB != null)
		{
			nOIBENINIII.JOHAFKBDFPB.HPHKPDEPOGL = Mathf.Max(0.01f, NLEPJEHDPIN);
		}
	}

	private void DLKADJJHKCL(NOIBENINIII AGFOOEIJDHF, Vector3? AFEANGCIHIP)
	{
		AGFOOEIJDHF.AAPDEIGHAPB?.CMEHAGHHBEE(AFEANGCIHIP);
	}

	public void ABKCJDKNAAP()
	{
		GIHKAGKCKEL?.OONPPDDLLNL?.ABKCJDKNAAP();
	}

	public bool KINOJJOCFGE(fixV3 AFEANGCIHIP)
	{
		return KINOJJOCFGE(AFEANGCIHIP, 10f);
	}

	public bool DJLNBLBMNNH(uint CMIJCFHPPEM)
	{
		return GIHKAGKCKEL?.GPOLBJDHLIF?.DJLNBLBMNNH(CMIJCFHPPEM) ?? false;
	}

	public void KBOMBBLPICM(fix64 IMBDBDFDNLH)
	{
		KKNMGMLPEPH?.KBOMBBLPICM(fix64.KPIDMNAKHIJ(IMBDBDFDNLH));
	}

	public bool LOCOEEKLJFN(uint FJLPDJOIEAI, out fixV3 MAFGBGEHLBJ)
	{
		MAFGBGEHLBJ = fixV3.zero;
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(FJLPDJOIEAI);
		if (nOIBENINIII == null)
		{
			return false;
		}
		Vector3 vector = nOIBENINIII.COAJIAIFHLN.NMKKOHAHIJE;
		MAFGBGEHLBJ = new fixV3(fix64.MEKONCAOKFG(vector.x), fix64.MEKONCAOKFG(0), fix64.MEKONCAOKFG(vector.z));
		return true;
	}

	public void GEGMMJHKJMP()
	{
	}

	public bool NFDOOEAOOFL(fixV3 AFEANGCIHIP)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		EEPFACLAADJ eEPFACLAADJ = nOIBENINIII?.DIMLPEDMIBI?.KCIBLBOIOAI;
		if (eEPFACLAADJ != null)
		{
			if (!nOIBENINIII.FLOFFJEJKGL.GJOIEEPLCJK)
			{
				return eEPFACLAADJ.NFDOOEAOOFL(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI, GFPPEJDHLID(AFEANGCIHIP));
			}
			return true;
		}
		return false;
	}

	private float FAJHKPMFKAJ(NOIBENINIII AGFOOEIJDHF, Vector3 BFGPGDPBLCG, Vector3 AFEANGCIHIP, float KKJHPMHOBDG, float IHDIKKIEBKL)
	{
		float num = float.MaxValue;
		float num2 = 0f;
		int num3 = 0;
		foreach (NOIBENINIII aJJDPEPDKIum in AJJDPEPDKIA)
		{
			if (aJJDPEPDKIum != null && aJJDPEPDKIum.DECAHODEMEC != AGFOOEIJDHF.DECAHODEMEC)
			{
				float num4 = GIHLEIOIJFI(BFGPGDPBLCG, aJJDPEPDKIum.COAJIAIFHLN.NNIKPDKALCI);
				num = Mathf.Min(num, num4);
				num2 += num4;
				num3++;
			}
		}
		if (num3 == 0)
		{
			return LGOMMNGIKGL(BFGPGDPBLCG, AFEANGCIHIP, KKJHPMHOBDG, IHDIKKIEBKL);
		}
		float num5 = num2 / (float)num3;
		return num * 2f + num5 + LGOMMNGIKGL(BFGPGDPBLCG, AFEANGCIHIP, KKJHPMHOBDG, IHDIKKIEBKL);
	}

	public void KDFPCBCLMHO(bool CDMOPNHABEN, long JMFBHFILGKD)
	{
		BBKMJOEJEMP.KDFPCBCLMHO(KKNMGMLPEPH, CDMOPNHABEN, JMFBHFILGKD);
	}

	public JCJMHEMIFHC NNFNCNGPHEF()
	{
		return GIHKAGKCKEL?.FLOFFJEJKGL?.NNFNCNGPHEF() ?? default(JCJMHEMIFHC);
	}

	public bool NLFLAAAOCOJ(fixV3 FEJNILNCPEL, fixV3 BHPNAHLMIHE)
	{
		if (GIHKAGKCKEL == null)
		{
			return false;
		}
		GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		if (gBKHGKCNLLH == null)
		{
			return true;
		}
		return !gBKHGKCNLLH.ENPLDEJICDN(GFPPEJDHLID(fixV3.PFGINIDOEPH(FEJNILNCPEL, fixV3.up)), GFPPEJDHLID(fixV3.PFGINIDOEPH(BHPNAHLMIHE, fixV3.up)));
	}

	public bool MEGBBABOMNI(uint FJLPDJOIEAI, out fixV3 HIBJHKBGELE)
	{
		HIBJHKBGELE = fixV3.zero;
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(FJLPDJOIEAI);
		if (nOIBENINIII == null)
		{
			return false;
		}
		HIBJHKBGELE = fixV3.MEKONCAOKFG(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI);
		return true;
	}

	public void DFLKFLJECPK(fixV3 ACCPPFCJFKG)
	{
		Vector3 vector = GFPPEJDHLID(ACCPPFCJFKG);
		vector.y = 0f;
		if (!(vector.sqrMagnitude <= 0.0001f))
		{
			MFNIMLPMJMJ?.MIFAMMMJPLH(new Vector2(vector.x, vector.z).normalized);
		}
	}

	public bool KCFNDKGBAIO(out fixV3 HIBJHKBGELE)
	{
		HIBJHKBGELE = fixV3.zero;
		if (BBKMJOEJEMP.KCFNDKGBAIO(KKNMGMLPEPH, out var HIBJHKBGELE2))
		{
			HIBJHKBGELE = fixV3.MEKONCAOKFG(HIBJHKBGELE2);
			return true;
		}
		return false;
	}

	public uint FLCFDOHLMAL()
	{
		uint eCDKBGDEBBK = GIHKAGKCKEL.LCJGEJKPIFD.KDMCOCPGJKM();
		return NOPECNBKLGJ.IMEHFOJFKKB.HMDLKDCMFMB(GIHKAGKCKEL.LCJGEJKPIFD.AKFBPHIKGDJ.ENDIAEJLCGL, eCDKBGDEBBK, GIHKAGKCKEL.LCJGEJKPIFD.GHNKEEPGGFM);
	}

	private static Vector3 OBKEDLIBEEE(Vector3 AFEANGCIHIP, Vector3 NAFHJNMHMON)
	{
		Vector3 vector = NAFHJNMHMON - AFEANGCIHIP;
		if (vector.sqrMagnitude < 0.001f)
		{
			return new Vector3(UnityEngine.Random.Range(-1f, 1f), 0f, UnityEngine.Random.Range(-1f, 1f)).normalized;
		}
		vector.y = 0f;
		return vector.normalized;
	}

	private static Vector3 GFPPEJDHLID(fixV3 NECKPKCEBJM)
	{
		return new Vector3(fix64.KPIDMNAKHIJ(NECKPKCEBJM.x), fix64.KPIDMNAKHIJ(NECKPKCEBJM.y), fix64.KPIDMNAKHIJ(NECKPKCEBJM.z));
	}

	public bool DGCLGAGOMCM()
	{
		if (!GINMAGKEEKK.GKNMFLDLBMC)
		{
			return BPOGKNEMPGH.KLLIPFBBNOM();
		}
		return true;
	}

	private bool PLGFFFBACNP(Vector3 PIGOJIEBAAF, float GHDNCGMKIAO, float JIILEHGLGBP, out Vector3 BFGPGDPBLCG)
	{
		float num = Mathf.Sqrt(UnityEngine.Random.Range(GHDNCGMKIAO * GHDNCGMKIAO, JIILEHGLGBP * JIILEHGLGBP));
		float f = UnityEngine.Random.Range(0f, (float)Math.PI * 2f);
		if (!NavMesh.SamplePosition(PIGOJIEBAAF + new Vector3(Mathf.Cos(f) * num, 0f, Mathf.Sin(f) * num), out var hit, 0.75f, -1) || !MBNKLIJFCGH(fixV3.MEKONCAOKFG(hit.position), out var PLDNADKNAIA))
		{
			BFGPGDPBLCG = Vector3.zero;
			return false;
		}
		BFGPGDPBLCG = GFPPEJDHLID(PLDNADKNAIA);
		float num2 = GIHLEIOIJFI(PIGOJIEBAAF, BFGPGDPBLCG);
		if (num2 < GHDNCGMKIAO || num2 > JIILEHGLGBP + 0.75f)
		{
			BFGPGDPBLCG = Vector3.zero;
			return false;
		}
		return true;
	}

	public DBGCNOLOFOI JKPDLFCAGII(fixV3 AFEANGCIHIP)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		Vector3 vector = GFPPEJDHLID(AFEANGCIHIP);
		if (nOIBENINIII == null || !nOIBENINIII.IICLBAHAHAP || !LAAJGIMJFAC.KHJMECKLPGG(vector))
		{
			return new DBGCNOLOFOI(OIJGMCILIDE.Unavailable);
		}
		GEGBEOJGOOD gEGBEOJGOOD = nOIBENINIII.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client);
		if (!LAAJGIMJFAC.KHJMECKLPGG(gEGBEOJGOOD.NNIKPDKALCI) || !LAAJGIMJFAC.HCDJGOPBEKF(gEGBEOJGOOD.KJHBGFCCFCE))
		{
			return new DBGCNOLOFOI(OIJGMCILIDE.Unavailable);
		}
		float num = LAAJGIMJFAC.GIPPKKLFPLN(gEGBEOJGOOD.KJHBGFCCFCE, gEGBEOJGOOD.NNIKPDKALCI, vector);
		COAILNHLMOA aAPDEIGHAPB = nOIBENINIII.AAPDEIGHAPB;
		bool flag = aAPDEIGHAPB?.PMKEJAGAGAG ?? false;
		if (!flag && Mathf.Abs(num) <= 10f)
		{
			return new DBGCNOLOFOI(OIJGMCILIDE.Aligned, num);
		}
		if (aAPDEIGHAPB == null || nOIBENINIII.DIMLPEDMIBI?.NNGDJJABHDA == null || nOIBENINIII.HPMHAMDGPII?.JMPFMEIHELG == null)
		{
			return new DBGCNOLOFOI(OIJGMCILIDE.Unavailable, num);
		}
		if (nOIBENINIII.JOHAFKBDFPB != null && nOIBENINIII.JOHAFKBDFPB.MEOHLEBPPMC(MBKAAMJMAKE.Turn))
		{
			return new DBGCNOLOFOI(OIJGMCILIDE.Blocked, num);
		}
		if (flag)
		{
			return new DBGCNOLOFOI(OIJGMCILIDE.Turning, num);
		}
		if (aAPDEIGHAPB.OJICPHLICCN)
		{
			return new DBGCNOLOFOI(OIJGMCILIDE.Stalled, num);
		}
		return new DBGCNOLOFOI(nOIBENINIII.HPMHAMDGPII.JMPFMEIHELG.HMJGALHBBFB<IGBPNDDFDLM>() ? OIJGMCILIDE.Ready : OIJGMCILIDE.WaitingStand, num);
	}

	public bool BCBFDNIKGAP(uint CMIJCFHPPEM, fixV3 HIBJHKBGELE)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII != null && nOIBENINIII.GPOLBJDHLIF.ACLPJFKKOGJ)
		{
			return false;
		}
		int num;
		if (nOIBENINIII?.GPOLBJDHLIF != null)
		{
			num = ((nOIBENINIII.GPOLBJDHLIF.ELIHPHPCLJL(CMIJCFHPPEM, GFPPEJDHLID(HIBJHKBGELE)) == KHMCKKAAMOF.Success) ? 1 : 0);
			if (num != 0)
			{
				COAILNHLMOA aAPDEIGHAPB = nOIBENINIII.AAPDEIGHAPB;
				if (aAPDEIGHAPB == null)
				{
					return (byte)num != 0;
				}
				aAPDEIGHAPB.NBDKKFDCFAP();
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}

	public HMENLKNAMLP(NCKPFMJOBJH HEPBDCAFMOL)
	{
		KKNMGMLPEPH = HEPBDCAFMOL;
		GINMAGKEEKK = new CEONIIPFBDN(HEPBDCAFMOL, this);
		BPOGKNEMPGH = new FBMLLKBMMGM(HEPBDCAFMOL);
		LOLIDEDKMBF = new DPIGCMJGEHJ(HEPBDCAFMOL);
	}

	public float PBLCNCNOFKC(int NBCAEGJOKDJ, float GBCDHGCNHLD)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		uint num = GIHKAGKCKEL.LCJGEJKPIFD.AKFBPHIKGDJ.HAOAIGEFJMN;
		PHCEMDPKFNO dataById = LKPKEOCIFAI.LPPHAIOJMNO.GetDataById(num, ignoreEmpty: true);
		if (dataById == null)
		{
			return 0f;
		}
		NBCAEGJOKDJ--;
		NBCAEGJOKDJ = Mathf.Max(0, NBCAEGJOKDJ);
		string[] array = dataById.BKCMIIAHHBL.Split(',');
		if (array.Length <= NBCAEGJOKDJ)
		{
			return 0f;
		}
		if (int.TryParse(array[NBCAEGJOKDJ], out var result) && nOIBENINIII?.DIMLPEDMIBI?.BGKHMNBJOPK != null)
		{
			MCEAMEKECIA dataById2 = LKPKEOCIFAI.GGDABIOELMM.GetDataById(result);
			GBCDHGCNHLD = ((GBCDHGCNHLD == 0f) ? ((float)dataById2.GDGOIGINGIB / 1000f) : GBCDHGCNHLD);
			nOIBENINIII.DIMLPEDMIBI.BGKHMNBJOPK.KLGJMMBAEPL.KPOBJBNKLJP((uint)result, GBCDHGCNHLD);
			return GBCDHGCNHLD;
		}
		return 0f;
	}

	public bool FILBKLLDANB(uint HMBMEJLFHFK, int HFJDIJMJKPO, out uint BMHIEPEKHLP)
	{
		return BBKMJOEJEMP.FILBKLLDANB(GIHKAGKCKEL, HMBMEJLFHFK, HFJDIJMJKPO, out BMHIEPEKHLP);
	}

	public void GNPMPBNIIOA()
	{
		GINMAGKEEKK.CMDIPCEEPHO();
	}

	public void GHLECOCMHFL()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Invalid branch target*/;
	}

	public bool BJMMKIEGCCI(fixV3 AFEANGCIHIP, fixV3 NKBNLKLPLCG, float MMGJKANABCM, float LLCPCJCANOM, float LGAFANGDPKH, float MIOBHBFJFGC, float MGGBJPHMOOK, out fixV3 PLDNADKNAIA)
	{
		Vector3 vector = GFPPEJDHLID(AFEANGCIHIP);
		Vector3 vector2 = GFPPEJDHLID(NKBNLKLPLCG);
		float num = Mathf.Min(LGAFANGDPKH, MIOBHBFJFGC);
		float num2 = Mathf.Max(LGAFANGDPKH, MIOBHBFJFGC);
		float min = Mathf.Min(Mathf.Abs(MMGJKANABCM), Mathf.Abs(LLCPCJCANOM));
		float max = Mathf.Max(Mathf.Abs(MMGJKANABCM), Mathf.Abs(LLCPCJCANOM));
		Vector3 vector3 = OBKEDLIBEEE(vector, vector2);
		float num3 = UnityEngine.Random.Range(min, max);
		float num4 = ((UnityEngine.Random.value < 0.5f) ? (-1f) : 1f);
		float f = Mathf.Atan2(vector3.z, vector3.x) + num4 * num3 * ((float)Math.PI / 180f);
		float num5 = Mathf.Sqrt(UnityEngine.Random.Range(num * num, num2 * num2));
		Vector3 vector4 = new Vector3(vector.x + num5 * Mathf.Cos(f), vector.y, vector.z + num5 * Mathf.Sin(f));
		MGGBJPHMOOK /= 100f;
		if (MGGBJPHMOOK > 0f)
		{
			Vector3 vector5 = vector4 - vector2;
			float magnitude = vector5.magnitude;
			if (magnitude > MGGBJPHMOOK)
			{
				vector4 = vector2 + vector5 / magnitude * MGGBJPHMOOK;
			}
		}
		if (EMKDCEAOPID.FMGGODHBDBA(vector4, out var DPPELIBFEDH) && MBNKLIJFCGH(fixV3.MEKONCAOKFG(DPPELIBFEDH), out var PLDNADKNAIA2) && GHMPKAPHKBJ(vector, vector2, vector4, GFPPEJDHLID(PLDNADKNAIA2), num, num2, MGGBJPHMOOK))
		{
			PLDNADKNAIA = PLDNADKNAIA2;
			return true;
		}
		PLDNADKNAIA = NKBNLKLPLCG;
		return false;
	}

	public void GOFEODCBMII(fixV3 OEKBDIEELED, fix64 FMDDONDECMJ, bool JDFJOKJCFHK, List<uint> PLDNADKNAIA)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (PLDNADKNAIA == null || nOIBENINIII == null || gMHPHGGHCAL == null || fix64.GJFPPBMKEJA(FMDDONDECMJ, fix64.Zero))
		{
			return;
		}
		FKNFLEFPELC.Clear();
		FPHGDKJCODL fPHGDKJCODL = new FPHGDKJCODL(GFPPEJDHLID(OEKBDIEELED), Vector3.zero, fix64.KPIDMNAKHIJ(FMDDONDECMJ));
		BPEKNADFHBE bPEKNADFHBE = new BPEKNADFHBE(nOIBENINIII.GMFACDDDBBA?.PMNKNAAFMAO ?? 0)
		{
			APPDBAJLLFG = (JDFJOKJCFHK ? GKLICMGGPHN.Hostile : GKLICMGGPHN.Friendly)
		};
		gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.UnitCharacter, ref FKNFLEFPELC, fPHGDKJCODL, bPEKNADFHBE);
		gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.EnemyEntity, ref FKNFLEFPELC, fPHGDKJCODL, bPEKNADFHBE);
		for (int i = 0; i < FKNFLEFPELC.Count; i++)
		{
			NOIBENINIII nOIBENINIII2 = FKNFLEFPELC.get_Item(i);
			if (nOIBENINIII2 != null && nOIBENINIII2.IGIGMFBACPM && nOIBENINIII2.DECAHODEMEC != nOIBENINIII.DECAHODEMEC)
			{
				PLDNADKNAIA.Add(nOIBENINIII2.DECAHODEMEC);
			}
		}
	}

	public bool PLMKGJLNIPN(out fixV3 HIBJHKBGELE)
	{
		HIBJHKBGELE = fixV3.zero;
		if (BBKMJOEJEMP.ILIJIMKLBNC(out var HIBJHKBGELE2))
		{
			HIBJHKBGELE = fixV3.MEKONCAOKFG(HIBJHKBGELE2);
			return true;
		}
		return false;
	}

	public void BMIHLKDEJDB()
	{
		MFNIMLPMJMJ?.BMIHLKDEJDB();
	}

	public void NDNNLKKPBPP()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Invalid branch target*/;
	}

	public bool COKMPEJFHBE(string HCABKPDFIFA)
	{
		if (string.IsNullOrEmpty(HCABKPDFIFA))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] TryEnterCombatBt missing bt_key, cannot load combat BT");
			return false;
		}
		IBOIEAAPEMO iBOIEAAPEMO = DMAIBPDOCDD.IIMPKBCGMGN.DACCFKEKPEJ();
		PHEEPCOGGGB pHEEPCOGGGB = DMAIBPDOCDD.IIMPKBCGMGN.OGMCKICGHEO();
		if (iBOIEAAPEMO == null || pHEEPCOGGGB == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] TryEnterCombatBt failed to get BtManager resources");
			return false;
		}
		int num = iBOIEAAPEMO.GMBACJEEACH(HCABKPDFIFA, out var MCKHOKCGENJ);
		if (num != 0 || string.IsNullOrEmpty(MCKHOKCGENJ))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] TryEnterCombatBt failed to get config for {0}, rc: {1}", HCABKPDFIFA, num);
			return false;
		}
		uint num2;
		try
		{
			num2 = KKNMGMLPEPH.IPDNKGEFHAN().LCJGEJKPIFD.AKFBPHIKGDJ.EKAAENPHHEP;
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] TryEnterCombatBt failed to get btProfileType, exception: {0}", ex.Message);
			return false;
		}
		Dictionary<string, object> dictionary = DMAIBPDOCDD.IIMPKBCGMGN.LDLBBHAIFMJ(num2);
		if (dictionary == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] TryEnterCombatBt ParamOverrides not found for btProfileType={0}", num2);
			return false;
		}
		BKEDGDGJAAP.COCPCFDKMPI eGDBNFCGDDA = new BKEDGDGJAAP.COCPCFDKMPI
		{
			NEFHLLBFFFJ = OPKIFFAPCND.IMEHFOJFKKB,
			HJHLAKMMHNK = dictionary
		};
		int num3 = BKEDGDGJAAP.PNJENMEMLGE(KKNMGMLPEPH, MCKHOKCGENJ, pHEEPCOGGGB, out var DJDJEPMCFMI, eGDBNFCGDDA);
		if (num3 != 0 || DJDJEPMCFMI == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] TryEnterCombatBt failed to load AiBt, rc: {0}", num3);
			return false;
		}
		if (!(KKNMGMLPEPH.NOBFIIIHBAO() is GIPJDDMBGLJ gIPJDDMBGLJ))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] TryEnterCombatBt GetBehaviorTreeAdapter is not AiBtAdapter");
			return false;
		}
		if (!(gIPJDDMBGLJ.NAIEIHGHFDE() is GLCOBLDMFIF gLCOBLDMFIF))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarkovAiSys] TryEnterCombatBt failed to get AiStack");
			return false;
		}
		gLCOBLDMFIF.HANPADACAEC().DKFGGMGIDHM(new GKMMMLBGIHK(HCABKPDFIFA, DJDJEPMCFMI));
		long nPCCFMGCDCI = KKNMGMLPEPH.CNFHLMJFGAJ();
		BBKMJOEJEMP.OOIOCDECABA(GIHKAGKCKEL, $"enter combat bt={HCABKPDFIFA}, canReturnHome={KKNMGMLPEPH.IHJCGKDLLNK}, " + $"hasEntry={BBKMJOEJEMP.OPPPCKPHBKM(KKNMGMLPEPH, out var _)}");
		BBKMJOEJEMP.APNJMDFFOJK(KKNMGMLPEPH);
		KKNMGMLPEPH.GPPGEIEGDED(nPCCFMGCDCI);
		DMAIBPDOCDD.OGEJIHNMBNJ?.BIFKMGLOIJB(nPCCFMGCDCI);
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.AI);
		return true;
	}

	public bool GFOCDOOIECE(out fixV3 HIBJHKBGELE)
	{
		HIBJHKBGELE = fixV3.zero;
		if (BBKMJOEJEMP.KECDMIHNBGL(KKNMGMLPEPH, out var HIBJHKBGELE2))
		{
			HIBJHKBGELE = fixV3.MEKONCAOKFG(HIBJHKBGELE2);
			return true;
		}
		return false;
	}

	public void KMJHDDELFOO(fixV3 HIBJHKBGELE)
	{
		BBKMJOEJEMP.KMJHDDELFOO(GIHKAGKCKEL, GFPPEJDHLID(HIBJHKBGELE));
	}

	public bool JBFJDGEMACG(fixV3 GJJFBIJAIKD, out fixV3 PLDNADKNAIA, float FLFFOBIOCPG = 0.5f)
	{
		if (EMKDCEAOPID.FMGGODHBDBA(GFPPEJDHLID(GJJFBIJAIKD), out var DPPELIBFEDH, FLFFOBIOCPG))
		{
			PLDNADKNAIA = fixV3.MEKONCAOKFG(DPPELIBFEDH);
			return true;
		}
		PLDNADKNAIA = GJJFBIJAIKD;
		return false;
	}

	public bool NLICEAIDEDE(uint DBPCINOPKFM, uint NHOFAPDFLPC)
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(DBPCINOPKFM);
		NOIBENINIII nOIBENINIII2 = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(NHOFAPDFLPC);
		if (nOIBENINIII == null || nOIBENINIII2 == null)
		{
			return false;
		}
		GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		if (gBKHGKCNLLH != null)
		{
			return !gBKHGKCNLLH.GJFOHMNBBGM(nOIBENINIII, nOIBENINIII2);
		}
		return true;
	}

	public void KCKNLPAGFKL()
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII != null)
		{
			Vector3 vector = nOIBENINIII.COAJIAIFHLN.NMKKOHAHIJE;
			MFNIMLPMJMJ?.MIFAMMMJPLH(new Vector2(vector.x, vector.z));
		}
	}

	public bool MDPLCCJIICM()
	{
		return BBKMJOEJEMP.BGOIANLKIJJ(KKNMGMLPEPH);
	}

	public void DALGFFBNBCC()
	{
		MFNIMLPMJMJ?.DALGFFBNBCC();
	}

	public fixV3 IHEHGNBKOMH()
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII == null)
		{
			return fixV3.zero;
		}
		return fixV3.MEKONCAOKFG(nOIBENINIII.FLOFFJEJKGL.IHEHGNBKOMH());
	}

	public bool KAHOPLOEHCI(uint MJLGNMONAGI, fixV3 AFEANGCIHIP, fix64 PBACBGDGFAO)
	{
		return GIHKAGKCKEL?.FLOFFJEJKGL.HEEEDKKDKOK(MJLGNMONAGI, GFPPEJDHLID(AFEANGCIHIP), Mathf.Max(0.5f, fix64.KPIDMNAKHIJ(PBACBGDGFAO))) ?? false;
	}

	public void PBLCNCNOFKC(string EFAOABPGIJN, float GBCDHGCNHLD)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII?.DIMLPEDMIBI?.BGKHMNBJOPK != null)
		{
			nOIBENINIII.DIMLPEDMIBI.BGKHMNBJOPK.KEBLCABJMJL(EFAOABPGIJN, GBCDHGCNHLD);
		}
	}

	public void ONEDMHCABOC()
	{
		GIHKAGKCKEL?.FLOFFJEJKGL.ONEDMHCABOC();
	}

	public bool ODMLNAAPECJ(out fixV3 HIBJHKBGELE)
	{
		HIBJHKBGELE = fixV3.zero;
		if (BBKMJOEJEMP.ODMLNAAPECJ(null, KKNMGMLPEPH, out var HIBJHKBGELE2))
		{
			HIBJHKBGELE = fixV3.MEKONCAOKFG(HIBJHKBGELE2);
			return true;
		}
		return false;
	}

	public bool HGHAGIMDKJH()
	{
		return GIHKAGKCKEL?.FLOFFJEJKGL.BPHAOHOPFBC() ?? true;
	}

	public void JNNNOPDHDPC(uint FCNKFBNHCLH)
	{
	}

	public void DLOGBKKABPE()
	{
		KKNMGMLPEPH?.DLOGBKKABPE();
	}

	public bool FDFOKLNCKBB(uint CMIJCFHPPEM, uint MJLGNMONAGI)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII?.GPOLBJDHLIF == null)
		{
			return false;
		}
		NOIBENINIII nOIBENINIII2 = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(MJLGNMONAGI);
		if (nOIBENINIII2 == null)
		{
			return false;
		}
		bool flag = ((MJLGNMONAGI != nOIBENINIII.DECAHODEMEC) ? (nOIBENINIII.GPOLBJDHLIF.ELIHPHPCLJL(CMIJCFHPPEM, nOIBENINIII2) == KHMCKKAAMOF.Success) : (nOIBENINIII.GPOLBJDHLIF.ELIHPHPCLJL(CMIJCFHPPEM) == KHMCKKAAMOF.Success));
		if (flag)
		{
			nOIBENINIII.AAPDEIGHAPB?.NBDKKFDCFAP();
		}
		return flag;
	}

	public void OABCBFGNLNM()
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII != null)
		{
			nOIBENINIII.AAPDEIGHAPB?.FLKHFKCODLD();
			nOIBENINIII.OONPPDDLLNL?.CHBDNMMIKHP();
		}
	}

	public void JIFMLCNPBKJ()
	{
		if (POBBECMPCMH != 0)
		{
			CGBMGEDJEOK.GNLCJEHFIOO((int)POBBECMPCMH, GIHKAGKCKEL.NKGLAKNLJJM?.DIMLPEDMIBI?.PECNJHLPLBO);
		}
	}

	public void AOECCINBPJE()
	{
		if (!GIHKAGKCKEL.HPMHAMDGPII.JMPFMEIHELG.HMJGALHBBFB("AimHold"))
		{
			MFNIMLPMJMJ?.AOECCINBPJE();
		}
	}

	public bool OGDJMPJHPDN(uint MJLGNMONAGI, out NEAAGALECHG IEELGIJIDAL)
	{
		EFNJNPDBIBH eFNJNPDBIBH = KKNMGMLPEPH?.FFEMOGKDGLP();
		if (eFNJNPDBIBH != null)
		{
			return eFNJNPDBIBH.OGDJMPJHPDN(MJLGNMONAGI, out IEELGIJIDAL);
		}
		IEELGIJIDAL = default;
		return false;
	}

	public void PDBCBCBBNDP()
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII != null)
		{
			Vector3 vector = nOIBENINIII.COAJIAIFHLN.NMKKOHAHIJE;
			MFNIMLPMJMJ?.FEEJPOONKEC(new Vector2(vector.x, vector.z));
		}
	}

	public void HAIABPHKMIA(bool MGOFJDOHCNI)
	{
		MFNIMLPMJMJ?.HAIABPHKMIA(MGOFJDOHCNI);
	}

	public void IIBGFMDMEMA(fixV3 OEKBDIEELED, fix64 FMDDONDECMJ, List<uint> PLDNADKNAIA)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		FKHFJIIBCAJ.Clear();
		DMAIBPDOCDD.DDIEJIKCEEN?.LKOGPJGLDIF(GAOIAFMJJNA.InterationEntity, ref FKHFJIIBCAJ, new FPHGDKJCODL(GFPPEJDHLID(OEKBDIEELED), Vector3.zero, fix64.KPIDMNAKHIJ(FMDDONDECMJ)));
		for (int i = 0; i < FKHFJIIBCAJ.Count; i++)
		{
			NOIBENINIII nOIBENINIII = FKHFJIIBCAJ.get_Item(i);
			if (nOIBENINIII != null)
			{
				PLDNADKNAIA.Add(nOIBENINIII.DECAHODEMEC);
			}
		}
	}

	public bool IGIGMFBACPM(uint FJLPDJOIEAI)
	{
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.DDIEJIKCEEN?.FCADPJACLIC(FJLPDJOIEAI);
		if (nOIBENINIII != null)
		{
			if (nOIBENINIII.EFNIKCHMADF != null)
			{
				return !nOIBENINIII.EFNIKCHMADF.LADOMFNPHAO;
			}
			return true;
		}
		return false;
	}

	public void FECMGFHCEGF(fixV3 HIBJHKBGELE)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII != null)
		{
			DLKADJJHKCL(nOIBENINIII, GFPPEJDHLID(HIBJHKBGELE));
		}
	}

	public fixV3 KGJOBHKIAIN()
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		if (nOIBENINIII == null)
		{
			return fixV3.zero;
		}
		fixV3 result = fixV3.MEKONCAOKFG(nOIBENINIII.COAJIAIFHLN.GMBACJEEACH(IDPCGPNFNAE.Client).KJHBGFCCFCE);
		result.y = fix64.Zero;
		return result;
	}

	public bool EBKDCOCPBJK(uint FCNKFBNHCLH)
	{
		return true;
	}

	public void DKHKBAHDEOA()
	{
		BBKMJOEJEMP.HKIEDNPOADO(KKNMGMLPEPH);
	}

	public bool JPAFALJCBFH(uint CMIJCFHPPEM)
	{
		NOIBENINIII nOIBENINIII = GIHKAGKCKEL;
		int num;
		if (nOIBENINIII?.GPOLBJDHLIF != null)
		{
			num = ((nOIBENINIII.GPOLBJDHLIF.ELIHPHPCLJL(CMIJCFHPPEM) == KHMCKKAAMOF.Success) ? 1 : 0);
			if (num != 0)
			{
				COAILNHLMOA aAPDEIGHAPB = nOIBENINIII.AAPDEIGHAPB;
				if (aAPDEIGHAPB == null)
				{
					return (byte)num != 0;
				}
				aAPDEIGHAPB.NBDKKFDCFAP();
			}
		}
		else
		{
			num = 0;
		}
		return (byte)num != 0;
	}
}
