using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class JLHMKBPLDGB : HCMEGELGGDA, HPHKNEEAIHA
{
	private List<OAPGPFCGHPA> ELPMCABNGHD;

	[CompilerGenerated]
	private MODJOHAABAE ECCPANPLMKF__BackingField;

	[CompilerGenerated]
	private HHKDFLPHHAJ FIEHAEPBPBM__BackingField;

	[CompilerGenerated]
	private readonly FJJJLNABNJB OMJNEDFADCH__BackingField = new HOENIFJNCBD();

	[CompilerGenerated]
	private readonly int KFPMJBDLGMF__BackingField;

	[CompilerGenerated]
	private readonly bool CKLMOLLNNOE__BackingField;

	[CompilerGenerated]
	private int NJCMEFMHFAA__BackingField;

	[CompilerGenerated]
	private uint DIPNLCDEDGF__BackingField;

	public MODJOHAABAE HLHFOFNDINC
	{
		[CompilerGenerated]
		get
		{
			return ECCPANPLMKF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ECCPANPLMKF__BackingField = value;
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

	protected override FJJJLNABNJB MIEPEBJGECJ
	{
		[CompilerGenerated]
		get
		{
			return OMJNEDFADCH__BackingField;
		}
	}

	public IReadOnlyList<GIINKEMJOJA> BONNJGHCNBD => ELPMCABNGHD;

	public int DEGIHLKPONG
	{
		[CompilerGenerated]
		get
		{
			return KFPMJBDLGMF__BackingField;
		}
	}

	public override bool JMOLKKOFLPL
	{
		[CompilerGenerated]
		get
		{
			return CKLMOLLNNOE__BackingField;
		}
	}

	public override uint FFBPLOIDHDG
	{
		get
		{
			if (HLHFOFNDINC != null)
			{
				return HLHFOFNDINC.BJHIGAPDGBP;
			}
			return 0u;
		}
	}

	public int NKADKGAMLLJ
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

	public override GIINKEMJOJA AOHCGJCCECN(uint EFGNEKBGPIA)
	{
		foreach (OAPGPFCGHPA item in ELPMCABNGHD)
		{
			if (item.DEGJLAGLPCD.IDOMIMABNKL == EFGNEKBGPIA)
			{
				return item;
			}
		}
		return null;
	}

	public override GIINKEMJOJA LJLHJLABMOC(long IHCHOJFOAAJ)
	{
		foreach (OAPGPFCGHPA item in ELPMCABNGHD)
		{
			if (item.GPNEDNDNELJ == IHCHOJFOAAJ)
			{
				return item;
			}
		}
		return null;
	}

	public override void DCLAJKEOCMC(Vector3 DLMLEODJMLE, Vector3 FJIPLBGLBBG)
	{
		base.DCLAJKEOCMC(DLMLEODJMLE, FJIPLBGLBBG);
		NHJELBMKLGM();
		bool flag = false;
		foreach (OAPGPFCGHPA item in ELPMCABNGHD)
		{
			if (item.DEGJLAGLPCD.OLGHHLPPAMF != 0)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			OJJIHPLEFLM(AEMIODFJKKJ.BMPKMJAHGJB + FJIPLBGLBBG, 5f);
		}
	}

	public override void ICMOFECFKMA()
	{
		base.ICMOFECFKMA();
		foreach (OAPGPFCGHPA item in ELPMCABNGHD)
		{
			item.ICMOFECFKMA();
		}
	}

	public override bool PBOPALFNLKK(out uint LLHOLOLDGHL)
	{
		base.PBOPALFNLKK(out LLHOLOLDGHL);
		LLHOLOLDGHL = HLHFOFNDINC.LLHOLOLDGHL;
		return true;
	}

	public override void BMECJDJCBDP()
	{
		base.BMECJDJCBDP();
		if (!LADOMFNPHAO && GFBBPOKJGNF == GFBBPOKJGNF.kAlive)
		{
			DCLAJKEOCMC(AEMIODFJKKJ.KEDKDBNFCJF, KEDKDBNFCJF);
		}
	}

	public override void DIFFLAMCCHH(NCNLJOAEJGK AHPBDLGGLLM)
	{
		base.DIFFLAMCCHH(AHPBDLGGLLM);
		PJMCJFAEDFP mCFCFONAKIL = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(BNFMIPDHKBK);
		foreach (OAPGPFCGHPA item in ELPMCABNGHD)
		{
			NCNLJOAEJGK jCMPGFFGENB = OEOECJDKKGM.OOKFNIAKNCG(mCFCFONAKIL, item.DEGJLAGLPCD, NLNIOFKGBOH, AHPBDLGGLLM.GPNEDNDNELJ);
			item.DIFFLAMCCHH(jCMPGFFGENB);
		}
	}

	public override void ACEBDKOGKLG()
	{
		foreach (OAPGPFCGHPA item in ELPMCABNGHD)
		{
			item.ACEBDKOGKLG();
		}
		base.ACEBDKOGKLG();
	}

	public override GIINKEMJOJA JFCMPOADBDB(uint CJJKMPMJOGB)
	{
		foreach (OAPGPFCGHPA item in ELPMCABNGHD)
		{
			if (item.DEGJLAGLPCD.BJHIGAPDGBP == CJJKMPMJOGB)
			{
				return item;
			}
		}
		return null;
	}

	public void NHJELBMKLGM()
	{
		PJMCJFAEDFP mCFCFONAKIL = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(BNFMIPDHKBK);
		foreach (OAPGPFCGHPA item in ELPMCABNGHD)
		{
			NCNLJOAEJGK nCNLJOAEJGK = OEOECJDKKGM.OOKFNIAKNCG(mCFCFONAKIL, item.DEGJLAGLPCD, NLNIOFKGBOH, HCPKAHOHHNO.GPNEDNDNELJ);
			item.BEPDNMEENHG(nCNLJOAEJGK);
			item.DIFFLAMCCHH(nCNLJOAEJGK);
		}
	}

	public override void BEPDNMEENHG(NCNLJOAEJGK FOLIMFHAPKK)
	{
		base.BEPDNMEENHG(FOLIMFHAPKK);
	}

	protected override KOPOLCBDIDH ELNGOLGAABG()
	{
		CKHHAGIJBNH dataById = LKPKEOCIFAI.HKFCIPKNHAN.GetDataById(MPFHIJHNEIP);
		if (dataById != null)
		{
			return Singleton<BGDJPLGKDON>.Instance.CPHAJOBJLKL(this, (PFGCFLADCDD)dataById.IOFEFLCDKNN);
		}
		return null;
	}

	public override bool BPKGAGADLNF(JGLEJONPJJG BHKDNMIMMFI)
	{
		base.BPKGAGADLNF(BHKDNMIMMFI);
		long num = BHKDNMIMMFI.GPNEDNDNELJ;
		if (BHKDNMIMMFI is OAPGPFCGHPA oAPGPFCGHPA)
		{
			num = oAPGPFCGHPA.HAGCIPIKHFH;
		}
		return num == GPNEDNDNELJ;
	}

	public JLHMKBPLDGB(MLGCBFDMNPA LBAGFFMFJLC, CDGIGKCKBGD AELKCIIBIFL, FEEBKCEFLHH EIGDNKPHKAF)
		: base(LBAGFFMFJLC, AELKCIIBIFL.JEIHABHDHOH.EMELMHEJHPF, EIGDNKPHKAF)
	{
		HLHFOFNDINC = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(AELKCIIBIFL.JEIHABHDHOH.EMELMHEJHPF.FDGBMNHFJAL);
		AENAHKGIEBP = (uint)HLHFOFNDINC.ABJGGHCOLHM;
		MPFHIJHNEIP = HLHFOFNDINC.LHPMJICHMEA;
		CKLMOLLNNOE__BackingField = HLHFOFNDINC.IILPPJKCLIO == 3;
		OMPGGEAPCHA = (ANGFNEBMJNJ)AELKCIIBIFL.JEIHABHDHOH.OMPGGEAPCHA;
		HHKDFLPHHAJ = new NEIFOMEECMH();
		HHKDFLPHHAJ.PKBKGFGNFBL(HLHFOFNDINC, AELKCIIBIFL.JEIHABHDHOH.EMELMHEJHPF.CBLHHMLLKCE);
		HHKDFLPHHAJ.DHBJGOICGOG(AELKCIIBIFL.HMBAIKJEIPK);
		MBKFGKEGDKO = AELKCIIBIFL.JEIHABHDHOH.MBKFGKEGDKO;
		KFPMJBDLGMF__BackingField = AELKCIIBIFL.JEIHABHDHOH.DEGIHLKPONG;
		MIEPEBJGECJ.HEAKDELLBPK = JPKBLHJDOAI.MEKONCAOKFG(HLHFOFNDINC.MOLMKCBPIAH);
		MIEPEBJGECJ.HGNGACCPDEC = AELKCIIBIFL.JEIHABHDHOH.HGNGACCPDEC;
		MIEPEBJGECJ.NMNNDHHFFIC = "Monster";
		MIEPEBJGECJ.BFBADFOJAOI = HLHFOFNDINC.NBAJHIOHHID;
		MIEPEBJGECJ.DNNMGNFMNJB = HHKDFLPHHAJ.IJJPEKBCOPB;
		ELPMCABNGHD = new List<OAPGPFCGHPA>(AELKCIIBIFL.BONNJGHCNBD.Count);
		JJFJOECBHPM = HLHFOFNDINC.JJFJOECBHPM;
		MJKKDIJGFNA = (PNPHCOMDJDL)HLHFOFNDINC.NGEHLFJDLCG;
		HOEMCOPCBLP = HLHFOFNDINC.AHDNEPGHKBH;
		PGFHGNNBODG = CNCNIMPHOAM.GODFBEJJCOE(HLHFOFNDINC.EFGPFIDHMIO);
		NKADKGAMLLJ = AELKCIIBIFL.NKADKGAMLLJ;
		foreach (KEODDBIBANI item2 in AELKCIIBIFL.BONNJGHCNBD)
		{
			OAPGPFCGHPA item = PEIMNEINELE.DKOAFMOOAJI.NGGGDIOCAND(item2, this);
			ELPMCABNGHD.Add(item);
		}
		NLNIOFKGBOH = AELKCIIBIFL.JEIHABHDHOH.EMELMHEJHPF.NLNIOFKGBOH.BBIDCLOJABF();
		GOOJKACKHMK = new HGMCBKNLAEM(0u);
	}

	public new void NMEMPNFCFNJ(Vector3 KJHBGFCCFCE)
	{
		foreach (OAPGPFCGHPA item in ELPMCABNGHD)
		{
			item.BEPDNMEENHG(item.BHHDFGNPJGE);
		}
	}

	public override void KHNNDCPKJNP()
	{
		base.KHNNDCPKJNP();
		if (!LADOMFNPHAO && GFBBPOKJGNF == GFBBPOKJGNF.kAlive)
		{
			DCLAJKEOCMC(AEMIODFJKKJ.KEDKDBNFCJF, KEDKDBNFCJF);
		}
	}

	public override void ODJBGCHLOCE()
	{
		base.ODJBGCHLOCE();
		foreach (OAPGPFCGHPA item in ELPMCABNGHD)
		{
			item.ODJBGCHLOCE();
		}
	}
}
