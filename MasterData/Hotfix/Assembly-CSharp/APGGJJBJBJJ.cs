using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class APGGJJBJBJJ : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private float OGIKMMLFLHP__BackingField = 0.5f;

	private HashSet<BDMBBEEBBJP> LKKLICGMOFE = new HashSet<BDMBBEEBBJP>();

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

	public APGGJJBJBJJ(EFGBCNGCECE.DOPEEDDNIJF.MLKPCDNMHEN CBJNHMPKKCN, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		foreach (DGJLFHADLFC item in CBJNHMPKKCN.CDNIGNNHPKN.KFNMHJOJCOP)
		{
			BDMBBEEBBJP bDMBBEEBBJP = DMAIBPDOCDD.LJDOEGJAKGD.NNFADBALEHG(item, KECMJIJHEPD.PKAHHCEKBPK.DICICPAMGPP);
			bDMBBEEBBJP.NKGLAKNLJJM.EDAPCAOIBNC(ACLFMBOGKNM: true);
			bDMBBEEBBJP.NKGLAKNLJJM.NNDFAHGIDBF(JLDANEKNAAH: false);
			LKKLICGMOFE.Add(bDMBBEEBBJP);
		}
	}

	public void CMDIPCEEPHO()
	{
		BFNMHCFDELN = IGGNGIGKCGC.Abort;
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		/*Error: Read out of bounds.*/;
	}

	public void BCAPDAOGDPO()
	{
		foreach (BDMBBEEBBJP item in LKKLICGMOFE)
		{
			item.NKGLAKNLJJM.NNDFAHGIDBF(JLDANEKNAAH: true);
		}
		BFNMHCFDELN = IGGNGIGKCGC.Running;
	}

	public HashSet<BDMBBEEBBJP> DPAMBCHCEKO()
	{
		return LKKLICGMOFE;
	}
}
