using System.Runtime.CompilerServices;

public class KMBIIMNIHCA : PCLOHHJANJL
{
	[CompilerGenerated]
	private OLMCFGLICAG LBGPLPCFIFN__BackingField;

	public uint DNFLJBBMKBJ => DLIOGPHHGBC.DFIEAENAOEP;

	public OLMCFGLICAG DLIOGPHHGBC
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

	protected override bool FEIGKOPOJHI()
	{
		if (DLIOGPHHGBC == null)
		{
			return false;
		}
		return base.FEIGKOPOJHI();
	}

	public bool POBADBOHDDD()
	{
		if (!FEIGKOPOJHI())
		{
			return false;
		}
		LEGMADIIOEP lEGMADIIOEP = (LEGMADIIOEP)DLIOGPHHGBC.NLCEOGLCJCH;
		if (lEGMADIIOEP == LEGMADIIOEP.InteractSuccessByType || lEGMADIIOEP == LEGMADIIOEP.LootCollectDynamic)
		{
			return true;
		}
		return false;
	}

	protected override void CCHJCIGJJDH()
	{
		HHCGBIIMFED.OMIBMHHMEMM.NBIDDKCPJNI = DLIOGPHHGBC.IEHIOEDNFAH;
		HHCGBIIMFED.OMIBMHHMEMM.MEGBENKDIPG(JPKBLHJDOAI.MEKONCAOKFG(DLIOGPHHGBC.ODABMLGKIBL));
		HHCGBIIMFED.OMIBMHHMEMM.CEJLOKCKGEN((LEGMADIIOEP)DLIOGPHHGBC.NLCEOGLCJCH);
	}

	public KMBIIMNIHCA(BDNMKOMGJCE NLNIODAMACF)
	{
		DLIOGPHHGBC = LKPKEOCIFAI.MNFGBAFKLIJ.GetDataById(NLNIODAMACF.ILPFBONJBCK);
	}
}
