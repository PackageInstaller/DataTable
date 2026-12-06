using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class BJDDBJFDACJ : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private float OGIKMMLFLHP__BackingField = 0.1f;

	protected uint IFIAOCGNNBN;

	protected BDMBBEEBBJP FCMOCHCHDPI;

	protected BDMBBEEBBJP IDIDBJKFHJI;

	protected HashSet<BDMBBEEBBJP> BLGNDMEIIHG = new HashSet<BDMBBEEBBJP>();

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
		protected set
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
		protected set
		{
			OGIKMMLFLHP__BackingField = value;
		}
	}

	public HashSet<BDMBBEEBBJP> DPAMBCHCEKO()
	{
		return BLGNDMEIIHG;
	}

	public void CMDIPCEEPHO()
	{
		BFNMHCFDELN = IGGNGIGKCGC.Abort;
		FCMOCHCHDPI.GPOLBJDHLIF.AFFJFIKMNJI((int)IFIAOCGNNBN);
	}

	public BJDDBJFDACJ(EFGBCNGCECE CBJNHMPKKCN, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		IFIAOCGNNBN = CBJNHMPKKCN.AEHNFHLMEGG;
		if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(CBJNHMPKKCN.EKDIPJCKMFF, out FCMOCHCHDPI))
		{
			BLGNDMEIIHG.Add(FCMOCHCHDPI);
			FCMOCHCHDPI.NKGLAKNLJJM.EDAPCAOIBNC(ACLFMBOGKNM: true);
			FJGEBJEBPJG = FCMOCHCHDPI.GPOLBJDHLIF.LLBHNAACICM(IFIAOCGNNBN);
		}
		else
		{
			ICGIBJMKKJL.HCACLDKOOCC("找不到施法者{0}", CBJNHMPKKCN.EKDIPJCKMFF);
		}
		if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(CBJNHMPKKCN.KPAAPLGHKIO, out IDIDBJKFHJI))
		{
			BLGNDMEIIHG.Add(IDIDBJKFHJI);
			IDIDBJKFHJI.NKGLAKNLJJM.EDAPCAOIBNC(ACLFMBOGKNM: true);
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD("找不到受击者{0}", CBJNHMPKKCN.KPAAPLGHKIO);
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

	public virtual void BCAPDAOGDPO()
	{
		FCMOCHCHDPI.GPOLBJDHLIF.LAAEGJNIHHH(IFIAOCGNNBN, IDIDBJKFHJI);
		BFNMHCFDELN = IGGNGIGKCGC.Running;
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		/*Error: Read out of bounds.*/;
	}
}
