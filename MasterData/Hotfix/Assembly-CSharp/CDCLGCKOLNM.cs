using System.Runtime.CompilerServices;

public struct CDCLGCKOLNM : HAJKBPMKPKJ
{
	[CompilerGenerated]
	private uint KFKEFDHDNNB__BackingField;

	[CompilerGenerated]
	private int BMDDIJINFGO__BackingField;

	public uint DECAHODEMEC
	{
		[CompilerGenerated]
		get
		{
			return KFKEFDHDNNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KFKEFDHDNNB__BackingField = value;
		}
	}

	public int GEFKPPLJBOB
	{
		[CompilerGenerated]
		get
		{
			return BMDDIJINFGO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BMDDIJINFGO__BackingField = value;
		}
	}

	public static bool CIFICAPLELP(NOIBENINIII GEEIOAEFEIG, bool DEENCDEBMMB = true)
	{
		if (GEEIOAEFEIG == null || (GEEIOAEFEIG.BINOPALHLCI && PHAMBNPEHFF.DGNIOFIBODL) || (DEENCDEBMMB && !PHAMBNPEHFF.DDJOICBAOMO(GEEIOAEFEIG)))
		{
			return false;
		}
		AIIIDGEAPCF aIIIDGEAPCF = GEEIOAEFEIG.HPMHAMDGPII?.EKECCBHMBDD;
		if (aIIIDGEAPCF == null)
		{
			return true;
		}
		if (!aIIIDGEAPCF.FENLMHJFDPP(NHMIALIMBEH.Interact))
		{
			return false;
		}
		if (!GEEIOAEFEIG.HPMHAMDGPII.DAHNMNJMPFL())
		{
			return false;
		}
		return aIIIDGEAPCF.JMACNOAHBPJ(MLOPDAPGEGH.Interact);
	}

	public void ANAKHIOHHFB(NOIBENINIII GEEIOAEFEIG)
	{
		if (DECAHODEMEC != 0)
		{
			IKGIAKKDHIC iKGIAKKDHIC = GEEIOAEFEIG.HPMHAMDGPII.JMPFMEIHELG;
			iKGIAKKDHIC.HOFNHGOGACB("IsInteract", IMBDBDFDNLH: true);
			iKGIAKKDHIC.IFCJIADCJDM("InteractItemId", DECAHODEMEC);
			iKGIAKKDHIC.JLMFMPLFJFL("InteractTime", GEFKPPLJBOB);
		}
	}

	public CDCLGCKOLNM(uint BELEJMIPJMO, int PGIFMINNOPJ)
	{
		DECAHODEMEC = BELEJMIPJMO;
		GEFKPPLJBOB = PGIFMINNOPJ;
	}

	public bool AGLNCOHJFDO(NOIBENINIII GEEIOAEFEIG)
	{
		return CIFICAPLELP(GEEIOAEFEIG, DEENCDEBMMB: false);
	}
}
