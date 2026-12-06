using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
internal sealed class GDIIMHCALLJ : NDNCLKONPHL, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[CompilerGenerated]
	private uint LLDJAFKBKNP__BackingField;

	[CompilerGenerated]
	private uint HCGFKCCBNIA__BackingField;

	[CompilerGenerated]
	private bool ELKJCDAKDKN__BackingField;

	[CompilerGenerated]
	private Vector3 CPPHBGHLJKK__BackingField;

	[CompilerGenerated]
	private int NABBHKMMJHM__BackingField;

	[CompilerGenerated]
	private KKKHLGEPPEJ ACNKILDBAPB__BackingField = KKKHLGEPPEJ.Stand;

	[CompilerGenerated]
	private PNPHCOMDJDL ODIJCCIKHIA__BackingField;

	[CompilerGenerated]
	private uint OHIAFHGJDJA__BackingField;

	[CompilerGenerated]
	private int CACCIDBPBPF__BackingField;

	[CompilerGenerated]
	private PJEKEGFHHOC PGAFHNIMCKN__BackingField;

	private List<uint> FBHLCMEGNJI = new List<uint>();

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public uint OIHOGHDOJED
	{
		[CompilerGenerated]
		get
		{
			return LLDJAFKBKNP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LLDJAFKBKNP__BackingField = value;
		}
	}

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public uint LLNFIDOBHCG
	{
		[CompilerGenerated]
		get
		{
			return HCGFKCCBNIA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HCGFKCCBNIA__BackingField = value;
		}
	}

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public bool NLHDMEHLPMB
	{
		[CompilerGenerated]
		get
		{
			return ELKJCDAKDKN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ELKJCDAKDKN__BackingField = value;
		}
	}

	public uint BMIIGAFHLBN
	{
		set
		{
			LLNFIDOBHCG = value;
		}
	}

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public Vector3 NLNIOFKGBOH
	{
		[CompilerGenerated]
		get
		{
			return CPPHBGHLJKK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CPPHBGHLJKK__BackingField = value;
		}
	}

	public int PHEBNNGENLM
	{
		[CompilerGenerated]
		get
		{
			return NABBHKMMJHM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NABBHKMMJHM__BackingField = value;
		}
	}

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public KKKHLGEPPEJ JJFJOECBHPM
	{
		[CompilerGenerated]
		get
		{
			return ACNKILDBAPB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ACNKILDBAPB__BackingField = value;
		}
	}

	public PNPHCOMDJDL MJKKDIJGFNA
	{
		[CompilerGenerated]
		get
		{
			return ODIJCCIKHIA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ODIJCCIKHIA__BackingField = value;
		}
	}

	public uint AENAHKGIEBP
	{
		[CompilerGenerated]
		get
		{
			return OHIAFHGJDJA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OHIAFHGJDJA__BackingField = value;
		}
	}

	public int HOEMCOPCBLP
	{
		[CompilerGenerated]
		get
		{
			return CACCIDBPBPF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CACCIDBPBPF__BackingField = value;
		}
	}

	public PJEKEGFHHOC ILAIDCFCGCI
	{
		[CompilerGenerated]
		get
		{
			return PGAFHNIMCKN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PGAFHNIMCKN__BackingField = value;
		}
	}

	public IReadOnlyList<uint> BDLGJOHFKJO => FBHLCMEGNJI;

	public override void GCOIBHGFMOC()
	{
		OIHOGHDOJED = 0u;
		LLNFIDOBHCG = 0u;
		NLNIOFKGBOH = Vector3.zero;
		PHEBNNGENLM = 0;
		JJFJOECBHPM = KKKHLGEPPEJ.Stand;
		MJKKDIJGFNA = PNPHCOMDJDL.eNone;
		AENAHKGIEBP = 0u;
		HOEMCOPCBLP = 0;
		ILAIDCFCGCI = PJEKEGFHHOC.eNone;
		FBHLCMEGNJI?.Clear();
		FBHLCMEGNJI = null;
		base.GCOIBHGFMOC();
	}

	public void BPDALEJBNMO(Vector3 ACCPPFCJFKG)
	{
		NLNIOFKGBOH = ACCPPFCJFKG;
	}

	public new void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, AFFCEHLODON(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public override void Clear()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void DNLBPBBEFFM(IReadOnlyList<NCNLJOAEJGK> ELNHEKLHDIE)
	{
		if (FBHLCMEGNJI == null)
		{
			FBHLCMEGNJI = new List<uint>();
		}
		foreach (NCNLJOAEJGK item in ELNHEKLHDIE)
		{
			FBHLCMEGNJI.Add(item.GPNEDNDNELJ);
		}
	}

	public ALFIIKKEGMO AFFCEHLODON(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new ALFIIKKEGMO
		{
			NDLNINNCHLP = JFIALBFINIP(MLJAAIOBKGA),
			OIHOGHDOJED = OIHOGHDOJED,
			LLNFIDOBHCG = LLNFIDOBHCG,
			NLHDMEHLPMB = NLHDMEHLPMB,
			NLNIOFKGBOH = NLNIOFKGBOH,
			PHEBNNGENLM = PHEBNNGENLM,
			JJFJOECBHPM = (int)JJFJOECBHPM,
			MJKKDIJGFNA = (int)MJKKDIJGFNA,
			AENAHKGIEBP = AENAHKGIEBP,
			HOEMCOPCBLP = HOEMCOPCBLP,
			ILAIDCFCGCI = (int)ILAIDCFCGCI,
			FBHLCMEGNJI = MLJAAIOBKGA.JFMHLCOKBOA(FBHLCMEGNJI)
		};
	}

	public new void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<ALFIIKKEGMO>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	protected void KDDHKNKGMEJ(in ALFIIKKEGMO OAFBONBDCFF, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in OAFBONBDCFF.NDLNINNCHLP, MLJAAIOBKGA);
		OIHOGHDOJED = OAFBONBDCFF.OIHOGHDOJED;
		LLNFIDOBHCG = OAFBONBDCFF.LLNFIDOBHCG;
		NLHDMEHLPMB = OAFBONBDCFF.NLHDMEHLPMB;
		NLNIOFKGBOH = OAFBONBDCFF.NLNIOFKGBOH;
		PHEBNNGENLM = OAFBONBDCFF.PHEBNNGENLM;
		JJFJOECBHPM = (KKKHLGEPPEJ)OAFBONBDCFF.JJFJOECBHPM;
		MJKKDIJGFNA = (PNPHCOMDJDL)OAFBONBDCFF.MJKKDIJGFNA;
		AENAHKGIEBP = OAFBONBDCFF.AENAHKGIEBP;
		HOEMCOPCBLP = OAFBONBDCFF.HOEMCOPCBLP;
		ILAIDCFCGCI = (PJEKEGFHHOC)OAFBONBDCFF.ILAIDCFCGCI;
		List<uint> fBHLCMEGNJI = MLJAAIOBKGA.HMAHCAJJIFG<List<uint>, uint>(OAFBONBDCFF.FBHLCMEGNJI);
		FBHLCMEGNJI = fBHLCMEGNJI;
	}

	public void FFGEHBENKBI(int HFICGCLNLIB)
	{
		if (HFICGCLNLIB == int.MinValue)
		{
			PHEBNNGENLM = 0;
		}
		else
		{
			PHEBNNGENLM += HFICGCLNLIB;
		}
	}

	public void FDLAHECCNDB()
	{
		FBHLCMEGNJI?.Clear();
	}

	public new void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		OIHOGHDOJED = 0u;
		LLNFIDOBHCG = 0u;
		NLHDMEHLPMB = false;
		NLNIOFKGBOH = default;
		PHEBNNGENLM = 0;
		JJFJOECBHPM = KKKHLGEPPEJ.None;
		MJKKDIJGFNA = PNPHCOMDJDL.eNone;
		AENAHKGIEBP = 0u;
		HOEMCOPCBLP = 0;
		ILAIDCFCGCI = PJEKEGFHHOC.eNone;
		HNHBCCDGDDP.CNCPCIANMPM<List<uint>, uint>(FBHLCMEGNJI);
		FBHLCMEGNJI = null;
	}

	public void GHLGOHAFBLD(PENABNHHBNN FGIBNGCGJBF)
	{
		KCPOGLKMCPP kCPOGLKMCPP = FGIBNGCGJBF.CKFHLFLKCGG;
		LNMKMFBBFIP pCFGNGICKMM = FGIBNGCGJBF.CICKLNEGFNH.PCFGNGICKMM;
		OIHOGHDOJED = kCPOGLKMCPP.OIHOGHDOJED;
		JJFJOECBHPM = kCPOGLKMCPP.JJFJOECBHPM;
		LLNFIDOBHCG = pCFGNGICKMM.DLANOMPCCOF;
		NLNIOFKGBOH = pCFGNGICKMM.MBBACMGANGM;
		MJKKDIJGFNA = kCPOGLKMCPP.MJKKDIJGFNA;
		NLHDMEHLPMB = kCPOGLKMCPP.MJKKDIJGFNA != PNPHCOMDJDL.eNone;
		AENAHKGIEBP = kCPOGLKMCPP.AENAHKGIEBP;
		HOEMCOPCBLP = (int)kCPOGLKMCPP.AHDNEPGHKBH;
		ILAIDCFCGCI = kCPOGLKMCPP.ILAIDCFCGCI;
	}
}
