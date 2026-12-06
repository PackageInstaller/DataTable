using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class PDGEOIKLCPM : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private readonly float OGIKMMLFLHP__BackingField;

	private HashSet<GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF> ILNELNPJCOB = new HashSet<GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF>();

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
	}

	public void Update(float PHLIBECGKMO)
	{
	}

	public PDGEOIKLCPM(FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
	}

	public void CMDIPCEEPHO()
	{
		BFNMHCFDELN = IGGNGIGKCGC.Abort;
		foreach (GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF item in ILNELNPJCOB)
		{
			DMAIBPDOCDD.BPPADJBBEHI.KDHGKJHDPLI(item);
		}
	}

	public void LDMLDKJPKDI(GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF CBJNHMPKKCN)
	{
		ILNELNPJCOB.Add(CBJNHMPKKCN);
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		/*Error: Read out of bounds.*/;
	}

	public HashSet<BDMBBEEBBJP> DPAMBCHCEKO()
	{
		/*Error: Read out of bounds.*/;
	}

	public void BCAPDAOGDPO()
	{
		foreach (GBDDENNDLIH.AHMHENJLGLJ.IBFKLKEPDHF item in ILNELNPJCOB)
		{
			DMAIBPDOCDD.BPPADJBBEHI.KDHGKJHDPLI(item);
		}
		BFNMHCFDELN = IGGNGIGKCGC.End;
	}
}
