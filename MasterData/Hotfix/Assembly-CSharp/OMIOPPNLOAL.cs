using System;
using LitJson;

public class OMIOPPNLOAL : GKDENDBBCFE
{
	public static readonly string FGKBDPGEDFA = "squad_blackboard_set_action";

	public OMIOPPNLOAL()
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

	public KJACHEJHFFE CPHAJOBJLKL(IServiceProvider NAPOICNDPCB, JsonData EANBKMBGOBJ)
	{
		DOGNNCMCPEE.MOCPPAPAHOE mOCPPAPAHOE = LNOMHKBHGLK(EANBKMBGOBJ, out var KHIJNOPHDOJ);
		if (string.IsNullOrEmpty(mOCPPAPAHOE.OMLJOLDNBOE))
		{
			return null;
		}
		if (!KHIJNOPHDOJ || !mOCPPAPAHOE.PIGBKLHFGHF)
		{
			return null;
		}
		return new DOGNNCMCPEE(mOCPPAPAHOE.OMLJOLDNBOE, mOCPPAPAHOE.DNKINNAGKKE);
	}

	private static DOGNNCMCPEE.MOCPPAPAHOE LNOMHKBHGLK(JsonData GLMFLEDLPEK, out bool KHIJNOPHDOJ)
	{
		KHIJNOPHDOJ = true;
		DOGNNCMCPEE.MOCPPAPAHOE mOCPPAPAHOE = new DOGNNCMCPEE.MOCPPAPAHOE();
		if (GLMFLEDLPEK == null)
		{
			return mOCPPAPAHOE;
		}
		if (GLMFLEDLPEK.Keys.Contains("key"))
		{
			mOCPPAPAHOE.OMLJOLDNBOE = GLMFLEDLPEK.get_Item("key")?.ToString() ?? mOCPPAPAHOE.OMLJOLDNBOE;
		}
		if (GLMFLEDLPEK.Keys.Contains("value"))
		{
			mOCPPAPAHOE.PIGBKLHFGHF = true;
			JsonData jsonData = GLMFLEDLPEK.get_Item("value");
			int result;
			if (jsonData == null)
			{
				KHIJNOPHDOJ = false;
			}
			else if (jsonData.IsInt)
			{
				mOCPPAPAHOE.DNKINNAGKKE = (int)jsonData;
			}
			else if (jsonData.IsLong)
			{
				long num = (long)jsonData;
				if (num < int.MinValue || num > int.MaxValue)
				{
					KHIJNOPHDOJ = false;
				}
				else
				{
					mOCPPAPAHOE.DNKINNAGKKE = (int)num;
				}
			}
			else if (jsonData.IsString && int.TryParse((string)jsonData, out result))
			{
				mOCPPAPAHOE.DNKINNAGKKE = result;
			}
			else
			{
				KHIJNOPHDOJ = false;
			}
		}
		return mOCPPAPAHOE;
	}

	public static int PCMKFAELKIL(PHEEPCOGGGB FAPBHCGKGLH)
	{
		return FAPBHCGKGLH?.MLGBPJDKCCH(FGKBDPGEDFA, new OMIOPPNLOAL()) ?? (-1);
	}

	public static int CPHAJOBJLKL(IServiceProvider NAPOICNDPCB, JsonData EANBKMBGOBJ, out DOGNNCMCPEE EKKHGACDHMG)
	{
		DOGNNCMCPEE.MOCPPAPAHOE mOCPPAPAHOE = LNOMHKBHGLK(EANBKMBGOBJ, out var KHIJNOPHDOJ);
		if (string.IsNullOrEmpty(mOCPPAPAHOE.OMLJOLDNBOE))
		{
			EKKHGACDHMG = null;
			return -1;
		}
		if (!KHIJNOPHDOJ || !mOCPPAPAHOE.PIGBKLHFGHF)
		{
			EKKHGACDHMG = null;
			return -2;
		}
		EKKHGACDHMG = new DOGNNCMCPEE(mOCPPAPAHOE.OMLJOLDNBOE, mOCPPAPAHOE.DNKINNAGKKE);
		return 0;
	}
}
