using System;
using LitJson;

public class CNLEGMOLGFF : DDPOKCJKIIF
{
	public static readonly string FGKBDPGEDFA = "uniform_dist_random";

	private static bool LIOBLPEGFKO(JsonData DMLAAAJAFLL, string JJHIEGJDPCP, out long IMBDBDFDNLH)
	{
		IMBDBDFDNLH = 0L;
		if (DMLAAAJAFLL == null || !DMLAAAJAFLL.IsObject || !DMLAAAJAFLL.Keys.Contains(JJHIEGJDPCP))
		{
			return false;
		}
		JsonData jsonData = DMLAAAJAFLL.get_Item(JJHIEGJDPCP);
		if (jsonData == null)
		{
			return false;
		}
		if (jsonData.IsLong)
		{
			IMBDBDFDNLH = (long)jsonData;
			return true;
		}
		if (jsonData.IsInt)
		{
			IMBDBDFDNLH = (int)jsonData;
			return true;
		}
		if (jsonData.IsDouble)
		{
			IMBDBDFDNLH = (long)Math.Round((double)jsonData);
			return true;
		}
		if (jsonData.IsString && long.TryParse(jsonData.ToString(), out var result))
		{
			IMBDBDFDNLH = result;
			return true;
		}
		return false;
	}

	public static int PCMKFAELKIL(PHEEPCOGGGB FAPBHCGKGLH)
	{
		return FAPBHCGKGLH?.ODMBGDJNCFO(FGKBDPGEDFA, new CNLEGMOLGFF()) ?? (-1);
	}

	public MLDEKKGCFHG CPHAJOBJLKL(IServiceProvider NAPOICNDPCB, JsonData EANBKMBGOBJ)
	{
		if (CPHAJOBJLKL(NAPOICNDPCB, EANBKMBGOBJ, out var LLMJBLCIHEN) != 0)
		{
			return null;
		}
		return LLMJBLCIHEN;
	}

	public static int CPHAJOBJLKL(IServiceProvider NAPOICNDPCB, JsonData EANBKMBGOBJ, out ANBAGEJMPND LLMJBLCIHEN)
	{
		LLMJBLCIHEN = null;
		if (!LIOBLPEGFKO(EANBKMBGOBJ, "min", out var IMBDBDFDNLH) || !LIOBLPEGFKO(EANBKMBGOBJ, "max", out var IMBDBDFDNLH2))
		{
			return -1;
		}
		if (IMBDBDFDNLH2 < IMBDBDFDNLH)
		{
			return -2;
		}
		LLMJBLCIHEN = new ANBAGEJMPND(IMBDBDFDNLH, IMBDBDFDNLH2);
		return 0;
	}

	public CNLEGMOLGFF()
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
