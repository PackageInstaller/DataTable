using System;
using System.Runtime.CompilerServices;

public sealed class DMIHKOCAINA
{
	[CompilerGenerated]
	private static DMIHKOCAINA PAOHMIJMEPF__BackingField;

	public static Func<FEBAGDKOGAO> MAOFCHNDBCH;

	[CompilerGenerated]
	private readonly AIHDDAHOKDH PBAHPMAOHBB__BackingField;

	[CompilerGenerated]
	private readonly FEBAGDKOGAO DFLKNLHJKOC__BackingField;

	public static DMIHKOCAINA CPBCCELOMJJ
	{
		[CompilerGenerated]
		get
		{
			return PAOHMIJMEPF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PAOHMIJMEPF__BackingField = value;
		}
	}

	public AIHDDAHOKDH KFFDPKCLPJH
	{
		[CompilerGenerated]
		get
		{
			return PBAHPMAOHBB__BackingField;
		}
	}

	public FEBAGDKOGAO HIAOJFFNJJP
	{
		[CompilerGenerated]
		get
		{
			return DFLKNLHJKOC__BackingField;
		}
	}

	public void CIHOBLAFLGL()
	{
		HIAOJFFNJJP.DJFLDIGDAMB();
		if (CPBCCELOMJJ == this)
		{
			CPBCCELOMJJ = null;
			ACICDLHOIDK.DNGOOEBKGBL(null);
		}
	}

	private DMIHKOCAINA(AIHDDAHOKDH FCCOCILHOGN, FEBAGDKOGAO FCDKIJEAMOF)
	{
		PBAHPMAOHBB__BackingField = FCCOCILHOGN;
		DFLKNLHJKOC__BackingField = FCDKIJEAMOF;
	}

	public static DMIHKOCAINA DPKIFEBIKEK(MIJDIDLBAPH POCGMANGLML)
	{
		CPBCCELOMJJ?.CIHOBLAFLGL();
		DMIHKOCAINA dMIHKOCAINA = (CPBCCELOMJJ = new DMIHKOCAINA(new AIHDDAHOKDH(POCGMANGLML), MAOFCHNDBCH?.Invoke() ?? DIBEFILPODD.IMEHFOJFKKB));
		ACICDLHOIDK.DNGOOEBKGBL(dMIHKOCAINA.KFFDPKCLPJH);
		return dMIHKOCAINA;
	}
}
