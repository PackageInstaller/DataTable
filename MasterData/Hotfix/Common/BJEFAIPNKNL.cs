using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal class BJEFAIPNKNL : AGJJAJMOEEO, ADBLGNPIBCJ
{
	internal struct AOCKLMAEIFA
	{
		public uint DCNCKLOKFJM;

		public int CCFNJIAIHMB;
	}

	[CompilerGenerated]
	private uint FFOFOBKPMKD__BackingField;

	private List<AOCKLMAEIFA> MOPMBJGGKLL;

	public bool LLHJPBFFKDG;

	private bool JBPONPIFLAK;

	public uint BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public void LDNJHKNJAHK(uint DEBFDDJHJMG)
	{
		uint num = BFNMHCFDELN;
		if (JBPONPIFLAK)
		{
			for (int num2 = MOPMBJGGKLL.Count - 1; num2 >= 0; num2--)
			{
				AOCKLMAEIFA value = MOPMBJGGKLL.get_Item(num2);
				if (value.DCNCKLOKFJM == DEBFDDJHJMG)
				{
					value.CCFNJIAIHMB--;
					if (value.CCFNJIAIHMB <= 0)
					{
						MOPMBJGGKLL.RemoveAt(num2);
						DKBKNANJEIA();
					}
					else
					{
						MOPMBJGGKLL.set_Item(num2, value);
					}
					break;
				}
			}
		}
		else
		{
			BFNMHCFDELN &= ~DEBFDDJHJMG;
		}
		LLHJPBFFKDG = num != BFNMHCFDELN;
	}

	public BJEFAIPNKNL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		BFNMHCFDELN = 0u;
		HNHBCCDGDDP.CNCPCIANMPM<List<AOCKLMAEIFA>, AOCKLMAEIFA>(MOPMBJGGKLL);
		MOPMBJGGKLL = null;
		LLHJPBFFKDG = false;
		JBPONPIFLAK = false;
	}

	public void NIJCKENBIHJ()
	{
		BFNMHCFDELN = 0u;
		if (MOPMBJGGKLL != null)
		{
			MOPMBJGGKLL.Clear();
		}
		LLHJPBFFKDG = false;
	}

	protected void KDDHKNKGMEJ(in COCCKAFPIJL MPGFNCOPAIB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		BFNMHCFDELN = MPGFNCOPAIB.BFNMHCFDELN;
		List<AOCKLMAEIFA> mOPMBJGGKLL = MLJAAIOBKGA.HMAHCAJJIFG<List<AOCKLMAEIFA>, AOCKLMAEIFA>(MPGFNCOPAIB.MOPMBJGGKLL);
		MOPMBJGGKLL = mOPMBJGGKLL;
		LLHJPBFFKDG = MPGFNCOPAIB.LLHJPBFFKDG;
		JBPONPIFLAK = MPGFNCOPAIB.JBPONPIFLAK;
	}

	public COCCKAFPIJL GNLFPNIAAMM(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new COCCKAFPIJL
		{
			BFNMHCFDELN = BFNMHCFDELN,
			MOPMBJGGKLL = MLJAAIOBKGA.JFMHLCOKBOA(MOPMBJGGKLL),
			LLHJPBFFKDG = LLHJPBFFKDG,
			JBPONPIFLAK = JBPONPIFLAK
		};
	}

	public void CLMHKIKNFKA(uint DEBFDDJHJMG)
	{
		uint num = BFNMHCFDELN;
		if (JBPONPIFLAK)
		{
			for (int i = 0; i < MOPMBJGGKLL.Count; i++)
			{
				AOCKLMAEIFA value = MOPMBJGGKLL.get_Item(i);
				if (value.DCNCKLOKFJM == DEBFDDJHJMG)
				{
					value.CCFNJIAIHMB++;
					MOPMBJGGKLL.set_Item(i, value);
					return;
				}
			}
			MOPMBJGGKLL.Add(new AOCKLMAEIFA
			{
				DCNCKLOKFJM = DEBFDDJHJMG,
				CCFNJIAIHMB = 1
			});
			DKBKNANJEIA();
		}
		else
		{
			BFNMHCFDELN |= DEBFDDJHJMG;
		}
		LLHJPBFFKDG = num != BFNMHCFDELN;
	}

	public bool JMPMDLNJKKJ(uint DEBFDDJHJMG)
	{
		if (DEBFDDJHJMG != 0)
		{
			return (BFNMHCFDELN & DEBFDDJHJMG) == DEBFDDJHJMG;
		}
		return false;
	}

	private void DKBKNANJEIA()
	{
		BFNMHCFDELN = 0u;
		foreach (AOCKLMAEIFA item in MOPMBJGGKLL)
		{
			if (item.CCFNJIAIHMB > 0)
			{
				BFNMHCFDELN |= item.DCNCKLOKFJM;
			}
		}
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<COCCKAFPIJL>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, GNLFPNIAAMM(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public BJEFAIPNKNL(bool MEPJAADDEKO)
	{
		JBPONPIFLAK = MEPJAADDEKO;
		if (JBPONPIFLAK)
		{
			MOPMBJGGKLL = new List<AOCKLMAEIFA>();
		}
	}
}
