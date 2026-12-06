using System.Runtime.CompilerServices;

internal class EOCHNKAMGAL : AGJJAJMOEEO, ADBLGNPIBCJ
{
	[CompilerGenerated]
	private int PNBALAMGKMJ__BackingField;

	[CompilerGenerated]
	private int OILGABCJKLN__BackingField;

	public int KGLKJOFNCNG
	{
		[CompilerGenerated]
		get
		{
			return PNBALAMGKMJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PNBALAMGKMJ__BackingField = value;
		}
	}

	public int JNKCJHIEODG
	{
		[CompilerGenerated]
		get
		{
			return OILGABCJKLN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OILGABCJKLN__BackingField = value;
		}
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		KGLKJOFNCNG = 0;
		JNKCJHIEODG = 0;
	}

	public void EGHPBIFPDNP(int IMJEPJKHLDA)
	{
		JNKCJHIEODG -= IMJEPJKHLDA;
		if (JNKCJHIEODG < 0)
		{
			JNKCJHIEODG = 0;
		}
	}

	public void JGMALAKILFN(int IMJEPJKHLDA)
	{
		JNKCJHIEODG += IMJEPJKHLDA;
		if (JNKCJHIEODG > KGLKJOFNCNG)
		{
			JNKCJHIEODG = KGLKJOFNCNG;
		}
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, OCNHCEGHLFD(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<CGKFFNGIPEG>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public EOCHNKAMGAL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	protected void KDDHKNKGMEJ(in CGKFFNGIPEG OKPLALHKLGP, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KGLKJOFNCNG = OKPLALHKLGP.KGLKJOFNCNG;
		JNKCJHIEODG = OKPLALHKLGP.JNKCJHIEODG;
	}

	public CGKFFNGIPEG OCNHCEGHLFD(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new CGKFFNGIPEG
		{
			KGLKJOFNCNG = KGLKJOFNCNG,
			JNKCJHIEODG = JNKCJHIEODG
		};
	}
}
