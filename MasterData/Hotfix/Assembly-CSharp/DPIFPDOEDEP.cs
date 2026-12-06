using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class DPIFPDOEDEP : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	private HashSet<BDMBBEEBBJP> LKKLICGMOFE = new HashSet<BDMBBEEBBJP>();

	public bool KIINJDJJPCF
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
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
		private set
		{
			FFOFOBKPMKD__BackingField = value;
		}
	}

	public float FJGEBJEBPJG => 0.5f;

	public void BCAPDAOGDPO()
	{
		foreach (BDMBBEEBBJP item in LKKLICGMOFE)
		{
			JHBBJCFBLBE iPGDKGJKDNO = JHBBJCFBLBE.NBEIDALGGAH(GNGCBBDALLC.UnitDie);
			item.IKGMFACKCPA(iPGDKGJKDNO);
			item.CBJCMKLPMJD.BKENNGMFAGL(KLLBNEAPIKC: true);
		}
		BFNMHCFDELN = IGGNGIGKCGC.Running;
	}

	public HashSet<BDMBBEEBBJP> DPAMBCHCEKO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public DPIFPDOEDEP(EFGBCNGCECE.DOPEEDDNIJF.MLKPCDNMHEN CBJNHMPKKCN, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		foreach (uint item in CBJNHMPKKCN.FDDEJNJBIID.MNHAHEHAOPG)
		{
			if (DMAIBPDOCDD.LJDOEGJAKGD.HBDBLNDHGOA(item, out var PLJIMODMACH) && PLJIMODMACH.EOOGFICNNAN != CCPAMCMKACC.Character && !LKKLICGMOFE.Contains(PLJIMODMACH))
			{
				PLJIMODMACH.NKGLAKNLJJM.EDAPCAOIBNC(ACLFMBOGKNM: true);
				LKKLICGMOFE.Add(PLJIMODMACH);
			}
		}
	}

	public void Update(float PHLIBECGKMO)
	{
		foreach (BDMBBEEBBJP item in LKKLICGMOFE)
		{
			NMHIMGJJDFL nMHIMGJJDFL = item.DIMLPEDMIBI.DABMFHCKJLB<NMHIMGJJDFL>();
			if (nMHIMGJJDFL != null && nMHIMGJJDFL.GCKEKIHDCJN)
			{
				return;
			}
		}
		BFNMHCFDELN = IGGNGIGKCGC.End;
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public void CMDIPCEEPHO()
	{
		BFNMHCFDELN = IGGNGIGKCGC.Abort;
	}
}
