using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.Battle.Meta;
using GF2.FixedMath;
using UnityEngine;

[BEHBPPGFFJE]
internal class DACJDNDJMAG : MHENBDMLMAE, AGJJAJMOEEO, ADBLGNPIBCJ
{
	public enum KDKKBNADHDP
	{
		GridWeight,
		MoveGridWeight,
		MoveFirstWeight,
		DefendFirstWeight,
		SkillWeight,
		UseSpecialCommandWeight,
		Num
	}

	private static readonly global::CBJBMMNFNCJ<DACJDNDJMAG> LGGHMEPPBPK;

	[CompilerGenerated]
	private KPMGCBPIFBH JDDILCMEMAJ__BackingField;

	[CompilerGenerated]
	private CGDNCFOLPIG PLHKBLCHCMJ__BackingField;

	public CGDNCFOLPIG POPIHLPCOML;

	[CompilerGenerated]
	private CGDNCFOLPIG FFKCLLAFDGB__BackingField;

	[CompilerGenerated]
	private NCNLJOAEJGK INKHBBPBLJF__BackingField;

	[CompilerGenerated]
	private NCNLJOAEJGK KFKPHJNCMJB__BackingField;

	[CompilerGenerated]
	private NCNLJOAEJGK OEDKEDGADAB__BackingField;

	public uint? MHIGHNBLIML;

	[CompilerGenerated]
	private KPMGCBPIFBH OJHNALAMLDG__BackingField;

	public Unique? ODLAFFGJOOM;

	[CompilerGenerated]
	private uint LMKHCKJIEHG__BackingField;

	[CompilerGenerated]
	private bool DOJCOEFFNPI__BackingField;

	public Unique ECMBHJBOFAF;

	public bool FEANJLKOMDB;

	public bool DOFPPKJOEMF;

	public int CJMPPCOMKAB;

	public bool LFGCKEBAKMA;

	[CompilerGenerated]
	private long LAGAHHMALGJ__BackingField;

	private long[] EJLPONEHBMD;

	public uint JODBDIKKCIO;

	public long ELNHHALBIAE;

	public uint ANOLINFHLDB;

	public int BGDAIAEADBE = -1;

	public KPMGCBPIFBH CHOJAILHNIJ
	{
		[CompilerGenerated]
		get
		{
			return JDDILCMEMAJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JDDILCMEMAJ__BackingField = value;
		}
	}

	public CGDNCFOLPIG AMOOGBFOCCJ
	{
		[CompilerGenerated]
		get
		{
			return PLHKBLCHCMJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PLHKBLCHCMJ__BackingField = value;
		}
	}

	public CGDNCFOLPIG BJGHCEANOPB
	{
		[CompilerGenerated]
		get
		{
			return FFKCLLAFDGB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFKCLLAFDGB__BackingField = value;
		}
	}

	public NCNLJOAEJGK OAAMLLMPFEG
	{
		[CompilerGenerated]
		get
		{
			return INKHBBPBLJF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			INKHBBPBLJF__BackingField = value;
		}
	}

	public NCNLJOAEJGK AFCACHODDKD
	{
		[CompilerGenerated]
		get
		{
			return KFKPHJNCMJB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KFKPHJNCMJB__BackingField = value;
		}
	}

	public NCNLJOAEJGK GDHADEKOECN
	{
		[CompilerGenerated]
		get
		{
			return OEDKEDGADAB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OEDKEDGADAB__BackingField = value;
		}
	}

	public KPMGCBPIFBH HBLOAPNMMHD
	{
		[CompilerGenerated]
		get
		{
			return OJHNALAMLDG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OJHNALAMLDG__BackingField = value;
		}
	}

	public uint OKDJILPKGKL
	{
		[CompilerGenerated]
		get
		{
			return LMKHCKJIEHG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LMKHCKJIEHG__BackingField = value;
		}
	}

	public bool FJDBPGLPHAJ
	{
		[CompilerGenerated]
		get
		{
			return DOJCOEFFNPI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DOJCOEFFNPI__BackingField = value;
		}
	}

	public long BBIBCNNCPOL
	{
		[CompilerGenerated]
		get
		{
			return LAGAHHMALGJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LAGAHHMALGJ__BackingField = value;
		}
	}

	public static int PHJCPBEEPGH(List<NCNLJOAEJGK> LJOKKHADJFE, NCNLJOAEJGK EGOOMCHELHO)
	{
		if (LJOKKHADJFE.Count == 0)
		{
			return 0;
		}
		int num = 0;
		fix64 mDLJCPCEJCM = fix64.MEKONCAOKFG(0);
		while (num < LJOKKHADJFE.Count)
		{
			NCNLJOAEJGK nCNLJOAEJGK = LJOKKHADJFE.get_Item(num);
			num++;
			if (num >= LJOKKHADJFE.Count)
			{
				break;
			}
			NCNLJOAEJGK nCNLJOAEJGK2 = LJOKKHADJFE.get_Item(num);
			mDLJCPCEJCM = fix64.PFGINIDOEPH(mDLJCPCEJCM, fix64.MEKONCAOKFG(OEOECJDKKGM.MKPBIDFIDEH(nCNLJOAEJGK.HMAFMFPMMAA, nCNLJOAEJGK.PDJKLHDPGMC, nCNLJOAEJGK2.HMAFMFPMMAA, nCNLJOAEJGK2.PDJKLHDPGMC)));
		}
		NCNLJOAEJGK nCNLJOAEJGK3 = LJOKKHADJFE.get_Item(LJOKKHADJFE.Count - 1);
		mDLJCPCEJCM = fix64.PFGINIDOEPH(mDLJCPCEJCM, fix64.MEKONCAOKFG(OEOECJDKKGM.MKPBIDFIDEH(nCNLJOAEJGK3.HMAFMFPMMAA, nCNLJOAEJGK3.PDJKLHDPGMC, EGOOMCHELHO.HMAFMFPMMAA, EGOOMCHELHO.PDJKLHDPGMC)));
		return CGEMHMDNGBH.BGIOJLCMCEN(fix64.EPKDOJLJKKD(mDLJCPCEJCM, fix64.MEKONCAOKFG(100)));
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<GFIPDIAPJGL>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public unsafe void GCOIBHGFMOC()
	{
		//IL_0003: Invalid comparison between F4 and Unknown
		if ((float)(*(long*)(nint)/*Error near IL_0001: Stack underflow*/) <= (float)/*Error near IL_0002: ldloc 1 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public static DACJDNDJMAG KIOMHMGBHLJ()
	{
		return LGGHMEPPBPK.KIOMHMGBHLJ();
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, AIFKMBKFDOD(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public unsafe static void GCOIBHGFMOC(DACJDNDJMAG PLDNADKNAIA)
	{
		//IL_0003: Invalid comparison between F4 and Unknown
		if ((float)(*(long*)(nint)/*Error near IL_0001: Stack underflow*/) <= (float)/*Error near IL_0002: ldloc 1 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000a: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ < /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	public void GIFJFJMKABP(KDKKBNADHDP FCJPEPINNCH, int CLJAGNNBCDP)
	{
		if (CABDKIHGEDP.FKJMIHMOPDB)
		{
			if (EJLPONEHBMD == null)
			{
				EJLPONEHBMD = new long[6];
			}
			EJLPONEHBMD[(int)FCJPEPINNCH] += CLJAGNNBCDP;
		}
		BBIBCNNCPOL += CLJAGNNBCDP;
	}

	static DACJDNDJMAG()
	{
		LGGHMEPPBPK = new global::CBJBMMNFNCJ<DACJDNDJMAG>(16);
		LGGHMEPPBPK.PHMFBAOGBPJ(16);
	}

	public GFIPDIAPJGL AIFKMBKFDOD(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new GFIPDIAPJGL
		{
			CHOJAILHNIJ = MLJAAIOBKGA.DCNPFJFDNCK(CHOJAILHNIJ),
			AMOOGBFOCCJ = MLJAAIOBKGA.DCNPFJFDNCK(AMOOGBFOCCJ),
			POPIHLPCOML = MLJAAIOBKGA.DCNPFJFDNCK(POPIHLPCOML),
			BJGHCEANOPB = MLJAAIOBKGA.DCNPFJFDNCK(BJGHCEANOPB),
			OAAMLLMPFEG = MLJAAIOBKGA.DCNPFJFDNCK(OAAMLLMPFEG),
			AFCACHODDKD = MLJAAIOBKGA.DCNPFJFDNCK(AFCACHODDKD),
			GDHADEKOECN = MLJAAIOBKGA.DCNPFJFDNCK(GDHADEKOECN),
			MHIGHNBLIML = MHIGHNBLIML,
			HBLOAPNMMHD = MLJAAIOBKGA.DCNPFJFDNCK(HBLOAPNMMHD),
			ODLAFFGJOOM = ODLAFFGJOOM,
			OKDJILPKGKL = OKDJILPKGKL,
			FJDBPGLPHAJ = FJDBPGLPHAJ,
			ECMBHJBOFAF = ECMBHJBOFAF,
			FEANJLKOMDB = FEANJLKOMDB,
			DOFPPKJOEMF = DOFPPKJOEMF,
			CJMPPCOMKAB = CJMPPCOMKAB,
			LFGCKEBAKMA = LFGCKEBAKMA,
			BBIBCNNCPOL = BBIBCNNCPOL,
			EJLPONEHBMD = MLJAAIOBKGA.NBJAIIHOMJG(EJLPONEHBMD),
			JODBDIKKCIO = JODBDIKKCIO,
			ELNHHALBIAE = ELNHHALBIAE,
			ANOLINFHLDB = ANOLINFHLDB,
			BGDAIAEADBE = BGDAIAEADBE
		};
	}

	public string BJFAHEHJNPD()
	{
		if (EJLPONEHBMD == null)
		{
			return "";
		}
		string text = null;
		for (int i = 0; i < 6; i++)
		{
			string text2 = text;
			KDKKBNADHDP kDKKBNADHDP = (KDKKBNADHDP)i;
			text = text2 + $"{kDKKBNADHDP.ToString()}:{EJLPONEHBMD[i]}";
		}
		return text;
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		HNHBCCDGDDP.OHBIFCKAMBO(CHOJAILHNIJ);
		CHOJAILHNIJ = null;
		HNHBCCDGDDP.OHBIFCKAMBO(AMOOGBFOCCJ);
		AMOOGBFOCCJ = null;
		HNHBCCDGDDP.OHBIFCKAMBO(POPIHLPCOML);
		POPIHLPCOML = null;
		HNHBCCDGDDP.OHBIFCKAMBO(BJGHCEANOPB);
		BJGHCEANOPB = null;
		OAAMLLMPFEG = null;
		AFCACHODDKD = null;
		GDHADEKOECN = null;
		MHIGHNBLIML = null;
		HNHBCCDGDDP.OHBIFCKAMBO(HBLOAPNMMHD);
		HBLOAPNMMHD = null;
		ODLAFFGJOOM = null;
		OKDJILPKGKL = 0u;
		FJDBPGLPHAJ = false;
		ECMBHJBOFAF = default;
		FEANJLKOMDB = false;
		DOFPPKJOEMF = false;
		CJMPPCOMKAB = 0;
		LFGCKEBAKMA = false;
		BBIBCNNCPOL = 0L;
		HNHBCCDGDDP.HLLDFDHEBDH(EJLPONEHBMD);
		EJLPONEHBMD = null;
		JODBDIKKCIO = 0u;
		ELNHHALBIAE = 0L;
		ANOLINFHLDB = 0u;
		BGDAIAEADBE = 0;
	}

	public override string ToString()
	{
		string text = ((GDHADEKOECN == null) ? HBLOAPNMMHD?.LHDLJFHBFHA.ToString() : GDHADEKOECN?.FIKBKOKEOIB.ToString());
		AKMOPIFGKBB? aKMOPIFGKBB = null;
		if (MHIGHNBLIML.HasValue && MHIGHNBLIML.Value != 0)
		{
			aKMOPIFGKBB = new AKMOPIFGKBB(MHIGHNBLIML.GetValueOrDefault(), KJJGJOKJEMG.eGrid);
		}
		else if (ODLAFFGJOOM.HasValue && !ODLAFFGJOOM.Value.KHNDLPPBBCE())
		{
			aKMOPIFGKBB = new AKMOPIFGKBB(ODLAFFGJOOM.GetValueOrDefault());
		}
		string text2 = $"决策: 点位{OAAMLLMPFEG?.FIKBKOKEOIB.ToString()},目标{text},技能{AMOOGBFOCCJ?.OHJJNCNJCCN.IHCHOJFOAAJ}  战场Idx:{OKDJILPKGKL.ToString()}";
		if (aKMOPIFGKBB.HasValue)
		{
			text2 = text2 + "  第二目标: " + aKMOPIFGKBB.GetValueOrDefault().ToString();
		}
		if (POPIHLPCOML != null)
		{
			text2 = text2 + " 多次选敌技能:" + POPIHLPCOML.IMMLAELBCLA;
		}
		return text2;
	}

	public void Clear()
	{
		BBIBCNNCPOL = 0L;
		CHOJAILHNIJ = null;
		AMOOGBFOCCJ = null;
		POPIHLPCOML = null;
		OAAMLLMPFEG = null;
		GDHADEKOECN = null;
		HBLOAPNMMHD = null;
		CJMPPCOMKAB = 0;
		LFGCKEBAKMA = false;
		JODBDIKKCIO = 0u;
		FEANJLKOMDB = false;
		ELNHHALBIAE = 0L;
		ANOLINFHLDB = 0u;
		BGDAIAEADBE = -1;
		MHIGHNBLIML = null;
		ODLAFFGJOOM = null;
		if (EJLPONEHBMD != null)
		{
			Array.Clear(EJLPONEHBMD, 0, EJLPONEHBMD.Length);
		}
	}

	private static fix64 LBPIMPMAIKH(NCNLJOAEJGK FEJNILNCPEL, NCNLJOAEJGK BHPNAHLMIHE)
	{
		if (FEJNILNCPEL.Equals(BHPNAHLMIHE))
		{
			return fix64.MEKONCAOKFG(0);
		}
		int num = CGEMHMDNGBH.GILFOBPFLDA(FEJNILNCPEL.HMAFMFPMMAA - BHPNAHLMIHE.HMAFMFPMMAA);
		int num2 = CGEMHMDNGBH.GILFOBPFLDA(FEJNILNCPEL.PDJKLHDPGMC - BHPNAHLMIHE.PDJKLHDPGMC);
		if (num <= 1 && num2 <= 1)
		{
			return fix64.MEKONCAOKFG((FEJNILNCPEL.HMAFMFPMMAA == BHPNAHLMIHE.HMAFMFPMMAA || FEJNILNCPEL.PDJKLHDPGMC == BHPNAHLMIHE.PDJKLHDPGMC) ? 1f : 1.414f);
		}
		return fix64.MEKONCAOKFG(Vector3.Distance(FEJNILNCPEL.FIKBKOKEOIB, BHPNAHLMIHE.FIKBKOKEOIB));
	}

	public void KJFBKFFEHOJ(KPMGCBPIFBH PLKKMOJMPPO, CGDNCFOLPIG PAICNDDONKG, NCNLJOAEJGK ILHLNCKIGOP, NCNLJOAEJGK BPNLMKDKOLK, KPMGCBPIFBH IEELGIJIDAL, Unique ACJCOMLECCL = default(Unique), long CJJKMPMJOGB = 0L, uint GMBJNEACJLN = 0u, CGDNCFOLPIG KKPJDNCNBAJ = null, NCNLJOAEJGK HFCJAOILHIC = null, uint OGMMFJMFBMM = 0u)
	{
		CHOJAILHNIJ = PLKKMOJMPPO;
		AMOOGBFOCCJ = PAICNDDONKG;
		BJGHCEANOPB = KKPJDNCNBAJ;
		OAAMLLMPFEG = ILHLNCKIGOP;
		GDHADEKOECN = BPNLMKDKOLK;
		HBLOAPNMMHD = IEELGIJIDAL;
		ECMBHJBOFAF = ACJCOMLECCL;
		ELNHHALBIAE = CJJKMPMJOGB;
		ANOLINFHLDB = GMBJNEACJLN;
		AFCACHODDKD = HFCJAOILHIC;
		OKDJILPKGKL = OGMMFJMFBMM;
	}

	protected void KDDHKNKGMEJ(in GFIPDIAPJGL HGNLIEJDHAB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		CHOJAILHNIJ = MLJAAIOBKGA.DIIELFEDCEA<KPMGCBPIFBH>(HGNLIEJDHAB.CHOJAILHNIJ);
		AMOOGBFOCCJ = MLJAAIOBKGA.DIIELFEDCEA<CGDNCFOLPIG>(HGNLIEJDHAB.AMOOGBFOCCJ);
		POPIHLPCOML = MLJAAIOBKGA.DIIELFEDCEA<CGDNCFOLPIG>(HGNLIEJDHAB.POPIHLPCOML);
		BJGHCEANOPB = MLJAAIOBKGA.DIIELFEDCEA<CGDNCFOLPIG>(HGNLIEJDHAB.BJGHCEANOPB);
		OAAMLLMPFEG = MLJAAIOBKGA.DIIELFEDCEA<NCNLJOAEJGK>(HGNLIEJDHAB.OAAMLLMPFEG);
		AFCACHODDKD = MLJAAIOBKGA.DIIELFEDCEA<NCNLJOAEJGK>(HGNLIEJDHAB.AFCACHODDKD);
		GDHADEKOECN = MLJAAIOBKGA.DIIELFEDCEA<NCNLJOAEJGK>(HGNLIEJDHAB.GDHADEKOECN);
		MHIGHNBLIML = HGNLIEJDHAB.MHIGHNBLIML;
		HBLOAPNMMHD = MLJAAIOBKGA.DIIELFEDCEA<KPMGCBPIFBH>(HGNLIEJDHAB.HBLOAPNMMHD);
		ODLAFFGJOOM = HGNLIEJDHAB.ODLAFFGJOOM;
		OKDJILPKGKL = HGNLIEJDHAB.OKDJILPKGKL;
		FJDBPGLPHAJ = HGNLIEJDHAB.FJDBPGLPHAJ;
		ECMBHJBOFAF = HGNLIEJDHAB.ECMBHJBOFAF;
		FEANJLKOMDB = HGNLIEJDHAB.FEANJLKOMDB;
		DOFPPKJOEMF = HGNLIEJDHAB.DOFPPKJOEMF;
		CJMPPCOMKAB = HGNLIEJDHAB.CJMPPCOMKAB;
		LFGCKEBAKMA = HGNLIEJDHAB.LFGCKEBAKMA;
		BBIBCNNCPOL = HGNLIEJDHAB.BBIBCNNCPOL;
		EJLPONEHBMD = MLJAAIOBKGA.DILACAFPPLJ<long>(HGNLIEJDHAB.EJLPONEHBMD);
		JODBDIKKCIO = HGNLIEJDHAB.JODBDIKKCIO;
		ELNHHALBIAE = HGNLIEJDHAB.ELNHHALBIAE;
		ANOLINFHLDB = HGNLIEJDHAB.ANOLINFHLDB;
		BGDAIAEADBE = HGNLIEJDHAB.BGDAIAEADBE;
	}
}
