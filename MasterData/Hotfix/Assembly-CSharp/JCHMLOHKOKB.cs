using System.Runtime.CompilerServices;
using CommonFrameWork;

public class JCHMLOHKOKB
{
	[CompilerGenerated]
	private uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private KKIBKFAMDBB BLHNFDHOODB__BackingField;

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

	public KKIBKFAMDBB IFADHALPIOF
	{
		[CompilerGenerated]
		get
		{
			return BLHNFDHOODB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BLHNFDHOODB__BackingField = value;
		}
	}

	public uint NAEJIDJEDKH
	{
		get
		{
			if (!OCMKMMFMIAG)
			{
				return Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.NewSystem, BJHIGAPDGBP);
			}
			return DAGGMHBMIGC;
		}
	}

	public uint DAGGMHBMIGC => IFADHALPIOF.HBKAGACFDJP;

	public bool OCMKMMFMIAG => EIODNKMIMFA;

	public bool EIODNKMIMFA => Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.NewSystem, BJHIGAPDGBP);

	public bool DKDFJMPGGEJ
	{
		get
		{
			if (NAEJIDJEDKH >= DAGGMHBMIGC)
			{
				return !EIODNKMIMFA;
			}
			return false;
		}
	}

	private JCHMLOHKOKB()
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

	public static JCHMLOHKOKB EAICCBIHGJE(uint EMOAEIIAJCD)
	{
		KKIBKFAMDBB dataById = LKPKEOCIFAI.PFLAHFBLNPN.GetDataById(EMOAEIIAJCD);
		if (dataById != null)
		{
			return new JCHMLOHKOKB
			{
				BJHIGAPDGBP = EMOAEIIAJCD,
				IFADHALPIOF = dataById
			};
		}
		return null;
	}
}
