using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class IAKAKPAMBJE : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly bool JAJAALIIMJG__BackingField = true;

	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private float OGIKMMLFLHP__BackingField;

	private HashSet<BDMBBEEBBJP> LKKLICGMOFE = new HashSet<BDMBBEEBBJP>();

	private BDMBBEEBBJP GDLEOKDBOJD;

	private bool ECACABAAFDJ;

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

	public void CMDIPCEEPHO()
	{
		BFNMHCFDELN = IGGNGIGKCGC.Abort;
	}

	public HashSet<BDMBBEEBBJP> DPAMBCHCEKO()
	{
		return LKKLICGMOFE;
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

	public IAKAKPAMBJE(BDMBBEEBBJP IEELGIJIDAL, bool ECACABAAFDJ, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		this.ECACABAAFDJ = ECACABAAFDJ;
		GDLEOKDBOJD = IEELGIJIDAL;
		LKKLICGMOFE.Add(GDLEOKDBOJD);
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		/*Error: Read out of bounds.*/;
	}

	public void BCAPDAOGDPO()
	{
		if (GDLEOKDBOJD != null)
		{
			GDLEOKDBOJD.NKGLAKNLJJM.JOAKNDDDMGP(ECACABAAFDJ);
		}
		BFNMHCFDELN = IGGNGIGKCGC.End;
	}
}
