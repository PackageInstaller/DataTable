using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class DBAANJALAPE : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private float OGIKMMLFLHP__BackingField = 0.1f;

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

	public DBAANJALAPE(EFGBCNGCECE.DOPEEDDNIJF.MLKPCDNMHEN CBJNHMPKKCN, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		if (CBJNHMPKKCN == null || CBJNHMPKKCN.OMIMHJOIENA == null)
		{
			return;
		}
		foreach (EFGBCNGCECE.DOPEEDDNIJF.HEBAAAENKJJ item in CBJNHMPKKCN.OMIMHJOIENA.IBPMKGLKAGO)
		{
			if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(item.BJHIGAPDGBP, out var PLJIMODMACH))
			{
				PLJIMODMACH.BEFNDFPBKPC.BLMKHCDIEKN.DFBLLFKCJKJ = item.DFBLLFKCJKJ;
				LKKLICGMOFE.Add(PLJIMODMACH);
			}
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
		BKOICDLGHDG bKOICDLGHDG = BADMHDJFNBB.NJDAHKKCOKB.BEBOEJBKKKN.OAIDGFPABCL;
		bKOICDLGHDG.GHKNAIKIELF(LKKLICGMOFE);
		FJGEBJEBPJG = bKOICDLGHDG.FIAJCLNOHFC();
		BFNMHCFDELN = IGGNGIGKCGC.Running;
	}
}
