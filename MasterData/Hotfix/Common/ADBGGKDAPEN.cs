using System.Collections.Generic;

internal abstract class ADBGGKDAPEN : AGJJAJMOEEO, ADBLGNPIBCJ
{
	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<GNJDBPOENCL>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	protected abstract bool BFMHCGDKGGC(KPMGCBPIFBH EKPJEDFPBNJ);

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, ODIFNBLDNFN(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public void BLJNNJPPFNK(INNEPKDCCGK LBAGFFMFJLC, MHPFNCHNKOP OIPNMIIEPGM, in List<KPMGCBPIFBH> BJCCGDDGGIB, ref List<KPMGCBPIFBH> INLLEKFIGMN)
	{
		if (OIPNMIIEPGM == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("parameters is null!");
		}
		else if (BJCCGDDGGIB == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("inContainer is null!");
		}
		else if (INLLEKFIGMN == null)
		{
			NKPCJIMOOLG.HCACLDKOOCC("outContainer is null!");
		}
		else
		{
			if (BJCCGDDGGIB.Count == 0)
			{
				return;
			}
			List<KPMGCBPIFBH> INLLEKFIGMN2 = global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.BPNNBLKPKGL();
			IAADDIAHBPC(LBAGFFMFJLC, OIPNMIIEPGM, in BJCCGDDGGIB, ref INLLEKFIGMN2);
			foreach (KPMGCBPIFBH item in INLLEKFIGMN2)
			{
				if (item != null && BFMHCGDKGGC(item))
				{
					INLLEKFIGMN.Add(item);
				}
			}
			global::CBJBMMNFNCJ<List<KPMGCBPIFBH>>.ReleaseGlobal(INLLEKFIGMN2);
		}
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public GNJDBPOENCL ODIFNBLDNFN(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return default;
	}

	public ADBGGKDAPEN()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	protected void KDDHKNKGMEJ(in GNJDBPOENCL AECHGLOBCOK, EEOOCJKKFLF MLJAAIOBKGA)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	protected abstract void IAADDIAHBPC(INNEPKDCCGK LBAGFFMFJLC, MHPFNCHNKOP OIPNMIIEPGM, in List<KPMGCBPIFBH> BJCCGDDGGIB, ref List<KPMGCBPIFBH> INLLEKFIGMN);
}
