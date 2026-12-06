using System.Runtime.CompilerServices;
using Minigame.PlatformJump;

public abstract class DOFLDDFAMIH
{
	[CompilerGenerated]
	private string OOKBHNHKFFN__BackingField;

	[CompilerGenerated]
	private PlatformJumpItemData LELKDKHLAIB__BackingField;

	[CompilerGenerated]
	private LJNCHKEKLEG GCDFBKBKCPC__BackingField;

	[CompilerGenerated]
	private int PDPMDLFAKGG__BackingField;

	[CompilerGenerated]
	private uint HDPDBHCMIFO__BackingField;

	[CompilerGenerated]
	private uint COGELEIBLFO__BackingField;

	[CompilerGenerated]
	private float AFLKGPCMMBH__BackingField;

	[CompilerGenerated]
	private float NDJGJGDJAHC__BackingField;

	public string MOLMKCBPIAH
	{
		[CompilerGenerated]
		get
		{
			return OOKBHNHKFFN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			OOKBHNHKFFN__BackingField = value;
		}
	}

	public PlatformJumpItemData HLBEMDFFEFE
	{
		[CompilerGenerated]
		get
		{
			return LELKDKHLAIB__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			LELKDKHLAIB__BackingField = value;
		}
	}

	public LJNCHKEKLEG OOFNHKBPKHK
	{
		[CompilerGenerated]
		get
		{
			return GCDFBKBKCPC__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			GCDFBKBKCPC__BackingField = value;
		}
	}

	public int MCECGOJNAPA
	{
		[CompilerGenerated]
		get
		{
			return PDPMDLFAKGG__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			PDPMDLFAKGG__BackingField = value;
		}
	}

	public uint EEMIJBMHGML
	{
		[CompilerGenerated]
		get
		{
			return HDPDBHCMIFO__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HDPDBHCMIFO__BackingField = value;
		}
	}

	public uint JAGBPCAJLPM
	{
		[CompilerGenerated]
		get
		{
			return COGELEIBLFO__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			COGELEIBLFO__BackingField = value;
		}
	}

	public float FHGFCABIMMN
	{
		[CompilerGenerated]
		get
		{
			return AFLKGPCMMBH__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			AFLKGPCMMBH__BackingField = value;
		}
	}

	public float PEKNBPKFMBB
	{
		[CompilerGenerated]
		get
		{
			return NDJGJGDJAHC__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			NDJGJGDJAHC__BackingField = value;
		}
	}

	public abstract bool COICNIOPOCG();

	public abstract void Update(float PHLIBECGKMO);

	public abstract void BPHECINOEEH();

	public abstract void KHHAIAPMDAF(PlatformJumpPlayerController IEELGIJIDAL);

	protected DOFLDDFAMIH(string LOFOELMBDBM, PlatformJumpItemData OEDJAIAEONJ)
	{
		MOLMKCBPIAH = LOFOELMBDBM;
		HLBEMDFFEFE = OEDJAIAEONJ;
		FHGFCABIMMN = OEDJAIAEONJ.duration;
		PEKNBPKFMBB = OEDJAIAEONJ.duration;
		MCECGOJNAPA = HLBEMDFFEFE.buffId;
		if (HLBEMDFFEFE.buffId == 0)
		{
			OOFNHKBPKHK = null;
			EEMIJBMHGML = 0u;
			JAGBPCAJLPM = 0u;
		}
		else
		{
			OOFNHKBPKHK = LKPKEOCIFAI.OEMFKMDNNHM.GetDataById(HLBEMDFFEFE.buffId);
			EEMIJBMHGML = OOFNHKBPKHK.EEMIJBMHGML;
			JAGBPCAJLPM = OOFNHKBPKHK.JAGBPCAJLPM;
		}
	}
}
