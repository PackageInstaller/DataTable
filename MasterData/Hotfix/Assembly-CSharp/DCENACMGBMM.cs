using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class DCENACMGBMM : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly bool JAJAALIIMJG__BackingField = true;

	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private float OGIKMMLFLHP__BackingField;

	public bool KIINJDJJPCF
	{
		[CompilerGenerated]
		get
		{
			return JAJAALIIMJG__BackingField;
		}
	}

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
	}

	public IGGNGIGKCGC BFNMHCFDELN
	{
		[CompilerGenerated]
		get
		{
			return FFOFOBKPMKD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public float FJGEBJEBPJG
	{
		[CompilerGenerated]
		get
		{
			return OGIKMMLFLHP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OGIKMMLFLHP__BackingField = value;
		}
	}

	public HashSet<BDMBBEEBBJP> DPAMBCHCEKO()
	{
		/*Error: Read out of bounds.*/;
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		/*Error: Read out of bounds.*/;
	}

	public DCENACMGBMM(FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
	}

	public void CMDIPCEEPHO()
	{
		BFNMHCFDELN = IGGNGIGKCGC.Abort;
	}

	public DCENACMGBMM(float LMPKNNDBFFF, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		FJGEBJEBPJG = LMPKNNDBFFF;
	}

	public void BCAPDAOGDPO()
	{
		if (FJGEBJEBPJG == 0f)
		{
			BFNMHCFDELN = IGGNGIGKCGC.End;
		}
		else
		{
			BFNMHCFDELN = IGGNGIGKCGC.Running;
		}
	}

	public void Update(float PHLIBECGKMO)
	{
		if (FJGEBJEBPJG > 0f)
		{
			FJGEBJEBPJG -= PHLIBECGKMO;
			if (FJGEBJEBPJG <= 0f)
			{
				BFNMHCFDELN = IGGNGIGKCGC.End;
			}
		}
	}
}
