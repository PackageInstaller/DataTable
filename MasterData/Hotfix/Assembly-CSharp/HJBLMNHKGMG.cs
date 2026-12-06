using System.Runtime.CompilerServices;
using CommonFrameWork;

public class HJBLMNHKGMG
{
	[CompilerGenerated]
	private uint EEHILFMHHOH__BackingField;

	[CompilerGenerated]
	private GNJOHGMEPAA PBHMMPKKAOO__BackingField;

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

	public GNJOHGMEPAA JKBFIAPPDKF
	{
		[CompilerGenerated]
		get
		{
			return PBHMMPKKAOO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PBHMMPKKAOO__BackingField = value;
		}
	}

	public int NAEJIDJEDKH => Singleton<IPEAKAMJFIH>.Instance.IAGFAKLHOJO(BJHIGAPDGBP);

	public uint DAGGMHBMIGC => JKBFIAPPDKF.HBKAGACFDJP;

	public bool EIODNKMIMFA => NAEJIDJEDKH >= DAGGMHBMIGC;

	public PNJFNFMIEAA BFNMHCFDELN
	{
		get
		{
			if (!EIODNKMIMFA)
			{
				return PNJFNFMIEAA.NotComplete;
			}
			return PNJFNFMIEAA.Received;
		}
	}

	public static HJBLMNHKGMG IHKLFBDIPGC(uint HNPMAKOFEGO)
	{
		GNJOHGMEPAA dataById = LKPKEOCIFAI.LHECEFKGDKE.GetDataById(HNPMAKOFEGO);
		if (dataById == null)
		{
			return null;
		}
		return new HJBLMNHKGMG
		{
			BJHIGAPDGBP = HNPMAKOFEGO,
			JKBFIAPPDKF = dataById
		};
	}

	private HJBLMNHKGMG()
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
