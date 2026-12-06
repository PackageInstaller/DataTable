using System.Collections.Generic;
using GF2.Battle.Meta;

internal class EHJNGOANNEJ : OCMPDANMCFF, AGJJAJMOEEO, ADBLGNPIBCJ
{
	private Unique DDKOKOGKNLI;

	private bool IOIKDHEIMFG;

	public EHJNGOANNEJ(INNEPKDCCGK LBAGFFMFJLC)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 109;
		/*Error near IL_0004: stloc 0 (out-of-bounds)*/;
		/*Error near IL_0005: Invalid branch target*/;
	}

	public EHJNGOANNEJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (double)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 1 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void Update()
	{
		if (!HNDHBANIPJJ && MLIILGAIONG.GPHKFJFIEDL.NDOCKNIAJFF(DDKOKOGKNLI, IOIKDHEIMFG))
		{
			OFCHJEBIIKP();
		}
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		DDKOKOGKNLI = default;
		IOIKDHEIMFG = false;
	}

	protected void KDDHKNKGMEJ(in HNACHALNBNJ DJIMNAEDEMJ, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in DJIMNAEDEMJ.NDLNINNCHLP, MLJAAIOBKGA);
		DDKOKOGKNLI = DJIMNAEDEMJ.DDKOKOGKNLI;
		IOIKDHEIMFG = DJIMNAEDEMJ.IOIKDHEIMFG;
	}

	public override void Start(List<KPMGCBPIFBH> LAOCNDJGLHF, bool HPBLKLICDLG, StageSide HPMLIOLJFFH)
	{
		base.Start(LAOCNDJGLHF, HPBLKLICDLG, HPMLIOLJFFH);
		if (NOJBKPBLIEC(LAOCNDJGLHF))
		{
			DDKOKOGKNLI = default;
			return;
		}
		IOIKDHEIMFG = HPBLKLICDLG;
		DDKOKOGKNLI = ((LAOCNDJGLHF.Count > 0) ? LAOCNDJGLHF.get_Item(0).LHDLJFHBFHA : default(Unique));
		if (!DDKOKOGKNLI.KHNDLPPBBCE())
		{
			MLIILGAIONG.GPHKFJFIEDL.NIEBNLOEEKL(DDKOKOGKNLI);
		}
	}

	public HNACHALNBNJ JJEJHOBMCJN(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new HNACHALNBNJ
		{
			NDLNINNCHLP = GMGEOBHOCAE(MLJAAIOBKGA),
			DDKOKOGKNLI = DDKOKOGKNLI,
			IOIKDHEIMFG = IOIKDHEIMFG
		};
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<HNACHALNBNJ>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, JJEJHOBMCJN(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
	}
}
