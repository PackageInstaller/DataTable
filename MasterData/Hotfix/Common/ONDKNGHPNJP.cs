using System.ComponentModel;

internal class ONDKNGHPNJP : CKANNGAJHFO, AGJJAJMOEEO, ADBLGNPIBCJ
{
	private enum LJOPJLLLCLM
	{
		[Description("新增天气")]
		Add = 1,
		[Description("去除天气")]
		Remove
	}

	public override void BHJJHABHLIL()
	{
		base.BHJJHABHLIL();
		IBNMKMMAJFP.DFPDKHOOKMJ dFPDKHOOKMJ = ODAKPMNCPFP.AEFKIJPCDEE;
		PNMADOJKAEO pNMADOJKAEO = MLIILGAIONG.EOIENIKJIGN;
		switch ((LJOPJLLLCLM)dFPDKHOOKMJ.KDBPKNFMCPI)
		{
		case LJOPJLLLCLM.Add:
			pNMADOJKAEO.INAJLNNIABE(dFPDKHOOKMJ.BCGNEJGHNHL);
			break;
		case LJOPJLLLCLM.Remove:
			pNMADOJKAEO.ECPDGJACCBP(dFPDKHOOKMJ.BCGNEJGHNHL);
			break;
		default:
			NKPCJIMOOLG.HCACLDKOOCC($"未处理的天气事件类型:{dFPDKHOOKMJ.KDBPKNFMCPI}  StageEvent表id:{ODAKPMNCPFP.BJHIGAPDGBP}");
			break;
		}
	}

	public ONDKNGHPNJP()
	{
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Read out of bounds.*/;
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, MLJMIJKJJJJ(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public MFFPGAEIANF MLJMIJKJJJJ(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new MFFPGAEIANF
		{
			NDLNINNCHLP = DMLOENMLFBJ(MLJAAIOBKGA)
		};
	}

	public ONDKNGHPNJP(INNEPKDCCGK LBAGFFMFJLC, IBNMKMMAJFP PIHEALAPANH)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0009: Stack underflow*/ <= /*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected void KDDHKNKGMEJ(in MFFPGAEIANF MNMODBALFPD, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in MNMODBALFPD.NDLNINNCHLP, MLJAAIOBKGA);
	}

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<MFFPGAEIANF>(ICHKEFEMKFB), MLJAAIOBKGA);
	}
}
