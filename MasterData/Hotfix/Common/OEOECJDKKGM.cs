using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using GF2.FixedMath;
using Google.Protobuf.Collections;
using UnityEngine;

public class OEOECJDKKGM
{
	public enum BLFKMNKLGMN
	{
		topRight,
		topLeft,
		bottomLeft,
		bottomRight
	}

	private class FDEPPEFPLFM
	{
		private List<NCNLJOAEJGK> DFJMBBACLKC = new List<NCNLJOAEJGK>();

		private fix64 JELECDPDJFC;

		private int IANLABIPKFI;

		private int APMLHNKDKEK;

		private uint IAOPOBJFBLD;

		public List<NCNLJOAEJGK> CGFDKEIEMGD(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK OJDADIGHIED, fix64 ACCPPFCJFKG, int CLFLLLIPCFD, int DAEPLFKAMAP, int NKGGHPAMPLD)
		{
			if (IAOPOBJFBLD != OJDADIGHIED.GPNEDNDNELJ || fix64.IBNIKKECHNI(ACCPPFCJFKG, JELECDPDJFC) || CLFLLLIPCFD != IANLABIPKFI || DAEPLFKAMAP != APMLHNKDKEK)
			{
				OEOECJDKKGM.CGFDKEIEMGD(MCFCFONAKIL, DFJMBBACLKC, OJDADIGHIED, ACCPPFCJFKG, CLFLLLIPCFD, DAEPLFKAMAP, NKGGHPAMPLD);
			}
			return DFJMBBACLKC;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CKDJDDDJCBJ
	{
		public PJMCJFAEDFP gridSys;

		public HCEJBJJELAC coverQuery;
	}

	public const float BLFJJBMLAIA = 2.8f;

	public static fix64 IBODMENCKFG = fix64.MEKONCAOKFG(5f / 9f);

	public const float EBEJMNJAJGJ = 1.8f;

	public const float LININMGMNKO = 0.9f;

	public const float JJFDOOCPDPG = 0.25f;

	public static fix64 LCHIKOHPDMJ = fix64.MEKONCAOKFG(0.9f);

	public static fix64 AHOGOEIIGFP = fix64.MEKONCAOKFG(0.089999996f);

	public const float CHGEJKEOEDB = 1f;

	public const float KMFBHKCGAPN = 0.01f;

	public const float PGINNPEHNGN = 1f;

	public static fix64 FHONLPNJDHA = fix64.MEKONCAOKFG(3.01f);

	public const float GBIMOCOCNCJ = 0.1f;

	public const float CBNBLIPAINP = 1f;

	public static fix64 KHEAEPNPJNE = fix64.MEKONCAOKFG(2f);

	public static fix64 OIOIOMOOAJL = fix64.PFGINIDOEPH(FHONLPNJDHA, fix64.MEKONCAOKFG(1f));

	public const uint BJJACPPNJHP = 0u;

	public const float HMFNDKFIOGB = 2f;

	public const float MEBKEABIHNA = 0.5f;

	public const float HPPBICHPIIN = 0.4f;

	private static Vector3 MEJOOCOKHFN = Vector3.zero;

	[ThreadStatic]
	private static List<fixV3> EHBPJICCBLB;

	[ThreadStatic]
	private static List<Vector3> LCBGNDHAOFC;

	[ThreadStatic]
	private static HashSet<NCNLJOAEJGK> FKAMEJGEMGI;

	[ThreadStatic]
	private static FDEPPEFPLFM OANECDJKOCI;

	private static fix64[] OLOIALPJELA = new fix64[8];

	[ThreadStatic]
	public static List<PAOAFHGGCAE> HPBMJMFIBAJ;

	[ThreadStatic]
	private static List<NCNLJOAEJGK> EEADJGKIDCP;

	[ThreadStatic]
	private static List<NCNLJOAEJGK> LCNGKBPNAOP;

	[ThreadStatic]
	private static HashSet<uint> KHKGPMBNLOB;

	private static List<Vector2Int> OFBODLEGDOH = new List<Vector2Int>
	{
		Vector2Int.up,
		Vector2Int.down,
		Vector2Int.left,
		Vector2Int.right,
		new Vector2Int(-1, -1),
		new Vector2Int(-1, 1),
		new Vector2Int(1, 1),
		new Vector2Int(1, -1)
	};

	[ThreadStatic]
	private static List<NCNLJOAEJGK> CBBEGHHJCHM;

	[ThreadStatic]
	private static List<Vector3> HIMALNBOACC;

	[ThreadStatic]
	private static List<EKCFANBOHEA> LMMBPMHFJAB;

	[ThreadStatic]
	private static List<NCNLJOAEJGK> JGFBGODPBBE;

	[ThreadStatic]
	private static List<Vector3> IADGLCMOCAF;

	[ThreadStatic]
	private static List<uint> CKNDGBJPDEP;

	public static bool DOGKJOJMBPP(fixV3 IMJEPJKHLDA, fixV3 IEELGIJIDAL, fix64 FGCMPAFPBJP, PJMCJFAEDFP PGBOJOIBNEE, List<NCNLJOAEJGK> CJGGMGEDAPJ)
	{
		if (EHBPJICCBLB == null)
		{
			EHBPJICCBLB = new List<fixV3>(4);
		}
		return DOGKJOJMBPP(IMJEPJKHLDA, IEELGIJIDAL, FGCMPAFPBJP, PGBOJOIBNEE, CJGGMGEDAPJ, EHBPJICCBLB);
	}

	public static uint OOMJHFMKNCA(Vector3 OAIDLDDMEKA)
	{
		return OOMJHFMKNCA((ushort)OAIDLDDMEKA.x, (ushort)OAIDLDDMEKA.z);
	}

	public static NCNLJOAEJGK OLAFMFMJMDD(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK OEKBDIEELED, BCMOLLNFFII MAFGBGEHLBJ, int ILCFCDFALLE)
	{
		AOGGPPOILCM dataById = LKPKEOCIFAI.BCALBAOMKHJ.GetDataById(ILCFCDFALLE);
		int num = OEKBDIEELED.HMAFMFPMMAA + dataById.JBGCJPFHIAJ;
		int num2 = OEKBDIEELED.PDJKLHDPGMC + dataById.ICGMCAOAHCH;
		int num3 = dataById.IPAHHGFCOBC + num;
		int num4 = dataById.GEBDCJDHHAG + num2;
		int num5 = num3 - OEKBDIEELED.HMAFMFPMMAA;
		int num6 = num4 - OEKBDIEELED.PDJKLHDPGMC;
		switch (MAFGBGEHLBJ)
		{
		case BCMOLLNFFII.Dir_Back:
			num3 = -num5 + OEKBDIEELED.HMAFMFPMMAA;
			num4 = -num6 + OEKBDIEELED.PDJKLHDPGMC;
			break;
		case BCMOLLNFFII.Dir_Left:
			num3 = -num6 + OEKBDIEELED.HMAFMFPMMAA;
			num4 = num5 + OEKBDIEELED.PDJKLHDPGMC;
			break;
		case BCMOLLNFFII.Dir_Right:
			num3 = num6 + OEKBDIEELED.HMAFMFPMMAA;
			num4 = -num5 + OEKBDIEELED.PDJKLHDPGMC;
			break;
		}
		return MCFCFONAKIL.KOABAJHAPNJ((ushort)num3, (ushort)num4);
	}

	internal static NCNLJOAEJGK EHFGBIKEIAB(INNEPKDCCGK LBAGFFMFJLC, int BJHIGAPDGBP, uint BMIIGAFHLBN, int OHILLLLJLKN, OFFINOLAEML OFFINOLAEML)
	{
		IKBLMGCOLMH dataById = LKPKEOCIFAI.GBHMMCGNKNB.GetDataById(BJHIGAPDGBP);
		PJMCJFAEDFP pJMCJFAEDFP = LBAGFFMFJLC.NKGFNBPBCGI<MHGNBDFBDCB>().ICELANLPIMM(BMIIGAFHLBN);
		HCEJBJJELAC iODBNOAGLBD = LBAGFFMFJLC.NKGFNBPBCGI<HCEJBJJELAC>();
		BGNNJEKBEJL oLHBNJPIPKA = LBAGFFMFJLC.NKGFNBPBCGI<BGNNJEKBEJL>();
		FHFLFCAJMLJ nCEHEEBKMBB = LBAGFFMFJLC.NKGFNBPBCGI<FHFLFCAJMLJ>();
		CNDDGIHAIKA bELBFACBIAH = LBAGFFMFJLC.NKGFNBPBCGI<CNDDGIHAIKA>();
		bool flag = dataById.AGHNAALGNHN == 1;
		NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(BMIIGAFHLBN);
		if (!pJMCJFAEDFP.BJLHJLFKMMM(nCNLJOAEJGK))
		{
			return null;
		}
		if (!KMIJGCGBBHB(pJMCJFAEDFP, iODBNOAGLBD, oLHBNJPIPKA, nCNLJOAEJGK, 1u))
		{
			if (OHILLLLJLKN == 0)
			{
				if (flag)
				{
					return null;
				}
			}
			else
			{
				uint num = KOGIKCFGAHB(pJMCJFAEDFP, iODBNOAGLBD, oLHBNJPIPKA, nCEHEEBKMBB, nCNLJOAEJGK, dataById.IHCHOJFOAAJ, 1u, OHILLLLJLKN, OFFINOLAEML, bELBFACBIAH, flag);
				if (num == 0)
				{
					return null;
				}
				nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(num);
			}
		}
		return nCNLJOAEJGK;
	}

	public static bool JIGGHNKBCBB(fix64 KLCPEBDGJAM)
	{
		return fix64.EMJMCILLGIE(KLCPEBDGJAM, fix64.MEKONCAOKFG(1f));
	}

	public static bool LEKHOBPBKMO(uint OEKBDIEELED, uint DCMKMAKLBDF, uint KKLLNAOJDIL)
	{
		ushort num = PNLPOAPCPPF(OEKBDIEELED);
		ushort num2 = MGPCLHCKCHA(OEKBDIEELED);
		ushort num3 = PNLPOAPCPPF(DCMKMAKLBDF);
		ushort num4 = MGPCLHCKCHA(DCMKMAKLBDF);
		if (CGEMHMDNGBH.GILFOBPFLDA(num - num3) <= KKLLNAOJDIL && num2 == num4)
		{
			return true;
		}
		if (CGEMHMDNGBH.GILFOBPFLDA(num2 - num4) <= KKLLNAOJDIL && num == num3)
		{
			return true;
		}
		return false;
	}

	public static int HNFNJKNIHBJ(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, PFCALOHBMDJ LIOCDCMNIJK, PFCALOHBMDJ AFEANGCIHIP, out EKCFANBOHEA CHLNGDKKBGH)
	{
		CHLNGDKKBGH = null;
		if (HPBMJMFIBAJ == null)
		{
			HPBMJMFIBAJ = new List<PAOAFHGGCAE>();
		}
		else
		{
			HPBMJMFIBAJ.Clear();
		}
		FJFPBNGMIDK.GMJBDBOLALH(MCFCFONAKIL, IODBNOAGLBD, LIOCDCMNIJK, AFEANGCIHIP, ref HPBMJMFIBAJ);
		if (LIOCDCMNIJK.JCMPGFFGENB.BEKHOLNEJPB && !AFEANGCIHIP.JCMPGFFGENB.BEKHOLNEJPB && (Math.Abs(AFEANGCIHIP.JCMPGFFGENB.HMAFMFPMMAA - LIOCDCMNIJK.JCMPGFFGENB.HMAFMFPMMAA) == 1 || Math.Abs(AFEANGCIHIP.JCMPGFFGENB.PDJKLHDPGMC - LIOCDCMNIJK.JCMPGFFGENB.PDJKLHDPGMC) == 1))
		{
			if (HPBMJMFIBAJ.Count == 1)
			{
				PAOAFHGGCAE pAOAFHGGCAE = HPBMJMFIBAJ.get_Item(0);
				if (pAOAFHGGCAE.FDCDOMFOPHL && BOBOHANDMNF(AFEANGCIHIP.JCMPGFFGENB, LIOCDCMNIJK.JCMPGFFGENB, pAOAFHGGCAE))
				{
					CHLNGDKKBGH = null;
					return 0;
				}
			}
			else if (HPBMJMFIBAJ.Count == 2)
			{
				PAOAFHGGCAE pAOAFHGGCAE2 = HPBMJMFIBAJ.get_Item(0);
				PAOAFHGGCAE pAOAFHGGCAE3 = HPBMJMFIBAJ.get_Item(1);
				PAOAFHGGCAE pAOAFHGGCAE4 = null;
				if (pAOAFHGGCAE2.FDCDOMFOPHL && BOBOHANDMNF(AFEANGCIHIP.JCMPGFFGENB, LIOCDCMNIJK.JCMPGFFGENB, pAOAFHGGCAE2))
				{
					pAOAFHGGCAE4 = pAOAFHGGCAE3;
				}
				if (pAOAFHGGCAE3.FDCDOMFOPHL && BOBOHANDMNF(AFEANGCIHIP.JCMPGFFGENB, LIOCDCMNIJK.JCMPGFFGENB, pAOAFHGGCAE3))
				{
					if (pAOAFHGGCAE4 == null)
					{
						pAOAFHGGCAE4 = pAOAFHGGCAE2;
					}
					else if (pAOAFHGGCAE4.IOAHBFCLDLM() > pAOAFHGGCAE2.IOAHBFCLDLM())
					{
						pAOAFHGGCAE4 = pAOAFHGGCAE2;
					}
				}
				if (pAOAFHGGCAE4 != null)
				{
					CHLNGDKKBGH = pAOAFHGGCAE4.LAPMFNNLGFA;
					return pAOAFHGGCAE4.DFKBPOAPFPG;
				}
			}
		}
		int num = 0;
		foreach (PAOAFHGGCAE item in HPBMJMFIBAJ)
		{
			if ((!LIOCDCMNIJK.JCMPGFFGENB.BEKHOLNEJPB || LIOCDCMNIJK.JCMPGFFGENB.NADEOFCHGHF(AFEANGCIHIP.JCMPGFFGENB.KLCPEBDGJAM) || !item.LAPMFNNLGFA.FLCALEBFJAH) && num < item.IOAHBFCLDLM())
			{
				num = item.DFKBPOAPFPG;
				CHLNGDKKBGH = item.LAPMFNNLGFA;
			}
		}
		FJFPBNGMIDK.OHJJEIPODPH(HPBMJMFIBAJ);
		HPBMJMFIBAJ.Clear();
		return num;
	}

	public static void EBEKJHFGHOF(uint HBHJPAJAFIH, out ushort FABHKIENPEK, out ushort LMBGELDDLDF)
	{
		FABHKIENPEK = (ushort)((HBHJPAJAFIH & 0xFFFF0000u) >> 16);
		LMBGELDDLDF = (ushort)(HBHJPAJAFIH & 0xFFFF);
	}

	public static void HAFGBIKODGH(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK OEKBDIEELED, List<NCNLJOAEJGK> FNMKOGOHBDM, int KGHDBOMBPLE, int PKFAGOOKOLL = 0)
	{
		FNMKOGOHBDM.Clear();
		if (KGHDBOMBPLE < 0 || PKFAGOOKOLL > KGHDBOMBPLE)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"异常输入, maxRadius = {KGHDBOMBPLE}, minRadius = {PKFAGOOKOLL}");
			return;
		}
		fix64 fix65 = fix64.MEKONCAOKFG((float)KGHDBOMBPLE * 0.01f);
		fix64 gELJLAALEGD = fix64.MEKONCAOKFG((float)PKFAGOOKOLL * 0.01f);
		int num = fix64.KPIDMNAKHIJ(fix65) + 1;
		int num2 = CGEMHMDNGBH.ECFJNJHLJDG(OEKBDIEELED.HMAFMFPMMAA - num, MCFCFONAKIL.OCOKJBLDFFD);
		int num3 = CGEMHMDNGBH.ECFJNJHLJDG(OEKBDIEELED.PDJKLHDPGMC - num, MCFCFONAKIL.BEMNKOPKJAG);
		int num4 = CGEMHMDNGBH.OLCCKIFEKOG(OEKBDIEELED.HMAFMFPMMAA + num, MCFCFONAKIL.KCEBGBAJOJJ);
		int num5 = CGEMHMDNGBH.OLCCKIFEKOG(OEKBDIEELED.PDJKLHDPGMC + num, MCFCFONAKIL.AFLNLPINBHC);
		for (int i = num2; i <= num4; i++)
		{
			for (int j = num3; j <= num5; j++)
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)i, (ushort)j);
				if (nCNLJOAEJGK != null && CFNJLIMNCBI(OEKBDIEELED, nCNLJOAEJGK, fix65, gELJLAALEGD))
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK);
				}
			}
		}
	}

	public static NCNLJOAEJGK CGDIACGIBPA(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK CONEILLICCH, NCNLJOAEJGK IEELGIJIDAL, int JMLDIMPIMDI, bool BPGCECHHJEF)
	{
		Vector3 vector = CONEILLICCH.DNDDFBCEICN - IEELGIJIDAL.DNDDFBCEICN;
		vector.y = 0f;
		if ((double)Math.Abs(Math.Abs(vector.x) - Math.Abs(vector.z)) < 0.001)
		{
			switch (LKPKEOCIFAI.CJBBBNEDPJE.OOKOLOGMAPG)
			{
			case 0:
				vector = Vector3.zero;
				break;
			case 1:
				vector.z = 0f;
				break;
			case 2:
				vector.x = 0f;
				break;
			}
		}
		else if ((double)Math.Abs(vector.x) > 0.001 && (double)Math.Abs(vector.z) > 0.001)
		{
			if (CGEMHMDNGBH.GILFOBPFLDA(vector.x) > CGEMHMDNGBH.GILFOBPFLDA(vector.z))
			{
				vector.z = 0f;
			}
			else
			{
				vector.x = 0f;
			}
		}
		vector = vector.normalized;
		if (BPGCECHHJEF)
		{
			vector = -vector;
		}
		Vector3 aMPIPOKGFDG = CONEILLICCH.DNDDFBCEICN + vector * ((float)JMLDIMPIMDI * 1.8f);
		if (aMPIPOKGFDG.x < 0f)
		{
			aMPIPOKGFDG.x = 0f;
		}
		if (aMPIPOKGFDG.z < 0f)
		{
			aMPIPOKGFDG.z = 0f;
		}
		return MCFCFONAKIL.HENIFNGPLIL(aMPIPOKGFDG);
	}

	public static uint BOHFMGEONNH(Vector3 MJKKFAGFKPA)
	{
		return OOMJHFMKNCA(KLOPCBPOFEP(MJKKFAGFKPA));
	}

	internal static NCNLJOAEJGK OFHPDPJKJCC(JHIPCCLDIPC EDLHCDFGJPN, uint BMIIGAFHLBN, int OHILLLLJLKN, OFFINOLAEML OFFINOLAEML, Func<uint, bool> LDGMPMNJILM)
	{
		NCNLJOAEJGK nCNLJOAEJGK = EDLHCDFGJPN.BMEPLLHOOAJ.EFNOKNLJFLE(BMIIGAFHLBN);
		if (OHILLLLJLKN <= 0)
		{
			if (!LDGMPMNJILM(BMIIGAFHLBN))
			{
				return null;
			}
			return nCNLJOAEJGK;
		}
		uint num = DFPDBBKBAMG(EDLHCDFGJPN, nCNLJOAEJGK, OHILLLLJLKN, OFFINOLAEML, LDGMPMNJILM);
		if (num != 0)
		{
			return EDLHCDFGJPN.BMEPLLHOOAJ.EFNOKNLJFLE(num);
		}
		return null;
	}

	private static bool DBGLNNGKNEJ(HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK NBFCCOJHGKC, NCNLJOAEJGK AHFBLMCPBIL, NCNLJOAEJGK GGFBFILKPKM, bool JIKGMAEMOHL, ref PHDNKNBCDJM HIKFOFOOKDP, ref fix64 FMHPFHDCEMH, ref fix64 PMFKFOGCPOK)
	{
		if (HIKFOFOOKDP.GHPECMOBOAA)
		{
			EKCFANBOHEA PDDNCBMGJHJ2;
			if (IODBNOAGLBD.PPPNJMKFDJB(NBFCCOJHGKC.GPNEDNDNELJ))
			{
				if (JIKGMAEMOHL && HIKFOFOOKDP.AENAHKGIEBP == 1)
				{
					if (IODBNOAGLBD.KBIKDFPICMO(AHFBLMCPBIL.GPNEDNDNELJ, NBFCCOJHGKC.GPNEDNDNELJ, out var PDDNCBMGJHJ) && !PDDNCBMGJHJ.DHILHJIILDM())
					{
						return false;
					}
				}
				else if (FJFPBNGMIDK.CFNIKCCLEAC(IODBNOAGLBD, HIMALNBOACC, LMMBPMHFJAB, NBFCCOJHGKC))
				{
					foreach (EKCFANBOHEA item in LMMBPMHFJAB)
					{
						if (!item.DHILHJIILDM())
						{
							return false;
						}
					}
				}
			}
			else if (IODBNOAGLBD.PNHJJGEINKO(NBFCCOJHGKC.GPNEDNDNELJ, out PDDNCBMGJHJ2) && !PDDNCBMGJHJ2.DHILHJIILDM())
			{
				return false;
			}
		}
		else
		{
			if (IODBNOAGLBD.PNHJJGEINKO(NBFCCOJHGKC.GPNEDNDNELJ, out var PDDNCBMGJHJ3) && !MGOIJPMOFMF(PDDNCBMGJHJ3.MJKKDIJGFNA, PNPHCOMDJDL.eMove))
			{
				return false;
			}
			if (!AIFOJEIPOJA(NBFCCOJHGKC, AHFBLMCPBIL, GGFBFILKPKM, ref HIKFOFOOKDP) && !IPGIBIDNJEL(IODBNOAGLBD, NBFCCOJHGKC, AHFBLMCPBIL, GGFBFILKPKM, ref HIKFOFOOKDP, JIKGMAEMOHL))
			{
				return false;
			}
			FMHPFHDCEMH = fix64.PFGINIDOEPH(FMHPFHDCEMH, fix64.MEKONCAOKFG(LKPKEOCIFAI.CJBBBNEDPJE.HPGAFADOAND));
			PMFKFOGCPOK = fix64.PFGINIDOEPH(PMFKFOGCPOK, fix64.MEKONCAOKFG(2f));
		}
		return true;
	}

	public static bool HJANILDLBCP(NCNLJOAEJGK OEKBDIEELED, NCNLJOAEJGK DCMKMAKLBDF)
	{
		if (OEKBDIEELED.HMAFMFPMMAA != DCMKMAKLBDF.HMAFMFPMMAA)
		{
			return OEKBDIEELED.PDJKLHDPGMC == DCMKMAKLBDF.PDJKLHDPGMC;
		}
		return true;
	}

	public unsafe static bool DOGKJOJMBPP(fixV3 IMJEPJKHLDA, fixV3 IEELGIJIDAL, fix64 FGCMPAFPBJP, PJMCJFAEDFP PGBOJOIBNEE, List<NCNLJOAEJGK> CJGGMGEDAPJ, List<fixV3> ODKMBEEDKME)
	{
		if (fix64.GJFPPBMKEJA(fixV3.CBMMNJHIOLH(IMJEPJKHLDA, IEELGIJIDAL), fix64.Epsilon))
		{
			return false;
		}
		if (FKAMEJGEMGI == null)
		{
			FKAMEJGEMGI = new HashSet<NCNLJOAEJGK>();
		}
		fixV3 fixV4 = fixV3.LIPKFHHPDOF(IEELGIJIDAL, IMJEPJKHLDA);
		fixV4.y = fix64.MEKONCAOKFG(0);
		fixV4 = fixV4.normalized;
		float iMBDBDFDNLH = fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(0.5f), FGCMPAFPBJP).AEGDKGKFIEC();
		fixV3 eGFNLOJKJML = new fixV3(fix64.NJFMLNBGHCA(fixV4.z), fix64.MEKONCAOKFG(0), fixV4.x);
		ODKMBEEDKME.Clear();
		ODKMBEEDKME.Add(fixV3.PFGINIDOEPH(IMJEPJKHLDA, fixV3.EPKDOJLJKKD(eGFNLOJKJML, fix64.MEKONCAOKFG(iMBDBDFDNLH))));
		ODKMBEEDKME.Add(fixV3.PFGINIDOEPH(IEELGIJIDAL, fixV3.EPKDOJLJKKD(eGFNLOJKJML, fix64.MEKONCAOKFG(iMBDBDFDNLH))));
		ODKMBEEDKME.Add(fixV3.LIPKFHHPDOF(IEELGIJIDAL, fixV3.EPKDOJLJKKD(eGFNLOJKJML, fix64.MEKONCAOKFG(iMBDBDFDNLH))));
		ODKMBEEDKME.Add(fixV3.LIPKFHHPDOF(IMJEPJKHLDA, fixV3.EPKDOJLJKKD(eGFNLOJKJML, fix64.MEKONCAOKFG(iMBDBDFDNLH))));
		if (fix64.GJFPPBMKEJA(FGCMPAFPBJP, fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(1.8f), fix64.Epsilon)))
		{
			MAAEMEEONAF(ODKMBEEDKME.get_Item(0), ODKMBEEDKME.get_Item(1), PGBOJOIBNEE, FKAMEJGEMGI);
			MAAEMEEONAF(ODKMBEEDKME.get_Item(3), ODKMBEEDKME.get_Item(2), PGBOJOIBNEE, CJGGMGEDAPJ);
			CJGGMGEDAPJ.RemoveAll((NCNLJOAEJGK grid) =>
			{
				//IL_0001: Invalid comparison between Unknown and I8
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Invalid comparison between Unknown and I4
				if ((long)/*Error near IL_0006: Stack underflow*/ > *(long*)(nint)/*Error near IL_0001: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000a: Stack underflow*/ == (int)((uint[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0007: Stack underflow*/ / /*Error near IL_0007: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error: End of method reached without returning.*/;
			});
			CJGGMGEDAPJ.AddRange(FKAMEJGEMGI);
		}
		else
		{
			CJGGMGEDAPJ.Clear();
			fix64 fix65 = fix64.EPKDOJLJKKD(fixV3.HDOBEMKPLIK(fixV4, fixV3.forward, fixV3.up), fix64.MEKONCAOKFG(0.01745329f));
			fix64 mDLJCPCEJCM = fix64.MEKONCAOKFG(CGEMHMDNGBH.GKIGLBAEGCI(fix65.AEGDKGKFIEC()));
			fix64 mDLJCPCEJCM2 = fix64.MEKONCAOKFG(CGEMHMDNGBH.EPKHNKHGELH(fix65.AEGDKGKFIEC()));
			fix64 mDLJCPCEJCM3 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, IMJEPJKHLDA.x), fix64.EPKDOJLJKKD(mDLJCPCEJCM, IMJEPJKHLDA.z));
			fix64 fix66 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, IMJEPJKHLDA.z), fix64.EPKDOJLJKKD(mDLJCPCEJCM, IMJEPJKHLDA.x));
			fix64 fix67 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, IEELGIJIDAL.z), fix64.EPKDOJLJKKD(mDLJCPCEJCM, IEELGIJIDAL.x));
			fix64 fix68 = fix64.LIPKFHHPDOF(mDLJCPCEJCM3, fix64.MEKONCAOKFG(iMBDBDFDNLH));
			fix64 fix69 = fix64.PFGINIDOEPH(mDLJCPCEJCM3, fix64.MEKONCAOKFG(iMBDBDFDNLH));
			fix64 jNMGEKPDOCF = fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(Math.Sqrt(2.0)), LCHIKOHPDMJ);
			fix64 jNMGEKPDOCF2 = fix64.LIPKFHHPDOF(fix68, jNMGEKPDOCF);
			fix64 jNMGEKPDOCF3 = fix64.PFGINIDOEPH(fix69, jNMGEKPDOCF);
			fix64 jNMGEKPDOCF4 = fix64.LIPKFHHPDOF(fix66, jNMGEKPDOCF);
			fix64 jNMGEKPDOCF5 = fix64.PFGINIDOEPH(fix67, jNMGEKPDOCF);
			fix64 x = ODKMBEEDKME.get_Item(0).x;
			fix64 fix70 = x;
			fix64 z = ODKMBEEDKME.get_Item(0).z;
			fix64 fix71 = z;
			for (int num = 1; num < 4; num++)
			{
				if (fix64.FNCJFNAMCBH(x, ODKMBEEDKME.get_Item(num).x))
				{
					x = ODKMBEEDKME.get_Item(num).x;
				}
				if (fix64.GJFPPBMKEJA(fix70, ODKMBEEDKME.get_Item(num).x))
				{
					fix70 = ODKMBEEDKME.get_Item(num).x;
				}
				if (fix64.FNCJFNAMCBH(z, ODKMBEEDKME.get_Item(num).z))
				{
					z = ODKMBEEDKME.get_Item(num).z;
				}
				if (fix64.GJFPPBMKEJA(fix71, ODKMBEEDKME.get_Item(num).z))
				{
					fix71 = ODKMBEEDKME.get_Item(num).z;
				}
			}
			int num2 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, x));
			int num3 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, fix70));
			int num4 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, z));
			int num5 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, fix71));
			for (int num6 = num2; num6 <= num3; num6++)
			{
				for (int num7 = num4; num7 <= num5; num7++)
				{
					NCNLJOAEJGK nCNLJOAEJGK = PGBOJOIBNEE.KOABAJHAPNJ((ushort)num6, (ushort)num7);
					fixV3 fixV5 = fixV3.MEKONCAOKFG(nCNLJOAEJGK.DNDDFBCEICN);
					fix64 mDLJCPCEJCM4 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fixV5.x), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fixV5.z));
					if (!fix64.FNCJFNAMCBH(mDLJCPCEJCM4, jNMGEKPDOCF2) || !fix64.GJFPPBMKEJA(mDLJCPCEJCM4, jNMGEKPDOCF3))
					{
						continue;
					}
					fix64 mDLJCPCEJCM5 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fixV5.z), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fixV5.x));
					if (!fix64.FNCJFNAMCBH(mDLJCPCEJCM5, jNMGEKPDOCF4) || !fix64.GJFPPBMKEJA(mDLJCPCEJCM5, jNMGEKPDOCF5))
					{
						continue;
					}
					bool flag = false;
					for (int num8 = 0; num8 < 4; num8++)
					{
						fixV3 fixV6 = fixV3.MEKONCAOKFG(nCNLJOAEJGK.GJDGOMKHHPL.get_Item(num8));
						fix64 mDLJCPCEJCM6 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fixV6.x), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fixV6.z));
						if (fix64.FNCJFNAMCBH(mDLJCPCEJCM6, fix68) && fix64.GJFPPBMKEJA(mDLJCPCEJCM6, fix69))
						{
							fix64 mDLJCPCEJCM7 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fixV6.z), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fixV6.x));
							if (fix64.FNCJFNAMCBH(mDLJCPCEJCM7, fix66) && fix64.GJFPPBMKEJA(mDLJCPCEJCM7, fix67))
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						for (int num9 = 0; num9 < 4; num9++)
						{
							fixV3 fixV7 = ODKMBEEDKME.get_Item(num9);
							if (fix64.FNCJFNAMCBH(fixV7.x, fix64.MEKONCAOKFG(nCNLJOAEJGK.GJDGOMKHHPL.get_Item(0).x)) && fix64.GJFPPBMKEJA(fixV7.x, fix64.MEKONCAOKFG(nCNLJOAEJGK.GJDGOMKHHPL.get_Item(2).x)) && fix64.FNCJFNAMCBH(fixV7.z, fix64.MEKONCAOKFG(nCNLJOAEJGK.GJDGOMKHHPL.get_Item(0).z)) && fix64.GJFPPBMKEJA(fixV7.z, fix64.MEKONCAOKFG(nCNLJOAEJGK.GJDGOMKHHPL.get_Item(2).z)))
							{
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						CJGGMGEDAPJ.Add(nCNLJOAEJGK);
					}
				}
			}
		}
		return true;
	}

	public static Vector3 GIGNFADLMKO(Vector3 MJKKFAGFKPA)
	{
		EBBOFLCOKFP(MJKKFAGFKPA);
		Vector3 vector = new Vector3(CGEMHMDNGBH.BGIOJLCMCEN(MJKKFAGFKPA.x), MJKKFAGFKPA.y, CGEMHMDNGBH.BGIOJLCMCEN(MJKKFAGFKPA.z));
		float x = vector.x;
		if (CGEMHMDNGBH.GILFOBPFLDA(vector.x - MJKKFAGFKPA.x) > 0.25f)
		{
			x = CGEMHMDNGBH.CHFJFDPPDAG(MJKKFAGFKPA.x);
		}
		float z = vector.z;
		if (CGEMHMDNGBH.GILFOBPFLDA(vector.z - MJKKFAGFKPA.z) > 0.25f)
		{
			z = CGEMHMDNGBH.CHFJFDPPDAG(MJKKFAGFKPA.z);
		}
		return new Vector3(x, MJKKFAGFKPA.y, z);
	}

	public static Vector3 ECODGCKNFCL(ushort FABHKIENPEK, ushort LMBGELDDLDF)
	{
		return new Vector3(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(1.8f * (float)(int)FABHKIENPEK), LCHIKOHPDMJ).AEGDKGKFIEC(), 0f, fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(1.8f * (float)(int)LMBGELDDLDF), LCHIKOHPDMJ).AEGDKGKFIEC());
	}

	private static bool OIBBIDLNNDP(StageSide EIDJMEBEHEJ, uint JONLJMEHNAM, CCNHLBBPHCM OLHBNJPIPKA, bool DHGBCJLHGDA)
	{
		bool flag = GIFLOLFJBHJ(EIDJMEBEHEJ, JONLJMEHNAM, OLHBNJPIPKA, out var OOOLMDDJPED);
		if (OOOLMDDJPED)
		{
			if (!flag)
			{
				return false;
			}
		}
		else if (!DHGBCJLHGDA && OLHBNJPIPKA.LMGDJNALIML(JONLJMEHNAM, FEIGEFKHBMM.GIDOKNDIBFL(EIDJMEBEHEJ)))
		{
			return false;
		}
		return true;
	}

	public static Vector2 IPNEBCLEHDD(ushort FABHKIENPEK, ushort LMBGELDDLDF)
	{
		return new Vector2(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(1.8f * (float)(int)FABHKIENPEK), LCHIKOHPDMJ).AEGDKGKFIEC(), fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(1.8f * (float)(int)LMBGELDDLDF), LCHIKOHPDMJ).AEGDKGKFIEC());
	}

	public static uint OOMJHFMKNCA(ushort FABHKIENPEK, ushort LMBGELDDLDF)
	{
		return (uint)(((FABHKIENPEK & 0xFFFF) << 16) | (LMBGELDDLDF & 0xFFFF));
	}

	private static void JEAJHAHLLEI(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK EPDAFDOFMNA, uint MICLJJNHJEA, List<NCNLJOAEJGK> HBDKKFGMGKK, List<uint> OHNCDDJBCFO, bool BFGDPOMINEG)
	{
		if (MICLJJNHJEA == 0)
		{
			return;
		}
		if (BFGDPOMINEG)
		{
			HBDKKFGMGKK?.Clear();
			OHNCDDJBCFO?.Clear();
		}
		uint num = MICLJJNHJEA / 2;
		uint num2 = EPDAFDOFMNA.HMAFMFPMMAA - num;
		uint num3 = EPDAFDOFMNA.HMAFMFPMMAA + num;
		uint num4 = EPDAFDOFMNA.PDJKLHDPGMC - num;
		uint num5 = EPDAFDOFMNA.PDJKLHDPGMC + num;
		for (uint num6 = num2; num6 <= num3; num6++)
		{
			for (uint num7 = num4; num7 <= num5; num7++)
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)num6, (ushort)num7);
				HBDKKFGMGKK?.Add(nCNLJOAEJGK);
				OHNCDDJBCFO?.Add(nCNLJOAEJGK.GPNEDNDNELJ);
			}
		}
	}

	internal static bool MLGPPKLMJFP(FHFLFCAJMLJ NCEHEEBKMBB, NCNLJOAEJGK JCMPGFFGENB, uint FIHNFFKHICD)
	{
		if (NCEHEEBKMBB != null)
		{
			List<JGLEJONPJJG> list = global::CBJBMMNFNCJ<List<JGLEJONPJJG>>.BPNNBLKPKGL();
			NCEHEEBKMBB.IEPGILMFPDJ(list);
			foreach (JGLEJONPJJG item in list)
			{
				if (!item.ABNKINHJJGO && object.Equals(item.BHHDFGNPJGE, JCMPGFFGENB) && item.MCGAGLHLLPG == FIHNFFKHICD)
				{
					return true;
				}
			}
			global::CBJBMMNFNCJ<List<JGLEJONPJJG>>.ReleaseGlobal(list);
		}
		return false;
	}

	public static NCNLJOAEJGK OOKFNIAKNCG(PJMCJFAEDFP MCFCFONAKIL, HLNADPBABED HDANFONMEFE, Vector3 CIKJKHKCLPO, uint CJOKJMGDBHP)
	{
		RepeatedField<int> repeatedField = HDANFONMEFE.CHFANEJAFCF;
		NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.EFNOKNLJFLE(CJOKJMGDBHP);
		if (repeatedField.Length > 1 && (repeatedField[0] != 0 || repeatedField[1] != 0))
		{
			Vector3 vector = default;
			if (repeatedField[0] != 0)
			{
				Vector3 vector2 = CIKJKHKCLPO.DCLAJKEOCMC(fix64.MEKONCAOKFG((repeatedField[0] < 0) ? 90 : (-90))) * (1.8f * (float)CGEMHMDNGBH.GILFOBPFLDA(repeatedField[0]));
				vector += vector2;
			}
			if (repeatedField[1] != 0)
			{
				Vector3 vector3 = CIKJKHKCLPO * (1.8f * (float)CGEMHMDNGBH.GILFOBPFLDA(repeatedField[1]));
				vector += ((repeatedField[1] < 0) ? (-vector3) : vector3);
			}
			return MCFCFONAKIL.HENIFNGPLIL(vector + nCNLJOAEJGK.DNDDFBCEICN);
		}
		return nCNLJOAEJGK;
	}

	private static bool CFNJLIMNCBI(NCNLJOAEJGK OJDADIGHIED, NCNLJOAEJGK JJNEKNEBJLB, fix64 BDPHCHAHKCI, fix64 GELJLAALEGD)
	{
		fix64 fix65 = OHBEPEJDKND(OJDADIGHIED, JJNEKNEBJLB);
		if (fix64.EADCAHOAADH(GELJLAALEGD, fix65))
		{
			return fix64.EADCAHOAADH(fix65, BDPHCHAHKCI);
		}
		return false;
	}

	private static bool BOBOHANDMNF(NCNLJOAEJGK NBFCCOJHGKC, NCNLJOAEJGK PPOBGFJLFNO, PAOAFHGGCAE FBGEPGBAJPN)
	{
		if (Math.Abs(NBFCCOJHGKC.HMAFMFPMMAA - PPOBGFJLFNO.HMAFMFPMMAA) != 1 || (FBGEPGBAJPN.NLNIOFKGBOH != PHIKKEPADGA.eLeft && FBGEPGBAJPN.NLNIOFKGBOH != PHIKKEPADGA.eRight))
		{
			if (Math.Abs(NBFCCOJHGKC.PDJKLHDPGMC - PPOBGFJLFNO.PDJKLHDPGMC) == 1)
			{
				if (FBGEPGBAJPN.NLNIOFKGBOH != PHIKKEPADGA.eUp)
				{
					return FBGEPGBAJPN.NLNIOFKGBOH == PHIKKEPADGA.eDown;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	public static uint PLAOOPAIHCP(NCNLJOAEJGK OEKBDIEELED, BCMOLLNFFII MAFGBGEHLBJ, int DAEOFHFNLCE)
	{
		int num = ADKLOMPNHEF(DAEOFHFNLCE);
		return MAFGBGEHLBJ switch
		{
			BCMOLLNFFII.Dir_Forward => OOMJHFMKNCA(OEKBDIEELED.HMAFMFPMMAA, (OEKBDIEELED.PDJKLHDPGMC != ushort.MaxValue) ? ((ushort)(OEKBDIEELED.PDJKLHDPGMC + num)) : ushort.MaxValue), 
			BCMOLLNFFII.Dir_Right => OOMJHFMKNCA((OEKBDIEELED.HMAFMFPMMAA != ushort.MaxValue) ? ((ushort)(OEKBDIEELED.HMAFMFPMMAA + num)) : ushort.MaxValue, OEKBDIEELED.PDJKLHDPGMC), 
			BCMOLLNFFII.Dir_Back => OOMJHFMKNCA(OEKBDIEELED.HMAFMFPMMAA, (ushort)((OEKBDIEELED.PDJKLHDPGMC != 0) ? ((ushort)(OEKBDIEELED.PDJKLHDPGMC - num)) : 0)), 
			BCMOLLNFFII.Dir_Left => OOMJHFMKNCA((ushort)((OEKBDIEELED.HMAFMFPMMAA != 0) ? ((ushort)(OEKBDIEELED.HMAFMFPMMAA - num)) : 0), OEKBDIEELED.PDJKLHDPGMC), 
			_ => 0u, 
		};
	}

	internal static bool HPGAMIMJFIP(FHFLFCAJMLJ NCEHEEBKMBB, NCNLJOAEJGK JCMPGFFGENB, uint GNLLDGGGEAG)
	{
		if (NCEHEEBKMBB != null)
		{
			List<JCKKLPALODD> list = global::CBJBMMNFNCJ<List<JCKKLPALODD>>.BPNNBLKPKGL();
			NCEHEEBKMBB.EPHPLPHGLJI(list);
			foreach (JCKKLPALODD item in list)
			{
				if (item.AGHNAALGNHN == 0 && item.JEPIDDBKLIN == JCMPGFFGENB.GPNEDNDNELJ)
				{
					return true;
				}
			}
			global::CBJBMMNFNCJ<List<JCKKLPALODD>>.ReleaseGlobal(list);
		}
		return false;
	}

	private static bool GIFLOLFJBHJ(StageSide EIDJMEBEHEJ, uint JONLJMEHNAM, CCNHLBBPHCM OLHBNJPIPKA, out bool OOOLMDDJPED)
	{
		NBNCGDIPEPO nBNCGDIPEPO = OLHBNJPIPKA.BBHDGMKAKCG(JONLJMEHNAM);
		if (nBNCGDIPEPO.GPLALFMHHMK())
		{
			if ((EIDJMEBEHEJ == StageSide.Player1 && nBNCGDIPEPO.ABJMHMEFHOE == StageSide.Player4) || (EIDJMEBEHEJ == StageSide.Player4 && nBNCGDIPEPO.ABJMHMEFHOE == StageSide.Player1))
			{
				OOOLMDDJPED = true;
				return true;
			}
			OOOLMDDJPED = false;
			return false;
		}
		OOOLMDDJPED = false;
		return false;
	}

	public static bool MGOIJPMOFMF(PNPHCOMDJDL FJPEDDJOIPP, PNPHCOMDJDL AAOOABGNCFP, PNPHCOMDJDL CCBHILFOGIJ)
	{
		return (FJPEDDJOIPP & AAOOABGNCFP & ~CCBHILFOGIJ) != 0;
	}

	public static bool GNEPPLGAMAA(NCNLJOAEJGK CONEILLICCH, NCNLJOAEJGK JCMPGFFGENB, fix64 DLGKCNPIMMD, int LNDNIMKEEPG, int GCKEPJIKPIG, int HDHMIBIFLHH)
	{
		fix64 aJKFCPJPDHH = fix64.MEKONCAOKFG((float)LNDNIMKEEPG * 0.01f);
		fix64 bJCGOAHMIFP = fix64.MEKONCAOKFG((float)GCKEPJIKPIG * 0.01f);
		fix64 mCGMAMCGAFK = fix64.MEKONCAOKFG((float)HDHMIBIFLHH * 0.01f);
		fix64[] cDPKDIGHIJP = FKFGHCCJGKN(CONEILLICCH, DLGKCNPIMMD, aJKFCPJPDHH, bJCGOAHMIFP, mCGMAMCGAFK);
		return HIOOBCPCLOH(fix64.MEKONCAOKFG(JCMPGFFGENB.HMAFMFPMMAA), fix64.MEKONCAOKFG(JCMPGFFGENB.PDJKLHDPGMC), cDPKDIGHIJP);
	}

	public unsafe static uint OOMJHFMKNCA(fix64 JAGEDBIJEOJ, fix64 IIDLNHFNHMB)
	{
		_ = -(*(short*)(nint)/*Error near IL_0001: Stack underflow*/);
		/*Error near IL_0002: Invalid calli metadata token*/;
	}

	private static bool HIOOBCPCLOH(fix64 JFOAKPKMACC, fix64 KHHDJLDNOAJ, IList<fix64> CDPKDIGHIJP)
	{
		if (CDPKDIGHIJP == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("error [PtInPolygon] ptPolygon == null");
			return false;
		}
		int num = 0;
		int num2 = CDPKDIGHIJP.Count / 2;
		for (int i = 0; i < num2; i++)
		{
			fix64 fix65 = CDPKDIGHIJP.get_Item(i * 2);
			fix64 fix66 = CDPKDIGHIJP.get_Item(i * 2 + 1);
			int num3 = (i + 1) % num2;
			fix64 fix67 = CDPKDIGHIJP.get_Item(num3 * 2);
			fix64 fix68 = CDPKDIGHIJP.get_Item(num3 * 2 + 1);
			if (fix64.DPCKPIFHMEG(fix66, fix68))
			{
				if (fix64.DPCKPIFHMEG(KHHDJLDNOAJ, fix66) && ((fix64.EADCAHOAADH(fix65, JFOAKPKMACC) && fix64.EADCAHOAADH(JFOAKPKMACC, fix67)) || (fix64.EADCAHOAADH(fix67, JFOAKPKMACC) && fix64.EADCAHOAADH(JFOAKPKMACC, fix65))))
				{
					return true;
				}
				continue;
			}
			if (fix64.DPCKPIFHMEG(fix65, fix67) && fix64.DPCKPIFHMEG(JFOAKPKMACC, fix65) && ((fix64.EADCAHOAADH(fix66, KHHDJLDNOAJ) && fix64.EADCAHOAADH(KHHDJLDNOAJ, fix68)) || (fix64.EADCAHOAADH(fix68, KHHDJLDNOAJ) && fix64.EADCAHOAADH(KHHDJLDNOAJ, fix66))))
			{
				return true;
			}
			fix64 jNMGEKPDOCF = (fix64.GJFPPBMKEJA(fix66, fix68) ? fix66 : fix68);
			if (!fix64.GJFPPBMKEJA(KHHDJLDNOAJ, jNMGEKPDOCF))
			{
				fix64 jNMGEKPDOCF2 = (fix64.FNCJFNAMCBH(fix66, fix68) ? fix66 : fix68);
				if (!fix64.EMJMCILLGIE(KHHDJLDNOAJ, jNMGEKPDOCF2) && fix64.FNCJFNAMCBH(fix64.PFGINIDOEPH(fix64.NHLIFFEIEPA(fix64.EPKDOJLJKKD(fix64.LIPKFHHPDOF(KHHDJLDNOAJ, fix66), fix64.LIPKFHHPDOF(fix67, fix65)), fix64.LIPKFHHPDOF(fix68, fix66)), fix65), JFOAKPKMACC))
				{
					num++;
				}
			}
		}
		return num % 2 == 1;
	}

	public static bool AJEHBFBLHJI(uint CHPGNIOOKNI, PHIKKEPADGA MAFGBGEHLBJ, out uint IKAAJHFHNOF)
	{
		ushort num = PNLPOAPCPPF(CHPGNIOOKNI);
		ushort num2 = MGPCLHCKCHA(CHPGNIOOKNI);
		switch (MAFGBGEHLBJ)
		{
		case PHIKKEPADGA.eUp:
			IKAAJHFHNOF = OOMJHFMKNCA(num, (ushort)(num2 + 1));
			return true;
		case PHIKKEPADGA.eDown:
			if (num2 > 0)
			{
				IKAAJHFHNOF = OOMJHFMKNCA(num, (ushort)(num2 - 1));
				return true;
			}
			break;
		case PHIKKEPADGA.eLeft:
			if (num > 0)
			{
				IKAAJHFHNOF = OOMJHFMKNCA((ushort)(num - 1), num2);
				return true;
			}
			break;
		case PHIKKEPADGA.eRight:
			IKAAJHFHNOF = OOMJHFMKNCA((ushort)(num + 1), num2);
			return true;
		}
		IKAAJHFHNOF = 0u;
		return false;
	}

	public static void HGCAEMKCBOD(ref List<NCNLJOAEJGK> FNMKOGOHBDM, NCNLJOAEJGK OEKBDIEELED, bool CIHGDNLHMBB = true)
	{
		int count = FNMKOGOHBDM.Count;
		if (count <= 1)
		{
			return;
		}
		for (int i = 1; i < count; i++)
		{
			NCNLJOAEJGK nCNLJOAEJGK = FNMKOGOHBDM.get_Item(i);
			int num = CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(OHBEPEJDKND(nCNLJOAEJGK, OEKBDIEELED), fix64.MEKONCAOKFG(100)));
			int num2;
			for (num2 = i - 1; num2 >= 0; num2--)
			{
				int num3 = CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(OHBEPEJDKND(FNMKOGOHBDM.get_Item(num2), OEKBDIEELED), fix64.MEKONCAOKFG(100)));
				if (CIHGDNLHMBB && num3 > num)
				{
					FNMKOGOHBDM.set_Item(num2 + 1, FNMKOGOHBDM.get_Item(num2));
				}
				else
				{
					if (CIHGDNLHMBB || num3 >= num)
					{
						break;
					}
					FNMKOGOHBDM.set_Item(num2 + 1, FNMKOGOHBDM.get_Item(num2));
				}
			}
			FNMKOGOHBDM.set_Item(num2 + 1, nCNLJOAEJGK);
		}
	}

	public unsafe static bool NMINEMCPNMM(Vector3 IMJEPJKHLDA, Vector3 IEELGIJIDAL, fix64 FGCMPAFPBJP, PJMCJFAEDFP PGBOJOIBNEE, List<NCNLJOAEJGK> CJGGMGEDAPJ, List<Vector3> ODKMBEEDKME)
	{
		if (fix64.GJFPPBMKEJA(fix64.MEKONCAOKFG(Vector3.Distance(IMJEPJKHLDA, IEELGIJIDAL)), fix64.Epsilon))
		{
			return false;
		}
		if (FKAMEJGEMGI == null)
		{
			FKAMEJGEMGI = new HashSet<NCNLJOAEJGK>();
		}
		Vector3 vector = IEELGIJIDAL - IMJEPJKHLDA;
		vector.y = 0f;
		vector = vector.normalized;
		float num = fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(0.5f), FGCMPAFPBJP).AEGDKGKFIEC();
		Vector3 vector2 = new Vector3(0f - vector.z, 0f, vector.x);
		ODKMBEEDKME.Clear();
		ODKMBEEDKME.Add(IMJEPJKHLDA + vector2 * num);
		ODKMBEEDKME.Add(IEELGIJIDAL + vector2 * num);
		ODKMBEEDKME.Add(IEELGIJIDAL - vector2 * num);
		ODKMBEEDKME.Add(IMJEPJKHLDA - vector2 * num);
		if (fix64.GJFPPBMKEJA(FGCMPAFPBJP, fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(1.8f), fix64.Epsilon)))
		{
			MAAEMEEONAF(fixV3.MEKONCAOKFG(ODKMBEEDKME.get_Item(0)), fixV3.MEKONCAOKFG(ODKMBEEDKME.get_Item(1)), PGBOJOIBNEE, FKAMEJGEMGI);
			MAAEMEEONAF(fixV3.MEKONCAOKFG(ODKMBEEDKME.get_Item(3)), fixV3.MEKONCAOKFG(ODKMBEEDKME.get_Item(2)), PGBOJOIBNEE, CJGGMGEDAPJ);
			CJGGMGEDAPJ.RemoveAll((NCNLJOAEJGK grid) =>
			{
				//IL_0001: Invalid comparison between Unknown and I8
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_0008: Invalid comparison between Unknown and I4
				if ((long)/*Error near IL_0006: Stack underflow*/ > *(long*)(nint)/*Error near IL_0001: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_000a: Stack underflow*/ == (int)((uint[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0007: Stack underflow*/ / /*Error near IL_0007: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error: End of method reached without returning.*/;
			});
			CJGGMGEDAPJ.AddRange(FKAMEJGEMGI);
		}
		else
		{
			CJGGMGEDAPJ.Clear();
			fix64 fix65 = fix64.MEKONCAOKFG(Vector3.SignedAngle(vector, Vector3.forward, Vector3.up) * 0.01745329f);
			fix64 mDLJCPCEJCM = fix64.MEKONCAOKFG(CGEMHMDNGBH.GKIGLBAEGCI(fix65.AEGDKGKFIEC()));
			fix64 mDLJCPCEJCM2 = fix64.MEKONCAOKFG(CGEMHMDNGBH.EPKHNKHGELH(fix65.AEGDKGKFIEC()));
			fix64 mDLJCPCEJCM3 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(IMJEPJKHLDA.x)), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(IMJEPJKHLDA.z)));
			fix64 fix66 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(IMJEPJKHLDA.z)), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(IMJEPJKHLDA.x)));
			fix64 fix67 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(IEELGIJIDAL.z)), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(IEELGIJIDAL.x)));
			fix64 fix68 = fix64.LIPKFHHPDOF(mDLJCPCEJCM3, fix64.MEKONCAOKFG(num));
			fix64 fix69 = fix64.PFGINIDOEPH(mDLJCPCEJCM3, fix64.MEKONCAOKFG(num));
			fix64 jNMGEKPDOCF = fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(Math.Sqrt(2.0)), LCHIKOHPDMJ);
			fix64 jNMGEKPDOCF2 = fix64.LIPKFHHPDOF(fix68, jNMGEKPDOCF);
			fix64 jNMGEKPDOCF3 = fix64.PFGINIDOEPH(fix69, jNMGEKPDOCF);
			fix64 jNMGEKPDOCF4 = fix64.LIPKFHHPDOF(fix66, jNMGEKPDOCF);
			fix64 jNMGEKPDOCF5 = fix64.PFGINIDOEPH(fix67, jNMGEKPDOCF);
			fix64 fix70 = fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(0).x);
			fix64 fix71 = fix70;
			fix64 fix72 = fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(0).z);
			fix64 fix73 = fix72;
			for (int num2 = 1; num2 < 4; num2++)
			{
				if (fix64.FNCJFNAMCBH(fix70, fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(num2).x)))
				{
					fix70 = fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(num2).x);
				}
				if (fix64.GJFPPBMKEJA(fix71, fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(num2).x)))
				{
					fix71 = fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(num2).x);
				}
				if (fix64.FNCJFNAMCBH(fix72, fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(num2).z)))
				{
					fix72 = fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(num2).z);
				}
				if (fix64.GJFPPBMKEJA(fix73, fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(num2).z)))
				{
					fix73 = fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(num2).z);
				}
			}
			int num3 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, fix70));
			int num4 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, fix71));
			int num5 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, fix72));
			int num6 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, fix73));
			for (int num7 = num3; num7 <= num4; num7++)
			{
				for (int num8 = num5; num8 <= num6; num8++)
				{
					NCNLJOAEJGK nCNLJOAEJGK = PGBOJOIBNEE.KOABAJHAPNJ((ushort)num7, (ushort)num8);
					Vector3 vector3 = nCNLJOAEJGK.DNDDFBCEICN;
					fix64 mDLJCPCEJCM4 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(vector3.x)), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(vector3.z)));
					if (!fix64.FNCJFNAMCBH(mDLJCPCEJCM4, jNMGEKPDOCF2) || !fix64.GJFPPBMKEJA(mDLJCPCEJCM4, jNMGEKPDOCF3))
					{
						continue;
					}
					fix64 mDLJCPCEJCM5 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(vector3.z)), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(vector3.x)));
					if (!fix64.FNCJFNAMCBH(mDLJCPCEJCM5, jNMGEKPDOCF4) || !fix64.GJFPPBMKEJA(mDLJCPCEJCM5, jNMGEKPDOCF5))
					{
						continue;
					}
					bool flag = false;
					for (int num9 = 0; num9 < 4; num9++)
					{
						Vector3 vector4 = nCNLJOAEJGK.GJDGOMKHHPL.get_Item(num9);
						fix64 mDLJCPCEJCM6 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(vector4.x)), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(vector4.z)));
						if (fix64.FNCJFNAMCBH(mDLJCPCEJCM6, fix68) && fix64.GJFPPBMKEJA(mDLJCPCEJCM6, fix69))
						{
							fix64 mDLJCPCEJCM7 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(vector4.z)), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(vector4.x)));
							if (fix64.FNCJFNAMCBH(mDLJCPCEJCM7, fix66) && fix64.GJFPPBMKEJA(mDLJCPCEJCM7, fix67))
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						for (int num10 = 0; num10 < 4; num10++)
						{
							Vector3 vector5 = ODKMBEEDKME.get_Item(num10);
							if (vector5.x > nCNLJOAEJGK.GJDGOMKHHPL.get_Item(0).x && vector5.x < nCNLJOAEJGK.GJDGOMKHHPL.get_Item(2).x && vector5.z > nCNLJOAEJGK.GJDGOMKHHPL.get_Item(0).z && vector5.z < nCNLJOAEJGK.GJDGOMKHHPL.get_Item(2).z)
							{
								flag = true;
								break;
							}
						}
					}
					if (flag)
					{
						CJGGMGEDAPJ.Add(nCNLJOAEJGK);
					}
				}
			}
		}
		return true;
	}

	public static uint IDBAFFJDILL(Vector3 OPADFCOKLIM)
	{
		double num = Math.Round(OPADFCOKLIM.x, 1);
		double num2 = Math.Round(OPADFCOKLIM.z, 1);
		return OOMJHFMKNCA(KLOPCBPOFEP(new Vector3((float)num, OPADFCOKLIM.y, (float)num2)));
	}

	public static bool LEIEHIPJFIF(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK OJDADIGHIED, NCNLJOAEJGK JJNEKNEBJLB, fix64 ACCPPFCJFKG, int CLFLLLIPCFD, int DAEPLFKAMAP, int NKGGHPAMPLD = 1)
	{
		if (OANECDJKOCI == null)
		{
			OANECDJKOCI = new FDEPPEFPLFM();
		}
		List<NCNLJOAEJGK> list = OANECDJKOCI.CGFDKEIEMGD(MCFCFONAKIL, OJDADIGHIED, ACCPPFCJFKG, CLFLLLIPCFD, DAEPLFKAMAP, NKGGHPAMPLD);
		bool result = false;
		foreach (NCNLJOAEJGK item in list)
		{
			if (item.GPNEDNDNELJ == JJNEKNEBJLB.GPNEDNDNELJ)
			{
				result = true;
				break;
			}
		}
		list.Clear();
		return result;
	}

	public static uint CBBODIGGCJG(Vector3 HIBJHKBGELE)
	{
		return OOMJHFMKNCA(JONHGLEONGL(HIBJHKBGELE));
	}

	private static void MIKCMHLJIHH(PJMCJFAEDFP MCFCFONAKIL, List<NCNLJOAEJGK> FNMKOGOHBDM, NCNLJOAEJGK OEKBDIEELED, Vector3 ACCPPFCJFKG, int DLGKCNPIMMD, int KGHDBOMBPLE, int PKFAGOOKOLL = 0)
	{
		FNMKOGOHBDM.Clear();
		if (DLGKCNPIMMD <= 0 || KGHDBOMBPLE < 0 || PKFAGOOKOLL > KGHDBOMBPLE)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"异常输入 degree ={DLGKCNPIMMD} ,maxRadius = {KGHDBOMBPLE},minRadius = {PKFAGOOKOLL}");
			return;
		}
		fix64 mDLJCPCEJCM = fix64.MEKONCAOKFG((float)DLGKCNPIMMD + 0.01f);
		fix64 fix65 = fix64.MEKONCAOKFG((float)KGHDBOMBPLE * 0.01f);
		fix64 bNMOKNLOMOF = fix64.MEKONCAOKFG((float)PKFAGOOKOLL * 0.01f);
		fix64 fCIGPOKDBKK = fix64.EPKDOJLJKKD(fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.Deg2Rad), fix64.Half);
		int num = fix64.KPIDMNAKHIJ(fix65) + 1;
		int num2 = CGEMHMDNGBH.ECFJNJHLJDG(OEKBDIEELED.HMAFMFPMMAA - num, MCFCFONAKIL.OCOKJBLDFFD);
		int num3 = CGEMHMDNGBH.ECFJNJHLJDG(OEKBDIEELED.PDJKLHDPGMC - num, MCFCFONAKIL.BEMNKOPKJAG);
		int num4 = CGEMHMDNGBH.OLCCKIFEKOG(OEKBDIEELED.HMAFMFPMMAA + num, MCFCFONAKIL.KCEBGBAJOJJ);
		int num5 = CGEMHMDNGBH.OLCCKIFEKOG(OEKBDIEELED.PDJKLHDPGMC + num, MCFCFONAKIL.AFLNLPINBHC);
		for (int i = num2; i <= num4; i++)
		{
			for (int j = num3; j <= num5; j++)
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)i, (ushort)j);
				if (nCNLJOAEJGK != null && NIOEFBNLCLP(OEKBDIEELED, nCNLJOAEJGK, ACCPPFCJFKG, fix65, bNMOKNLOMOF, fCIGPOKDBKK))
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK);
				}
			}
		}
	}

	private static bool GIHMFDMMCAB(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK AHPBDLGGLLM, uint DAEOFHFNLCE, List<uint> ECBPHHHCKOH)
	{
		if (ECBPHHHCKOH == null || ECBPHHHCKOH.Count == 0)
		{
			return false;
		}
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		OBCDBHEOIGG(MCFCFONAKIL, AHPBDLGGLLM, DAEOFHFNLCE, list);
		bool result = false;
		for (int i = 0; i < list.Count; i++)
		{
			if (ECBPHHHCKOH.Contains(list.get_Item(i)))
			{
				result = true;
				break;
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
		return result;
	}

	public static void DJPBNEMIJBF(PJMCJFAEDFP MCFCFONAKIL, List<NCNLJOAEJGK> FNMKOGOHBDM, NCNLJOAEJGK OJDADIGHIED, NCNLJOAEJGK OEKBDIEELED)
	{
		fix64 dLGKCNPIMMD = fix64.MEKONCAOKFG(0);
		int num = 0;
		if (OEKBDIEELED.PDJKLHDPGMC - OJDADIGHIED.PDJKLHDPGMC > 0)
		{
			num = OEKBDIEELED.PDJKLHDPGMC - OJDADIGHIED.PDJKLHDPGMC;
		}
		else if (OEKBDIEELED.PDJKLHDPGMC - OJDADIGHIED.PDJKLHDPGMC < 0)
		{
			dLGKCNPIMMD = fix64.MEKONCAOKFG(180);
			num = OJDADIGHIED.PDJKLHDPGMC - OEKBDIEELED.PDJKLHDPGMC;
		}
		else if (OEKBDIEELED.HMAFMFPMMAA - OJDADIGHIED.HMAFMFPMMAA > 0)
		{
			dLGKCNPIMMD = fix64.MEKONCAOKFG(90);
			num = OEKBDIEELED.HMAFMFPMMAA - OJDADIGHIED.HMAFMFPMMAA;
		}
		else if (OEKBDIEELED.HMAFMFPMMAA - OJDADIGHIED.HMAFMFPMMAA < 0)
		{
			dLGKCNPIMMD = fix64.MEKONCAOKFG(-90);
			num = OJDADIGHIED.HMAFMFPMMAA - OEKBDIEELED.HMAFMFPMMAA;
		}
		CGFDKEIEMGD(MCFCFONAKIL, FNMKOGOHBDM, OJDADIGHIED, dLGKCNPIMMD, num * 100, 0, 0);
	}

	public static Vector2 FBFKEPBFDGE(Vector2 NECKPKCEBJM, fix64 DHGMFPJDFNG)
	{
		fix64 fix65 = fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(0.01745329f), fix64.NJFMLNBGHCA(DHGMFPJDFNG));
		fix64 jNMGEKPDOCF = fix64.MEKONCAOKFG(CGEMHMDNGBH.EPKHNKHGELH(fix65.AEGDKGKFIEC()));
		fix64 jNMGEKPDOCF2 = fix64.MEKONCAOKFG(CGEMHMDNGBH.GKIGLBAEGCI(fix65.AEGDKGKFIEC()));
		fix64 mDLJCPCEJCM = fix64.MEKONCAOKFG(NECKPKCEBJM.x);
		NECKPKCEBJM.x = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(NECKPKCEBJM.y), jNMGEKPDOCF2), fix64.EPKDOJLJKKD(mDLJCPCEJCM, jNMGEKPDOCF)).AEGDKGKFIEC();
		NECKPKCEBJM.y = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(NECKPKCEBJM.y), jNMGEKPDOCF), fix64.EPKDOJLJKKD(mDLJCPCEJCM, jNMGEKPDOCF2)).AEGDKGKFIEC();
		return NECKPKCEBJM;
	}

	public static void CGFDKEIEMGD(PJMCJFAEDFP MCFCFONAKIL, List<NCNLJOAEJGK> FNMKOGOHBDM, NCNLJOAEJGK CONEILLICCH, fix64 DLGKCNPIMMD, int LNDNIMKEEPG, int GCKEPJIKPIG = 0, int EDNHFGNIFOG = 1)
	{
		FNMKOGOHBDM.Clear();
		if (GCKEPJIKPIG > LNDNIMKEEPG || LNDNIMKEEPG <= 0)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"异常输入 maxLength ={LNDNIMKEEPG} ,minLength = {GCKEPJIKPIG}");
			return;
		}
		fix64 jNMGEKPDOCF = fix64.MEKONCAOKFG((float)LNDNIMKEEPG * 0.01f);
		fix64 fix65 = fix64.MEKONCAOKFG((float)GCKEPJIKPIG * 0.01f);
		fix64 fix66 = fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(CONEILLICCH.HMAFMFPMMAA), fix64.Half);
		fix64 fix67 = fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(CONEILLICCH.PDJKLHDPGMC), fix64.Half);
		fix64 fix68 = fix64.EPKDOJLJKKD(DLGKCNPIMMD, fix64.Deg2Rad);
		fix64 fix69 = fix64.MEKONCAOKFG(CGEMHMDNGBH.GKIGLBAEGCI(fix68.AEGDKGKFIEC()));
		fix64 fix70 = fix64.MEKONCAOKFG(CGEMHMDNGBH.EPKHNKHGELH(fix68.AEGDKGKFIEC()));
		fix64 fix71 = (fix64.FNCJFNAMCBH(fix65, fix64.MEKONCAOKFG(0)) ? fix64.PFGINIDOEPH(fix66, fix64.EPKDOJLJKKD(fix69, fix65)) : fix66);
		fix64 fix72 = (fix64.FNCJFNAMCBH(fix65, fix64.MEKONCAOKFG(0)) ? fix64.PFGINIDOEPH(fix67, fix64.EPKDOJLJKKD(fix70, fix65)) : fix67);
		fix64 mDLJCPCEJCM = fix64.PFGINIDOEPH(fix66, fix64.EPKDOJLJKKD(fix69, jNMGEKPDOCF));
		fix64 mDLJCPCEJCM2 = fix64.PFGINIDOEPH(fix67, fix64.EPKDOJLJKKD(fix70, jNMGEKPDOCF));
		int num;
		fix64 fix73;
		fix64 fix74;
		if (CGEMHMDNGBH.GILFOBPFLDA(fix64.NHLIFFEIEPA(fix69, fix70)) > 1f)
		{
			num = fix64.BJOMNPPFKNI(fix64.GILFOBPFLDA(fix64.LIPKFHHPDOF(mDLJCPCEJCM, fix71)));
			fix73 = fix64.MEKONCAOKFG(fix64.MINEBGHIHKO(fix69));
			fix74 = fix64.NHLIFFEIEPA(fix64.EPKDOJLJKKD(fix73, fix70), fix69);
		}
		else
		{
			num = fix64.BJOMNPPFKNI(fix64.GILFOBPFLDA(fix64.LIPKFHHPDOF(mDLJCPCEJCM2, fix72)));
			fix74 = fix64.MEKONCAOKFG(fix64.MINEBGHIHKO(fix70));
			fix73 = fix64.NHLIFFEIEPA(fix64.EPKDOJLJKKD(fix74, fix69), fix70);
		}
		bool num2 = EDNHFGNIFOG == 0;
		int num3 = num - 1;
		for (int i = (num2 ? 1 : 0); i <= num3; i++)
		{
			int num4 = fix64.MLFAJAPNCIG(fix64.PFGINIDOEPH(fix71, fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(i), fix73))).MOKLNBFLMFP();
			int num5 = fix64.MLFAJAPNCIG(fix64.PFGINIDOEPH(fix72, fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(i), fix74))).MOKLNBFLMFP();
			NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)num4, (ushort)num5);
			if (nCNLJOAEJGK != null)
			{
				FNMKOGOHBDM.Add(nCNLJOAEJGK);
			}
		}
	}

	internal static bool NGGEKCNMCKN(NCNLJOAEJGK AHFBLMCPBIL, NCNLJOAEJGK GGFBFILKPKM, ref PHDNKNBCDJM HIKFOFOOKDP, PJMCJFAEDFP MCFCFONAKIL, CCNHLBBPHCM OLHBNJPIPKA, HCEJBJJELAC IODBNOAGLBD, FAJMCJKBDIM IJIGNHJKKIC, bool KHHCHMDKBJC)
	{
		EIEELDGLGJB();
		LFFMNBABBOP(MCFCFONAKIL, GGFBFILKPKM, HIKFOFOOKDP.AENAHKGIEBP, JGFBGODPBBE);
		float num = fix64.MEKONCAOKFG(((float)HIKFOFOOKDP.AENAHKGIEBP * 1.8f - 0.4f) * 0.5f).AEGDKGKFIEC();
		IADGLCMOCAF.set_Item(0, GGFBFILKPKM.DNDDFBCEICN + new Vector3(0f - num, 0f, 0f - num));
		IADGLCMOCAF.set_Item(1, GGFBFILKPKM.DNDDFBCEICN + new Vector3(0f - num, 0f, num));
		IADGLCMOCAF.set_Item(2, GGFBFILKPKM.DNDDFBCEICN + new Vector3(num, 0f, num));
		IADGLCMOCAF.set_Item(3, GGFBFILKPKM.DNDDFBCEICN + new Vector3(num, 0f, 0f - num));
		foreach (NCNLJOAEJGK item in JGFBGODPBBE)
		{
			CKNDGBJPDEP.Add(item.GPNEDNDNELJ);
			if (!MCFCFONAKIL.BJLHJLFKMMM(item) || !MGOIJPMOFMF(item.MJKKDIJGFNA, HIKFOFOOKDP.MJKKDIJGFNA))
			{
				return false;
			}
			if (!KHHCHMDKBJC && !HIKFOFOOKDP.GHPECMOBOAA)
			{
				long num2 = OLHBNJPIPKA.HIHGMJKGBID(item.GPNEDNDNELJ);
				if (num2 != 0L && !IJIGNHJKKIC.DKOOOFFBLHD(num2, HIKFOFOOKDP.GGCNAAFDMME))
				{
					return false;
				}
			}
			if (MCFCFONAKIL.OAIIKDIECAP(item.GPNEDNDNELJ) > 0)
			{
				return false;
			}
			if (!item.HIIPEIBDAAI(AHFBLMCPBIL))
			{
				return false;
			}
			if (IODBNOAGLBD.PNHJJGEINKO(item.GPNEDNDNELJ, out var PDDNCBMGJHJ) && !MGOIJPMOFMF(PDDNCBMGJHJ.MJKKDIJGFNA, HIKFOFOOKDP.MJKKDIJGFNA))
			{
				return false;
			}
			if (!IODBNOAGLBD.PPPNJMKFDJB(item.GPNEDNDNELJ))
			{
				continue;
			}
			FJFPBNGMIDK.CFNIKCCLEAC(IODBNOAGLBD, IADGLCMOCAF, LMMBPMHFJAB, item);
			foreach (EKCFANBOHEA item2 in LMMBPMHFJAB)
			{
				if (!MGOIJPMOFMF(item2.MJKKDIJGFNA, HIKFOFOOKDP.MJKKDIJGFNA))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static void DDFHJJADEMM(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, ref List<Vector3> LJOKKHADJFE)
	{
		Vector3 vector = BHPNAHLMIHE - FEJNILNCPEL;
		vector.y = 0f;
		FEJNILNCPEL += new Vector3(0.5f, 0f, 0.5f);
		FEJNILNCPEL.y = 0f;
		BHPNAHLMIHE += new Vector3(0.5f, 0f, 0.5f);
		BHPNAHLMIHE.y = 0f;
		Vector3 vector2 = FEJNILNCPEL;
		while (fix64.GJFPPBMKEJA(fix64.MEKONCAOKFG(Vector3.Distance(FEJNILNCPEL, vector2)), fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(Vector3.Distance(FEJNILNCPEL, BHPNAHLMIHE)), fix64.Epsilon)))
		{
			Vector3 vector3;
			if (vector.x == 0f)
			{
				vector3 = new Vector3(vector2.x, 0f, (vector.z > 0f) ? CGEMHMDNGBH.CHFJFDPPDAG(vector2.z + 1f) : CGEMHMDNGBH.BBENFCPEDII(vector2.z - 1f));
			}
			else if (vector.z == 0f)
			{
				vector3 = new Vector3((vector.x > 0f) ? CGEMHMDNGBH.CHFJFDPPDAG(vector2.x + 1f) : CGEMHMDNGBH.BBENFCPEDII(vector2.x - 1f), 0f, vector2.z);
			}
			else
			{
				fix64 mDLJCPCEJCM = fix64.MEKONCAOKFG((vector.x > 0f) ? CGEMHMDNGBH.CHFJFDPPDAG(vector2.x + 1f) : CGEMHMDNGBH.BBENFCPEDII(vector2.x - 1f));
				fix64 fix65 = fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(vector2.z), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(vector.z / vector.x), fix64.LIPKFHHPDOF(mDLJCPCEJCM, fix64.MEKONCAOKFG(vector2.x))));
				if (fix64.FNCJFNAMCBH(fix64.MEKONCAOKFG(CGEMHMDNGBH.GILFOBPFLDA(vector2.z - (float)CGEMHMDNGBH.CHFJFDPPDAG(vector2.z))), fix64.Epsilon))
				{
					if (CGEMHMDNGBH.CHFJFDPPDAG(fix65) == CGEMHMDNGBH.CHFJFDPPDAG(vector2.z))
					{
						vector3 = new Vector3(mDLJCPCEJCM.AEGDKGKFIEC(), 0f, fix65.AEGDKGKFIEC());
					}
					else
					{
						fix65 = fix64.MEKONCAOKFG((vector.z > 0f) ? CGEMHMDNGBH.CHFJFDPPDAG(vector2.z + 1f) : CGEMHMDNGBH.BBENFCPEDII(vector2.z - 1f));
						vector3 = new Vector3(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(vector2.x), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(vector.x / vector.z), fix64.LIPKFHHPDOF(fix65, fix64.MEKONCAOKFG(vector2.z)))).AEGDKGKFIEC(), 0f, fix65.AEGDKGKFIEC());
					}
				}
				else if (CGEMHMDNGBH.GILFOBPFLDA(fix64.LIPKFHHPDOF(fix65, fix64.MEKONCAOKFG(vector2.z))) > 1f)
				{
					fix65 = fix64.MEKONCAOKFG((vector.z > 0f) ? CGEMHMDNGBH.CHFJFDPPDAG(vector2.z + 1f) : CGEMHMDNGBH.BBENFCPEDII(vector2.z - 1f));
					vector3 = new Vector3(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(vector2.x), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(vector.x / vector.z), fix64.LIPKFHHPDOF(fix65, fix64.MEKONCAOKFG(vector2.z)))).AEGDKGKFIEC(), 0f, fix65.AEGDKGKFIEC());
				}
				else
				{
					vector3 = new Vector3(mDLJCPCEJCM.AEGDKGKFIEC(), 0f, fix65.AEGDKGKFIEC());
				}
			}
			Vector3 vector4 = (vector3 + vector2) / 2f;
			vector4 = new Vector3(CGEMHMDNGBH.CHFJFDPPDAG(vector4.x), 0f, CGEMHMDNGBH.CHFJFDPPDAG(vector4.z));
			DHKKIPPJCNM(vector4, ref LJOKKHADJFE);
			vector2 = vector3;
		}
	}

	public static fix64 ODBMOHONKKM(JGLEJONPJJG PMIFAMGEMEO, JGLEJONPJJG BIIHFHLLJGA)
	{
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		ushort bGFDNEJJOMG = 0;
		ushort fELJDGKNPPF = 0;
		ushort pJGNGFOCMJI = 0;
		ushort mGCLLMDKBCM = 0;
		int num = int.MaxValue;
		int num2 = int.MaxValue;
		NLIHLIECCCH(PMIFAMGEMEO.BHHDFGNPJGE, PMIFAMGEMEO.AENAHKGIEBP, list);
		foreach (uint item in list)
		{
			EBEKJHFGHOF(item, out var FABHKIENPEK, out var LMBGELDDLDF);
			int num3 = MKPBIDFIDEH(FABHKIENPEK, LMBGELDDLDF, BIIHFHLLJGA.BHHDFGNPJGE.HMAFMFPMMAA, BIIHFHLLJGA.BHHDFGNPJGE.PDJKLHDPGMC);
			if (num3 < num)
			{
				num = num3;
				bGFDNEJJOMG = FABHKIENPEK;
				fELJDGKNPPF = LMBGELDDLDF;
			}
		}
		NLIHLIECCCH(BIIHFHLLJGA.BHHDFGNPJGE, BIIHFHLLJGA.AENAHKGIEBP, list);
		foreach (uint item2 in list)
		{
			EBEKJHFGHOF(item2, out var FABHKIENPEK2, out var LMBGELDDLDF2);
			int num4 = MKPBIDFIDEH(FABHKIENPEK2, LMBGELDDLDF2, PMIFAMGEMEO.BHHDFGNPJGE.HMAFMFPMMAA, PMIFAMGEMEO.BHHDFGNPJGE.PDJKLHDPGMC);
			if (num4 < num2)
			{
				num2 = num4;
				pJGNGFOCMJI = FABHKIENPEK2;
				mGCLLMDKBCM = LMBGELDDLDF2;
			}
		}
		return fix64.MEKONCAOKFG(MKPBIDFIDEH(bGFDNEJJOMG, fELJDGKNPPF, pJGNGFOCMJI, mGCLLMDKBCM));
	}

	internal static NCNLJOAEJGK AIOHNFPNJMI(JHIPCCLDIPC EDLHCDFGJPN, int BJHIGAPDGBP, uint BMIIGAFHLBN, int OHILLLLJLKN, OFFINOLAEML OFFINOLAEML)
	{
		HFJGCOAAHHK dataById = LKPKEOCIFAI.MJJMACOEBCN.GetDataById(BJHIGAPDGBP);
		if (dataById == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"召唤物表ID不存在。召唤物表ID={BJHIGAPDGBP}");
			return null;
		}
		NLFNBAOCONH nLFNBAOCONH = EDLHCDFGJPN.BMEPLLHOOAJ;
		HCEJBJJELAC iODBNOAGLBD = EDLHCDFGJPN.GPOKKJPMEGB.BONJLMMGMMJ;
		LFMHEIEKGGG oLHBNJPIPKA = EDLHCDFGJPN.GCHKIALMBPP;
		FHFLFCAJMLJ hOGCGOBDGCH = EDLHCDFGJPN.IDHPIPJFOED.HOGCGOBDGCH;
		JNJPOCJPKJH bELBFACBIAH = EDLHCDFGJPN.HPDKHEDKEFP;
		bool flag = dataById.ABNKINHJJGO;
		NCNLJOAEJGK nCNLJOAEJGK = nLFNBAOCONH.EFNOKNLJFLE(BMIIGAFHLBN);
		if (!nLFNBAOCONH.BJLHJLFKMMM(nCNLJOAEJGK))
		{
			return null;
		}
		if (!KMIJGCGBBHB(nLFNBAOCONH, iODBNOAGLBD, oLHBNJPIPKA, nCNLJOAEJGK, (uint)dataById.AENAHKGIEBP))
		{
			if (OHILLLLJLKN == 0)
			{
				if (flag || dataById.AOEKAAADNEL)
				{
					return null;
				}
			}
			else
			{
				uint num = BFPEKOLGMGE(nLFNBAOCONH, iODBNOAGLBD, oLHBNJPIPKA, hOGCGOBDGCH, nCNLJOAEJGK, dataById.IHCHOJFOAAJ, (uint)dataById.AENAHKGIEBP, OHILLLLJLKN, OFFINOLAEML, bELBFACBIAH, flag);
				if (num == 0)
				{
					return null;
				}
				nCNLJOAEJGK = nLFNBAOCONH.EFNOKNLJFLE(num);
			}
		}
		return nCNLJOAEJGK;
	}

	public static void EMBNHIHJOKE(uint JCMPGFFGENB, IList<uint> PLDNADKNAIA)
	{
		PLDNADKNAIA.Add(JCMPGFFGENB);
		for (int i = 0; i < 8; i++)
		{
			if (AJEHBFBLHJI(JCMPGFFGENB, (BCMOLLNFFII)i, out var IKAAJHFHNOF) && !PLDNADKNAIA.Contains(IKAAJHFHNOF))
			{
				PLDNADKNAIA.Add(IKAAJHFHNOF);
			}
		}
	}

	public static void IJKGMDGEPPK(ref List<NCNLJOAEJGK> FNMKOGOHBDM, NCNLJOAEJGK JCMPGFFGENB, CNDDGIHAIKA BELBFACBIAH)
	{
		int index = BELBFACBIAH.CFAGEAGKLIM(13).MCHDLFOLIFB(0, FNMKOGOHBDM.Count - 1);
		NCNLJOAEJGK item = FNMKOGOHBDM.get_Item(index);
		FNMKOGOHBDM.set_Item(index, JCMPGFFGENB);
		FNMKOGOHBDM.Add(item);
	}

	public static Vector3 ECODGCKNFCL(uint ADGAEJOCILH)
	{
		ushort fABHKIENPEK = PNLPOAPCPPF(ADGAEJOCILH);
		ushort lMBGELDDLDF = MGPCLHCKCHA(ADGAEJOCILH);
		return ECODGCKNFCL(fABHKIENPEK, lMBGELDDLDF);
	}

	public static uint ICMAPPMEIIF(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, CCNHLBBPHCM OLHBNJPIPKA, NCNLJOAEJGK AHPBDLGGLLM, uint DAEOFHFNLCE, int MOOIAKONNFG = 10, OFFINOLAEML FKPODLGHLCF = OFFINOLAEML.Nearest, CNDDGIHAIKA BELBFACBIAH = null, bool JOCEKNIGECB = true, List<uint> ECBPHHHCKOH = null)
	{
		if (KMIJGCGBBHB(MCFCFONAKIL, IODBNOAGLBD, OLHBNJPIPKA, AHPBDLGGLLM, DAEOFHFNLCE) && !GIHMFDMMCAB(MCFCFONAKIL, AHPBDLGGLLM, DAEOFHFNLCE, ECBPHHHCKOH))
		{
			return AHPBDLGGLLM.GPNEDNDNELJ;
		}
		switch (FKPODLGHLCF)
		{
		case OFFINOLAEML.Nearest:
		{
			if (KMIJGCGBBHB(MCFCFONAKIL, IODBNOAGLBD, OLHBNJPIPKA, AHPBDLGGLLM, DAEOFHFNLCE, JOCEKNIGECB) && !GIHMFDMMCAB(MCFCFONAKIL, AHPBDLGGLLM, DAEOFHFNLCE, ECBPHHHCKOH))
			{
				return AHPBDLGGLLM.GPNEDNDNELJ;
			}
			int m = 0;
			global::PPJPCMMKKCL<uint> pPJPCMMKKCL = global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.BPNNBLKPKGL();
			for (; m <= MOOIAKONNFG; m++)
			{
				for (int n = AHPBDLGGLLM.HMAFMFPMMAA - m; n <= AHPBDLGGLLM.HMAFMFPMMAA + m; n++)
				{
					for (int num4 = AHPBDLGGLLM.PDJKLHDPGMC - m; num4 < AHPBDLGGLLM.PDJKLHDPGMC + m; num4++)
					{
						NCNLJOAEJGK nCNLJOAEJGK3 = MCFCFONAKIL.KOABAJHAPNJ((ushort)n, (ushort)num4);
						if (!object.Equals(nCNLJOAEJGK3, AHPBDLGGLLM) && pPJPCMMKKCL.Add(nCNLJOAEJGK3.GPNEDNDNELJ) && KMIJGCGBBHB(MCFCFONAKIL, IODBNOAGLBD, OLHBNJPIPKA, nCNLJOAEJGK3, DAEOFHFNLCE, JOCEKNIGECB) && !GIHMFDMMCAB(MCFCFONAKIL, nCNLJOAEJGK3, DAEOFHFNLCE, ECBPHHHCKOH))
						{
							JNIOMFNJBID.EJCOJJOOHFG(pPJPCMMKKCL);
							return nCNLJOAEJGK3.GPNEDNDNELJ;
						}
					}
				}
			}
			JNIOMFNJBID.EJCOJJOOHFG(pPJPCMMKKCL);
			break;
		}
		case OFFINOLAEML.Furthest:
		{
			int num3 = MOOIAKONNFG;
			List<uint> list2 = new List<uint>();
			while (num3 >= 0)
			{
				for (int k = AHPBDLGGLLM.HMAFMFPMMAA - num3; k <= AHPBDLGGLLM.HMAFMFPMMAA + num3; k++)
				{
					for (int l = AHPBDLGGLLM.PDJKLHDPGMC - num3; l < AHPBDLGGLLM.PDJKLHDPGMC + num3; l++)
					{
						if (k > AHPBDLGGLLM.HMAFMFPMMAA - num3 && k < AHPBDLGGLLM.HMAFMFPMMAA + num3 && l > AHPBDLGGLLM.PDJKLHDPGMC - num3 && l < AHPBDLGGLLM.PDJKLHDPGMC + num3)
						{
							continue;
						}
						NCNLJOAEJGK nCNLJOAEJGK2 = MCFCFONAKIL.KOABAJHAPNJ((ushort)k, (ushort)l);
						if (!list2.Contains(nCNLJOAEJGK2.GPNEDNDNELJ))
						{
							list2.Add(nCNLJOAEJGK2.GPNEDNDNELJ);
							if (KMIJGCGBBHB(MCFCFONAKIL, IODBNOAGLBD, OLHBNJPIPKA, nCNLJOAEJGK2, DAEOFHFNLCE, JOCEKNIGECB) && !GIHMFDMMCAB(MCFCFONAKIL, nCNLJOAEJGK2, DAEOFHFNLCE, ECBPHHHCKOH))
							{
								return nCNLJOAEJGK2.GPNEDNDNELJ;
							}
						}
					}
				}
				num3--;
			}
			break;
		}
		default:
		{
			int num = 0;
			List<uint> list = new List<uint>();
			for (int i = AHPBDLGGLLM.HMAFMFPMMAA - MOOIAKONNFG; i <= AHPBDLGGLLM.HMAFMFPMMAA + MOOIAKONNFG; i++)
			{
				for (int j = AHPBDLGGLLM.PDJKLHDPGMC - MOOIAKONNFG; j <= AHPBDLGGLLM.PDJKLHDPGMC + MOOIAKONNFG; j++)
				{
					NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)i, (ushort)j);
					if (KMIJGCGBBHB(MCFCFONAKIL, IODBNOAGLBD, OLHBNJPIPKA, nCNLJOAEJGK, DAEOFHFNLCE, JOCEKNIGECB) && !GIHMFDMMCAB(MCFCFONAKIL, nCNLJOAEJGK, DAEOFHFNLCE, ECBPHHHCKOH) && !list.Contains(nCNLJOAEJGK.GPNEDNDNELJ))
					{
						list.Add(nCNLJOAEJGK.GPNEDNDNELJ);
						num++;
					}
				}
			}
			int num2 = BELBFACBIAH.CFAGEAGKLIM(8).MCHDLFOLIFB(0, num);
			if (list.Count > num2)
			{
				return list.ElementAt(num2);
			}
			return 0u;
		}
		}
		NKPCJIMOOLG.HCACLDKOOCC($"无法获取刷怪出生点！grid_id ={AHPBDLGGLLM.GPNEDNDNELJ} occupySize = {DAEOFHFNLCE}");
		return 0u;
	}

	public static bool JJJHEEJCGCP(Vector3 KDBNEJJLEJH, Vector3 GLHAHEGCOED, Vector3 DEBJFHPPMBI)
	{
		fix64 mDLJCPCEJCM = fix64.MEKONCAOKFG(CGEMHMDNGBH.FDDEMIGPCKK((GLHAHEGCOED.x - KDBNEJJLEJH.x) * (GLHAHEGCOED.x - KDBNEJJLEJH.x) + (GLHAHEGCOED.z - KDBNEJJLEJH.z) * (GLHAHEGCOED.z - KDBNEJJLEJH.z)));
		fix64 mDLJCPCEJCM2 = fix64.MEKONCAOKFG(CGEMHMDNGBH.FDDEMIGPCKK((DEBJFHPPMBI.x - KDBNEJJLEJH.x) * (DEBJFHPPMBI.x - KDBNEJJLEJH.x) + (DEBJFHPPMBI.z - KDBNEJJLEJH.z) * (DEBJFHPPMBI.z - KDBNEJJLEJH.z)));
		fix64 jNMGEKPDOCF = fix64.MEKONCAOKFG(CGEMHMDNGBH.FDDEMIGPCKK((GLHAHEGCOED.x - DEBJFHPPMBI.x) * (GLHAHEGCOED.x - DEBJFHPPMBI.x) + (GLHAHEGCOED.z - DEBJFHPPMBI.z) * (GLHAHEGCOED.z - DEBJFHPPMBI.z)));
		if ((double)CGEMHMDNGBH.GILFOBPFLDA(fix64.LIPKFHHPDOF(mDLJCPCEJCM, fix64.PFGINIDOEPH(mDLJCPCEJCM2, jNMGEKPDOCF))) < 0.01)
		{
			return true;
		}
		return false;
	}

	public static int OHBEPEJDKND(uint OGGDADCDNOP, uint KGDLJMDFCPI)
	{
		ushort bGFDNEJJOMG = PNLPOAPCPPF(OGGDADCDNOP);
		ushort fELJDGKNPPF = MGPCLHCKCHA(OGGDADCDNOP);
		ushort pJGNGFOCMJI = PNLPOAPCPPF(KGDLJMDFCPI);
		ushort mGCLLMDKBCM = MGPCLHCKCHA(KGDLJMDFCPI);
		return MKPBIDFIDEH(bGFDNEJJOMG, fELJDGKNPPF, pJGNGFOCMJI, mGCLLMDKBCM);
	}

	public static void DNGPGEEHLBI(PJMCJFAEDFP MIKNBKOEJHN, HCEJBJJELAC IODBNOAGLBD, uint CBNECGANPCH, bool CGPCOKLPMBO)
	{
		CKDJDDDJCBJ cKDJDDDJCBJ = default;
		cKDJDDDJCBJ.gridSys = MIKNBKOEJHN;
		cKDJDDDJCBJ.coverQuery = IODBNOAGLBD;
		NCNLJOAEJGK nCNLJOAEJGK = cKDJDDDJCBJ.gridSys.EFNOKNLJFLE(CBNECGANPCH);
		if (!CGPCOKLPMBO)
		{
			for (PHIKKEPADGA pHIKKEPADGA = PHIKKEPADGA.eLeft; pHIKKEPADGA < PHIKKEPADGA.eNum; pHIKKEPADGA++)
			{
				NCNLJOAEJGK nCNLJOAEJGK2 = cKDJDDDJCBJ.gridSys.BOGCIJHBKPK(nCNLJOAEJGK, pHIKKEPADGA);
				if (IFBMFMCLNOC(nCNLJOAEJGK2, ref cKDJDDDJCBJ))
				{
					nCNLJOAEJGK.CKOACBNJLJD(nCNLJOAEJGK2.GPNEDNDNELJ);
					nCNLJOAEJGK2.CKOACBNJLJD(nCNLJOAEJGK.GPNEDNDNELJ);
					nCNLJOAEJGK.PBBCGFFMABM(AADCAMIDAFA.eTeleport);
					nCNLJOAEJGK2.PBBCGFFMABM(AADCAMIDAFA.eTeleport);
				}
			}
			return;
		}
		for (PHIKKEPADGA pHIKKEPADGA2 = PHIKKEPADGA.eLeft; pHIKKEPADGA2 < PHIKKEPADGA.eNum; pHIKKEPADGA2++)
		{
			NCNLJOAEJGK nCNLJOAEJGK3 = cKDJDDDJCBJ.gridSys.BOGCIJHBKPK(nCNLJOAEJGK, pHIKKEPADGA2);
			if (IFBMFMCLNOC(nCNLJOAEJGK3, ref cKDJDDDJCBJ))
			{
				nCNLJOAEJGK.FJCACMJPPOD(nCNLJOAEJGK3.GPNEDNDNELJ);
				nCNLJOAEJGK3.FJCACMJPPOD(nCNLJOAEJGK.GPNEDNDNELJ);
				nCNLJOAEJGK.BLKHPCOFEHI(AADCAMIDAFA.eTeleport);
				nCNLJOAEJGK3.BLKHPCOFEHI(AADCAMIDAFA.eTeleport);
			}
		}
	}

	public static bool PPNIHADFJNN(HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK AHFBLMCPBIL, NCNLJOAEJGK GGFBFILKPKM, ref PHDNKNBCDJM HIKFOFOOKDP, PJMCJFAEDFP MCFCFONAKIL, CCNHLBBPHCM OLHBNJPIPKA, bool KHHCHMDKBJC)
	{
		LFFMNBABBOP(MCFCFONAKIL, GGFBFILKPKM, HIKFOFOOKDP.AENAHKGIEBP, JGFBGODPBBE);
		float num = fix64.MEKONCAOKFG(((float)HIKFOFOOKDP.AENAHKGIEBP * 1.8f - 0.4f) * 0.5f).AEGDKGKFIEC();
		IADGLCMOCAF.set_Item(0, GGFBFILKPKM.DNDDFBCEICN + new Vector3(0f - num, 0f, 0f - num));
		IADGLCMOCAF.set_Item(1, GGFBFILKPKM.DNDDFBCEICN + new Vector3(0f - num, 0f, num));
		IADGLCMOCAF.set_Item(2, GGFBFILKPKM.DNDDFBCEICN + new Vector3(num, 0f, num));
		IADGLCMOCAF.set_Item(3, GGFBFILKPKM.DNDDFBCEICN + new Vector3(num, 0f, 0f - num));
		foreach (NCNLJOAEJGK item in JGFBGODPBBE)
		{
			CKNDGBJPDEP.Add(item.GPNEDNDNELJ);
			if (!MCFCFONAKIL.BJLHJLFKMMM(item) || !MGOIJPMOFMF(item.MJKKDIJGFNA, HIKFOFOOKDP.MJKKDIJGFNA))
			{
				return false;
			}
			if (!KHHCHMDKBJC && !HIKFOFOOKDP.GHPECMOBOAA && OLHBNJPIPKA.FNDOPDJKPLK(item.GPNEDNDNELJ, HIKFOFOOKDP.HPMLIOLJFFH, IBCCCKFAFJG: true))
			{
				return false;
			}
			if (MCFCFONAKIL.OAIIKDIECAP(item.GPNEDNDNELJ) > 0)
			{
				return false;
			}
			if (!item.HIIPEIBDAAI(AHFBLMCPBIL))
			{
				return false;
			}
			if (IODBNOAGLBD.PNHJJGEINKO(item.GPNEDNDNELJ, out var PDDNCBMGJHJ) && !MGOIJPMOFMF(PDDNCBMGJHJ.MJKKDIJGFNA, HIKFOFOOKDP.MJKKDIJGFNA))
			{
				return false;
			}
			List<EKCFANBOHEA> list = global::CBJBMMNFNCJ<List<EKCFANBOHEA>>.BPNNBLKPKGL();
			IODBNOAGLBD.NOALNHBLECI(item.GPNEDNDNELJ, list);
			if (list.Count <= 0)
			{
				continue;
			}
			foreach (EKCFANBOHEA item2 in list)
			{
				if (!MGOIJPMOFMF(item2.MJKKDIJGFNA, HIKFOFOOKDP.MJKKDIJGFNA))
				{
					return false;
				}
			}
		}
		return true;
	}

	[CompilerGenerated]
	internal static bool IFBMFMCLNOC(NCNLJOAEJGK ODBMBKLIOKE, ref CKDJDDDJCBJ P_1)
	{
		if (ODBMBKLIOKE.LJENIPPOOHC || ODBMBKLIOKE.AFLEEEPAHJC || !P_1.gridSys.BJLHJLFKMMM(ODBMBKLIOKE) || !P_1.gridSys.NDINPIDCIKK(ODBMBKLIOKE))
		{
			return false;
		}
		if (P_1.coverQuery.IELDPCDONIK(ODBMBKLIOKE.GPNEDNDNELJ))
		{
			return false;
		}
		if (P_1.coverQuery.HEONOLNPPJC(ODBMBKLIOKE.GPNEDNDNELJ) is JNBCJCLLOFI { NKIHHKCEDHC: 4u })
		{
			return false;
		}
		return true;
	}

	private static void PIENAFFNOOI(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, BGNNJEKBEJL OLHBNJPIPKA, int OPGGAKHEHLP, int GKBBNDLKBID, NCNLJOAEJGK NBFCCOJHGKC, HashSet<uint> JPEIMMHNKKC, List<uint> JDOFOPPCLDE, uint DAEOFHFNLCE)
	{
		while (OPGGAKHEHLP <= GKBBNDLKBID)
		{
			for (int i = NBFCCOJHGKC.HMAFMFPMMAA - OPGGAKHEHLP; i <= NBFCCOJHGKC.HMAFMFPMMAA + OPGGAKHEHLP; i++)
			{
				for (int j = NBFCCOJHGKC.PDJKLHDPGMC - OPGGAKHEHLP; j <= NBFCCOJHGKC.PDJKLHDPGMC + OPGGAKHEHLP; j++)
				{
					NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)i, (ushort)j);
					if (!object.Equals(nCNLJOAEJGK, NBFCCOJHGKC) && JPEIMMHNKKC.Add(nCNLJOAEJGK.GPNEDNDNELJ) && KMIJGCGBBHB(MCFCFONAKIL, IODBNOAGLBD, OLHBNJPIPKA, nCNLJOAEJGK, DAEOFHFNLCE, JOCEKNIGECB: true, FJHCEGBHBJM: true))
					{
						JDOFOPPCLDE.Add(nCNLJOAEJGK.GPNEDNDNELJ);
					}
				}
			}
			OPGGAKHEHLP++;
		}
	}

	public OEOECJDKKGM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public static void HCLHPIDOGDD(ref List<NCNLJOAEJGK> FNMKOGOHBDM, NCNLJOAEJGK JCMPGFFGENB, NCNLJOAEJGK OEKBDIEELED, bool AJJPKAHKMHL)
	{
		for (int i = 0; i < FNMKOGOHBDM.Count; i++)
		{
			if (AJJPKAHKMHL && CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(OHBEPEJDKND(FNMKOGOHBDM.get_Item(i), OEKBDIEELED), fix64.MEKONCAOKFG(100))) >= CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(OHBEPEJDKND(JCMPGFFGENB, OEKBDIEELED), fix64.MEKONCAOKFG(100))))
			{
				FNMKOGOHBDM.Insert(i, JCMPGFFGENB);
				break;
			}
			if (!AJJPKAHKMHL && CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(OHBEPEJDKND(FNMKOGOHBDM.get_Item(i), OEKBDIEELED), fix64.MEKONCAOKFG(100))) <= CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(OHBEPEJDKND(JCMPGFFGENB, OEKBDIEELED), fix64.MEKONCAOKFG(100))))
			{
				FNMKOGOHBDM.Insert(i, JCMPGFFGENB);
				break;
			}
		}
	}

	public static NCNLJOAEJGK LDKCJDAKHHG(List<NCNLJOAEJGK> CJGGMGEDAPJ, NCNLJOAEJGK IEELGIJIDAL)
	{
		int num = int.MaxValue;
		NCNLJOAEJGK result = null;
		foreach (NCNLJOAEJGK item in CJGGMGEDAPJ)
		{
			if (item.GPNEDNDNELJ == IEELGIJIDAL.GPNEDNDNELJ)
			{
				return IEELGIJIDAL;
			}
			int num2 = IEELGIJIDAL.HMAFMFPMMAA - item.HMAFMFPMMAA;
			int num3 = IEELGIJIDAL.PDJKLHDPGMC - item.PDJKLHDPGMC;
			int num4 = num2 * num2 + num3 * num3;
			if (num4 < num)
			{
				result = item;
				num = num4;
			}
		}
		return result;
	}

	public static void CHKMPGKHOHN(PJMCJFAEDFP MCFCFONAKIL, List<NCNLJOAEJGK> FNMKOGOHBDM, NCNLJOAEJGK CONEILLICCH, BCMOLLNFFII MAFGBGEHLBJ, int ILCFCDFALLE)
	{
		AOGGPPOILCM dataById = LKPKEOCIFAI.BCALBAOMKHJ.GetDataById(ILCFCDFALLE);
		if (dataById == null)
		{
			return;
		}
		int num = CONEILLICCH.HMAFMFPMMAA + dataById.JBGCJPFHIAJ;
		int num2 = CONEILLICCH.PDJKLHDPGMC + dataById.ICGMCAOAHCH;
		List<List<uint>> list = dataById.MPHELGJFLJC;
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			for (int j = 0; j < list.get_Item(i).Count; j++)
			{
				if (list.get_Item(i).get_Item(j) != 0)
				{
					int num3 = j + num;
					int num4 = i + num2;
					int num5 = num3 - CONEILLICCH.HMAFMFPMMAA;
					int num6 = num4 - CONEILLICCH.PDJKLHDPGMC;
					switch (MAFGBGEHLBJ)
					{
					case BCMOLLNFFII.Dir_Back:
						num3 = -num5 + CONEILLICCH.HMAFMFPMMAA;
						num4 = -num6 + CONEILLICCH.PDJKLHDPGMC;
						break;
					case BCMOLLNFFII.Dir_Left:
						num3 = -num6 + CONEILLICCH.HMAFMFPMMAA;
						num4 = num5 + CONEILLICCH.PDJKLHDPGMC;
						break;
					case BCMOLLNFFII.Dir_Right:
						num3 = num6 + CONEILLICCH.HMAFMFPMMAA;
						num4 = -num5 + CONEILLICCH.PDJKLHDPGMC;
						break;
					}
					FNMKOGOHBDM.Add(MCFCFONAKIL.KOABAJHAPNJ((ushort)num3, (ushort)num4));
				}
			}
		}
	}

	public static bool NIOEFBNLCLP(NCNLJOAEJGK OJDADIGHIED, NCNLJOAEJGK JJNEKNEBJLB, fix64 AHGBJAMDBBA, int CLFLLLIPCFD, int DAEPLFKAMAP, int PAOKGDOPCIH)
	{
		fix64 hPAOEKPHOJO = fix64.MEKONCAOKFG((float)CLFLLLIPCFD * 0.01f);
		fix64 bNMOKNLOMOF = fix64.MEKONCAOKFG((float)DAEPLFKAMAP * 0.01f);
		fix64 fCIGPOKDBKK = fix64.EPKDOJLJKKD(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG((float)PAOKGDOPCIH + 0.01f), fix64.Deg2Rad), fix64.Half);
		float pPOHPBNCOJC = fix64.EPKDOJLJKKD(AHGBJAMDBBA, fix64.MEKONCAOKFG(0.01745329f)).AEGDKGKFIEC();
		Vector3 aCCPPFCJFKG = new Vector3(CGEMHMDNGBH.GKIGLBAEGCI(pPOHPBNCOJC), 0f, CGEMHMDNGBH.EPKHNKHGELH(pPOHPBNCOJC));
		return NIOEFBNLCLP(OJDADIGHIED, JJNEKNEBJLB, aCCPPFCJFKG, hPAOEKPHOJO, bNMOKNLOMOF, fCIGPOKDBKK);
	}

	public static void AJLECOMDLJA(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, int JHFANBOIACB, bool NLNNDKDIJCN, out Vector2 AFMCNNGIJMG, out Vector2 CHEDHPPCLNB, out Vector2 BLGJOBPAHIP, out Vector2 KPOIGEMLMJC)
	{
		fix64 mDLJCPCEJCM = DIKLPLCILFH(BHPNAHLMIHE - FEJNILNCPEL, Vector3.right);
		fix64 jNMGEKPDOCF = fix64.MaxValue;
		fix64 jNMGEKPDOCF2 = fix64.MinValue;
		fix64 jNMGEKPDOCF3 = fix64.MaxValue;
		fix64 jNMGEKPDOCF4 = fix64.MinValue;
		Vector2 vector = Vector2.zero;
		Vector2 vector2 = Vector2.zero;
		Vector2 vector3 = Vector2.zero;
		Vector2 vector4 = Vector2.zero;
		Vector2 b = new Vector2(FEJNILNCPEL.x, FEJNILNCPEL.x);
		Vector2 b2 = new Vector2(BHPNAHLMIHE.x, BHPNAHLMIHE.x);
		for (int i = 0; i < 4; i++)
		{
			Vector2 vector5 = AABOINCKCEI((BLFKMNKLGMN)i, FEJNILNCPEL, JHFANBOIACB, NLNNDKDIJCN);
			Vector2 vector6 = FBFKEPBFDGE(vector5, fix64.NJFMLNBGHCA(mDLJCPCEJCM));
			if (fix64.GJFPPBMKEJA(fix64.MEKONCAOKFG(vector6.y), jNMGEKPDOCF) || (fix64.EADCAHOAADH(fix64.MEKONCAOKFG(CGEMHMDNGBH.GILFOBPFLDA(fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG(vector6.y), jNMGEKPDOCF))), fix64.Epsilon) && Vector2.Distance(vector5, b) > Vector2.Distance(vector, b)))
			{
				jNMGEKPDOCF = fix64.MEKONCAOKFG(vector6.y);
				vector = vector5;
			}
			if (fix64.FNCJFNAMCBH(fix64.MEKONCAOKFG(vector6.y), jNMGEKPDOCF2) || (fix64.EADCAHOAADH(fix64.MEKONCAOKFG(CGEMHMDNGBH.GILFOBPFLDA(fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG(vector6.y), jNMGEKPDOCF2))), fix64.Epsilon) && Vector2.Distance(vector5, b) > Vector2.Distance(vector2, b)))
			{
				jNMGEKPDOCF2 = fix64.MEKONCAOKFG(vector6.y);
				vector2 = vector5;
			}
			Vector2 vector7 = AABOINCKCEI((BLFKMNKLGMN)i, BHPNAHLMIHE, JHFANBOIACB, NLNNDKDIJCN);
			vector6 = FBFKEPBFDGE(vector7, fix64.NJFMLNBGHCA(mDLJCPCEJCM));
			if (fix64.GJFPPBMKEJA(fix64.MEKONCAOKFG(vector6.y), jNMGEKPDOCF3) || (fix64.EADCAHOAADH(fix64.MEKONCAOKFG(CGEMHMDNGBH.GILFOBPFLDA(fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG(vector6.y), jNMGEKPDOCF3))), fix64.Epsilon) && Vector2.Distance(vector7, b2) > Vector2.Distance(vector3, b2)))
			{
				jNMGEKPDOCF3 = fix64.MEKONCAOKFG(vector6.y);
				vector3 = vector7;
			}
			if (fix64.FNCJFNAMCBH(fix64.MEKONCAOKFG(vector6.y), jNMGEKPDOCF4) || (fix64.EADCAHOAADH(fix64.MEKONCAOKFG(CGEMHMDNGBH.GILFOBPFLDA(fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG(vector6.y), jNMGEKPDOCF4))), fix64.Epsilon) && Vector2.Distance(vector7, b2) > Vector2.Distance(vector4, b2)))
			{
				jNMGEKPDOCF4 = fix64.MEKONCAOKFG(vector6.y);
				vector4 = vector7;
			}
		}
		AFMCNNGIJMG = vector2;
		CHEDHPPCLNB = vector4;
		BLGJOBPAHIP = vector;
		KPOIGEMLMJC = vector3;
	}

	private static bool DHKKIPPJCNM(Vector3 JCMPGFFGENB, ref List<Vector3> CJGGMGEDAPJ)
	{
		if (CJGGMGEDAPJ.Contains(JCMPGFFGENB))
		{
			return false;
		}
		CJGGMGEDAPJ.Add(JCMPGFFGENB);
		return true;
	}

	public static void NLIHLIECCCH(NCNLJOAEJGK EPDAFDOFMNA, uint MICLJJNHJEA, List<uint> OHNCDDJBCFO, bool BFGDPOMINEG = true)
	{
		if (BFGDPOMINEG)
		{
			OHNCDDJBCFO?.Clear();
		}
		uint num = MICLJJNHJEA / 2;
		uint num2 = EPDAFDOFMNA.HMAFMFPMMAA - num;
		uint num3 = EPDAFDOFMNA.HMAFMFPMMAA + num;
		uint num4 = EPDAFDOFMNA.PDJKLHDPGMC - num;
		uint num5 = EPDAFDOFMNA.PDJKLHDPGMC + num;
		for (uint num6 = num2; num6 <= num3; num6++)
		{
			for (uint num7 = num4; num7 <= num5; num7++)
			{
				uint item = OOMJHFMKNCA((ushort)num6, (ushort)num7);
				OHNCDDJBCFO?.Add(item);
			}
		}
	}

	private static void EIEELDGLGJB()
	{
		if (CBBEGHHJCHM == null)
		{
			CBBEGHHJCHM = new List<NCNLJOAEJGK>(512);
		}
		if (HIMALNBOACC == null)
		{
			HIMALNBOACC = new List<Vector3>(4);
		}
		if (LMMBPMHFJAB == null)
		{
			LMMBPMHFJAB = new List<EKCFANBOHEA>(64);
		}
		if (JGFBGODPBBE == null)
		{
			JGFBGODPBBE = new List<NCNLJOAEJGK>(32);
		}
		if (IADGLCMOCAF == null)
		{
			IADGLCMOCAF = new List<Vector3>
			{
				Vector3.zero,
				Vector3.zero,
				Vector3.zero,
				Vector3.zero
			};
		}
		if (CKNDGBJPDEP == null)
		{
			CKNDGBJPDEP = new List<uint>(10);
		}
		else
		{
			CKNDGBJPDEP.Clear();
		}
	}

	private static bool IPGIBIDNJEL(HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK NBFCCOJHGKC, NCNLJOAEJGK AHFBLMCPBIL, NCNLJOAEJGK GGFBFILKPKM, ref PHDNKNBCDJM HIKFOFOOKDP, bool JIKGMAEMOHL)
	{
		if (!JIKGMAEMOHL || GGFBFILKPKM.BEKHOLNEJPB || NBFCCOJHGKC.GPNEDNDNELJ != GGFBFILKPKM.GPNEDNDNELJ || !HIKFOFOOKDP.AINMFNCCFGA || HIKFOFOOKDP.AENAHKGIEBP > 1)
		{
			return false;
		}
		if (IODBNOAGLBD.KBIKDFPICMO(AHFBLMCPBIL.GPNEDNDNELJ, NBFCCOJHGKC.GPNEDNDNELJ, out var PDDNCBMGJHJ) && !PDDNCBMGJHJ.NMFIFOPOEFL())
		{
			return false;
		}
		return true;
	}

	public static bool MGOIJPMOFMF(PNPHCOMDJDL FJPEDDJOIPP, PNPHCOMDJDL AAOOABGNCFP)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public static Vector2 IPNEBCLEHDD(uint ADGAEJOCILH)
	{
		ushort fABHKIENPEK = PNLPOAPCPPF(ADGAEJOCILH);
		ushort lMBGELDDLDF = MGPCLHCKCHA(ADGAEJOCILH);
		return IPNEBCLEHDD(fABHKIENPEK, lMBGELDDLDF);
	}

	public static Vector2 AABOINCKCEI(BLFKMNKLGMN JFDBEBMJNEE, Vector3 LDANKEMAJMF, int JHFANBOIACB = 1, bool NLNNDKDIJCN = false)
	{
		fix64 fix65 = fix64.MEKONCAOKFG(0.001f);
		fix64 jNMGEKPDOCF = fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG((float)JHFANBOIACB * 0.5f), NLNNDKDIJCN ? fix65 : fix64.MEKONCAOKFG(0));
		return ((int)JFDBEBMJNEE) switch
		{
			0 => new Vector2(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(LDANKEMAJMF.x), jNMGEKPDOCF).AEGDKGKFIEC(), fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(LDANKEMAJMF.z), jNMGEKPDOCF).AEGDKGKFIEC()), 
			1 => new Vector2(fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG(LDANKEMAJMF.x), jNMGEKPDOCF).AEGDKGKFIEC(), fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(LDANKEMAJMF.z), jNMGEKPDOCF).AEGDKGKFIEC()), 
			2 => new Vector2(fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG(LDANKEMAJMF.x), jNMGEKPDOCF).AEGDKGKFIEC(), fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG(LDANKEMAJMF.z), jNMGEKPDOCF).AEGDKGKFIEC()), 
			_ => new Vector2(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(LDANKEMAJMF.x), jNMGEKPDOCF).AEGDKGKFIEC(), fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG(LDANKEMAJMF.z), jNMGEKPDOCF).AEGDKGKFIEC()), 
		};
	}

	public static bool AJEHBFBLHJI(uint CHPGNIOOKNI, BCMOLLNFFII MAFGBGEHLBJ, out uint IKAAJHFHNOF)
	{
		ushort num = PNLPOAPCPPF(CHPGNIOOKNI);
		ushort num2 = MGPCLHCKCHA(CHPGNIOOKNI);
		switch (MAFGBGEHLBJ)
		{
		case BCMOLLNFFII.Dir_Forward:
			IKAAJHFHNOF = OOMJHFMKNCA(num, (ushort)(num2 + 1));
			return true;
		case BCMOLLNFFII.Dir_Back:
			if (num2 > 0)
			{
				IKAAJHFHNOF = OOMJHFMKNCA(num, (ushort)(num2 - 1));
				return true;
			}
			break;
		case BCMOLLNFFII.Dir_Left:
			if (num > 0)
			{
				IKAAJHFHNOF = OOMJHFMKNCA((ushort)(num - 1), num2);
				return true;
			}
			break;
		case BCMOLLNFFII.Dir_Right:
			IKAAJHFHNOF = OOMJHFMKNCA((ushort)(num + 1), num2);
			return true;
		case BCMOLLNFFII.Dir_Left_Back:
			if (num2 > 0 && num > 0)
			{
				IKAAJHFHNOF = OOMJHFMKNCA((ushort)(num - 1), (ushort)(num2 - 1));
				return true;
			}
			break;
		case BCMOLLNFFII.Dir_Right_Back:
			if (num2 > 0)
			{
				IKAAJHFHNOF = OOMJHFMKNCA((ushort)(num + 1), (ushort)(num2 - 1));
				return true;
			}
			break;
		case BCMOLLNFFII.Dir_Left_Forward:
			if (num > 0)
			{
				IKAAJHFHNOF = OOMJHFMKNCA((ushort)(num - 1), (ushort)(num2 + 1));
				return true;
			}
			break;
		case BCMOLLNFFII.Dir_Right_Forward:
			IKAAJHFHNOF = OOMJHFMKNCA((ushort)(num + 1), (ushort)(num2 + 1));
			return true;
		}
		IKAAJHFHNOF = 0u;
		return false;
	}

	public static void PLKEDEOKKMH(int AONBOMAEOHM, int NPGHDHCADLC, int IPECNGCHNGO, int FEJKEEJAKIO, List<NCNLJOAEJGK> FNMKOGOHBDM, PJMCJFAEDFP MCFCFONAKIL)
	{
		FNMKOGOHBDM.Clear();
		if (AONBOMAEOHM > IPECNGCHNGO || NPGHDHCADLC > FEJKEEJAKIO)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"错误的输入参数！minX = {AONBOMAEOHM} minZ = {NPGHDHCADLC} maxX = {IPECNGCHNGO} maxZ");
		}
		else if (AONBOMAEOHM == IPECNGCHNGO && NPGHDHCADLC == FEJKEEJAKIO)
		{
			NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)AONBOMAEOHM, (ushort)NPGHDHCADLC);
			if (nCNLJOAEJGK != null)
			{
				FNMKOGOHBDM.Add(nCNLJOAEJGK);
			}
		}
		else if (AONBOMAEOHM < IPECNGCHNGO && NPGHDHCADLC < FEJKEEJAKIO)
		{
			for (int i = AONBOMAEOHM; i < IPECNGCHNGO; i++)
			{
				NCNLJOAEJGK nCNLJOAEJGK2 = MCFCFONAKIL.KOABAJHAPNJ((ushort)i, (ushort)NPGHDHCADLC);
				if (nCNLJOAEJGK2 != null)
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK2);
				}
			}
			for (int j = NPGHDHCADLC; j < FEJKEEJAKIO; j++)
			{
				NCNLJOAEJGK nCNLJOAEJGK3 = MCFCFONAKIL.KOABAJHAPNJ((ushort)IPECNGCHNGO, (ushort)j);
				if (nCNLJOAEJGK3 != null)
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK3);
				}
			}
			for (int num = IPECNGCHNGO; num > AONBOMAEOHM; num--)
			{
				NCNLJOAEJGK nCNLJOAEJGK4 = MCFCFONAKIL.KOABAJHAPNJ((ushort)num, (ushort)FEJKEEJAKIO);
				if (nCNLJOAEJGK4 != null)
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK4);
				}
			}
			for (int num2 = FEJKEEJAKIO; num2 > NPGHDHCADLC; num2--)
			{
				NCNLJOAEJGK nCNLJOAEJGK5 = MCFCFONAKIL.KOABAJHAPNJ((ushort)AONBOMAEOHM, (ushort)num2);
				if (nCNLJOAEJGK5 != null)
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK5);
				}
			}
		}
		else if (AONBOMAEOHM == IPECNGCHNGO)
		{
			for (int k = NPGHDHCADLC; k <= FEJKEEJAKIO; k++)
			{
				NCNLJOAEJGK nCNLJOAEJGK6 = MCFCFONAKIL.KOABAJHAPNJ((ushort)IPECNGCHNGO, (ushort)k);
				if (nCNLJOAEJGK6 != null)
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK6);
				}
			}
		}
		else
		{
			if (NPGHDHCADLC != FEJKEEJAKIO)
			{
				return;
			}
			for (int l = AONBOMAEOHM; l <= IPECNGCHNGO; l++)
			{
				NCNLJOAEJGK nCNLJOAEJGK7 = MCFCFONAKIL.KOABAJHAPNJ((ushort)l, (ushort)NPGHDHCADLC);
				if (nCNLJOAEJGK7 != null)
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK7);
				}
			}
		}
	}

	private static bool AIFOJEIPOJA(NCNLJOAEJGK NBFCCOJHGKC, NCNLJOAEJGK AHFBLMCPBIL, NCNLJOAEJGK GGFBFILKPKM, ref PHDNKNBCDJM HIKFOFOOKDP)
	{
		if (NBFCCOJHGKC.GPNEDNDNELJ == GGFBFILKPKM.GPNEDNDNELJ && HIKFOFOOKDP.PIFKOAJDPDB)
		{
			return AHFBLMCPBIL.IELHLDPNEPI(NBFCCOJHGKC.GPNEDNDNELJ);
		}
		return false;
	}

	public static bool JJFMPPJHJLJ(Vector3 KPDDINLDFED, Vector3 ADMINNHGBID, Vector3 HAGBOACNADN, Vector3 KDLDGNPPJCH)
	{
		fix64 mDLJCPCEJCM3;
		fix64 mDLJCPCEJCM;
		fix64 jNMGEKPDOCF2;
		fix64 jNMGEKPDOCF;
		if (ADMINNHGBID.x == KPDDINLDFED.x || KDLDGNPPJCH.x == HAGBOACNADN.x)
		{
			if (ADMINNHGBID.x == KPDDINLDFED.x && KDLDGNPPJCH.x == HAGBOACNADN.x)
			{
				if (KPDDINLDFED.x == HAGBOACNADN.x)
				{
					if (CGEMHMDNGBH.ECFJNJHLJDG(KPDDINLDFED.z, ADMINNHGBID.z) >= CGEMHMDNGBH.OLCCKIFEKOG(HAGBOACNADN.z, KDLDGNPPJCH.z) && CGEMHMDNGBH.OLCCKIFEKOG(KPDDINLDFED.z, ADMINNHGBID.z) <= CGEMHMDNGBH.ECFJNJHLJDG(HAGBOACNADN.z, KDLDGNPPJCH.z))
					{
						return true;
					}
					return false;
				}
				return false;
			}
			if (ADMINNHGBID.x == KPDDINLDFED.x)
			{
				mDLJCPCEJCM = fix64.MEKONCAOKFG((KDLDGNPPJCH.z - HAGBOACNADN.z) / (KDLDGNPPJCH.x - HAGBOACNADN.x));
				fix64 mDLJCPCEJCM2;
				if (fix64.DPCKPIFHMEG(mDLJCPCEJCM, fix64.MEKONCAOKFG(0)))
				{
					mDLJCPCEJCM2 = fix64.MEKONCAOKFG(HAGBOACNADN.z);
					if (fix64.EADCAHOAADH(mDLJCPCEJCM2, fix64.MEKONCAOKFG(CGEMHMDNGBH.ECFJNJHLJDG(KPDDINLDFED.z, ADMINNHGBID.z))) && fix64.EMJMCILLGIE(mDLJCPCEJCM2, fix64.MEKONCAOKFG(CGEMHMDNGBH.OLCCKIFEKOG(KPDDINLDFED.z, ADMINNHGBID.z))) && KPDDINLDFED.x <= CGEMHMDNGBH.ECFJNJHLJDG(HAGBOACNADN.x, KDLDGNPPJCH.x) && KPDDINLDFED.x >= CGEMHMDNGBH.OLCCKIFEKOG(HAGBOACNADN.x, KDLDGNPPJCH.x))
					{
						return true;
					}
					return false;
				}
				jNMGEKPDOCF = fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG(HAGBOACNADN.z), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(HAGBOACNADN.x)));
				mDLJCPCEJCM2 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(ADMINNHGBID.x)), jNMGEKPDOCF);
				if (fix64.EADCAHOAADH(mDLJCPCEJCM2, fix64.MEKONCAOKFG(CGEMHMDNGBH.ECFJNJHLJDG(HAGBOACNADN.z, KDLDGNPPJCH.z))) && fix64.EMJMCILLGIE(mDLJCPCEJCM2, fix64.MEKONCAOKFG(CGEMHMDNGBH.OLCCKIFEKOG(HAGBOACNADN.z, KDLDGNPPJCH.z))) && fix64.EADCAHOAADH(mDLJCPCEJCM2, fix64.MEKONCAOKFG(CGEMHMDNGBH.ECFJNJHLJDG(KPDDINLDFED.z, ADMINNHGBID.z))) && fix64.EMJMCILLGIE(mDLJCPCEJCM2, fix64.MEKONCAOKFG(CGEMHMDNGBH.OLCCKIFEKOG(KPDDINLDFED.z, ADMINNHGBID.z))))
				{
					return true;
				}
				return false;
			}
			if (KDLDGNPPJCH.x == HAGBOACNADN.x)
			{
				mDLJCPCEJCM3 = fix64.MEKONCAOKFG((ADMINNHGBID.z - KPDDINLDFED.z) / (ADMINNHGBID.x - KPDDINLDFED.x));
				fix64 mDLJCPCEJCM4;
				if (fix64.DPCKPIFHMEG(mDLJCPCEJCM3, fix64.MEKONCAOKFG(0)))
				{
					mDLJCPCEJCM4 = fix64.MEKONCAOKFG(KPDDINLDFED.z);
					if (fix64.EADCAHOAADH(mDLJCPCEJCM4, fix64.MEKONCAOKFG(CGEMHMDNGBH.ECFJNJHLJDG(HAGBOACNADN.z, KDLDGNPPJCH.z))) && fix64.EMJMCILLGIE(mDLJCPCEJCM4, fix64.MEKONCAOKFG(CGEMHMDNGBH.OLCCKIFEKOG(HAGBOACNADN.z, KDLDGNPPJCH.z))) && HAGBOACNADN.x <= CGEMHMDNGBH.ECFJNJHLJDG(KPDDINLDFED.x, ADMINNHGBID.x) && HAGBOACNADN.x >= CGEMHMDNGBH.OLCCKIFEKOG(KPDDINLDFED.x, ADMINNHGBID.x))
					{
						return true;
					}
					return false;
				}
				jNMGEKPDOCF2 = fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG(KPDDINLDFED.z), fix64.EPKDOJLJKKD(mDLJCPCEJCM3, fix64.MEKONCAOKFG(KPDDINLDFED.x)));
				mDLJCPCEJCM4 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(mDLJCPCEJCM3, fix64.MEKONCAOKFG(KDLDGNPPJCH.x)), jNMGEKPDOCF2);
				if (fix64.EADCAHOAADH(mDLJCPCEJCM4, fix64.MEKONCAOKFG(CGEMHMDNGBH.ECFJNJHLJDG(HAGBOACNADN.z, KDLDGNPPJCH.z))) && fix64.EMJMCILLGIE(mDLJCPCEJCM4, fix64.MEKONCAOKFG(CGEMHMDNGBH.OLCCKIFEKOG(HAGBOACNADN.z, KDLDGNPPJCH.z))) && fix64.EADCAHOAADH(mDLJCPCEJCM4, fix64.MEKONCAOKFG(CGEMHMDNGBH.ECFJNJHLJDG(KPDDINLDFED.z, ADMINNHGBID.z))) && fix64.EMJMCILLGIE(mDLJCPCEJCM4, fix64.MEKONCAOKFG(CGEMHMDNGBH.OLCCKIFEKOG(KPDDINLDFED.z, ADMINNHGBID.z))))
				{
					return true;
				}
				return false;
			}
		}
		mDLJCPCEJCM3 = fix64.MEKONCAOKFG((ADMINNHGBID.z - KPDDINLDFED.z) / (ADMINNHGBID.x - KPDDINLDFED.x));
		mDLJCPCEJCM = fix64.MEKONCAOKFG((KDLDGNPPJCH.z - HAGBOACNADN.z) / (KDLDGNPPJCH.x - HAGBOACNADN.x));
		jNMGEKPDOCF2 = fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG(KPDDINLDFED.z), fix64.EPKDOJLJKKD(mDLJCPCEJCM3, fix64.MEKONCAOKFG(KPDDINLDFED.x)));
		jNMGEKPDOCF = fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG(HAGBOACNADN.z), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(HAGBOACNADN.x)));
		if (fix64.DPCKPIFHMEG(mDLJCPCEJCM3, mDLJCPCEJCM))
		{
			if (fix64.IBNIKKECHNI(jNMGEKPDOCF2, jNMGEKPDOCF))
			{
				return false;
			}
			if (CGEMHMDNGBH.ECFJNJHLJDG(KPDDINLDFED.x, ADMINNHGBID.x) >= CGEMHMDNGBH.OLCCKIFEKOG(HAGBOACNADN.x, KDLDGNPPJCH.x) && CGEMHMDNGBH.OLCCKIFEKOG(KPDDINLDFED.x, ADMINNHGBID.x) <= CGEMHMDNGBH.ECFJNJHLJDG(HAGBOACNADN.x, KDLDGNPPJCH.x))
			{
				return true;
			}
			return false;
		}
		fix64 mDLJCPCEJCM5 = fix64.NHLIFFEIEPA(fix64.LIPKFHHPDOF(jNMGEKPDOCF, jNMGEKPDOCF2), fix64.LIPKFHHPDOF(mDLJCPCEJCM3, mDLJCPCEJCM));
		if (fix64.EADCAHOAADH(mDLJCPCEJCM5, fix64.MEKONCAOKFG(CGEMHMDNGBH.ECFJNJHLJDG(KPDDINLDFED.x, ADMINNHGBID.x))) && fix64.EMJMCILLGIE(mDLJCPCEJCM5, fix64.MEKONCAOKFG(CGEMHMDNGBH.OLCCKIFEKOG(KPDDINLDFED.x, ADMINNHGBID.x))) && fix64.EADCAHOAADH(mDLJCPCEJCM5, fix64.MEKONCAOKFG(CGEMHMDNGBH.ECFJNJHLJDG(HAGBOACNADN.x, KDLDGNPPJCH.x))) && fix64.EMJMCILLGIE(mDLJCPCEJCM5, fix64.MEKONCAOKFG(CGEMHMDNGBH.OLCCKIFEKOG(HAGBOACNADN.x, KDLDGNPPJCH.x))))
		{
			return true;
		}
		return false;
	}

	public static bool NAGNADMGHLN(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK IEELGIJIDAL, NCNLJOAEJGK NDAJIJLLPDN, IList<EKCFANBOHEA> FCFIEGGCCGG = null)
	{
		EKCFANBOHEA eKCFANBOHEA = null;
		int num = NDAJIJLLPDN.HMAFMFPMMAA - IEELGIJIDAL.HMAFMFPMMAA;
		int num2 = NDAJIJLLPDN.PDJKLHDPGMC - IEELGIJIDAL.PDJKLHDPGMC;
		if (num != 0)
		{
			NCNLJOAEJGK mKEOJELDMHD = MCFCFONAKIL.KOABAJHAPNJ((ushort)(IEELGIJIDAL.HMAFMFPMMAA + Math.Sign(num)), IEELGIJIDAL.PDJKLHDPGMC);
			eKCFANBOHEA = FJFPBNGMIDK.OPMANBOLOAB(IODBNOAGLBD, IEELGIJIDAL, mKEOJELDMHD, 0L);
			if (eKCFANBOHEA != null)
			{
				FCFIEGGCCGG?.Add(eKCFANBOHEA);
			}
		}
		if (num2 != 0 && (eKCFANBOHEA == null || FCFIEGGCCGG != null))
		{
			NCNLJOAEJGK mKEOJELDMHD2 = MCFCFONAKIL.KOABAJHAPNJ(IEELGIJIDAL.HMAFMFPMMAA, (ushort)(IEELGIJIDAL.PDJKLHDPGMC + Math.Sign(num2)));
			EKCFANBOHEA eKCFANBOHEA2 = FJFPBNGMIDK.OPMANBOLOAB(IODBNOAGLBD, IEELGIJIDAL, mKEOJELDMHD2, 0L);
			if (eKCFANBOHEA2 != null)
			{
				eKCFANBOHEA = eKCFANBOHEA2;
				FCFIEGGCCGG?.Add(eKCFANBOHEA2);
			}
		}
		return eKCFANBOHEA != null;
	}

	public static bool ACGPIHIONPP(HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK OEKBDIEELED, NCNLJOAEJGK JCMPGFFGENB, int ELMIMECHFIN, bool KEBDMMDIOEK = false)
	{
		if (!KEBDMMDIOEK && IODBNOAGLBD.PNHJJGEINKO(JCMPGFFGENB.GPNEDNDNELJ, out var PDDNCBMGJHJ) && PDDNCBMGJHJ.AHAEDOHAKAD == 0L && PDDNCBMGJHJ.BFNMHCFDELN != BOKGBPANEEH.Destruction)
		{
			return false;
		}
		if (!JCMPGFFGENB.HIIPEIBDAAI(OEKBDIEELED) && ELMIMECHFIN == 0)
		{
			return false;
		}
		return true;
	}

	public static bool KMIJGCGBBHB(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, CCNHLBBPHCM OLHBNJPIPKA, NCNLJOAEJGK AHPBDLGGLLM, uint DAEOFHFNLCE, bool JOCEKNIGECB = true, bool FJHCEGBHBJM = false)
	{
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		list.Clear();
		OBCDBHEOIGG(MCFCFONAKIL, AHPBDLGGLLM, DAEOFHFNLCE, list);
		bool flag = true;
		foreach (uint item in list)
		{
			NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.EFNOKNLJFLE(item);
			flag = MCFCFONAKIL.BJLHJLFKMMM(nCNLJOAEJGK) && !OLHBNJPIPKA.BEPLNHDONMN(nCNLJOAEJGK.GPNEDNDNELJ, FJHCEGBHBJM) && !IODBNOAGLBD.IELDPCDONIK(item) && !nCNLJOAEJGK.AFLEEEPAHJC && !nCNLJOAEJGK.LJENIPPOOHC && MCFCFONAKIL.OAIIKDIECAP(nCNLJOAEJGK.GPNEDNDNELJ) == 0;
			if (DAEOFHFNLCE > 1)
			{
				flag = flag && !IODBNOAGLBD.PPPNJMKFDJB(item) && AHPBDLGGLLM.BEKHOLNEJPB == nCNLJOAEJGK.BEKHOLNEJPB;
			}
			if (!flag)
			{
				break;
			}
		}
		list.Clear();
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
		return flag;
	}

	private static bool BEFIFMHIFHD(NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK IEELGIJIDAL, fix64 FGCMPAFPBJP, PJMCJFAEDFP PGBOJOIBNEE, List<NCNLJOAEJGK> CJGGMGEDAPJ)
	{
		if (IMJEPJKHLDA.GPNEDNDNELJ == IEELGIJIDAL.GPNEDNDNELJ)
		{
			return false;
		}
		ushort num = IMJEPJKHLDA.HMAFMFPMMAA;
		ushort num2 = IMJEPJKHLDA.PDJKLHDPGMC;
		ushort num3 = IEELGIJIDAL.HMAFMFPMMAA;
		ushort num4 = IEELGIJIDAL.PDJKLHDPGMC;
		FGCMPAFPBJP = fix64.EPKDOJLJKKD(FGCMPAFPBJP, IBODMENCKFG);
		CJGGMGEDAPJ.Clear();
		if (num == num3)
		{
			if (num2 < num4)
			{
				for (ushort num5 = num2; num5 <= num4; num5++)
				{
					CJGGMGEDAPJ.Add(PGBOJOIBNEE.KOABAJHAPNJ(num, num5));
				}
			}
			else
			{
				for (ushort num6 = num4; num6 <= num2; num6++)
				{
					CJGGMGEDAPJ.Add(PGBOJOIBNEE.KOABAJHAPNJ(num, num6));
				}
			}
		}
		else if (num2 == num4)
		{
			if (num < num3)
			{
				for (ushort num7 = num; num7 <= num3; num7++)
				{
					CJGGMGEDAPJ.Add(PGBOJOIBNEE.KOABAJHAPNJ(num7, num2));
				}
			}
			else
			{
				for (ushort num8 = num3; num8 <= num; num8++)
				{
					CJGGMGEDAPJ.Add(PGBOJOIBNEE.KOABAJHAPNJ(num8, num2));
				}
			}
		}
		else
		{
			int num9 = num3 - num;
			int num10 = num4 - num2;
			if (Math.Abs(num9) < Math.Abs(num10))
			{
				if (num9 < 0)
				{
					ushort num11 = num3;
					num3 = num;
					num = num11;
					ushort num12 = num4;
					num4 = num2;
					num2 = num12;
				}
				fix64 mDLJCPCEJCM = fix64.MEKONCAOKFG((float)(int)num2 + 0.5f);
				fix64 jNMGEKPDOCF = fix64.MEKONCAOKFG((float)(int)num + 0.5f);
				fix64 mDLJCPCEJCM2 = fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(num4 - num2), fix64.MEKONCAOKFG(num3 - num));
				fix64 mDLJCPCEJCM3 = fix64.LIPKFHHPDOF(mDLJCPCEJCM, fix64.EPKDOJLJKKD(mDLJCPCEJCM2, jNMGEKPDOCF));
				fix64 fix65 = fix64.NHLIFFEIEPA(FGCMPAFPBJP, fix64.EPKHNKHGELH(fix64.CKLODKJACIH(fix64.GILFOBPFLDA(fix64.MEKONCAOKFG(num4 - num2)), fix64.GILFOBPFLDA(fix64.MEKONCAOKFG(num3 - num)))));
				mDLJCPCEJCM3 = fix64.LIPKFHHPDOF(mDLJCPCEJCM3, fix64.NHLIFFEIEPA(fix65, fix64.MEKONCAOKFG(2)));
				int val = num2;
				int val2 = num2;
				int num17;
				for (ushort num13 = num; num13 < num3; num13++)
				{
					fix64 mDLJCPCEJCM4 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(num13 + 1)), mDLJCPCEJCM3);
					int num14 = mDLJCPCEJCM4.MOKLNBFLMFP();
					int num15 = fix64.PFGINIDOEPH(mDLJCPCEJCM4, fix65).MOKLNBFLMFP();
					int num16 = Math.Min(num14, val);
					num17 = Math.Max(num15, val2);
					for (ushort num18 = (ushort)num16; num18 <= num17; num18++)
					{
						CJGGMGEDAPJ.Add(PGBOJOIBNEE.KOABAJHAPNJ(num13, num18));
					}
					val = num14;
					val2 = num15;
				}
				int num19 = Math.Min(num4, val);
				num17 = Math.Max(num4, val2);
				for (ushort num20 = (ushort)num19; num20 <= num17; num20++)
				{
					CJGGMGEDAPJ.Add(PGBOJOIBNEE.KOABAJHAPNJ(num3, num20));
				}
			}
			else
			{
				if (num10 < 0)
				{
					ushort num21 = num3;
					num3 = num;
					num = num21;
					ushort num22 = num4;
					num4 = num2;
					num2 = num22;
				}
				fix64 mDLJCPCEJCM5 = fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(num3 - num), fix64.MEKONCAOKFG(num4 - num2));
				fix64 jNMGEKPDOCF2 = fix64.MEKONCAOKFG((float)(int)num2 + 0.5f);
				fix64 mDLJCPCEJCM6 = fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG((float)(int)num + 0.5f), fix64.EPKDOJLJKKD(mDLJCPCEJCM5, jNMGEKPDOCF2));
				fix64 fix66 = fix64.NHLIFFEIEPA(FGCMPAFPBJP, fix64.EPKHNKHGELH(fix64.CKLODKJACIH(fix64.GILFOBPFLDA(fix64.MEKONCAOKFG(num3 - num)), fix64.GILFOBPFLDA(fix64.MEKONCAOKFG(num4 - num2)))));
				mDLJCPCEJCM6 = fix64.LIPKFHHPDOF(mDLJCPCEJCM6, fix64.NHLIFFEIEPA(fix66, fix64.MEKONCAOKFG(2)));
				int val3 = num;
				int val4 = num;
				int num27;
				for (ushort num23 = num2; num23 < num4; num23++)
				{
					fix64 mDLJCPCEJCM7 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(mDLJCPCEJCM5, fix64.MEKONCAOKFG(num23 + 1)), mDLJCPCEJCM6);
					int num24 = mDLJCPCEJCM7.MOKLNBFLMFP();
					int num25 = fix64.PFGINIDOEPH(mDLJCPCEJCM7, fix66).MOKLNBFLMFP();
					int num26 = Math.Min(num24, val3);
					num27 = Math.Max(num25, val4);
					for (ushort num28 = (ushort)num26; num28 <= num27; num28++)
					{
						CJGGMGEDAPJ.Add(PGBOJOIBNEE.KOABAJHAPNJ(num28, num23));
					}
					val3 = num24;
					val4 = num25;
				}
				int num29 = Math.Min(num3, val3);
				num27 = Math.Max(num3, val4);
				for (ushort num30 = (ushort)num29; num30 <= num27; num30++)
				{
					CJGGMGEDAPJ.Add(PGBOJOIBNEE.KOABAJHAPNJ(num30, num4));
				}
			}
		}
		return true;
	}

	public unsafe static uint IDBAFFJDILL(fix64 PLMGEHDBGHL, fix64 BIHMLNMMIFD)
	{
		_ = -(*(short*)(nint)/*Error near IL_0001: Stack underflow*/);
		/*Error near IL_0002: Invalid calli metadata token*/;
	}

	public static bool CEMEGCCDADK(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, int FGCMPAFPBJP, List<Vector3> LJOKKHADJFE)
	{
		LJOKKHADJFE.Clear();
		if (FEJNILNCPEL == BHPNAHLMIHE)
		{
			return false;
		}
		DDFHJJADEMM(FEJNILNCPEL, BHPNAHLMIHE, ref LJOKKHADJFE);
		for (int i = 0; i < FGCMPAFPBJP / 2 + 1; i++)
		{
			AJLECOMDLJA(FEJNILNCPEL, BHPNAHLMIHE, i * 2 + 1, NLNNDKDIJCN: true, out var AFMCNNGIJMG, out var CHEDHPPCLNB, out var BLGJOBPAHIP, out var KPOIGEMLMJC);
			DDFHJJADEMM(AFMCNNGIJMG, CHEDHPPCLNB, ref LJOKKHADJFE);
			DDFHJJADEMM(BLGJOBPAHIP, KPOIGEMLMJC, ref LJOKKHADJFE);
		}
		return true;
	}

	private static uint DFPDBBKBAMG(JHIPCCLDIPC EDLHCDFGJPN, NCNLJOAEJGK AHPBDLGGLLM, int MOOIAKONNFG, OFFINOLAEML FKPODLGHLCF, Func<uint, bool> LDGMPMNJILM)
	{
		NLFNBAOCONH nLFNBAOCONH = EDLHCDFGJPN.BMEPLLHOOAJ;
		global::PPJPCMMKKCL<uint> pPJPCMMKKCL = global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.BPNNBLKPKGL();
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		uint result = 0u;
		switch (FKPODLGHLCF)
		{
		case OFFINOLAEML.Nearest:
		{
			int k = 0;
			int num = 0;
			uint num2 = 0u;
			for (; k <= MOOIAKONNFG; k++)
			{
				for (int l = AHPBDLGGLLM.HMAFMFPMMAA - k; l <= AHPBDLGGLLM.HMAFMFPMMAA + k; l++)
				{
					for (int m = AHPBDLGGLLM.PDJKLHDPGMC - k; m <= AHPBDLGGLLM.PDJKLHDPGMC + k; m++)
					{
						NCNLJOAEJGK nCNLJOAEJGK2 = nLFNBAOCONH.KOABAJHAPNJ((ushort)l, (ushort)m);
						if (pPJPCMMKKCL.Add(nCNLJOAEJGK2.GPNEDNDNELJ))
						{
							if (!CFNJLIMNCBI(AHPBDLGGLLM, nCNLJOAEJGK2, k * 100, 0))
							{
								pPJPCMMKKCL.Remove(nCNLJOAEJGK2.GPNEDNDNELJ);
							}
							else if (LDGMPMNJILM(nCNLJOAEJGK2.GPNEDNDNELJ))
							{
								num++;
								list.Add(nCNLJOAEJGK2.GPNEDNDNELJ);
							}
						}
					}
				}
				int num3 = EDLHCDFGJPN.HPDKHEDKEFP.CFAGEAGKLIM(9).MCHDLFOLIFB(0, num);
				if (list.Count > num3)
				{
					num2 = list.get_Item(num3);
					break;
				}
				num = 0;
				list.Clear();
			}
			result = num2;
			break;
		}
		case OFFINOLAEML.Furthest:
		{
			int num4 = MOOIAKONNFG;
			int num5 = 0;
			while (num4 >= 0)
			{
				for (int n = AHPBDLGGLLM.HMAFMFPMMAA - num4; n <= AHPBDLGGLLM.HMAFMFPMMAA + num4; n++)
				{
					for (int num6 = AHPBDLGGLLM.PDJKLHDPGMC - num4; num6 < AHPBDLGGLLM.PDJKLHDPGMC + num4; num6++)
					{
						if (n <= AHPBDLGGLLM.HMAFMFPMMAA - num4 || n >= AHPBDLGGLLM.HMAFMFPMMAA + num4 || num6 <= AHPBDLGGLLM.PDJKLHDPGMC - num4 || num6 >= AHPBDLGGLLM.PDJKLHDPGMC + num4)
						{
							NCNLJOAEJGK nCNLJOAEJGK3 = nLFNBAOCONH.KOABAJHAPNJ((ushort)n, (ushort)num6);
							if (pPJPCMMKKCL.Add(nCNLJOAEJGK3.GPNEDNDNELJ) && CFNJLIMNCBI(AHPBDLGGLLM, nCNLJOAEJGK3, num4 * 100, 0) && LDGMPMNJILM(nCNLJOAEJGK3.GPNEDNDNELJ))
							{
								num5++;
								list.Add(nCNLJOAEJGK3.GPNEDNDNELJ);
							}
						}
					}
				}
				if (list.Count > 0)
				{
					int index2 = EDLHCDFGJPN.HPDKHEDKEFP.CFAGEAGKLIM(10).MCHDLFOLIFB(0, num5);
					result = list.get_Item(index2);
					break;
				}
				num5 = 0;
				list.Clear();
				num4--;
			}
			break;
		}
		default:
		{
			for (int i = AHPBDLGGLLM.HMAFMFPMMAA - MOOIAKONNFG; i <= AHPBDLGGLLM.HMAFMFPMMAA + MOOIAKONNFG; i++)
			{
				for (int j = AHPBDLGGLLM.PDJKLHDPGMC - MOOIAKONNFG; j <= AHPBDLGGLLM.PDJKLHDPGMC + MOOIAKONNFG; j++)
				{
					NCNLJOAEJGK nCNLJOAEJGK = nLFNBAOCONH.KOABAJHAPNJ((ushort)i, (ushort)j);
					if (CFNJLIMNCBI(AHPBDLGGLLM, nCNLJOAEJGK, MOOIAKONNFG * 100, 0) && LDGMPMNJILM(nCNLJOAEJGK.GPNEDNDNELJ))
					{
						list.Add(nCNLJOAEJGK.GPNEDNDNELJ);
					}
				}
			}
			if (list.Count > 0)
			{
				int index = EDLHCDFGJPN.HPDKHEDKEFP.CFAGEAGKLIM(11).MCHDLFOLIFB(0, list.Count);
				result = list.get_Item(index);
			}
			break;
		}
		}
		JNIOMFNJBID.EJCOJJOOHFG(pPJPCMMKKCL);
		JNIOMFNJBID.EJCOJJOOHFG(list);
		return result;
	}

	public static bool CFNJLIMNCBI(NCNLJOAEJGK OJDADIGHIED, NCNLJOAEJGK JJNEKNEBJLB, int CLFLLLIPCFD, int DAEPLFKAMAP)
	{
		fix64 bDPHCHAHKCI = fix64.MEKONCAOKFG((float)CLFLLLIPCFD * 0.01f);
		fix64 gELJLAALEGD = fix64.MEKONCAOKFG((float)DAEPLFKAMAP * 0.01f);
		return CFNJLIMNCBI(OJDADIGHIED, JJNEKNEBJLB, bDPHCHAHKCI, gELJLAALEGD);
	}

	public static uint JFECJKGIMFD(NLFNBAOCONH MCFCFONAKIL, uint ADGAEJOCILH, BMAAECOBFBE MAFGBGEHLBJ, int IPDHDDIDLHD)
	{
		if (MCFCFONAKIL == null)
		{
			return ADGAEJOCILH;
		}
		int num = PNLPOAPCPPF(ADGAEJOCILH);
		int num2 = MGPCLHCKCHA(ADGAEJOCILH);
		switch (MAFGBGEHLBJ)
		{
		case BMAAECOBFBE.Left:
			num -= IPDHDDIDLHD;
			break;
		case BMAAECOBFBE.Right:
			num += IPDHDDIDLHD;
			break;
		case BMAAECOBFBE.Up:
			num2 += IPDHDDIDLHD;
			break;
		case BMAAECOBFBE.Down:
			num2 -= IPDHDDIDLHD;
			break;
		}
		num = CGEMHMDNGBH.LACLIAFNBKE(num, MCFCFONAKIL.OCOKJBLDFFD, MCFCFONAKIL.KCEBGBAJOJJ);
		num2 = CGEMHMDNGBH.LACLIAFNBKE(num2, MCFCFONAKIL.BEMNKOPKJAG, MCFCFONAKIL.AFLNLPINBHC);
		return OOMJHFMKNCA((ushort)num, (ushort)num2);
	}

	public static bool NMINEMCPNMM(Vector3 IMJEPJKHLDA, Vector3 IEELGIJIDAL, fix64 FGCMPAFPBJP, PJMCJFAEDFP PGBOJOIBNEE, List<NCNLJOAEJGK> CJGGMGEDAPJ)
	{
		if (LCBGNDHAOFC == null)
		{
			LCBGNDHAOFC = new List<Vector3>(4);
		}
		return NMINEMCPNMM(IMJEPJKHLDA, IEELGIJIDAL, FGCMPAFPBJP, PGBOJOIBNEE, CJGGMGEDAPJ, LCBGNDHAOFC);
	}

	public static Vector3 JONHGLEONGL(Vector3 MJKKFAGFKPA)
	{
		Vector3 vector = EBBOFLCOKFP(MJKKFAGFKPA);
		Vector3 vector2 = new Vector3(1.8f * vector.x, vector.y, 1.8f * vector.z);
		float x = vector.x;
		if (CGEMHMDNGBH.GILFOBPFLDA(vector2.x - MJKKFAGFKPA.x) > 0.25f)
		{
			x = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, fix64.MEKONCAOKFG(MJKKFAGFKPA.x)));
		}
		float z = vector.z;
		if (CGEMHMDNGBH.GILFOBPFLDA(vector2.z - MJKKFAGFKPA.z) > 0.25f)
		{
			z = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, fix64.MEKONCAOKFG(MJKKFAGFKPA.z)));
		}
		return new Vector3(x, MJKKFAGFKPA.y, z);
	}

	public static int GODCILJKBPK(ushort FABHKIENPEK, ushort LMBGELDDLDF, int AONBOMAEOHM, int IPECNGCHNGO, int GBOCHNIMIFF, int KNANNLAAHBJ)
	{
		if (FABHKIENPEK > IPECNGCHNGO || FABHKIENPEK < AONBOMAEOHM || LMBGELDDLDF < GBOCHNIMIFF || LMBGELDDLDF > KNANNLAAHBJ)
		{
			return -1;
		}
		return (LMBGELDDLDF - GBOCHNIMIFF) * (IPECNGCHNGO - AONBOMAEOHM + 1) + FABHKIENPEK - AONBOMAEOHM;
	}

	public static bool OGFDACPGMLG(HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK JCMPGFFGENB, KKKHLGEPPEJ PGOMGCJDPLJ, bool KMIKDNPNNHF = false)
	{
		if (KMIKDNPNNHF)
		{
			if ((JCMPGFFGENB.AADIIFBGHGI & PGOMGCJDPLJ) == 0)
			{
				if (IODBNOAGLBD.PNHJJGEINKO(JCMPGFFGENB.GPNEDNDNELJ, out var PDDNCBMGJHJ))
				{
					return (PDDNCBMGJHJ.AADIIFBGHGI & PGOMGCJDPLJ) != 0;
				}
				return false;
			}
			return true;
		}
		if ((JCMPGFFGENB.LJLAKOHOFEP & PGOMGCJDPLJ) == 0)
		{
			if (IODBNOAGLBD.PNHJJGEINKO(JCMPGFFGENB.GPNEDNDNELJ, out var PDDNCBMGJHJ2))
			{
				return (PDDNCBMGJHJ2.LJLAKOHOFEP & PGOMGCJDPLJ) != 0;
			}
			return false;
		}
		return true;
	}

	public static Vector3 JBMGCHNFEPO(Vector3 OAIDLDDMEKA)
	{
		return new Vector3(fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(1.8f * OAIDLDDMEKA.x), LCHIKOHPDMJ).AEGDKGKFIEC(), OAIDLDDMEKA.y, fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(1.8f * OAIDLDDMEKA.z), LCHIKOHPDMJ).AEGDKGKFIEC());
	}

	public static int MAAEMEEONAF(fixV3 IMJEPJKHLDA, fixV3 IEELGIJIDAL, PJMCJFAEDFP PGBOJOIBNEE, ICollection<NCNLJOAEJGK> CJGGMGEDAPJ)
	{
		int num = 0;
		CJGGMGEDAPJ?.Clear();
		fix64 x = IMJEPJKHLDA.x;
		fix64 z = IMJEPJKHLDA.z;
		fix64 x2 = IEELGIJIDAL.x;
		fix64 z2 = IEELGIJIDAL.z;
		int num2 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, IMJEPJKHLDA.x));
		int num3 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, IEELGIJIDAL.x));
		int num4 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, IMJEPJKHLDA.z));
		int num5 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, IEELGIJIDAL.z));
		int num6 = Math.Abs(num3 - num2);
		int num7 = Math.Abs(num5 - num4);
		if (num6 == 0)
		{
			int num8 = Math.Sign(num5 - num4);
			if (num8 != 0)
			{
				for (int i = num4; i != num5; i += num8)
				{
					CJGGMGEDAPJ?.Add(PGBOJOIBNEE.KOABAJHAPNJ((ushort)num2, (ushort)i));
					num++;
				}
			}
			CJGGMGEDAPJ?.Add(PGBOJOIBNEE.KOABAJHAPNJ((ushort)num2, (ushort)num5));
			return num + 1;
		}
		if (num7 == 0)
		{
			int num9 = Math.Sign(num3 - num2);
			if (num9 != 0)
			{
				for (int j = num2; j != num3; j += num9)
				{
					CJGGMGEDAPJ?.Add(PGBOJOIBNEE.KOABAJHAPNJ((ushort)j, (ushort)num4));
					num++;
				}
			}
			CJGGMGEDAPJ?.Add(PGBOJOIBNEE.KOABAJHAPNJ((ushort)num3, (ushort)num4));
			return num + 1;
		}
		fix64 fix65 = fix64.NHLIFFEIEPA(fix64.EPKDOJLJKKD(fix64.LIPKFHHPDOF(z2, z), fix64.MEKONCAOKFG(1f)), fix64.LIPKFHHPDOF(x2, x));
		fix64 jNMGEKPDOCF = fix64.LIPKFHHPDOF(z, fix64.EPKDOJLJKKD(fix65, x));
		if (num6 > num7)
		{
			int num10 = num2;
			int num11 = Math.Sign(num5 - num4);
			for (int k = num4; k != num5; k += num11)
			{
				fix64 jNMGEKPDOCF2 = fix64.NHLIFFEIEPA(fix64.LIPKFHHPDOF(fix64.MEKONCAOKFG((float)(k + ((num11 >= 0) ? 1 : 0)) * 1.8f), jNMGEKPDOCF), fix65);
				int num12 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, jNMGEKPDOCF2));
				int num13 = Math.Sign(num12 - num10);
				for (int l = num10; l != num12; l += num13)
				{
					CJGGMGEDAPJ?.Add(PGBOJOIBNEE.KOABAJHAPNJ((ushort)l, (ushort)k));
					num++;
				}
				CJGGMGEDAPJ?.Add(PGBOJOIBNEE.KOABAJHAPNJ((ushort)num12, (ushort)k));
				num++;
				num10 = num12;
			}
			int num14 = Math.Sign(num3 - num10);
			for (int m = num10; m != num3; m += num14)
			{
				CJGGMGEDAPJ?.Add(PGBOJOIBNEE.KOABAJHAPNJ((ushort)m, (ushort)num5));
				num++;
			}
			CJGGMGEDAPJ?.Add(PGBOJOIBNEE.KOABAJHAPNJ((ushort)num3, (ushort)num5));
			return num + 1;
		}
		int num15 = num4;
		int num16 = Math.Sign(num3 - num2);
		for (int n = num2; n != num3; n += num16)
		{
			fix64 jNMGEKPDOCF3 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(fix64.EPKDOJLJKKD(fix65, fix64.MEKONCAOKFG(n + ((num16 >= 0) ? 1 : 0))), fix64.MEKONCAOKFG(1.8f)), jNMGEKPDOCF);
			int num17 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, jNMGEKPDOCF3));
			int num18 = Math.Sign(num17 - num15);
			for (int num19 = num15; num19 != num17; num19 += num18)
			{
				CJGGMGEDAPJ?.Add(PGBOJOIBNEE.KOABAJHAPNJ((ushort)n, (ushort)num19));
				num++;
			}
			CJGGMGEDAPJ?.Add(PGBOJOIBNEE.KOABAJHAPNJ((ushort)n, (ushort)num17));
			num++;
			num15 = num17;
		}
		int num20 = Math.Sign(num5 - num15);
		for (int num21 = num15; num21 != num5; num21 += num20)
		{
			CJGGMGEDAPJ?.Add(PGBOJOIBNEE.KOABAJHAPNJ((ushort)num3, (ushort)num21));
			num++;
		}
		CJGGMGEDAPJ?.Add(PGBOJOIBNEE.KOABAJHAPNJ((ushort)num3, (ushort)num5));
		return num + 1;
	}

	public static int MAAEMEEONAF(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK IEELGIJIDAL, ICollection<NCNLJOAEJGK> CJGGMGEDAPJ = null)
	{
		return MAAEMEEONAF(fixV3.MEKONCAOKFG(IMJEPJKHLDA.DNDDFBCEICN), fixV3.MEKONCAOKFG(IEELGIJIDAL.DNDDFBCEICN), MCFCFONAKIL, CJGGMGEDAPJ);
	}

	public static PHIKKEPADGA KNMFMFAFKLE(int DKKKHIEKEHJ, int PJPPNIJJLOC)
	{
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (PHIKKEPADGA)/*Error near IL_0008: Stack underflow*/;
		}
		/*Error near IL_001f: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public static PHIKKEPADGA KNMFMFAFKLE(BCMOLLNFFII ONIMFFHEJJI)
	{
		//IL_0007: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if ((int)/*Error near IL_0009: Stack underflow*/ > 624047486)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Invalid field token*/;
		}
		if (/*Error near IL_001e: Stack underflow*/ > /*Error near IL_001e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error near IL_001f: Invalid branch target*/;
	}

	public static void MBMJGFCJPEF(List<NCNLJOAEJGK> FNMKOGOHBDM, CNDDGIHAIKA BELBFACBIAH)
	{
		int count = FNMKOGOHBDM.Count;
		if (count > 1)
		{
			for (int num = count - 1; num > 0; num--)
			{
				int index = BELBFACBIAH.CFAGEAGKLIM(12).MCHDLFOLIFB(0, num + 1);
				NCNLJOAEJGK value = FNMKOGOHBDM.get_Item(num);
				FNMKOGOHBDM.set_Item(num, FNMKOGOHBDM.get_Item(index));
				FNMKOGOHBDM.set_Item(index, value);
			}
		}
	}

	public static Vector3 KLOPCBPOFEP(Vector3 MJKKFAGFKPA)
	{
		return new Vector3(CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, fix64.MEKONCAOKFG(MJKKFAGFKPA.x))), MJKKFAGFKPA.y, CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, fix64.MEKONCAOKFG(MJKKFAGFKPA.z))));
	}

	public static void LFFMNBABBOP(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK EPDAFDOFMNA, uint MICLJJNHJEA, List<NCNLJOAEJGK> HBDKKFGMGKK, bool BFGDPOMINEG = true)
	{
		if (HBDKKFGMGKK == null)
		{
			return;
		}
		if (BFGDPOMINEG)
		{
			HBDKKFGMGKK.Clear();
		}
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		NLIHLIECCCH(EPDAFDOFMNA, MICLJJNHJEA, list, BFGDPOMINEG);
		foreach (uint item in list)
		{
			HBDKKFGMGKK.Add(MCFCFONAKIL.EFNOKNLJFLE(item));
		}
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
	}

	public static bool NLNJELEEGCJ(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK CONEILLICCH, NCNLJOAEJGK DCMKMAKLBDF, fix64 ACCPPFCJFKG, int LHHJOFMHAAE)
	{
		AOGGPPOILCM dataById = LKPKEOCIFAI.BCALBAOMKHJ.GetDataById(LHHJOFMHAAE);
		int num = CONEILLICCH.HMAFMFPMMAA + dataById.JBGCJPFHIAJ;
		int num2 = CONEILLICCH.PDJKLHDPGMC + dataById.ICGMCAOAHCH;
		List<List<uint>> list = dataById.MPHELGJFLJC;
		int count = list.Count;
		BCMOLLNFFII bCMOLLNFFII = GLOHNDDICHG.KPNECDBEKNP(ACCPPFCJFKG);
		for (int i = 0; i < count; i++)
		{
			for (int j = 0; j < list.get_Item(i).Count; j++)
			{
				if (list.get_Item(i).get_Item(j) != 0)
				{
					int num3 = j + num;
					int num4 = i + num2;
					int num5 = num3 - CONEILLICCH.HMAFMFPMMAA;
					int num6 = num4 - CONEILLICCH.PDJKLHDPGMC;
					switch (bCMOLLNFFII)
					{
					case BCMOLLNFFII.Dir_Back:
						num3 = -num5 + CONEILLICCH.HMAFMFPMMAA;
						num4 = -num6 + CONEILLICCH.PDJKLHDPGMC;
						break;
					case BCMOLLNFFII.Dir_Left:
						num3 = -num6 + CONEILLICCH.HMAFMFPMMAA;
						num4 = num5 + CONEILLICCH.PDJKLHDPGMC;
						break;
					case BCMOLLNFFII.Dir_Right:
						num3 = num6 + CONEILLICCH.HMAFMFPMMAA;
						num4 = -num5 + CONEILLICCH.PDJKLHDPGMC;
						break;
					}
					if (object.Equals(MCFCFONAKIL.KOABAJHAPNJ((ushort)num3, (ushort)num4).GPNEDNDNELJ, DCMKMAKLBDF.GPNEDNDNELJ))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public static bool GMLEDLBNMCH(NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK KCMEBKDDDDO, fix64 NOAFIFBGIOI, fix64 MMNMDBMPGAN, bool JOGKKGLAMAB = false)
	{
		if (JOGKKGLAMAB)
		{
			return MPFBELIPKKG(IMJEPJKHLDA, KCMEBKDDDDO, CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(NOAFIFBGIOI, fix64.MEKONCAOKFG(100))), CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(MMNMDBMPGAN, fix64.MEKONCAOKFG(100))));
		}
		int num = CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(OHBEPEJDKND(IMJEPJKHLDA, KCMEBKDDDDO), fix64.MEKONCAOKFG(100)));
		if (CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(MMNMDBMPGAN, fix64.MEKONCAOKFG(100))) <= num)
		{
			return num <= CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(NOAFIFBGIOI, fix64.MEKONCAOKFG(100)));
		}
		return false;
	}

	public static fix64 OHBEPEJDKND(NCNLJOAEJGK OGGDADCDNOP, NCNLJOAEJGK KGDLJMDFCPI)
	{
		return fix64.MEKONCAOKFG(MKPBIDFIDEH(OGGDADCDNOP.HMAFMFPMMAA, OGGDADCDNOP.PDJKLHDPGMC, KGDLJMDFCPI.HMAFMFPMMAA, KGDLJMDFCPI.PDJKLHDPGMC));
	}

	internal static uint BFPEKOLGMGE(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, CCNHLBBPHCM OLHBNJPIPKA, FHFLFCAJMLJ NCEHEEBKMBB, NCNLJOAEJGK AHPBDLGGLLM, uint FIHNFFKHICD, uint DAEOFHFNLCE, int MOOIAKONNFG = 10, OFFINOLAEML FKPODLGHLCF = OFFINOLAEML.Nearest, CNDDGIHAIKA BELBFACBIAH = null, bool JOCEKNIGECB = true)
	{
		switch (FKPODLGHLCF)
		{
		case OFFINOLAEML.Nearest:
		{
			int m = 0;
			global::PPJPCMMKKCL<uint> pPJPCMMKKCL = global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.BPNNBLKPKGL();
			List<uint> list4 = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
			int num6 = 0;
			uint result = 0u;
			for (; m <= MOOIAKONNFG; m++)
			{
				for (int n = AHPBDLGGLLM.HMAFMFPMMAA - m; n <= AHPBDLGGLLM.HMAFMFPMMAA + m; n++)
				{
					for (int num7 = AHPBDLGGLLM.PDJKLHDPGMC - m; num7 <= AHPBDLGGLLM.PDJKLHDPGMC + m; num7++)
					{
						NCNLJOAEJGK nCNLJOAEJGK3 = MCFCFONAKIL.KOABAJHAPNJ((ushort)n, (ushort)num7);
						if (nCNLJOAEJGK3.GPNEDNDNELJ != AHPBDLGGLLM.GPNEDNDNELJ && pPJPCMMKKCL.Add(nCNLJOAEJGK3.GPNEDNDNELJ))
						{
							if (!CFNJLIMNCBI(AHPBDLGGLLM, nCNLJOAEJGK3, m * 100, 0))
							{
								pPJPCMMKKCL.Remove(nCNLJOAEJGK3.GPNEDNDNELJ);
							}
							else if (KMIJGCGBBHB(MCFCFONAKIL, IODBNOAGLBD, OLHBNJPIPKA, nCNLJOAEJGK3, DAEOFHFNLCE, JOCEKNIGECB) && !MLGPPKLMJFP(NCEHEEBKMBB, nCNLJOAEJGK3, FIHNFFKHICD))
							{
								num6++;
								list4.Add(nCNLJOAEJGK3.GPNEDNDNELJ);
							}
						}
					}
				}
				int num8 = BELBFACBIAH.CFAGEAGKLIM(9).MCHDLFOLIFB(0, num6);
				if (list4.Count > num8)
				{
					result = list4.get_Item(num8);
					break;
				}
				num6 = 0;
				list4.Clear();
			}
			JNIOMFNJBID.EJCOJJOOHFG(pPJPCMMKKCL);
			JNIOMFNJBID.EJCOJJOOHFG(list4);
			return result;
		}
		case OFFINOLAEML.Furthest:
		{
			int num3 = MOOIAKONNFG;
			List<uint> list2 = new List<uint>();
			int num4 = 0;
			List<uint> list3 = new List<uint>();
			while (num3 >= 0)
			{
				for (int k = AHPBDLGGLLM.HMAFMFPMMAA - num3; k <= AHPBDLGGLLM.HMAFMFPMMAA + num3; k++)
				{
					for (int l = AHPBDLGGLLM.PDJKLHDPGMC - num3; l < AHPBDLGGLLM.PDJKLHDPGMC + num3; l++)
					{
						if (k > AHPBDLGGLLM.HMAFMFPMMAA - num3 && k < AHPBDLGGLLM.HMAFMFPMMAA + num3 && l > AHPBDLGGLLM.PDJKLHDPGMC - num3 && l < AHPBDLGGLLM.PDJKLHDPGMC + num3)
						{
							continue;
						}
						NCNLJOAEJGK nCNLJOAEJGK2 = MCFCFONAKIL.KOABAJHAPNJ((ushort)k, (ushort)l);
						if (!object.Equals(nCNLJOAEJGK2, AHPBDLGGLLM) && !list2.Contains(nCNLJOAEJGK2.GPNEDNDNELJ) && CFNJLIMNCBI(AHPBDLGGLLM, nCNLJOAEJGK2, num3 * 100, 0))
						{
							list2.Add(nCNLJOAEJGK2.GPNEDNDNELJ);
							if (KMIJGCGBBHB(MCFCFONAKIL, IODBNOAGLBD, OLHBNJPIPKA, nCNLJOAEJGK2, DAEOFHFNLCE, JOCEKNIGECB) && !MLGPPKLMJFP(NCEHEEBKMBB, nCNLJOAEJGK2, FIHNFFKHICD))
							{
								num4++;
								list3.Add(nCNLJOAEJGK2.GPNEDNDNELJ);
							}
						}
					}
				}
				int num5 = BELBFACBIAH.CFAGEAGKLIM(10).MCHDLFOLIFB(0, num4);
				if (list3.Count > num5)
				{
					return list3.ElementAt(num5);
				}
				num4 = 0;
				list3.Clear();
				num3--;
			}
			NKPCJIMOOLG.HCACLDKOOCC($"无法获取召唤物出生点！grid_id ={AHPBDLGGLLM.GPNEDNDNELJ} occupySize = {DAEOFHFNLCE}");
			return 0u;
		}
		default:
		{
			int num = 0;
			List<uint> list = new List<uint>();
			for (int i = AHPBDLGGLLM.HMAFMFPMMAA - MOOIAKONNFG; i <= AHPBDLGGLLM.HMAFMFPMMAA + MOOIAKONNFG; i++)
			{
				for (int j = AHPBDLGGLLM.PDJKLHDPGMC - MOOIAKONNFG; j <= AHPBDLGGLLM.PDJKLHDPGMC + MOOIAKONNFG; j++)
				{
					NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)i, (ushort)j);
					if (CFNJLIMNCBI(AHPBDLGGLLM, nCNLJOAEJGK, MOOIAKONNFG * 100, 0) && KMIJGCGBBHB(MCFCFONAKIL, IODBNOAGLBD, OLHBNJPIPKA, nCNLJOAEJGK, DAEOFHFNLCE, JOCEKNIGECB) && !list.Contains(nCNLJOAEJGK.GPNEDNDNELJ) && !MLGPPKLMJFP(NCEHEEBKMBB, nCNLJOAEJGK, FIHNFFKHICD))
					{
						list.Add(nCNLJOAEJGK.GPNEDNDNELJ);
						num++;
					}
				}
			}
			int num2 = BELBFACBIAH.CFAGEAGKLIM(11).MCHDLFOLIFB(0, num);
			if (list.Count > num2)
			{
				return list.ElementAt(num2);
			}
			return 0u;
		}
		}
	}

	public static bool LFNNAHNIDJI(NCNLJOAEJGK AHFBLMCPBIL, NCNLJOAEJGK GGFBFILKPKM, PHDNKNBCDJM HIKFOFOOKDP, PJMCJFAEDFP MCFCFONAKIL, CCNHLBBPHCM OOCGBDCMGEP, OHJHLHKNINP OJKFMPJFNOO, HCEJBJJELAC IODBNOAGLBD, out fix64 FMHPFHDCEMH, out fix64 PMFKFOGCPOK, bool KHHCHMDKBJC = false, bool JDCHLECILDJ = false, bool CABABDMMEKH = false)
	{
		FMHPFHDCEMH = fix64.MEKONCAOKFG(0);
		PMFKFOGCPOK = fix64.MEKONCAOKFG(0);
		if (JDCHLECILDJ && IODBNOAGLBD.IELDPCDONIK(GGFBFILKPKM.GPNEDNDNELJ))
		{
			return false;
		}
		if (GGFBFILKPKM.AFLEEEPAHJC)
		{
			return false;
		}
		if (MCFCFONAKIL.OAIIKDIECAP(GGFBFILKPKM.GPNEDNDNELJ) > 0)
		{
			return false;
		}
		if (!MGOIJPMOFMF(GGFBFILKPKM.MJKKDIJGFNA, HIKFOFOOKDP.MJKKDIJGFNA))
		{
			return false;
		}
		EIEELDGLGJB();
		bool flag = AHFBLMCPBIL.MFACEHFKONL(GGFBFILKPKM);
		if (flag)
		{
			CBBEGHHJCHM.Clear();
			CBBEGHHJCHM.Add(GGFBFILKPKM);
		}
		else if (!ALNEGPJFHIA(AHFBLMCPBIL, GGFBFILKPKM, fix64.MEKONCAOKFG((float)HIKFOFOOKDP.AENAHKGIEBP * 1.8f - 0.4f), MCFCFONAKIL, CBBEGHHJCHM, HIMALNBOACC))
		{
			return false;
		}
		CKNDGBJPDEP.Add(AHFBLMCPBIL.GPNEDNDNELJ);
		if (HIKFOFOOKDP.AENAHKGIEBP > 1 && !PPNIHADFJNN(IODBNOAGLBD, AHFBLMCPBIL, GGFBFILKPKM, ref HIKFOFOOKDP, MCFCFONAKIL, OOCGBDCMGEP, KHHCHMDKBJC))
		{
			return false;
		}
		if (CABABDMMEKH && (HIKFOFOOKDP.ILAIDCFCGCI & PJEKEGFHHOC.eNotHighLand) != 0 && !AHFBLMCPBIL.BEKHOLNEJPB && GGFBFILKPKM.BEKHOLNEJPB)
		{
			return false;
		}
		if (HIKFOFOOKDP.LBHIOOGDMHL != null)
		{
			if (!GLDAPJEAOPD.KFABCIHDBBH(in HIKFOFOOKDP, GGFBFILKPKM.GPNEDNDNELJ))
			{
				return false;
			}
			for (int i = 0; i < CBBEGHHJCHM.Count; i++)
			{
				NCNLJOAEJGK nCNLJOAEJGK = CBBEGHHJCHM.get_Item(i);
				if (nCNLJOAEJGK != null && !GLDAPJEAOPD.KFABCIHDBBH(in HIKFOFOOKDP, nCNLJOAEJGK.GPNEDNDNELJ))
				{
					return false;
				}
			}
			if (HIKFOFOOKDP.AENAHKGIEBP > 1)
			{
				for (int j = 0; j < JGFBGODPBBE.Count; j++)
				{
					if (!GLDAPJEAOPD.KFABCIHDBBH(in HIKFOFOOKDP, JGFBGODPBBE.get_Item(j).GPNEDNDNELJ))
					{
						return false;
					}
				}
			}
		}
		for (int k = 0; k < CBBEGHHJCHM.Count; k++)
		{
			NCNLJOAEJGK nCNLJOAEJGK2 = CBBEGHHJCHM.get_Item(k);
			if (nCNLJOAEJGK2 == null || CKNDGBJPDEP.Remove(nCNLJOAEJGK2.GPNEDNDNELJ))
			{
				continue;
			}
			if ((HIKFOFOOKDP.ILAIDCFCGCI & PJEKEGFHHOC.eNotHighLand) != 0 && AHFBLMCPBIL.BEKHOLNEJPB && GGFBFILKPKM.BEKHOLNEJPB && !nCNLJOAEJGK2.BEKHOLNEJPB)
			{
				return false;
			}
			if (nCNLJOAEJGK2.AFLEEEPAHJC || !MCFCFONAKIL.BJLHJLFKMMM(nCNLJOAEJGK2) || !MGOIJPMOFMF(nCNLJOAEJGK2.MJKKDIJGFNA, HIKFOFOOKDP.MJKKDIJGFNA))
			{
				return false;
			}
			if ((!KHHCHMDKBJC || nCNLJOAEJGK2.GPNEDNDNELJ != GGFBFILKPKM.GPNEDNDNELJ) && !HIKFOFOOKDP.GHPECMOBOAA && !OIBBIDLNNDP(HIKFOFOOKDP.HPMLIOLJFFH, nCNLJOAEJGK2.GPNEDNDNELJ, OOCGBDCMGEP, HIKFOFOOKDP.HOEKEBDLMBA))
			{
				return false;
			}
			if ((!KHHCHMDKBJC || nCNLJOAEJGK2.GPNEDNDNELJ != GGFBFILKPKM.GPNEDNDNELJ) && OJKFMPJFNOO != null && OJKFMPJFNOO.FFMEKDMOGKK(nCNLJOAEJGK2.GPNEDNDNELJ))
			{
				return false;
			}
			if (!nCNLJOAEJGK2.HIIPEIBDAAI(AHFBLMCPBIL))
			{
				if (!DBGLNNGKNEJ(IODBNOAGLBD, nCNLJOAEJGK2, AHFBLMCPBIL, GGFBFILKPKM, flag, ref HIKFOFOOKDP, ref FMHPFHDCEMH, ref PMFKFOGCPOK))
				{
					return false;
				}
			}
			else if (!GDMGKPMPOOK(IODBNOAGLBD, nCNLJOAEJGK2, AHFBLMCPBIL, GGFBFILKPKM, flag, ref HIKFOFOOKDP, ref PMFKFOGCPOK))
			{
				return false;
			}
			if (MCFCFONAKIL.DJFFBHBPOBO(AHFBLMCPBIL, nCNLJOAEJGK2))
			{
				return false;
			}
		}
		return true;
	}

	public static bool MNCGAAFFBKK(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK IEELGIJIDAL)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public static bool PJLCJGBJIFC(PJMCJFAEDFP MCFCFONAKIL, PFCALOHBMDJ ONPBCOBKFAG, PFCALOHBMDJ CGPKBOLDIDH, HOOKCBGHHLC.MBGFNIEAKDI PMPLKAPKFGI, Vector3 HDGFBKHLBFN)
	{
		if (PMPLKAPKFGI == HOOKCBGHHLC.MBGFNIEAKDI.eNone)
		{
			return true;
		}
		if (EEADJGKIDCP == null)
		{
			EEADJGKIDCP = new List<NCNLJOAEJGK>(64);
		}
		NCNLJOAEJGK nCNLJOAEJGK = ONPBCOBKFAG.JCMPGFFGENB;
		NCNLJOAEJGK nCNLJOAEJGK2 = CGPKBOLDIDH.JCMPGFFGENB;
		bool jBKCEGJBJHA = nCNLJOAEJGK.BEKHOLNEJPB;
		bool flag = nCNLJOAEJGK.HIIPEIBDAAI(nCNLJOAEJGK2);
		MAAEMEEONAF(fixV3.MEKONCAOKFG(HDGFBKHLBFN), fixV3.MEKONCAOKFG(nCNLJOAEJGK2.DNDDFBCEICN), MCFCFONAKIL, EEADJGKIDCP);
		if (flag && !ONPBCOBKFAG.LKOOFIFCEFF && !CGPKBOLDIDH.LKOOFIFCEFF)
		{
			Vector3 jCECOLIPJCB = nCNLJOAEJGK2.DNDDFBCEICN;
			foreach (NCNLJOAEJGK item in EEADJGKIDCP)
			{
				if (MCFCFONAKIL.EFBFMPJJJLE(item.GPNEDNDNELJ, HDGFBKHLBFN, jCECOLIPJCB, jBKCEGJBJHA, PMPLKAPKFGI))
				{
					return true;
				}
			}
		}
		else
		{
			fix64 jNMGEKPDOCF = fix64.MEKONCAOKFG(LKPKEOCIFAI.NFHGNKKDPII.MPDKJOEDPIF);
			if (ONPBCOBKFAG.LKOOFIFCEFF)
			{
				HDGFBKHLBFN.y = (nCNLJOAEJGK.BEKHOLNEJPB ? FHONLPNJDHA : fix64.MEKONCAOKFG(0.01f)).AEGDKGKFIEC() + ONPBCOBKFAG.JPEGBKGMGLP;
			}
			else
			{
				HDGFBKHLBFN.y = fix64.PFGINIDOEPH(nCNLJOAEJGK.BEKHOLNEJPB ? FHONLPNJDHA : fix64.MEKONCAOKFG(0.01f), jNMGEKPDOCF).AEGDKGKFIEC();
			}
			Vector3 jCECOLIPJCB2 = nCNLJOAEJGK2.DNDDFBCEICN;
			if (CGPKBOLDIDH.LKOOFIFCEFF)
			{
				jCECOLIPJCB2.y = (nCNLJOAEJGK2.BEKHOLNEJPB ? FHONLPNJDHA : fix64.MEKONCAOKFG(0.01f)).AEGDKGKFIEC() + CGPKBOLDIDH.JPEGBKGMGLP;
			}
			else
			{
				jCECOLIPJCB2.y = fix64.PFGINIDOEPH(nCNLJOAEJGK2.BEKHOLNEJPB ? FHONLPNJDHA : fix64.MEKONCAOKFG(0.01f), jNMGEKPDOCF).AEGDKGKFIEC();
			}
			foreach (NCNLJOAEJGK item2 in EEADJGKIDCP)
			{
				if (MCFCFONAKIL.GKMILDDKFAD(item2.GPNEDNDNELJ, HDGFBKHLBFN, jCECOLIPJCB2, PMPLKAPKFGI))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static fix64 DIKLPLCILFH(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE)
	{
		fix64 mDLJCPCEJCM = fix64.MEKONCAOKFG(Vector3.Angle(FEJNILNCPEL, BHPNAHLMIHE));
		Vector3 lhs = Vector3.Cross(FEJNILNCPEL, BHPNAHLMIHE);
		mDLJCPCEJCM = fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(CGEMHMDNGBH.MINEBGHIHKO(Vector3.Dot(lhs, Vector3.up))));
		if (fix64.GJFPPBMKEJA(mDLJCPCEJCM, fix64.MEKONCAOKFG(0)))
		{
			mDLJCPCEJCM = fix64.PFGINIDOEPH(mDLJCPCEJCM, fix64.MEKONCAOKFG(360));
		}
		if (fix64.EMJMCILLGIE(mDLJCPCEJCM, fix64.MEKONCAOKFG(360)))
		{
			mDLJCPCEJCM = fix64.LIPKFHHPDOF(mDLJCPCEJCM, fix64.MEKONCAOKFG(360));
		}
		return mDLJCPCEJCM;
	}

	private static bool GDMGKPMPOOK(HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK NBFCCOJHGKC, NCNLJOAEJGK AHFBLMCPBIL, NCNLJOAEJGK GGFBFILKPKM, bool JIKGMAEMOHL, ref PHDNKNBCDJM HIKFOFOOKDP, ref fix64 PMFKFOGCPOK)
	{
		EKCFANBOHEA PDDNCBMGJHJ2;
		if (IODBNOAGLBD.PPPNJMKFDJB(NBFCCOJHGKC.GPNEDNDNELJ))
		{
			if (JIKGMAEMOHL && HIKFOFOOKDP.AENAHKGIEBP == 1)
			{
				LMMBPMHFJAB.Clear();
				if (IODBNOAGLBD.KBIKDFPICMO(AHFBLMCPBIL.GPNEDNDNELJ, NBFCCOJHGKC.GPNEDNDNELJ, out var PDDNCBMGJHJ))
				{
					LMMBPMHFJAB.Add(PDDNCBMGJHJ);
				}
			}
			else
			{
				FJFPBNGMIDK.CFNIKCCLEAC(IODBNOAGLBD, HIMALNBOACC, LMMBPMHFJAB, NBFCCOJHGKC);
			}
			if (LMMBPMHFJAB.Count > 0)
			{
				foreach (EKCFANBOHEA item in LMMBPMHFJAB)
				{
					if ((!item.DHILHJIILDM() || !HIKFOFOOKDP.GHPECMOBOAA) && (!item.AOAPGFJLCLB() || !HIKFOFOOKDP.GHJAMLFPGLG))
					{
						if (!item.MDMNIJNJGEH() || !HIKFOFOOKDP.KKPFJLFJHFN || GGFBFILKPKM.GPNEDNDNELJ != NBFCCOJHGKC.GPNEDNDNELJ || !AHFBLMCPBIL.MFACEHFKONL(NBFCCOJHGKC))
						{
							return false;
						}
						PMFKFOGCPOK = fix64.PFGINIDOEPH(PMFKFOGCPOK, fix64.MEKONCAOKFG(0.5f));
					}
				}
			}
		}
		else if (IODBNOAGLBD.PNHJJGEINKO(NBFCCOJHGKC.GPNEDNDNELJ, out PDDNCBMGJHJ2) && !MGOIJPMOFMF(PDDNCBMGJHJ2.MJKKDIJGFNA, HIKFOFOOKDP.MJKKDIJGFNA, PNPHCOMDJDL.eRunOver | PNPHCOMDJDL.eClimb))
		{
			return false;
		}
		return true;
	}

	public static bool KMIJGCGBBHB(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, CCNHLBBPHCM OLHBNJPIPKA, NCNLJOAEJGK AHPBDLGGLLM, uint DAEOFHFNLCE)
	{
		return KMIJGCGBBHB(MCFCFONAKIL, IODBNOAGLBD, OLHBNJPIPKA, AHPBDLGGLLM, DAEOFHFNLCE, true, false);
	}

	public static void OLAOJIIHJKB<T>(List<T> NAIJCLKMPEF)
	{
		System.Random random = new System.Random();
		int num = 0;
		for (int i = 0; i < NAIJCLKMPEF.Count; i++)
		{
			num = random.Next(0, NAIJCLKMPEF.Count - 1);
			if (num != i)
			{
				T value = NAIJCLKMPEF.get_Item(i);
				NAIJCLKMPEF.set_Item(i, NAIJCLKMPEF.get_Item(num));
				NAIJCLKMPEF.set_Item(num, value);
			}
		}
	}

	public static bool FDGIOONJCCE(NCNLJOAEJGK OCFPBMHKNFO, NCNLJOAEJGK IEELGIJIDAL, int MIOBHBFJFGC, int LGAFANGDPKH = 0)
	{
		int num = Math.Abs(OCFPBMHKNFO.HMAFMFPMMAA - IEELGIJIDAL.HMAFMFPMMAA);
		int num2 = Math.Abs(OCFPBMHKNFO.PDJKLHDPGMC - IEELGIJIDAL.PDJKLHDPGMC);
		int num3 = (num + num2) * 100;
		if (num3 < LGAFANGDPKH)
		{
			return false;
		}
		if (num3 > MIOBHBFJFGC)
		{
			return false;
		}
		return true;
	}

	public static void DKDHDOMDOJD(IReadOnlyList<uint> CJGGMGEDAPJ, IList<uint> PLDNADKNAIA)
	{
		int count = CJGGMGEDAPJ.Count;
		for (int i = 0; i < count; i++)
		{
			EMBNHIHJOKE(CJGGMGEDAPJ.get_Item(i), PLDNADKNAIA);
		}
	}

	public static bool ALNEGPJFHIA(NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK IEELGIJIDAL, fix64 FGCMPAFPBJP, PJMCJFAEDFP PGBOJOIBNEE, List<NCNLJOAEJGK> CJGGMGEDAPJ, List<Vector3> ODKMBEEDKME)
	{
		Vector3 vector = IEELGIJIDAL.DNDDFBCEICN - IMJEPJKHLDA.DNDDFBCEICN;
		vector.y = 0f;
		vector = vector.normalized;
		float num = fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(0.5f), FGCMPAFPBJP).AEGDKGKFIEC();
		Vector3 vector2 = new Vector3(0f - vector.z, 0f, vector.x);
		ODKMBEEDKME.Clear();
		ODKMBEEDKME.Add(IMJEPJKHLDA.DNDDFBCEICN + vector2 * num);
		ODKMBEEDKME.Add(IEELGIJIDAL.DNDDFBCEICN + vector2 * num);
		ODKMBEEDKME.Add(IEELGIJIDAL.DNDDFBCEICN - vector2 * num);
		ODKMBEEDKME.Add(IMJEPJKHLDA.DNDDFBCEICN - vector2 * num);
		if (fix64.GJFPPBMKEJA(FGCMPAFPBJP, fix64.PFGINIDOEPH(fix64.MEKONCAOKFG(1.8f), fix64.Epsilon)))
		{
			return BEFIFMHIFHD(IMJEPJKHLDA, IEELGIJIDAL, FGCMPAFPBJP, PGBOJOIBNEE, CJGGMGEDAPJ);
		}
		CJGGMGEDAPJ.Clear();
		fix64 fix65 = fix64.MEKONCAOKFG(Vector3.SignedAngle(vector, Vector3.forward, Vector3.up) * 0.01745329f);
		fix64 mDLJCPCEJCM = fix64.MEKONCAOKFG(CGEMHMDNGBH.GKIGLBAEGCI(fix65.AEGDKGKFIEC()));
		fix64 mDLJCPCEJCM2 = fix64.MEKONCAOKFG(CGEMHMDNGBH.EPKHNKHGELH(fix65.AEGDKGKFIEC()));
		fix64 mDLJCPCEJCM3 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(IMJEPJKHLDA.DNDDFBCEICN.x)), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(IMJEPJKHLDA.DNDDFBCEICN.z)));
		fix64 fix66 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(IMJEPJKHLDA.DNDDFBCEICN.z)), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(IMJEPJKHLDA.DNDDFBCEICN.x)));
		fix64 fix67 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(IEELGIJIDAL.DNDDFBCEICN.z)), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(IEELGIJIDAL.DNDDFBCEICN.x)));
		fix64 fix68 = fix64.LIPKFHHPDOF(mDLJCPCEJCM3, fix64.MEKONCAOKFG(num));
		fix64 fix69 = fix64.PFGINIDOEPH(mDLJCPCEJCM3, fix64.MEKONCAOKFG(num));
		fix64 jNMGEKPDOCF = fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(Math.Sqrt(2.0)), LCHIKOHPDMJ);
		fix64 jNMGEKPDOCF2 = fix64.LIPKFHHPDOF(fix68, jNMGEKPDOCF);
		fix64 jNMGEKPDOCF3 = fix64.PFGINIDOEPH(fix69, jNMGEKPDOCF);
		fix64 jNMGEKPDOCF4 = fix64.LIPKFHHPDOF(fix66, jNMGEKPDOCF);
		fix64 jNMGEKPDOCF5 = fix64.PFGINIDOEPH(fix67, jNMGEKPDOCF);
		fix64 fix70 = fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(0).x);
		fix64 fix71 = fix70;
		fix64 fix72 = fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(0).z);
		fix64 fix73 = fix72;
		for (int i = 1; i < 4; i++)
		{
			if (fix64.FNCJFNAMCBH(fix70, fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(i).x)))
			{
				fix70 = fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(i).x);
			}
			if (fix64.GJFPPBMKEJA(fix71, fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(i).x)))
			{
				fix71 = fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(i).x);
			}
			if (fix64.FNCJFNAMCBH(fix72, fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(i).z)))
			{
				fix72 = fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(i).z);
			}
			if (fix64.GJFPPBMKEJA(fix73, fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(i).z)))
			{
				fix73 = fix64.MEKONCAOKFG(ODKMBEEDKME.get_Item(i).z);
			}
		}
		int num2 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, fix70));
		int num3 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, fix71));
		int num4 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, fix72));
		int num5 = CGEMHMDNGBH.CHFJFDPPDAG(fix64.EPKDOJLJKKD(IBODMENCKFG, fix73));
		for (int j = num2; j <= num3; j++)
		{
			for (int k = num4; k <= num5; k++)
			{
				NCNLJOAEJGK nCNLJOAEJGK = PGBOJOIBNEE.KOABAJHAPNJ((ushort)j, (ushort)k);
				Vector3 vector3 = nCNLJOAEJGK.DNDDFBCEICN;
				fix64 mDLJCPCEJCM4 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(vector3.x)), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(vector3.z)));
				if (!fix64.FNCJFNAMCBH(mDLJCPCEJCM4, jNMGEKPDOCF2) || !fix64.GJFPPBMKEJA(mDLJCPCEJCM4, jNMGEKPDOCF3))
				{
					continue;
				}
				fix64 mDLJCPCEJCM5 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(vector3.z)), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(vector3.x)));
				if (!fix64.FNCJFNAMCBH(mDLJCPCEJCM5, jNMGEKPDOCF4) || !fix64.GJFPPBMKEJA(mDLJCPCEJCM5, jNMGEKPDOCF5))
				{
					continue;
				}
				bool flag = false;
				for (int l = 0; l < 4; l++)
				{
					Vector3 vector4 = nCNLJOAEJGK.GJDGOMKHHPL.get_Item(l);
					fix64 mDLJCPCEJCM6 = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(vector4.x)), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(vector4.z)));
					if (fix64.FNCJFNAMCBH(mDLJCPCEJCM6, fix68) && fix64.GJFPPBMKEJA(mDLJCPCEJCM6, fix69))
					{
						fix64 mDLJCPCEJCM7 = fix64.LIPKFHHPDOF(fix64.EPKDOJLJKKD(mDLJCPCEJCM2, fix64.MEKONCAOKFG(vector4.z)), fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(vector4.x)));
						if (fix64.FNCJFNAMCBH(mDLJCPCEJCM7, fix66) && fix64.GJFPPBMKEJA(mDLJCPCEJCM7, fix67))
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					for (int m = 0; m < 4; m++)
					{
						Vector3 vector5 = ODKMBEEDKME.get_Item(m);
						if (vector5.x > nCNLJOAEJGK.GJDGOMKHHPL.get_Item(0).x && vector5.x < nCNLJOAEJGK.GJDGOMKHHPL.get_Item(2).x && vector5.z > nCNLJOAEJGK.GJDGOMKHHPL.get_Item(0).z && vector5.z < nCNLJOAEJGK.GJDGOMKHHPL.get_Item(2).z)
						{
							flag = true;
							break;
						}
					}
				}
				if (flag)
				{
					CJGGMGEDAPJ.Add(nCNLJOAEJGK);
				}
			}
		}
		return true;
	}

	private static bool PKLBKHMCPIN(fix64 IMBDBDFDNLH, fix64 AHODKMPDNEP, fix64 HIDMHKCBMGC)
	{
		if (fix64.FNCJFNAMCBH(IMBDBDFDNLH, AHODKMPDNEP))
		{
			return fix64.GJFPPBMKEJA(IMBDBDFDNLH, HIDMHKCBMGC);
		}
		return false;
	}

	public static int ADKLOMPNHEF(int DAEOFHFNLCE)
	{
		return DAEOFHFNLCE / 2 + 1;
	}

	public static void DDFHJJADEMM(Vector2 FEJNILNCPEL, Vector2 BHPNAHLMIHE, ref List<Vector3> LJOKKHADJFE)
	{
		DDFHJJADEMM(new Vector3(FEJNILNCPEL.x, 0f, FEJNILNCPEL.y), new Vector3(BHPNAHLMIHE.x, 0f, BHPNAHLMIHE.y), ref LJOKKHADJFE);
	}

	public static bool BEEIKNNEGAO(fix64 KLCPEBDGJAM)
	{
		if (fix64.FNCJFNAMCBH(KLCPEBDGJAM, fix64.MEKONCAOKFG(0.1f)))
		{
			return fix64.GJFPPBMKEJA(KLCPEBDGJAM, fix64.MEKONCAOKFG(1f));
		}
		return false;
	}

	private static fix64[] FKFGHCCJGKN(NCNLJOAEJGK CONEILLICCH, fix64 DLGKCNPIMMD, fix64 AJKFCPJPDHH, fix64 BJCGOAHMIFP, fix64 MCGMAMCGAFK)
	{
		fix64 fix65 = fix64.MEKONCAOKFG(CONEILLICCH.HMAFMFPMMAA);
		fix64 fix66 = fix64.MEKONCAOKFG(CONEILLICCH.PDJKLHDPGMC);
		fix64 mDLJCPCEJCM = fix64.MEKONCAOKFG(0);
		fix64 mDLJCPCEJCM2 = fix64.MEKONCAOKFG(0);
		if (fix64.DPCKPIFHMEG(fix64.MFNNACHANHK(DLGKCNPIMMD, fix64.MEKONCAOKFG(90)), fix64.MEKONCAOKFG(0)))
		{
			int num = DLGKCNPIMMD.MOKLNBFLMFP();
			num %= 360;
			if (num < -180)
			{
				num += 360;
			}
			else if (num > 180)
			{
				num -= 360;
			}
			switch (num)
			{
			case -180:
			case 180:
				mDLJCPCEJCM = fix64.MEKONCAOKFG(0);
				mDLJCPCEJCM2 = fix64.MEKONCAOKFG(-1);
				break;
			case 0:
				mDLJCPCEJCM = fix64.MEKONCAOKFG(0);
				mDLJCPCEJCM2 = fix64.MEKONCAOKFG(1);
				break;
			case 90:
				mDLJCPCEJCM = fix64.MEKONCAOKFG(1);
				mDLJCPCEJCM2 = fix64.MEKONCAOKFG(0);
				break;
			case -90:
				mDLJCPCEJCM = fix64.MEKONCAOKFG(-1);
				mDLJCPCEJCM2 = fix64.MEKONCAOKFG(0);
				break;
			}
		}
		else
		{
			fix64 fix67 = fix64.EPKDOJLJKKD(DLGKCNPIMMD, fix64.Deg2Rad);
			mDLJCPCEJCM = fix64.MEKONCAOKFG(CGEMHMDNGBH.GKIGLBAEGCI(fix67.AEGDKGKFIEC()));
			mDLJCPCEJCM2 = fix64.MEKONCAOKFG(CGEMHMDNGBH.EPKHNKHGELH(fix67.AEGDKGKFIEC()));
		}
		fix64 mDLJCPCEJCM3 = (fix64.FNCJFNAMCBH(BJCGOAHMIFP, fix64.MEKONCAOKFG(0)) ? fix64.PFGINIDOEPH(fix65, fix64.EPKDOJLJKKD(mDLJCPCEJCM, BJCGOAHMIFP)) : fix65);
		fix64 mDLJCPCEJCM4 = (fix64.FNCJFNAMCBH(BJCGOAHMIFP, fix64.MEKONCAOKFG(0)) ? fix64.PFGINIDOEPH(fix66, fix64.EPKDOJLJKKD(mDLJCPCEJCM2, BJCGOAHMIFP)) : fix66);
		fix64 mDLJCPCEJCM5 = fix64.PFGINIDOEPH(fix65, fix64.EPKDOJLJKKD(mDLJCPCEJCM, AJKFCPJPDHH));
		fix64 mDLJCPCEJCM6 = fix64.PFGINIDOEPH(fix66, fix64.EPKDOJLJKKD(mDLJCPCEJCM2, AJKFCPJPDHH));
		OLOIALPJELA[0] = fix64.PFGINIDOEPH(mDLJCPCEJCM3, fix64.EPKDOJLJKKD(mDLJCPCEJCM2, MCGMAMCGAFK));
		OLOIALPJELA[1] = fix64.LIPKFHHPDOF(mDLJCPCEJCM4, fix64.EPKDOJLJKKD(mDLJCPCEJCM, MCGMAMCGAFK));
		OLOIALPJELA[2] = fix64.LIPKFHHPDOF(mDLJCPCEJCM3, fix64.EPKDOJLJKKD(mDLJCPCEJCM2, MCGMAMCGAFK));
		OLOIALPJELA[3] = fix64.PFGINIDOEPH(mDLJCPCEJCM4, fix64.EPKDOJLJKKD(mDLJCPCEJCM, MCGMAMCGAFK));
		OLOIALPJELA[4] = fix64.LIPKFHHPDOF(mDLJCPCEJCM5, fix64.EPKDOJLJKKD(mDLJCPCEJCM2, MCGMAMCGAFK));
		OLOIALPJELA[5] = fix64.PFGINIDOEPH(mDLJCPCEJCM6, fix64.EPKDOJLJKKD(mDLJCPCEJCM, MCGMAMCGAFK));
		OLOIALPJELA[6] = fix64.PFGINIDOEPH(mDLJCPCEJCM5, fix64.EPKDOJLJKKD(mDLJCPCEJCM2, MCGMAMCGAFK));
		OLOIALPJELA[7] = fix64.LIPKFHHPDOF(mDLJCPCEJCM6, fix64.EPKDOJLJKKD(mDLJCPCEJCM, MCGMAMCGAFK));
		return OLOIALPJELA;
	}

	public static bool JLHIIMMOFEH(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC BBCKNKNFPCK, PFCALOHBMDJ ONPBCOBKFAG, PFCALOHBMDJ CGPKBOLDIDH, int MIEDEBMLGDC, Vector3 HDGFBKHLBFN)
	{
		if (EEADJGKIDCP == null)
		{
			EEADJGKIDCP = new List<NCNLJOAEJGK>(64);
		}
		NCNLJOAEJGK nCNLJOAEJGK = ONPBCOBKFAG.JCMPGFFGENB;
		NCNLJOAEJGK nCNLJOAEJGK2 = CGPKBOLDIDH.JCMPGFFGENB;
		MAAEMEEONAF(fixV3.MEKONCAOKFG(HDGFBKHLBFN), fixV3.MEKONCAOKFG(nCNLJOAEJGK2.DNDDFBCEICN), MCFCFONAKIL, EEADJGKIDCP);
		int num = nCNLJOAEJGK2.HMAFMFPMMAA - nCNLJOAEJGK.HMAFMFPMMAA;
		int num2 = nCNLJOAEJGK2.PDJKLHDPGMC - nCNLJOAEJGK.PDJKLHDPGMC;
		PHIKKEPADGA jHFANBOIACB = KOBEGALEFEO.MCDCBIMBGOG(num, num2);
		PHIKKEPADGA jHFANBOIACB2 = KOBEGALEFEO.MCDCBIMBGOG(-num, -num2);
		foreach (NCNLJOAEJGK item in EEADJGKIDCP)
		{
			if (BBCKNKNFPCK.PNHJJGEINKO(item.GPNEDNDNELJ, out var PDDNCBMGJHJ))
			{
				if (PDDNCBMGJHJ.MNODBJJNELH == MIEDEBMLGDC)
				{
					return true;
				}
				continue;
			}
			if (item.GPNEDNDNELJ == nCNLJOAEJGK.GPNEDNDNELJ)
			{
				if (BBCKNKNFPCK.KBIKDFPICMO(item.GPNEDNDNELJ, jHFANBOIACB, out var PDDNCBMGJHJ2) && PDDNCBMGJHJ2.MNODBJJNELH == MIEDEBMLGDC)
				{
					return true;
				}
				continue;
			}
			if (item.GPNEDNDNELJ == nCNLJOAEJGK2.GPNEDNDNELJ)
			{
				if (BBCKNKNFPCK.KBIKDFPICMO(item.GPNEDNDNELJ, jHFANBOIACB2, out var PDDNCBMGJHJ3) && PDDNCBMGJHJ3.MNODBJJNELH == MIEDEBMLGDC)
				{
					return true;
				}
				continue;
			}
			if (BBCKNKNFPCK.KBIKDFPICMO(item.GPNEDNDNELJ, jHFANBOIACB, out var PDDNCBMGJHJ4) && PDDNCBMGJHJ4.MNODBJJNELH == MIEDEBMLGDC)
			{
				return true;
			}
			if (BBCKNKNFPCK.KBIKDFPICMO(item.GPNEDNDNELJ, jHFANBOIACB2, out var PDDNCBMGJHJ5) && PDDNCBMGJHJ5.MNODBJJNELH == MIEDEBMLGDC)
			{
				return true;
			}
		}
		return false;
	}

	private static bool NIOEFBNLCLP(NCNLJOAEJGK OJDADIGHIED, NCNLJOAEJGK JJNEKNEBJLB, Vector3 ACCPPFCJFKG, fix64 HPAOEKPHOJO, fix64 BNMOKNLOMOF, fix64 FCIGPOKDBKK)
	{
		int num = JJNEKNEBJLB.HMAFMFPMMAA - OJDADIGHIED.HMAFMFPMMAA;
		int num2 = JJNEKNEBJLB.PDJKLHDPGMC - OJDADIGHIED.PDJKLHDPGMC;
		fix64 fix65 = fix64.MEKONCAOKFG(Math.Abs(num) + Math.Abs(num2));
		if (fix64.EADCAHOAADH(BNMOKNLOMOF, fix65) && fix64.EADCAHOAADH(fix65, HPAOEKPHOJO))
		{
			fix64 mDLJCPCEJCM = fix64.PFGINIDOEPH(fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(ACCPPFCJFKG.x), fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(num), fix65)), fix64.EPKDOJLJKKD(fix64.MEKONCAOKFG(ACCPPFCJFKG.z), fix64.NHLIFFEIEPA(fix64.MEKONCAOKFG(num2), fix65)));
			if (fix64.GJFPPBMKEJA(mDLJCPCEJCM, fix64.MEKONCAOKFG(-1)))
			{
				mDLJCPCEJCM = fix64.MEKONCAOKFG(-1);
			}
			if (fix64.FNCJFNAMCBH(mDLJCPCEJCM, fix64.MEKONCAOKFG(1)))
			{
				mDLJCPCEJCM = fix64.MEKONCAOKFG(1);
			}
			return fix64.EADCAHOAADH(fix64.NNEFKCJGPFH(mDLJCPCEJCM), FCIGPOKDBKK);
		}
		return false;
	}

	public static bool BNDHIBENFFF(HCEJBJJELAC IODBNOAGLBD, NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK FGKOBABLIJG)
	{
		if (FGKOBABLIJG == null)
		{
			return false;
		}
		int dKKKHIEKEHJ = FGKOBABLIJG.HMAFMFPMMAA - IMJEPJKHLDA.HMAFMFPMMAA;
		int pJPPNIJJLOC = FGKOBABLIJG.PDJKLHDPGMC - IMJEPJKHLDA.PDJKLHDPGMC;
		if (IODBNOAGLBD.KBIKDFPICMO(IMJEPJKHLDA.GPNEDNDNELJ, KNMFMFAFKLE(dKKKHIEKEHJ, pJPPNIJJLOC), out var _))
		{
			return true;
		}
		if (IMJEPJKHLDA.BEKHOLNEJPB == FGKOBABLIJG.BEKHOLNEJPB)
		{
			return IODBNOAGLBD.IELDPCDONIK(FGKOBABLIJG.GPNEDNDNELJ);
		}
		return FGKOBABLIJG.BEKHOLNEJPB;
	}

	public static void MIKCMHLJIHH(PJMCJFAEDFP MCFCFONAKIL, List<NCNLJOAEJGK> FNMKOGOHBDM, NCNLJOAEJGK OEKBDIEELED, fix64 AHGBJAMDBBA, int DLGKCNPIMMD, int KGHDBOMBPLE, int PKFAGOOKOLL = 0)
	{
		FNMKOGOHBDM.Clear();
		float pPOHPBNCOJC = fix64.EPKDOJLJKKD(AHGBJAMDBBA, fix64.MEKONCAOKFG(0.01745329f)).AEGDKGKFIEC();
		Vector3 aCCPPFCJFKG = new Vector3(CGEMHMDNGBH.GKIGLBAEGCI(pPOHPBNCOJC), 0f, CGEMHMDNGBH.EPKHNKHGELH(pPOHPBNCOJC));
		MIKCMHLJIHH(MCFCFONAKIL, FNMKOGOHBDM, OEKBDIEELED, aCCPPFCJFKG, DLGKCNPIMMD, KGHDBOMBPLE, PKFAGOOKOLL);
	}

	public static NCNLJOAEJGK NJPCENKBKBH(HCEJBJJELAC IODBNOAGLBD, PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK IMJEPJKHLDA, NCNLJOAEJGK IEELGIJIDAL)
	{
		if (IMJEPJKHLDA == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("CalculatePotentialAttackPoints source == null ");
			return null;
		}
		if (IEELGIJIDAL == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("CalculatePotentialAttackPoints target == null ");
			return null;
		}
		int num = IEELGIJIDAL.HMAFMFPMMAA - IMJEPJKHLDA.HMAFMFPMMAA;
		int num2 = IEELGIJIDAL.PDJKLHDPGMC - IMJEPJKHLDA.PDJKLHDPGMC;
		if (num != 0 && num2 != 0)
		{
			int num3 = Math.Abs(num);
			int num4 = Math.Abs(num2);
			if (num3 >= num4)
			{
				PHIKKEPADGA pHIKKEPADGA = ((num > 0) ? PHIKKEPADGA.eRight : PHIKKEPADGA.eLeft);
				EKCFANBOHEA eKCFANBOHEA = FJFPBNGMIDK.HAEOBEIODIK(IODBNOAGLBD, MCFCFONAKIL, IMJEPJKHLDA, pHIKKEPADGA);
				if (eKCFANBOHEA != null && eKCFANBOHEA.MAOAIACCANA)
				{
					PHIKKEPADGA pHIKKEPADGA2 = ((num2 > 0) ? PHIKKEPADGA.eUp : PHIKKEPADGA.eDown);
					if (FJFPBNGMIDK.GPJIJBOPNAK(IODBNOAGLBD, MCFCFONAKIL, IMJEPJKHLDA, eKCFANBOHEA, pHIKKEPADGA, pHIKKEPADGA2))
					{
						return MCFCFONAKIL.BOGCIJHBKPK(IMJEPJKHLDA, pHIKKEPADGA2);
					}
				}
			}
			if (num3 <= num4)
			{
				PHIKKEPADGA pHIKKEPADGA3 = ((num2 > 0) ? PHIKKEPADGA.eUp : PHIKKEPADGA.eDown);
				EKCFANBOHEA eKCFANBOHEA2 = FJFPBNGMIDK.HAEOBEIODIK(IODBNOAGLBD, MCFCFONAKIL, IMJEPJKHLDA, pHIKKEPADGA3);
				if (eKCFANBOHEA2 != null && eKCFANBOHEA2.MAOAIACCANA)
				{
					PHIKKEPADGA pHIKKEPADGA4 = ((num > 0) ? PHIKKEPADGA.eRight : PHIKKEPADGA.eLeft);
					if (FJFPBNGMIDK.GPJIJBOPNAK(IODBNOAGLBD, MCFCFONAKIL, IMJEPJKHLDA, eKCFANBOHEA2, pHIKKEPADGA3, pHIKKEPADGA4))
					{
						return MCFCFONAKIL.BOGCIJHBKPK(IMJEPJKHLDA, pHIKKEPADGA4);
					}
				}
			}
		}
		return null;
	}

	public static int MKPBIDFIDEH(int BGFDNEJJOMG, int FELJDGKNPPF, int PJGNGFOCMJI, int MGCLLMDKBCM)
	{
		int value = BGFDNEJJOMG - PJGNGFOCMJI;
		int value2 = FELJDGKNPPF - MGCLLMDKBCM;
		return Math.Abs(value) + Math.Abs(value2);
	}

	public static void BGKIDDDCIEH(PJMCJFAEDFP MCFCFONAKIL, ref List<NCNLJOAEJGK> FNMKOGOHBDM)
	{
		for (ushort num = MCFCFONAKIL.OCOKJBLDFFD; num <= MCFCFONAKIL.KCEBGBAJOJJ; num++)
		{
			for (ushort num2 = MCFCFONAKIL.BEMNKOPKJAG; num2 <= MCFCFONAKIL.AFLNLPINBHC; num2++)
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ(num, num2);
				if (MCFCFONAKIL.BJLHJLFKMMM(nCNLJOAEJGK))
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK);
				}
			}
		}
	}

	public static Vector3 EBBOFLCOKFP(Vector3 MJKKFAGFKPA)
	{
		return new Vector3(CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(IBODMENCKFG, fix64.MEKONCAOKFG(MJKKFAGFKPA.x))), MJKKFAGFKPA.y, CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(IBODMENCKFG, fix64.MEKONCAOKFG(MJKKFAGFKPA.z))));
	}

	public static void PNNIGEBDJIN(PJMCJFAEDFP MCFCFONAKIL, List<NCNLJOAEJGK> FNMKOGOHBDM, NCNLJOAEJGK CONEILLICCH, NCNLJOAEJGK OEKBDIEELED, int GCKEPJIKPIG, int ALIDHOKAOOP, in CNCNIMPHOAM.KIODIPANMDI FPPAAHBGDIC)
	{
		NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.EFNOKNLJFLE(FPPAAHBGDIC.OEBICOJMODN);
		fix64 dLGKCNPIMMD = fix64.MEKONCAOKFG(GLOHNDDICHG.JMMDHFCPKEK(Vector3.forward, nCNLJOAEJGK.FIKBKOKEOIB - CONEILLICCH.FIKBKOKEOIB));
		int lNDNIMKEEPG = CNCNIMPHOAM.OEMENINKCFL(dLGKCNPIMMD, CONEILLICCH, nCNLJOAEJGK) * 100;
		BHMPMIDHBBG(MCFCFONAKIL, FNMKOGOHBDM, CONEILLICCH, dLGKCNPIMMD, lNDNIMKEEPG, GCKEPJIKPIG, ALIDHOKAOOP);
		List<NCNLJOAEJGK> list = global::CBJBMMNFNCJ<List<NCNLJOAEJGK>>.BPNNBLKPKGL();
		global::PPJPCMMKKCL<uint> pPJPCMMKKCL = global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.BPNNBLKPKGL();
		fix64 dLGKCNPIMMD2 = fix64.MEKONCAOKFG(GLOHNDDICHG.JMMDHFCPKEK(Vector3.forward, OEKBDIEELED.FIKBKOKEOIB - nCNLJOAEJGK.FIKBKOKEOIB));
		int lNDNIMKEEPG2 = CNCNIMPHOAM.OEMENINKCFL(dLGKCNPIMMD2, nCNLJOAEJGK, OEKBDIEELED) * 100;
		BHMPMIDHBBG(MCFCFONAKIL, list, nCNLJOAEJGK, dLGKCNPIMMD2, lNDNIMKEEPG2, GCKEPJIKPIG, ALIDHOKAOOP);
		foreach (NCNLJOAEJGK item in FNMKOGOHBDM)
		{
			pPJPCMMKKCL.Add(item.GPNEDNDNELJ);
		}
		foreach (NCNLJOAEJGK item2 in list)
		{
			if (pPJPCMMKKCL.Add(item2.GPNEDNDNELJ))
			{
				FNMKOGOHBDM.Add(item2);
			}
		}
		JNIOMFNJBID.EJCOJJOOHFG(list);
		JNIOMFNJBID.EJCOJJOOHFG(pPJPCMMKKCL);
	}

	public static bool PJLCJGBJIFC(PJMCJFAEDFP MCFCFONAKIL, PFCALOHBMDJ IMJEPJKHLDA, PFCALOHBMDJ IEELGIJIDAL, HOOKCBGHHLC.MBGFNIEAKDI BIDNAEFCIMO)
	{
		return PJLCJGBJIFC(MCFCFONAKIL, IMJEPJKHLDA, IEELGIJIDAL, BIDNAEFCIMO, IMJEPJKHLDA.JCMPGFFGENB.DNDDFBCEICN);
	}

	public static bool MPFBELIPKKG(NCNLJOAEJGK OJDADIGHIED, NCNLJOAEJGK JJNEKNEBJLB, int CLFLLLIPCFD, int DAEPLFKAMAP)
	{
		int hCJBHNCMKJE = CGEMHMDNGBH.BBENFCPEDII((float)DAEPLFKAMAP * 0.01f * 0.5f) - 1;
		int nHAJJINAAJP = CGEMHMDNGBH.BBENFCPEDII((float)CLFLLLIPCFD * 0.01f * 0.5f) - 1;
		return IOFHJDPEDDL(OJDADIGHIED, JJNEKNEBJLB, nHAJJINAAJP, hCJBHNCMKJE);
	}

	public static void NINKFIMEOKB(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK OEKBDIEELED, List<NCNLJOAEJGK> FNMKOGOHBDM, int GKBBNDLKBID, int JHIKIJJLLOP = 0)
	{
		FNMKOGOHBDM.Clear();
		if (JHIKIJJLLOP < 0 || GKBBNDLKBID <= 0 || JHIKIJJLLOP >= GKBBNDLKBID)
		{
			NKPCJIMOOLG.HCACLDKOOCC("异常输入 maxSize ={0} ,minSize = {1}", GKBBNDLKBID, JHIKIJJLLOP);
			return;
		}
		int hCJBHNCMKJE = CGEMHMDNGBH.BBENFCPEDII((float)JHIKIJJLLOP * 0.01f * 0.5f) - 1;
		int num = CGEMHMDNGBH.BBENFCPEDII((float)GKBBNDLKBID * 0.01f * 0.5f) - 1;
		int num2 = CGEMHMDNGBH.ECFJNJHLJDG(OEKBDIEELED.HMAFMFPMMAA - num, MCFCFONAKIL.OCOKJBLDFFD);
		int num3 = CGEMHMDNGBH.ECFJNJHLJDG(OEKBDIEELED.PDJKLHDPGMC - num, MCFCFONAKIL.BEMNKOPKJAG);
		int num4 = CGEMHMDNGBH.OLCCKIFEKOG(OEKBDIEELED.HMAFMFPMMAA + num, MCFCFONAKIL.KCEBGBAJOJJ);
		int num5 = CGEMHMDNGBH.OLCCKIFEKOG(OEKBDIEELED.PDJKLHDPGMC + num, MCFCFONAKIL.AFLNLPINBHC);
		for (int i = num2; i <= num4; i++)
		{
			for (int j = num3; j <= num5; j++)
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)i, (ushort)j);
				if (nCNLJOAEJGK != null && IOFHJDPEDDL(OEKBDIEELED, nCNLJOAEJGK, num, hCJBHNCMKJE))
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK);
				}
			}
		}
	}

	public static ushort PNLPOAPCPPF(uint HBHJPAJAFIH)
	{
		return (ushort)((HBHJPAJAFIH & 0xFFFF0000u) >> 16);
	}

	public static void BHMPMIDHBBG(PJMCJFAEDFP MCFCFONAKIL, List<NCNLJOAEJGK> FNMKOGOHBDM, NCNLJOAEJGK CONEILLICCH, fix64 DLGKCNPIMMD, int LNDNIMKEEPG, int GCKEPJIKPIG, int HDHMIBIFLHH)
	{
		FNMKOGOHBDM.Clear();
		if (GCKEPJIKPIG > LNDNIMKEEPG || LNDNIMKEEPG <= 0)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"异常输入 maxLength ={LNDNIMKEEPG} ,minLength = {GCKEPJIKPIG}");
			return;
		}
		fix64 aJKFCPJPDHH = fix64.MEKONCAOKFG((float)LNDNIMKEEPG * 0.01f);
		fix64 bJCGOAHMIFP = fix64.MEKONCAOKFG((float)GCKEPJIKPIG * 0.01f);
		fix64 mCGMAMCGAFK = fix64.MEKONCAOKFG((float)HDHMIBIFLHH * 0.01f);
		fix64[] array = FKFGHCCJGKN(CONEILLICCH, DLGKCNPIMMD, aJKFCPJPDHH, bJCGOAHMIFP, mCGMAMCGAFK);
		fix64 fix65 = array[0];
		fix64 fix66 = fix65;
		fix64 fix67 = array[1];
		fix64 fix68 = fix67;
		for (int i = 1; i < 4; i++)
		{
			fix64 fix69 = array[i * 2];
			if (fix64.GJFPPBMKEJA(fix69, fix65))
			{
				fix65 = fix69;
			}
			if (fix64.FNCJFNAMCBH(fix69, fix66))
			{
				fix66 = fix69;
			}
			fix64 fix70 = array[i * 2 + 1];
			if (fix64.GJFPPBMKEJA(fix70, fix67))
			{
				fix67 = fix70;
			}
			if (fix64.FNCJFNAMCBH(fix70, fix68))
			{
				fix68 = fix70;
			}
		}
		int num = CGEMHMDNGBH.ECFJNJHLJDG(fix64.MLFAJAPNCIG(fix65).MOKLNBFLMFP(), MCFCFONAKIL.OCOKJBLDFFD);
		int num2 = CGEMHMDNGBH.ECFJNJHLJDG(fix64.MLFAJAPNCIG(fix67).MOKLNBFLMFP(), MCFCFONAKIL.BEMNKOPKJAG);
		int num3 = CGEMHMDNGBH.OLCCKIFEKOG(fix64.BJOMNPPFKNI(fix66), MCFCFONAKIL.KCEBGBAJOJJ);
		int num4 = CGEMHMDNGBH.OLCCKIFEKOG(fix64.BJOMNPPFKNI(fix68), MCFCFONAKIL.AFLNLPINBHC);
		for (int j = num; j <= num3; j++)
		{
			for (int k = num2; k <= num4; k++)
			{
				NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)j, (ushort)k);
				if (nCNLJOAEJGK != null && HIOOBCPCLOH(fix64.MEKONCAOKFG(nCNLJOAEJGK.HMAFMFPMMAA), fix64.MEKONCAOKFG(nCNLJOAEJGK.PDJKLHDPGMC), array))
				{
					FNMKOGOHBDM.Add(nCNLJOAEJGK);
				}
			}
		}
	}

	public static void OBCDBHEOIGG(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK EPDAFDOFMNA, uint MICLJJNHJEA, List<uint> HBDKKFGMGKK, bool BFGDPOMINEG = true)
	{
		JEAJHAHLLEI(MCFCFONAKIL, EPDAFDOFMNA, MICLJJNHJEA, null, HBDKKFGMGKK, BFGDPOMINEG);
	}

	public static void OJDPIMFDAKD(PJMCJFAEDFP MCFCFONAKIL, ref List<NCNLJOAEJGK> PLDNADKNAIA, uint OEKBDIEELED, uint KKLLNAOJDIL)
	{
		ushort num = PNLPOAPCPPF(OEKBDIEELED);
		ushort num2 = MGPCLHCKCHA(OEKBDIEELED);
		for (int i = (int)(0 - KKLLNAOJDIL); i <= KKLLNAOJDIL; i++)
		{
			ushort fABHKIENPEK = (ushort)(num + i);
			ushort lMBGELDDLDF = (ushort)(num2 + i);
			NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ(fABHKIENPEK, num2);
			if (MCFCFONAKIL.BJLHJLFKMMM(nCNLJOAEJGK) && !PLDNADKNAIA.Contains(nCNLJOAEJGK))
			{
				PLDNADKNAIA.Add(nCNLJOAEJGK);
			}
			NCNLJOAEJGK nCNLJOAEJGK2 = MCFCFONAKIL.KOABAJHAPNJ(num, lMBGELDDLDF);
			if (MCFCFONAKIL.BJLHJLFKMMM(nCNLJOAEJGK2) && !PLDNADKNAIA.Contains(nCNLJOAEJGK2))
			{
				PLDNADKNAIA.Add(nCNLJOAEJGK2);
			}
		}
	}

	private static bool IOFHJDPEDDL(NCNLJOAEJGK OJDADIGHIED, NCNLJOAEJGK JJNEKNEBJLB, int NHAJJINAAJP, int HCJBHNCMKJE)
	{
		int num = Math.Abs(JJNEKNEBJLB.HMAFMFPMMAA - OJDADIGHIED.HMAFMFPMMAA);
		int num2 = Math.Abs(JJNEKNEBJLB.PDJKLHDPGMC - OJDADIGHIED.PDJKLHDPGMC);
		if (num >= HCJBHNCMKJE || num2 >= HCJBHNCMKJE)
		{
			if (num <= NHAJJINAAJP)
			{
				return num2 <= NHAJJINAAJP;
			}
			return false;
		}
		return false;
	}

	public static bool JLHIIMMOFEH(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC BBCKNKNFPCK, PFCALOHBMDJ IMJEPJKHLDA, PFCALOHBMDJ IEELGIJIDAL, int MIEDEBMLGDC)
	{
		return JLHIIMMOFEH(MCFCFONAKIL, BBCKNKNFPCK, IMJEPJKHLDA, IEELGIJIDAL, MIEDEBMLGDC, IMJEPJKHLDA.JCMPGFFGENB.DNDDFBCEICN);
	}

	public static void CMPCGEIOPKE(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, BGNNJEKBEJL OLHBNJPIPKA, BFEBHFECLJD IEELGIJIDAL, List<uint> JDOFOPPCLDE, NLFNBAOCONH HBBEPEKGPBH)
	{
		uint dAEOFHFNLCE = IEELGIJIDAL.AENAHKGIEBP;
		int oPGGAKHEHLP = ADKLOMPNHEF((int)IEELGIJIDAL.AENAHKGIEBP);
		global::PPJPCMMKKCL<uint> pPJPCMMKKCL = global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.BPNNBLKPKGL();
		pPJPCMMKKCL.Clear();
		uint num = (uint)Math.Max(HBBEPEKGPBH.KCEBGBAJOJJ - HBBEPEKGPBH.OCOKJBLDFFD, HBBEPEKGPBH.AFLNLPINBHC - HBBEPEKGPBH.BEMNKOPKJAG);
		int num2 = ADKLOMPNHEF((int)IEELGIJIDAL.AENAHKGIEBP) + ADKLOMPNHEF((int)dAEOFHFNLCE) - 1;
		while (JDOFOPPCLDE.Count == 0 && num2 <= num)
		{
			PIENAFFNOOI(MCFCFONAKIL, IODBNOAGLBD, OLHBNJPIPKA, oPGGAKHEHLP, num2++, IEELGIJIDAL.BHHDFGNPJGE, pPJPCMMKKCL, JDOFOPPCLDE, IEELGIJIDAL.AENAHKGIEBP);
		}
		CNCNIMPHOAM.DHFDOOANLNM(MCFCFONAKIL, JDOFOPPCLDE, IEELGIJIDAL.BHHDFGNPJGE.GPNEDNDNELJ);
		global::CBJBMMNFNCJ<global::PPJPCMMKKCL<uint>>.ReleaseGlobal(pPJPCMMKKCL);
	}

	public static bool BMKCDAOFIFF(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK CONEILLICCH, NCNLJOAEJGK JCECOLIPJCB, List<NCNLJOAEJGK> LJOKKHADJFE)
	{
		LJOKKHADJFE.Clear();
		if (object.Equals(CONEILLICCH, JCECOLIPJCB))
		{
			return false;
		}
		MAAEMEEONAF(MCFCFONAKIL, CONEILLICCH, JCECOLIPJCB, LJOKKHADJFE);
		return true;
	}

	public static bool CCDOLGJLOAL(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK OJDADIGHIED, NCNLJOAEJGK JJNEKNEBJLB, NCNLJOAEJGK OEKBDIEELED)
	{
		if (OANECDJKOCI == null)
		{
			OANECDJKOCI = new FDEPPEFPLFM();
		}
		fix64 aCCPPFCJFKG = fix64.MEKONCAOKFG(0);
		int num = 0;
		if (OEKBDIEELED.PDJKLHDPGMC - OJDADIGHIED.PDJKLHDPGMC > 0)
		{
			num = OEKBDIEELED.PDJKLHDPGMC - OJDADIGHIED.PDJKLHDPGMC;
		}
		else if (OEKBDIEELED.PDJKLHDPGMC - OJDADIGHIED.PDJKLHDPGMC < 0)
		{
			aCCPPFCJFKG = fix64.MEKONCAOKFG(180);
			num = OJDADIGHIED.PDJKLHDPGMC - OEKBDIEELED.PDJKLHDPGMC;
		}
		else if (OEKBDIEELED.HMAFMFPMMAA - OJDADIGHIED.HMAFMFPMMAA > 0)
		{
			aCCPPFCJFKG = fix64.MEKONCAOKFG(90);
			num = OEKBDIEELED.HMAFMFPMMAA - OJDADIGHIED.HMAFMFPMMAA;
		}
		else if (OEKBDIEELED.HMAFMFPMMAA - OJDADIGHIED.HMAFMFPMMAA < 0)
		{
			aCCPPFCJFKG = fix64.MEKONCAOKFG(-90);
			num = OJDADIGHIED.HMAFMFPMMAA - OEKBDIEELED.HMAFMFPMMAA;
		}
		List<NCNLJOAEJGK> list = OANECDJKOCI.CGFDKEIEMGD(MCFCFONAKIL, OJDADIGHIED, aCCPPFCJFKG, num * 100, 0, 0);
		bool result = false;
		foreach (NCNLJOAEJGK item in list)
		{
			if (item.GPNEDNDNELJ == JJNEKNEBJLB.GPNEDNDNELJ)
			{
				result = true;
				break;
			}
		}
		list.Clear();
		return result;
	}

	internal static uint KOGIKCFGAHB(PJMCJFAEDFP MCFCFONAKIL, HCEJBJJELAC IODBNOAGLBD, CCNHLBBPHCM OLHBNJPIPKA, FHFLFCAJMLJ NCEHEEBKMBB, NCNLJOAEJGK AHPBDLGGLLM, uint GNLLDGGGEAG, uint DAEOFHFNLCE, int MOOIAKONNFG = 10, OFFINOLAEML FKPODLGHLCF = OFFINOLAEML.Nearest, CNDDGIHAIKA BELBFACBIAH = null, bool JOCEKNIGECB = true)
	{
		switch (FKPODLGHLCF)
		{
		case OFFINOLAEML.Nearest:
		{
			int m = 0;
			HashSet<uint> hashSet2 = new HashSet<uint>();
			int num6 = 0;
			List<uint> list3 = new List<uint>();
			for (; m <= MOOIAKONNFG; m++)
			{
				for (int n = AHPBDLGGLLM.HMAFMFPMMAA - m; n <= AHPBDLGGLLM.HMAFMFPMMAA + m; n++)
				{
					for (int num7 = AHPBDLGGLLM.PDJKLHDPGMC - m; num7 < AHPBDLGGLLM.PDJKLHDPGMC + m; num7++)
					{
						NCNLJOAEJGK nCNLJOAEJGK3 = MCFCFONAKIL.KOABAJHAPNJ((ushort)n, (ushort)num7);
						if (!object.Equals(nCNLJOAEJGK3, AHPBDLGGLLM) && hashSet2.Add(nCNLJOAEJGK3.GPNEDNDNELJ))
						{
							if (!CFNJLIMNCBI(AHPBDLGGLLM, nCNLJOAEJGK3, m * 100, 0))
							{
								hashSet2.Remove(nCNLJOAEJGK3.GPNEDNDNELJ);
							}
							else if (KMIJGCGBBHB(MCFCFONAKIL, IODBNOAGLBD, OLHBNJPIPKA, nCNLJOAEJGK3, DAEOFHFNLCE, JOCEKNIGECB) && !HPGAMIMJFIP(NCEHEEBKMBB, nCNLJOAEJGK3, GNLLDGGGEAG))
							{
								num6++;
								list3.Add(nCNLJOAEJGK3.GPNEDNDNELJ);
							}
						}
					}
				}
				int num8 = BELBFACBIAH.CFAGEAGKLIM(9).MCHDLFOLIFB(0, num6);
				if (list3.Count > num8)
				{
					return list3.ElementAt(num8);
				}
				num6 = 0;
				list3.Clear();
			}
			break;
		}
		case OFFINOLAEML.Furthest:
		{
			int num3 = MOOIAKONNFG;
			HashSet<uint> hashSet = new HashSet<uint>();
			int num4 = 0;
			List<uint> list2 = new List<uint>();
			while (num3 >= 0)
			{
				for (int k = AHPBDLGGLLM.HMAFMFPMMAA - num3; k <= AHPBDLGGLLM.HMAFMFPMMAA + num3; k++)
				{
					for (int l = AHPBDLGGLLM.PDJKLHDPGMC - num3; l < AHPBDLGGLLM.PDJKLHDPGMC + num3; l++)
					{
						if (k <= AHPBDLGGLLM.HMAFMFPMMAA - num3 || k >= AHPBDLGGLLM.HMAFMFPMMAA + num3 || l <= AHPBDLGGLLM.PDJKLHDPGMC - num3 || l >= AHPBDLGGLLM.PDJKLHDPGMC + num3)
						{
							NCNLJOAEJGK nCNLJOAEJGK2 = MCFCFONAKIL.KOABAJHAPNJ((ushort)k, (ushort)l);
							if (!object.Equals(nCNLJOAEJGK2, AHPBDLGGLLM) && hashSet.Add(nCNLJOAEJGK2.GPNEDNDNELJ) && CFNJLIMNCBI(AHPBDLGGLLM, nCNLJOAEJGK2, num3 * 100, 0) && KMIJGCGBBHB(MCFCFONAKIL, IODBNOAGLBD, OLHBNJPIPKA, nCNLJOAEJGK2, DAEOFHFNLCE, JOCEKNIGECB) && !HPGAMIMJFIP(NCEHEEBKMBB, nCNLJOAEJGK2, GNLLDGGGEAG))
							{
								num4++;
								list2.Add(nCNLJOAEJGK2.GPNEDNDNELJ);
							}
						}
					}
				}
				int num5 = BELBFACBIAH.CFAGEAGKLIM(10).MCHDLFOLIFB(0, num4);
				if (list2.Count > num5)
				{
					return list2.ElementAt(num5);
				}
				num4 = 0;
				list2.Clear();
				num3--;
			}
			break;
		}
		default:
		{
			int num = 0;
			List<uint> list = new List<uint>();
			for (int i = AHPBDLGGLLM.HMAFMFPMMAA - MOOIAKONNFG; i <= AHPBDLGGLLM.HMAFMFPMMAA + MOOIAKONNFG; i++)
			{
				for (int j = AHPBDLGGLLM.PDJKLHDPGMC - MOOIAKONNFG; j <= AHPBDLGGLLM.PDJKLHDPGMC + MOOIAKONNFG; j++)
				{
					NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.KOABAJHAPNJ((ushort)i, (ushort)j);
					if (CFNJLIMNCBI(AHPBDLGGLLM, nCNLJOAEJGK, MOOIAKONNFG * 100, 0) && KMIJGCGBBHB(MCFCFONAKIL, IODBNOAGLBD, OLHBNJPIPKA, nCNLJOAEJGK, DAEOFHFNLCE, JOCEKNIGECB) && !list.Contains(nCNLJOAEJGK.GPNEDNDNELJ) && !HPGAMIMJFIP(NCEHEEBKMBB, nCNLJOAEJGK, GNLLDGGGEAG))
					{
						list.Add(nCNLJOAEJGK.GPNEDNDNELJ);
						num++;
					}
				}
			}
			int num2 = BELBFACBIAH.CFAGEAGKLIM(11).MCHDLFOLIFB(0, num);
			if (list.Count > num2)
			{
				return list.ElementAt(num2);
			}
			return 0u;
		}
		}
		NKPCJIMOOLG.HCACLDKOOCC($"无法获取召唤物出生点！grid_id ={AHPBDLGGLLM.GPNEDNDNELJ} occupySize = {DAEOFHFNLCE}");
		return 0u;
	}

	public static ushort MGPCLHCKCHA(uint HBHJPAJAFIH)
	{
		return (ushort)(HBHJPAJAFIH & 0xFFFF);
	}

	public static bool JFFKNHHOCHK(PJMCJFAEDFP MCFCFONAKIL, NCNLJOAEJGK CONEILLICCH, NCNLJOAEJGK JJNEKNEBJLB, NCNLJOAEJGK IEELGIJIDAL, int GCKEPJIKPIG, int HDHMIBIFLHH, in CNCNIMPHOAM.KIODIPANMDI FPPAAHBGDIC)
	{
		NCNLJOAEJGK nCNLJOAEJGK = MCFCFONAKIL.EFNOKNLJFLE(FPPAAHBGDIC.OEBICOJMODN);
		fix64 dLGKCNPIMMD = fix64.MEKONCAOKFG(GLOHNDDICHG.JMMDHFCPKEK(Vector3.forward, nCNLJOAEJGK.FIKBKOKEOIB - CONEILLICCH.FIKBKOKEOIB));
		int lNDNIMKEEPG = CNCNIMPHOAM.OEMENINKCFL(dLGKCNPIMMD, CONEILLICCH, nCNLJOAEJGK) * 100;
		if (GNEPPLGAMAA(CONEILLICCH, JJNEKNEBJLB, dLGKCNPIMMD, lNDNIMKEEPG, GCKEPJIKPIG, HDHMIBIFLHH))
		{
			return true;
		}
		fix64 dLGKCNPIMMD2 = fix64.MEKONCAOKFG(GLOHNDDICHG.JMMDHFCPKEK(Vector3.forward, IEELGIJIDAL.FIKBKOKEOIB - nCNLJOAEJGK.FIKBKOKEOIB));
		int num = CNCNIMPHOAM.OEMENINKCFL(dLGKCNPIMMD2, nCNLJOAEJGK, IEELGIJIDAL) * 100;
		num *= 100;
		return GNEPPLGAMAA(nCNLJOAEJGK, JJNEKNEBJLB, dLGKCNPIMMD2, num, GCKEPJIKPIG, HDHMIBIFLHH);
	}
}
