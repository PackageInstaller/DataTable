using System;
using System.Collections.Generic;
using GF2.Data;

internal class PIKGOCEBFDJ : ADBGGKDAPEN, AGJJAJMOEEO, ADBLGNPIBCJ
{
	private DevelopProperty AFDOKFKDOEO;

	private DevelopProperty EHOEAJNKFKP;

	private EMPGCJBCODH PEGNLHJJMJA;

	private float MGHKEHCOCFN;

	public override void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<LJCNIKOIIOO>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public override void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		base.APPDBDPPKNO(HNHBCCDGDDP);
		AFDOKFKDOEO = DevelopProperty.None;
		EHOEAJNKFKP = DevelopProperty.None;
		PEGNLHJJMJA = (EMPGCJBCODH)0;
		MGHKEHCOCFN = 0f;
	}

	public LJCNIKOIIOO HHILHKLJOBK(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new LJCNIKOIIOO
		{
			NDLNINNCHLP = ODIFNBLDNFN(MLJAAIOBKGA),
			AFDOKFKDOEO = (int)AFDOKFKDOEO,
			EHOEAJNKFKP = (int)EHOEAJNKFKP,
			PEGNLHJJMJA = (int)PEGNLHJJMJA,
			MGHKEHCOCFN = MGHKEHCOCFN
		};
	}

	public override void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, HHILHKLJOBK(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public PIKGOCEBFDJ(DevelopProperty FBPJBMGPHGK, DevelopProperty CPKIKHNIDJD, EMPGCJBCODH ENPNIEMFOMP, float OAFCAFJOCDM)
	{
		AFDOKFKDOEO = FBPJBMGPHGK;
		EHOEAJNKFKP = CPKIKHNIDJD;
		PEGNLHJJMJA = ENPNIEMFOMP;
		MGHKEHCOCFN = OAFCAFJOCDM;
	}

	protected void KDDHKNKGMEJ(in LJCNIKOIIOO PGNEHFAJCHK, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(in PGNEHFAJCHK.NDLNINNCHLP, MLJAAIOBKGA);
		AFDOKFKDOEO = (DevelopProperty)PGNEHFAJCHK.AFDOKFKDOEO;
		EHOEAJNKFKP = (DevelopProperty)PGNEHFAJCHK.EHOEAJNKFKP;
		PEGNLHJJMJA = (EMPGCJBCODH)PGNEHFAJCHK.PEGNLHJJMJA;
		MGHKEHCOCFN = PGNEHFAJCHK.MGHKEHCOCFN;
	}

	protected override bool BFMHCGDKGGC(KPMGCBPIFBH EKPJEDFPBNJ)
	{
		if (EKPJEDFPBNJ == null)
		{
			return false;
		}
		int num = EKPJEDFPBNJ.JMJGDAGECHD(AFDOKFKDOEO);
		int num2 = EKPJEDFPBNJ.JMJGDAGECHD(EHOEAJNKFKP);
		float num3 = 0f;
		num3 = ((num2 != 0) ? ((float)num * 1f / (float)num2) : float.MaxValue);
		return PEGNLHJJMJA switch
		{
			EMPGCJBCODH.Less => num3 < MGHKEHCOCFN / 1000f, 
			EMPGCJBCODH.LessEquals => num3 <= MGHKEHCOCFN / 1000f, 
			EMPGCJBCODH.Equals => (double)Math.Abs(num3 - MGHKEHCOCFN / 1000f) < 0.0001, 
			EMPGCJBCODH.Greater => num3 > MGHKEHCOCFN / 1000f, 
			EMPGCJBCODH.GreaterEquals => num3 >= MGHKEHCOCFN / 1000f, 
			_ => false, 
		};
	}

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

	public PIKGOCEBFDJ()
	{
	}
}
