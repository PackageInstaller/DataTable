using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF2.FixedMath;

public class JLKDJDCNPOP : OKFDNLAHEJO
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

	private fixV3 OPADFCOKLIM;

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
		return LKKLICGMOFE;
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		/*Error: Read out of bounds.*/;
	}

	public void CMDIPCEEPHO()
	{
		BFNMHCFDELN = IGGNGIGKCGC.Abort;
	}

	public void BCAPDAOGDPO()
	{
		if (GDLEOKDBOJD != null)
		{
			GDLEOKDBOJD.EDIEEOPCNLN(OPADFCOKLIM);
		}
		BFNMHCFDELN = IGGNGIGKCGC.End;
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

	public JLKDJDCNPOP(BDMBBEEBBJP IEELGIJIDAL, fixV3 OPADFCOKLIM, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		this.OPADFCOKLIM = OPADFCOKLIM;
		GDLEOKDBOJD = IEELGIJIDAL;
		LKKLICGMOFE.Add(GDLEOKDBOJD);
	}
}
