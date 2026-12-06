using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using UnityEngine;

public class MJDGGFCLNLM : HCMEGELGGDA, HPHKNEEAIHA
{
	[CompilerGenerated]
	private KIGIFPPMDJM DJODMGJDNBJ__BackingField;

	[CompilerGenerated]
	private HHKDFLPHHAJ FIEHAEPBPBM__BackingField;

	[CompilerGenerated]
	private bool LGDAFKKFHFM__BackingField;

	[CompilerGenerated]
	private int KFPMJBDLGMF__BackingField;

	[CompilerGenerated]
	private long NJCMEFMHFAA__BackingField;

	[CompilerGenerated]
	private int GPGEOMGMJBO__BackingField;

	[CompilerGenerated]
	private uint GHNABMBPCGI__BackingField;

	[CompilerGenerated]
	private uint DIPNLCDEDGF__BackingField;

	public KIGIFPPMDJM LCJGEJKPIFD
	{
		[CompilerGenerated]
		get
		{
			return DJODMGJDNBJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DJODMGJDNBJ__BackingField = value;
		}
	}

	public HHKDFLPHHAJ HHKDFLPHHAJ
	{
		[CompilerGenerated]
		get
		{
			return FIEHAEPBPBM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FIEHAEPBPBM__BackingField = value;
		}
	}

	public bool EJEIOJLGPKF
	{
		[CompilerGenerated]
		get
		{
			return LGDAFKKFHFM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LGDAFKKFHFM__BackingField = value;
		}
	}

	public int DEGIHLKPONG
	{
		[CompilerGenerated]
		get
		{
			return KFPMJBDLGMF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KFPMJBDLGMF__BackingField = value;
		}
	}

	public long NKADKGAMLLJ
	{
		[CompilerGenerated]
		get
		{
			return NJCMEFMHFAA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NJCMEFMHFAA__BackingField = value;
		}
	}

	public override uint GEHDGIPELJC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override bool JMOLKKOFLPL => LCJGEJKPIFD.LLHOLOLDGHL == 3;

	public override uint FHLLOFEAJDN => LCJGEJKPIFD.PJMIJMENMEB;

	public override uint HJAMBANEMFE
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override uint FFBPLOIDHDG
	{
		get
		{
			if (LCJGEJKPIFD != null)
			{
				return LCJGEJKPIFD.BJHIGAPDGBP;
			}
			return 0u;
		}
	}

	public override bool MLAHCNOFMJH => LCJGEJKPIFD.AGGDHEEDEEB;

	public int LCDEHPKFBKJ
	{
		[CompilerGenerated]
		get
		{
			return GPGEOMGMJBO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GPGEOMGMJBO__BackingField = value;
		}
	}

	public uint EJNJEKKMDMC
	{
		[CompilerGenerated]
		get
		{
			return GHNABMBPCGI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GHNABMBPCGI__BackingField = value;
		}
	}

	public uint MGHHIKEPMBM
	{
		[CompilerGenerated]
		get
		{
			return DIPNLCDEDGF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DIPNLCDEDGF__BackingField = value;
		}
	}

	private void DGMFPPGNJML(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (OPBFJDLPIAP)
		{
			Singleton<JOLKMJMIHOP>.Instance.PJBAMEOFOIJ(GPNEDNDNELJ, BCPDEKKLGDE.FAMJHILFHOJ.Normal);
		}
	}

	private bool LNHEHAEJPAB(NCNLJOAEJGK IMJEPJKHLDA, List<uint> JDOFOPPCLDE, int HLKKMCDAIEN)
	{
		if (JDOFOPPCLDE == null)
		{
			return false;
		}
		foreach (uint item in JDOFOPPCLDE)
		{
			NCNLJOAEJGK kCMEBKDDDDO = NLFNBAOCONH.EFNOKNLJFLE(item);
			if (OEOECJDKKGM.GMLEDLBNMCH(IMJEPJKHLDA, kCMEBKDDDDO, fix64.MEKONCAOKFG((float)HLKKMCDAIEN * 0.01f), fix64.MEKONCAOKFG(0)))
			{
				return true;
			}
		}
		return false;
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		IMGJCKONECM.DBKDFKOEEIF.RemoveListener(101166u, PFKFJBKCDML);
		IMGJCKONECM.DBKDFKOEEIF.RemoveListener(101179u, DGMFPPGNJML);
		IMGJCKONECM.DBKDFKOEEIF.RemoveListener(101212u, PFKFJBKCDML);
	}

	public void LKICKMJOJCG(BCPDEKKLGDE.FAMJHILFHOJ MIKBOCGBNAJ)
	{
		if (Singleton<JOLKMJMIHOP>.Instance.FGELJCKIMOM(GPNEDNDNELJ) == null || Singleton<JOLKMJMIHOP>.Instance.FGELJCKIMOM(GPNEDNDNELJ).JJJALFFELEN() == MIKBOCGBNAJ)
		{
			return;
		}
		foreach (long item in IMGJCKONECM.DKOAFMOOAJI.NHDJJBNMKBM(MBKFGKEGDKO))
		{
			Singleton<JOLKMJMIHOP>.Instance.PJBAMEOFOIJ(item, MIKBOCGBNAJ);
		}
	}

	private void PFKFJBKCDML(DNJBEJGCEKM IHIJNGMLPPK)
	{
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		list.Clear();
		if (IHIJNGMLPPK.PGLIFEADPLM is uint item)
		{
			list.Add(item);
		}
		else if (IHIJNGMLPPK.PGLIFEADPLM is List<uint> collection)
		{
			list.AddRange(collection);
		}
		GEDOJPFMCMG gEDOJPFMCMG = IHIJNGMLPPK.NGKDJOAJPGD as GEDOJPFMCMG;
		bool flag = false;
		if (gEDOJPFMCMG != null)
		{
			if (gEDOJPFMCMG is HPHKNEEAIHA hPHKNEEAIHA && hPHKNEEAIHA.HHKDFLPHHAJ.LMBLGKEEBBH)
			{
				return;
			}
			if (gEDOJPFMCMG.BPILEHJOEJO)
			{
				flag = !Singleton<OGNDAJIEOHA>.Instance.JPFEGKINDPE(gEDOJPFMCMG.GPNEDNDNELJ);
			}
		}
		if (FEIGEFKHBMM.KNHLHBEEDKK(HPMLIOLJFFH, StageSide.Player1))
		{
			return;
		}
		if (OPBFJDLPIAP)
		{
			if (LNHEHAEJPAB(BHHDFGNPJGE, list, LCDEHPKFBKJ) && !flag)
			{
				LKICKMJOJCG(BCPDEKKLGDE.FAMJHILFHOJ.Alarm);
			}
			else
			{
				IReadOnlyList<long> readOnlyList = IMGJCKONECM.DKOAFMOOAJI.NHDJJBNMKBM(MBKFGKEGDKO);
				foreach (long item2 in readOnlyList)
				{
					MJDGGFCLNLM mJDGGFCLNLM = (MJDGGFCLNLM)IMGJCKONECM.DKOAFMOOAJI.EPNMLFLMPJF(item2);
					if (LNHEHAEJPAB(mJDGGFCLNLM.BHHDFGNPJGE, list, mJDGGFCLNLM.LCDEHPKFBKJ) && !flag)
					{
						return;
					}
				}
				foreach (long item3 in readOnlyList)
				{
					Singleton<JOLKMJMIHOP>.Instance.PJBAMEOFOIJ(item3, BCPDEKKLGDE.FAMJHILFHOJ.Normal);
				}
			}
		}
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
	}

	public override void DCLAJKEOCMC(Vector3 DLMLEODJMLE, Vector3 FJIPLBGLBBG)
	{
		base.DCLAJKEOCMC(DLMLEODJMLE, FJIPLBGLBBG);
		if (LCJGEJKPIFD.GBHMFPANEKO)
		{
			OJJIHPLEFLM(AEMIODFJKKJ.BMPKMJAHGJB + FJIPLBGLBBG, 1f);
		}
		else
		{
			Debug.LogWarning("logic_direction is false!");
		}
	}

	public MJDGGFCLNLM(MLGCBFDMNPA LBAGFFMFJLC, GJFCLNLAPOK AELKCIIBIFL, FEEBKCEFLHH EIGDNKPHKAF)
		: base(LBAGFFMFJLC, AELKCIIBIFL.JEIHABHDHOH.EMELMHEJHPF, EIGDNKPHKAF)
	{
		LCJGEJKPIFD = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(AELKCIIBIFL.JEIHABHDHOH.EMELMHEJHPF.FDGBMNHFJAL);
		AENAHKGIEBP = LCJGEJKPIFD.AENAHKGIEBP;
		FEFOOLPNOHD fEFOOLPNOHD = (FEFOOLPNOHD)(HHKDFLPHHAJ = new FEFOOLPNOHD());
		HHKDFLPHHAJ.PKBKGFGNFBL(LCJGEJKPIFD, AELKCIIBIFL.JEIHABHDHOH.EMELMHEJHPF.CBLHHMLLKCE);
		fEFOOLPNOHD.DHBJGOICGOG(AELKCIIBIFL.HMBAIKJEIPK);
		EJEIOJLGPKF = AELKCIIBIFL.EJEIOJLGPKF;
		DEGIHLKPONG = AELKCIIBIFL.JEIHABHDHOH.DEGIHLKPONG;
		NKADKGAMLLJ = AELKCIIBIFL.NKADKGAMLLJ;
		MBKFGKEGDKO = AELKCIIBIFL.JEIHABHDHOH.MBKFGKEGDKO;
		LCDEHPKFBKJ = AELKCIIBIFL.EOJEDEBMOLB;
		OPBFJDLPIAP = AELKCIIBIFL.OAEPHCKLCKE;
		MCGAGLHLLPG = LCJGEJKPIFD.IHCHOJFOAAJ;
		MPFHIJHNEIP = LCJGEJKPIFD.MPFHIJHNEIP;
		OMPGGEAPCHA = (ANGFNEBMJNJ)AELKCIIBIFL.JEIHABHDHOH.OMPGGEAPCHA;
		MIEPEBJGECJ.HEAKDELLBPK = JPKBLHJDOAI.MEKONCAOKFG(LCJGEJKPIFD.MOLMKCBPIAH);
		MIEPEBJGECJ.HGNGACCPDEC = AELKCIIBIFL.JEIHABHDHOH.HGNGACCPDEC;
		MIEPEBJGECJ.LPONIGMCBGN = LCJGEJKPIFD.NLICOIEBJDC;
		MIEPEBJGECJ.NMNNDHHFFIC = (LCJGEJKPIFD.OMBMBNHHFID() ? "Avatar" : "Monster");
		MIEPEBJGECJ.BFBADFOJAOI = LCJGEJKPIFD.NBAJHIOHHID;
		MJKKDIJGFNA = (PNPHCOMDJDL)LCJGEJKPIFD.NGEHLFJDLCG;
		HOEMCOPCBLP = LCJGEJKPIFD.AHDNEPGHKBH;
		JJFJOECBHPM = LCJGEJKPIFD.JJFJOECBHPM;
		MGHHIKEPMBM = AELKCIIBIFL.JEIHABHDHOH.MGHHIKEPMBM;
		if (MGHHIKEPMBM != 0)
		{
			HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(MGHHIKEPMBM);
			GOOJKACKHMK = ((dataById != null) ? new HGMCBKNLAEM(dataById.FBCJAAKEGHB, dataById.PHBCGJMFMLO) : new HGMCBKNLAEM(0u));
		}
		else
		{
			GOOJKACKHMK = new HGMCBKNLAEM(0u);
		}
		NLNIOFKGBOH = AELKCIIBIFL.JEIHABHDHOH.EMELMHEJHPF.NLNIOFKGBOH.BBIDCLOJABF();
		DGAGCDIJHME.ONJMADNODMM fMJJCMPPEDI = new DGAGCDIJHME.ONJMADNODMM
		{
			CBLHHMLLKCE = CBLHHMLLKCE,
			DEGIHLKPONG = DEGIHLKPONG,
			MPNPDDJICHI = (int)LCJGEJKPIFD.BJHIGAPDGBP
		};
		int PHKIHNGFFMD = 0;
		int DKEAKCEHBDF = 0;
		DGAGCDIJHME.AOLHCJJKHBA(fMJJCMPPEDI, ref PHKIHNGFFMD, ref DKEAKCEHBDF, out var _);
		PGFHGNNBODG = DKEAKCEHBDF;
		if (LCJGEJKPIFD.ILKDKDGIFPC)
		{
			IMGJCKONECM.NKGFNBPBCGI<HGNAHHMJPDP>().CGCCHFPOPNE.HBADCEFODGB(this);
		}
		LBAGFFMFJLC.DBKDFKOEEIF.AddListener(101166u, PFKFJBKCDML);
		LBAGFFMFJLC.DBKDFKOEEIF.AddListener(101179u, DGMFPPGNJML);
		LBAGFFMFJLC.DBKDFKOEEIF.AddListener(101212u, PFKFJBKCDML);
	}

	public override void ACEBDKOGKLG()
	{
		base.ACEBDKOGKLG();
		IMGJCKONECM.DBKDFKOEEIF.RemoveListener(101166u, PFKFJBKCDML);
		IMGJCKONECM.DBKDFKOEEIF.RemoveListener(101179u, DGMFPPGNJML);
		IMGJCKONECM.DBKDFKOEEIF.RemoveListener(101212u, PFKFJBKCDML);
	}

	public override bool PBOPALFNLKK(out uint LLHOLOLDGHL)
	{
		base.PBOPALFNLKK(out LLHOLOLDGHL);
		LLHOLOLDGHL = (uint)LCJGEJKPIFD.LLHOLOLDGHL;
		return true;
	}
}
