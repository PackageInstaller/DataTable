using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FOHIKFILAJE : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private float OGIKMMLFLHP__BackingField = 0.1f;

	private Vector3 DKEFJCJFPHJ;

	private uint CLNJHIOFHPI;

	public bool KIINJDJJPCF => true;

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
		private set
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

	public FOHIKFILAJE(uint CLNJHIOFHPI, Vector3 HIBJHKBGELE, float LMPKNNDBFFF, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		this.CLNJHIOFHPI = CLNJHIOFHPI;
		DKEFJCJFPHJ = HIBJHKBGELE;
		FJGEBJEBPJG = LMPKNNDBFFF;
	}

	public void CMDIPCEEPHO()
	{
		BFNMHCFDELN = IGGNGIGKCGC.Abort;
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

	public void BCAPDAOGDPO()
	{
		LKODBJLPIEC lKODBJLPIEC = DMAIBPDOCDD.NBAOPNIFJJL.NKPLDDEDIKP();
		lKODBJLPIEC.OFODMNLFFGO(DKEFJCJFPHJ);
		if (!DMAIBPDOCDD.NBAOPNIFJJL.ALKPHMHCNPG(CLNJHIOFHPI, lKODBJLPIEC).AFFJPPPMDLD())
		{
			BFNMHCFDELN = IGGNGIGKCGC.End;
		}
		else
		{
			BFNMHCFDELN = IGGNGIGKCGC.Running;
		}
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		/*Error: Read out of bounds.*/;
	}
}
