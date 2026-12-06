using System.Runtime.CompilerServices;

public class PEOJLDELLEO : PCLOHHJANJL
{
	[CompilerGenerated]
	private DJHMCBKNEHA LBGPLPCFIFN__BackingField;

	[CompilerGenerated]
	private MHPGBDFAJDN PAHDBHDLJHC__BackingField;

	public DJHMCBKNEHA DLIOGPHHGBC
	{
		[CompilerGenerated]
		get
		{
			return LBGPLPCFIFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LBGPLPCFIFN__BackingField = value;
		}
	}

	public MHPGBDFAJDN NDABFKOEFNG
	{
		[CompilerGenerated]
		get
		{
			return PAHDBHDLJHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PAHDBHDLJHC__BackingField = value;
		}
	}

	protected override bool FEIGKOPOJHI()
	{
		if (DLIOGPHHGBC == null)
		{
			return false;
		}
		return base.FEIGKOPOJHI();
	}

	public string GDBGPKAELPN()
	{
		return JPKBLHJDOAI.MEKONCAOKFG(NDABFKOEFNG.APFFCLMCJAH);
	}

	protected override void CCHJCIGJJDH()
	{
		HHCGBIIMFED.OMIBMHHMEMM.NBIDDKCPJNI = DLIOGPHHGBC.IEHIOEDNFAH * 10000000 + NDABFKOEFNG.PBCFNHDFBKI;
		HHCGBIIMFED.OMIBMHHMEMM.MEGBENKDIPG(JPKBLHJDOAI.MEKONCAOKFG(DLIOGPHHGBC.AFPNLEODIBB));
		HHCGBIIMFED.OMIBMHHMEMM.CEJLOKCKGEN(LEGMADIIOEP.None);
	}

	public PEOJLDELLEO(BDNMKOMGJCE NLNIODAMACF)
	{
		DLIOGPHHGBC = LKPKEOCIFAI.CAHMMFFLNEI.GetDataById(NLNIODAMACF.NIGNAOPNOIE);
		NDABFKOEFNG = LKPKEOCIFAI.FNPBBPOIDEL.GetDataById(NLNIODAMACF.ILPFBONJBCK);
	}
}
