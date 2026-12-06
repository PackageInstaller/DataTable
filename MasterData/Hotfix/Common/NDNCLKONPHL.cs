using System.Runtime.CompilerServices;
using GF2.Battle.Meta;

[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
internal abstract class NDNCLKONPHL : MHENBDMLMAE, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[CompilerGenerated]
	private Unique FDLCMDDOPGI__BackingField;

	[CompilerGenerated]
	private KPMGCBPIFBH LAHACOPINKM__BackingField;

	protected MHDJPFEIAKO DHLGBHIAGFO;

	[CompilerGenerated]
	private bool GDPLNDDLGED__BackingField;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	public Unique PNLNNEAOHFK
	{
		[CompilerGenerated]
		get
		{
			return FDLCMDDOPGI__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			FDLCMDDOPGI__BackingField = value;
		}
	}

	public KPMGCBPIFBH MCJPFDOOONA
	{
		[CompilerGenerated]
		get
		{
			return LAHACOPINKM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LAHACOPINKM__BackingField = value;
		}
	}

	public bool IMBCBPKHKGM
	{
		[CompilerGenerated]
		get
		{
			return GDPLNDDLGED__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GDPLNDDLGED__BackingField = value;
		}
	}

	public abstract void Clear();

	public void PDEJHGJAKKO()
	{
		IMBCBPKHKGM = true;
	}

	public NDNCLKONPHL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		PNLNNEAOHFK = default;
		HNHBCCDGDDP.OHBIFCKAMBO(MCJPFDOOONA);
		MCJPFDOOONA = null;
		DHLGBHIAGFO = null;
		IMBCBPKHKGM = false;
	}

	public T PJPEHLOMEIM<T>() where T : NDNCLKONPHL
	{
		if (MCJPFDOOONA != null)
		{
			MCJPFDOOONA.CIDMEPDFGNC(out T AAKDAINNPBB);
			return AAKDAINNPBB;
		}
		return null;
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<MDJKAAIMNGC>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public virtual void GCOIBHGFMOC()
	{
		PNLNNEAOHFK = default;
		MCJPFDOOONA = null;
		DHLGBHIAGFO = null;
		IMBCBPKHKGM = false;
	}

	public MDJKAAIMNGC JFIALBFINIP(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new MDJKAAIMNGC
		{
			PNLNNEAOHFK = PNLNNEAOHFK,
			MCJPFDOOONA = MLJAAIOBKGA.DCNPFJFDNCK(MCJPFDOOONA),
			DHLGBHIAGFO = MLJAAIOBKGA.DCNPFJFDNCK(DHLGBHIAGFO),
			IMBCBPKHKGM = IMBCBPKHKGM
		};
	}

	protected void KDDHKNKGMEJ(in MDJKAAIMNGC HFEIEOEJLFF, EEOOCJKKFLF MLJAAIOBKGA)
	{
		PNLNNEAOHFK = HFEIEOEJLFF.PNLNNEAOHFK;
		MCJPFDOOONA = MLJAAIOBKGA.DIIELFEDCEA<KPMGCBPIFBH>(HFEIEOEJLFF.MCJPFDOOONA);
		DHLGBHIAGFO = MLJAAIOBKGA.DIIELFEDCEA<MHDJPFEIAKO>(HFEIEOEJLFF.DHLGBHIAGFO);
		IMBCBPKHKGM = HFEIEOEJLFF.IMBCBPKHKGM;
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, JFIALBFINIP(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public virtual void AJDJGIBPJBJ<THOST>(MHDJPFEIAKO LBAGFFMFJLC, THOST EIPIMJNNHOG) where THOST : KPMGCBPIFBH
	{
		DHLGBHIAGFO = LBAGFFMFJLC;
		PNLNNEAOHFK = EIPIMJNNHOG.LHDLJFHBFHA;
		MCJPFDOOONA = EIPIMJNNHOG;
	}

	public void HIKGHJEEFCA()
	{
		IMBCBPKHKGM = false;
	}
}
