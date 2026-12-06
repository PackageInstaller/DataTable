using CommonFrameWork;
using UnityEngine;

public class NJPAMFJFDPJ : FAMJDPHBNPO
{
	private readonly uint FFEKBIMOLKK;

	private bool CPGHEBOKMPA;

	private uint JDEJBDBHDCH;

	private uint FPEDDMPDEJP;

	private bool GJGLEOGFCMC = true;

	public uint BJHIGAPDGBP => FFEKBIMOLKK;

	public uint BDCJABPHONE()
	{
		return FPEDDMPDEJP;
	}

	public Sprite OOIALDOLBOF()
	{
		if (CPGHEBOKMPA)
		{
			return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/CommanderInfo/Icon_Dungeon_Unite_Ex");
		}
		return APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/CommanderInfo/Icon_Dungeon_Combat");
	}

	public void KKPEKIGHIOH(GHCOFOMMAMF GLJCEGGBFHC)
	{
		if (GLJCEGGBFHC?.ACGDJJFPCCH != null)
		{
			CPGHEBOKMPA = GLJCEGGBFHC.ACGDJJFPCCH.OEEANKAJDLH;
			JDEJBDBHDCH = GLJCEGGBFHC.ACGDJJFPCCH.PHFCPKNENHD;
			FPEDDMPDEJP = GLJCEGGBFHC.ACGDJJFPCCH.CEMLMEJLBMA;
			GJGLEOGFCMC = false;
		}
	}

	public bool AFFJPPPMDLD()
	{
		JDENBPILABA jDENBPILABA = Singleton<KILGDGPEMBF>.Instance.EEACBDHKFNO();
		uint num = 0u;
		if (jDENBPILABA != null)
		{
			num = jDENBPILABA.PHFCPKNENHD;
		}
		if (num != 0 && JDEJBDBHDCH == num)
		{
			return FPEDDMPDEJP != 0;
		}
		return false;
	}

	public bool JOJBNCMGKKE()
	{
		return GJGLEOGFCMC;
	}

	public NJPAMFJFDPJ(uint IHCHOJFOAAJ)
	{
		FFEKBIMOLKK = IHCHOJFOAAJ;
	}

	public void KKPEKIGHIOH(LBLBDBAFGHJ.MKPBKKAMJMC.LFENKLNAJFE GLJCEGGBFHC)
	{
	}
}
