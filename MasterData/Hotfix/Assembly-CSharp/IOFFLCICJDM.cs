using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class IOFFLCICJDM : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private float OGIKMMLFLHP__BackingField = 0.1f;

	private HashSet<BDMBBEEBBJP> LKKLICGMOFE = new HashSet<BDMBBEEBBJP>();

	private BDMBBEEBBJP GDLEOKDBOJD;

	private uint AGJGCDIDOIH;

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

	public void BCAPDAOGDPO()
	{
		if (GDLEOKDBOJD == null)
		{
			BFNMHCFDELN = IGGNGIGKCGC.End;
			return;
		}
		GDLEOKDBOJD.LJLGPNJMHOH.LPPAJJGAGKC(AGJGCDIDOIH, KEPKGPJDHAP.FromPerform);
		BFNMHCFDELN = IGGNGIGKCGC.Running;
	}

	public HashSet<BDMBBEEBBJP> DPAMBCHCEKO()
	{
		return LKKLICGMOFE;
	}

	public void CMDIPCEEPHO()
	{
		BFNMHCFDELN = IGGNGIGKCGC.Abort;
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		/*Error: Read out of bounds.*/;
	}

	public IOFFLCICJDM(DGJLFHADLFC.CAIPNONDJJK.FAADKBIGABD CBJNHMPKKCN, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		AGJGCDIDOIH = (uint)CBJNHMPKKCN.HBFAEFCEEGG.MHMFANKANBA;
		if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(CBJNHMPKKCN.BJHIGAPDGBP, out GDLEOKDBOJD))
		{
			LKKLICGMOFE.Add(GDLEOKDBOJD);
			GDLEOKDBOJD.NKGLAKNLJJM.EDAPCAOIBNC(ACLFMBOGKNM: true);
			FJGEBJEBPJG = GDLEOKDBOJD.NKGLAKNLJJM.NJPOLHALDBE(AGJGCDIDOIH);
		}
	}
}
