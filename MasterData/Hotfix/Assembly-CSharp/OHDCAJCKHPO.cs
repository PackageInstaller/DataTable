using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class OHDCAJCKHPO : OKFDNLAHEJO
{
	[CompilerGenerated]
	private readonly bool JAJAALIIMJG__BackingField = true;

	[CompilerGenerated]
	private readonly uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private IGGNGIGKCGC FFOFOBKPMKD__BackingField;

	[CompilerGenerated]
	private float OGIKMMLFLHP__BackingField;

	private HashSet<BDMBBEEBBJP> LKKLICGMOFE = new HashSet<BDMBBEEBBJP>();

	private GNGCBBDALLC IPGDKGJKDNO;

	private KBCCFPEPHBO[] MLNEABGBAND;

	public bool KIINJDJJPCF
	{
		[CompilerGenerated]
		get
		{
			return JAJAALIIMJG__BackingField;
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

	public OHDCAJCKHPO(GNGCBBDALLC IPGDKGJKDNO, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM, params KBCCFPEPHBO[] MLNEABGBAND)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		this.IPGDKGJKDNO = IPGDKGJKDNO;
		this.MLNEABGBAND = MLNEABGBAND;
	}

	public OHDCAJCKHPO(BDMBBEEBBJP IEELGIJIDAL, GNGCBBDALLC IPGDKGJKDNO, FMLHEMPKNAF.NABIIGALPPO CKGCAOMHEGM, params KBCCFPEPHBO[] MLNEABGBAND)
	{
		EEHILFMHHOH__BackingField = CKGCAOMHEGM.IANKCGBEOJA();
		this.IPGDKGJKDNO = IPGDKGJKDNO;
		this.MLNEABGBAND = MLNEABGBAND;
		LKKLICGMOFE.Add(IEELGIJIDAL);
	}

	public void FLDBHGLKPNJ(BDMBBEEBBJP IEELGIJIDAL)
	{
		LKKLICGMOFE.Add(IEELGIJIDAL);
	}

	public void BCAPDAOGDPO()
	{
		if (LKKLICGMOFE.Count > 0)
		{
			JHBBJCFBLBE iPGDKGJKDNO = JHBBJCFBLBE.NBEIDALGGAH(IPGDKGJKDNO);
			if (MLNEABGBAND != null && MLNEABGBAND.Length < 4)
			{
				for (int i = 0; i < MLNEABGBAND.Length; i++)
				{
					switch (i)
					{
					case 0:
						iPGDKGJKDNO.BGHNGDJOPPC = MLNEABGBAND[i];
						break;
					case 1:
						iPGDKGJKDNO.MLFAICGELIL = MLNEABGBAND[i];
						break;
					case 2:
						iPGDKGJKDNO.MOJFFFDCIOM = MLNEABGBAND[i];
						break;
					}
				}
			}
			foreach (BDMBBEEBBJP item in LKKLICGMOFE)
			{
				item.IKGMFACKCPA(iPGDKGJKDNO);
			}
		}
		BFNMHCFDELN = IGGNGIGKCGC.End;
	}

	public void CMDIPCEEPHO()
	{
		BFNMHCFDELN = IGGNGIGKCGC.Abort;
	}

	public HashSet<BDMBBEEBBJP> EIPODMMEHIG()
	{
		/*Error: Read out of bounds.*/;
	}

	public HashSet<BDMBBEEBBJP> DPAMBCHCEKO()
	{
		return LKKLICGMOFE;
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
}
