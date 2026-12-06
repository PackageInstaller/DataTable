using System.Runtime.CompilerServices;
using LobbyMinigame.PlatformJump;

public abstract class FLDAPMKMGAD
{
	[CompilerGenerated]
	private string OOKBHNHKFFN__BackingField;

	[CompilerGenerated]
	private LobbyPlatformJumpItemData LELKDKHLAIB__BackingField;

	[CompilerGenerated]
	private HAEAMGPOLGF GCDFBKBKCPC__BackingField;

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

	public LobbyPlatformJumpItemData HLBEMDFFEFE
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

	public HAEAMGPOLGF OOFNHKBPKHK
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

	protected FLDAPMKMGAD(string LOFOELMBDBM, LobbyPlatformJumpItemData OEDJAIAEONJ)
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
			OOFNHKBPKHK = LKPKEOCIFAI.NIHCJMBOGJN.GetDataById(HLBEMDFFEFE.buffId);
			EEMIJBMHGML = OOFNHKBPKHK.EEMIJBMHGML;
			JAGBPCAJLPM = OOFNHKBPKHK.JAGBPCAJLPM;
		}
	}

	public abstract void Update(float PHLIBECGKMO);

	public abstract bool COICNIOPOCG();

	public abstract void KHHAIAPMDAF(LobbyPlatformJumpPlayerController IEELGIJIDAL);

	public abstract void BPHECINOEEH();
}
