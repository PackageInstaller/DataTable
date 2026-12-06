using System.Runtime.CompilerServices;

public struct HDPNPLCJOLL
{
	[CompilerGenerated]
	private JBFDAJKEGCI KPNNAHBKOBF__BackingField;

	[CompilerGenerated]
	private uint MMFEFAEFMLK__BackingField;

	private uint FFEKBIMOLKK;

	public JBFDAJKEGCI OJBADDCFKGM
	{
		[CompilerGenerated]
		get
		{
			return KPNNAHBKOBF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KPNNAHBKOBF__BackingField = value;
		}
	}

	public uint GIJACPNFDLI
	{
		[CompilerGenerated]
		get
		{
			return MMFEFAEFMLK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MMFEFAEFMLK__BackingField = value;
		}
	}

	public uint BJHIGAPDGBP => FFEKBIMOLKK;

	public bool GPLALFMHHMK
	{
		get
		{
			if (OJBADDCFKGM != null && !OJBADDCFKGM.OGIBJMPHBCJ)
			{
				return FFEKBIMOLKK == OJBADDCFKGM.DECAHODEMEC;
			}
			return false;
		}
	}

	public void FEFCMDCNIAL(uint IHCHOJFOAAJ, uint NDJODELPCEN, JBFDAJKEGCI OEHBJHOIKDN)
	{
		FFEKBIMOLKK = IHCHOJFOAAJ;
		GIJACPNFDLI = NDJODELPCEN;
		OJBADDCFKGM = OEHBJHOIKDN;
	}

	public void GCOIBHGFMOC()
	{
		DMAIBPDOCDD.DFEEPCCOFGG.NALMLFBHNBK(this);
	}

	public bool AFFJPPPMDLD()
	{
		return FFEKBIMOLKK != 0;
	}

	public void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		if (GPLALFMHHMK)
		{
			OJBADDCFKGM.FCHGPGONDMM(KGLHBNLBMMA);
		}
	}
}
