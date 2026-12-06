using System;
using System.Runtime.CompilerServices;
using LitJson;

public class BPLNCBIJIMJ : DDPOKCJKIIF
{
	[CompilerGenerated]
	private sealed class GDDJNMKECGH
	{
		public long defaultScore;

		public GDDJNMKECGH()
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

		internal long BKCCEEPOPLL()
		{
			return defaultScore;
		}
	}

	public static readonly string FGKBDPGEDFA = "fixed_score";

	private readonly Func<long> KLODOCFGHEA;

	public MLDEKKGCFHG CPHAJOBJLKL(IServiceProvider NAPOICNDPCB, JsonData EANBKMBGOBJ)
	{
		if (OCFLEGCMJLL(EANBKMBGOBJ, out var CFPDINLKEEA))
		{
			return new AJMGMHHGKED(CFPDINLKEEA);
		}
		if (KLODOCFGHEA != null)
		{
			return new AJMGMHHGKED(KLODOCFGHEA());
		}
		return null;
	}

	public BPLNCBIJIMJ(Func<long> BBAAOCAGAPL)
	{
		KLODOCFGHEA = BBAAOCAGAPL ?? throw new ArgumentNullException("scoreProvider");
	}

	private static bool DCKHGOFHNFF(JsonData DMLAAAJAFLL, out long CFPDINLKEEA)
	{
		CFPDINLKEEA = 0L;
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		if (DMLAAAJAFLL.IsLong)
		{
			CFPDINLKEEA = (long)DMLAAAJAFLL;
			return true;
		}
		if (DMLAAAJAFLL.IsInt)
		{
			CFPDINLKEEA = (int)DMLAAAJAFLL;
			return true;
		}
		if (DMLAAAJAFLL.IsDouble)
		{
			CFPDINLKEEA = (long)Math.Round((double)DMLAAAJAFLL);
			return true;
		}
		if (DMLAAAJAFLL.IsString && long.TryParse(DMLAAAJAFLL.ToString(), out var result))
		{
			CFPDINLKEEA = result;
			return true;
		}
		return false;
	}

	public BPLNCBIJIMJ()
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

	public static int CPHAJOBJLKL(IServiceProvider NAPOICNDPCB, JsonData EANBKMBGOBJ, out AJMGMHHGKED LLMJBLCIHEN)
	{
		LLMJBLCIHEN = null;
		if (!OCFLEGCMJLL(EANBKMBGOBJ, out var CFPDINLKEEA))
		{
			if (EANBKMBGOBJ != null)
			{
				return -2;
			}
			return -1;
		}
		LLMJBLCIHEN = new AJMGMHHGKED(CFPDINLKEEA);
		return 0;
	}

	public static int PCMKFAELKIL(PHEEPCOGGGB FAPBHCGKGLH)
	{
		return FAPBHCGKGLH?.ODMBGDJNCFO(FGKBDPGEDFA, new BPLNCBIJIMJ()) ?? (-1);
	}

	private static bool OCFLEGCMJLL(JsonData DMLAAAJAFLL, out long CFPDINLKEEA)
	{
		CFPDINLKEEA = 0L;
		if (DMLAAAJAFLL == null)
		{
			return false;
		}
		if (DMLAAAJAFLL.IsObject && DMLAAAJAFLL.Keys.Contains("score"))
		{
			return DCKHGOFHNFF(DMLAAAJAFLL.get_Item("score"), out CFPDINLKEEA);
		}
		return DCKHGOFHNFF(DMLAAAJAFLL, out CFPDINLKEEA);
	}

	public BPLNCBIJIMJ(long ADIFJEDHGCD)
	{
		GDDJNMKECGH CS_0024_003C_003E8__locals2 = new GDDJNMKECGH();
		CS_0024_003C_003E8__locals2.defaultScore = ADIFJEDHGCD;
		base._002Ector();
		KLODOCFGHEA = () => CS_0024_003C_003E8__locals2.defaultScore;
	}
}
