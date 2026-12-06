using System;
using LitJson;

public class FOHDCPBDIIP : DDPOKCJKIIF
{
	public static readonly string FGKBDPGEDFA = "normal_dist_random";

	public static int PCMKFAELKIL(PHEEPCOGGGB FAPBHCGKGLH)
	{
		return FAPBHCGKGLH?.ODMBGDJNCFO(FGKBDPGEDFA, new FOHDCPBDIIP()) ?? (-1);
	}

	public MLDEKKGCFHG CPHAJOBJLKL(IServiceProvider NAPOICNDPCB, JsonData EANBKMBGOBJ)
	{
		if (CPHAJOBJLKL(NAPOICNDPCB, EANBKMBGOBJ, out var LLMJBLCIHEN) != 0)
		{
			return null;
		}
		return LLMJBLCIHEN;
	}

	private static bool PFNCECONPHN(JsonData DMLAAAJAFLL, string JJHIEGJDPCP, out double IMBDBDFDNLH)
	{
		IMBDBDFDNLH = 0.0;
		if (DMLAAAJAFLL == null || !DMLAAAJAFLL.IsObject || !DMLAAAJAFLL.Keys.Contains(JJHIEGJDPCP))
		{
			return false;
		}
		JsonData jsonData = DMLAAAJAFLL.get_Item(JJHIEGJDPCP);
		if (jsonData == null)
		{
			return false;
		}
		if (jsonData.IsDouble)
		{
			IMBDBDFDNLH = (double)jsonData;
			return true;
		}
		if (jsonData.IsInt)
		{
			IMBDBDFDNLH = (int)jsonData;
			return true;
		}
		if (jsonData.IsLong)
		{
			IMBDBDFDNLH = (long)jsonData;
			return true;
		}
		if (jsonData.IsString && double.TryParse(jsonData.ToString(), out var result))
		{
			IMBDBDFDNLH = result;
			return true;
		}
		return false;
	}

	public FOHDCPBDIIP()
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

	public static int CPHAJOBJLKL(IServiceProvider NAPOICNDPCB, JsonData EANBKMBGOBJ, out ANOIHCLBFPB LLMJBLCIHEN)
	{
		LLMJBLCIHEN = null;
		if (!PFNCECONPHN(EANBKMBGOBJ, "mean", out var IMBDBDFDNLH) | !PFNCECONPHN(EANBKMBGOBJ, "stddev", out var IMBDBDFDNLH2))
		{
			return -1;
		}
		if (IMBDBDFDNLH2 <= 0.0)
		{
			return -2;
		}
		LLMJBLCIHEN = new ANOIHCLBFPB(IMBDBDFDNLH, IMBDBDFDNLH2);
		return 0;
	}
}
