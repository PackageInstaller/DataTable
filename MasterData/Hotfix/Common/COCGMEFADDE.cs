using System.Collections.Generic;

internal class COCGMEFADDE : ADBGGKDAPEN, AGJJAJMOEEO, ADBLGNPIBCJ
{
	private StageSide LKOKPOGMOJH;

	protected unsafe override void IAADDIAHBPC(INNEPKDCCGK LBAGFFMFJLC, MHPFNCHNKOP OIPNMIIEPGM, in List<KPMGCBPIFBH> BJCCGDDGGIB, ref List<KPMGCBPIFBH> INLLEKFIGMN)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0006: Stack underflow*/ = /*Error near IL_0006: Stack underflow*/;
		if (/*Error near IL_0008: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/% /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	protected override bool BFMHCGDKGGC(KPMGCBPIFBH EKPJEDFPBNJ)
	{
		return (EKPJEDFPBNJ.HPMLIOLJFFH & LKOKPOGMOJH) != 0;
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		LKOKPOGMOJH = StageSide.NAN;
	}

	public PCKNKBOLIBP LOJANDCAOPI(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new PCKNKBOLIBP
		{
			NDLNINNCHLP = ODIFNBLDNFN(MLJAAIOBKGA),
			LKOKPOGMOJH = (int)LKOKPOGMOJH
		};
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, LOJANDCAOPI(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public COCGMEFADDE(StageSide LNJPHPCOMNB)
	{
		LKOKPOGMOJH = LNJPHPCOMNB;
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<PCKNKBOLIBP>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	protected void KDDHKNKGMEJ(in PCKNKBOLIBP ODDPEDFOCEP, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in ODDPEDFOCEP.NDLNINNCHLP, MLJAAIOBKGA);
		LKOKPOGMOJH = (StageSide)ODDPEDFOCEP.LKOKPOGMOJH;
	}

	public COCGMEFADDE()
	{
	}
}
