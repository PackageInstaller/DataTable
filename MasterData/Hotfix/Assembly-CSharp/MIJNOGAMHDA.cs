using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class MIJNOGAMHDA : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private float OGIKMMLFLHP__BackingField = 0.2f;

	private BDMBBEEBBJP ADJLDNENEON;

	private GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF AGEJHIALINK;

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

	public void BCAPDAOGDPO()
	{
		DMAIBPDOCDD.BPPADJBBEHI.KDHGKJHDPLI(AGEJHIALINK);
		BFNMHCFDELN = IGGNGIGKCGC.Running;
	}

	public MIJNOGAMHDA(GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF CBJNHMPKKCN, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		AGEJHIALINK = CBJNHMPKKCN;
		ADJLDNENEON = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL;
	}

	public void Update(float PHLIBECGKMO)
	{
		if (ADJLDNENEON.DIMLPEDMIBI.HKIAHPPIIPP)
		{
			BFNMHCFDELN = IGGNGIGKCGC.End;
		}
	}

	public HashSet<BDMBBEEBBJP> DPAMBCHCEKO()
	{
		return new HashSet<BDMBBEEBBJP> { ADJLDNENEON };
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		/*Error: Read out of bounds.*/;
	}

	public void CMDIPCEEPHO()
	{
		BFNMHCFDELN = IGGNGIGKCGC.Abort;
	}
}
