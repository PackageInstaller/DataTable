using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class MABOKEKCBHK : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private float OGIKMMLFLHP__BackingField;

	private HashSet<BDMBBEEBBJP> GNOHHKMMBFG;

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

	public MABOKEKCBHK(FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM, params uint[] PNNLKOIBBOP)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		if (PNNLKOIBBOP == null)
		{
			return;
		}
		foreach (uint iHCHOJFOAAJ in PNNLKOIBBOP)
		{
			if (DMAIBPDOCDD.LJDOEGJAKGD.ELLHBFLLHDD(iHCHOJFOAAJ, out var PLJIMODMACH))
			{
				if (GNOHHKMMBFG == null)
				{
					GNOHHKMMBFG = new HashSet<BDMBBEEBBJP>();
				}
				GNOHHKMMBFG.Add(PLJIMODMACH);
			}
		}
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public void BCAPDAOGDPO()
	{
		if (GNOHHKMMBFG == null)
		{
			BFNMHCFDELN = IGGNGIGKCGC.End;
			return;
		}
		foreach (BDMBBEEBBJP item in GNOHHKMMBFG)
		{
			if (item.DOFMJJNEHJK == ICKNDEEKFDO.Destroy)
			{
				item.DIMLPEDMIBI.DABMFHCKJLB<NMHIMGJJDFL>()?.DCKJFOOFMOF();
				DMAIBPDOCDD.LJDOEGJAKGD.MBKMLPEAIHL(item);
			}
		}
		BFNMHCFDELN = IGGNGIGKCGC.End;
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

	public HashSet<BDMBBEEBBJP> DPAMBCHCEKO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((long[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
		/*Error near IL_0003: Read out of bounds.*/;
	}
}
