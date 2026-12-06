using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class BBDEDOJGBJN : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private float OGIKMMLFLHP__BackingField = 0.5f;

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
				BDMBBEEBBJP bDMBBEEBBJP = BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL;
				bDMBBEEBBJP.DIMLPEDMIBI.FPNPPHIPMGF(HAMJCPFIONN: true);
				bDMBBEEBBJP.DIMLPEDMIBI.DBFNAPFGDDE(HBEDBKCMDME.AMOAJNLPBCK(bDMBBEEBBJP.JOHAFKBDFPB.OACGCJKMEEC), EBBOKNPMCDD: true);
				bDMBBEEBBJP.DIMLPEDMIBI.DBFNAPFGDDE(HBEDBKCMDME.EOEHNBDNEHN(bDMBBEEBBJP.MNBPAODDDJG.INNDIKKINDJ.AEGDKGKFIEC() * 0.01f), EBBOKNPMCDD: true);
				DMAIBPDOCDD.BNNAOFANOEO.JPHEIGGPILC(DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.BDFOCHGIHLA.GIHJMENPCML(), DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.BDFOCHGIHLA.IPJBPONNCHK(), MJDKBAOGCLE: true);
			}
		}
	}

	public HashSet<BDMBBEEBBJP> DPAMBCHCEKO()
	{
		/*Error: Read out of bounds.*/;
	}

	public void BCAPDAOGDPO()
	{
		Singleton<KOOODOBOGBA>.Instance.KHMPKLBOKIJ(GMAAODLDPNI: true, FJGEBJEBPJG);
		DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.Revive);
		BFNMHCFDELN = IGGNGIGKCGC.Running;
	}

	public BBDEDOJGBJN(FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		/*Error: Read out of bounds.*/;
	}
}
