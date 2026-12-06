using System.Runtime.CompilerServices;

public class LHNAPMBFONB : LLPOKAEMIDM
{
	[CompilerGenerated]
	private string DBOHDOLKCGJ__BackingField;

	[CompilerGenerated]
	private string OOKBHNHKFFN__BackingField;

	[CompilerGenerated]
	private uint EEHILFMHHOH__BackingField;

	public string MHEOFPKFHEI
	{
		[CompilerGenerated]
		get
		{
			return DBOHDOLKCGJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DBOHDOLKCGJ__BackingField = value;
		}
	}

	public string MOLMKCBPIAH
	{
		[CompilerGenerated]
		get
		{
			return OOKBHNHKFFN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OOKBHNHKFFN__BackingField = value;
		}
	}

	public uint BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public static LHNAPMBFONB FAPPFAFNNDM(uint DOIGOCDGIPI)
	{
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(DOIGOCDGIPI);
		return new LHNAPMBFONB
		{
			MOLMKCBPIAH = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH),
			MHEOFPKFHEI = dataById.MHEOFPKFHEI + "/" + dataById.HJANMMINPGN,
			BJHIGAPDGBP = DOIGOCDGIPI
		};
	}

	public static LHNAPMBFONB MIJELGFJFNP(uint DOIGOCDGIPI)
	{
		LHNAPMBFONB lHNAPMBFONB = new LHNAPMBFONB();
		LNNBKNKBKBL dataById = LKPKEOCIFAI.OCAJBODCPPC.GetDataById(DOIGOCDGIPI);
		lHNAPMBFONB.MOLMKCBPIAH = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOLMKCBPIAH);
		lHNAPMBFONB.MHEOFPKFHEI = dataById.GPCAEFFCAME;
		lHNAPMBFONB.BJHIGAPDGBP = DOIGOCDGIPI;
		return lHNAPMBFONB;
	}

	public LHNAPMBFONB()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
