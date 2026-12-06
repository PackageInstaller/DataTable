using System;
using LitJson;

public class GECKBBCGPJK : GKDENDBBCFE
{
	public static readonly string FGKBDPGEDFA = "blackboard_set_action";

	public static int PCMKFAELKIL(PHEEPCOGGGB FAPBHCGKGLH)
	{
		return FAPBHCGKGLH?.MLGBPJDKCCH(FGKBDPGEDFA, new GECKBBCGPJK()) ?? (-1);
	}

	public KJACHEJHFFE CPHAJOBJLKL(IServiceProvider NAPOICNDPCB, JsonData EANBKMBGOBJ)
	{
		JFDFENAJDAL.LDBIMIFDKNJ lDBIMIFDKNJ = LNOMHKBHGLK(EANBKMBGOBJ, out var KHIJNOPHDOJ);
		if (string.IsNullOrEmpty(lDBIMIFDKNJ.OMLJOLDNBOE))
		{
			return null;
		}
		if (!KHIJNOPHDOJ || !lDBIMIFDKNJ.PIGBKLHFGHF)
		{
			return null;
		}
		return new JFDFENAJDAL(lDBIMIFDKNJ.OMLJOLDNBOE, lDBIMIFDKNJ.DNKINNAGKKE);
	}

	public GECKBBCGPJK()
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

	private static JFDFENAJDAL.LDBIMIFDKNJ LNOMHKBHGLK(JsonData GLMFLEDLPEK, out bool KHIJNOPHDOJ)
	{
		KHIJNOPHDOJ = true;
		JFDFENAJDAL.LDBIMIFDKNJ lDBIMIFDKNJ = new JFDFENAJDAL.LDBIMIFDKNJ();
		if (GLMFLEDLPEK == null)
		{
			return lDBIMIFDKNJ;
		}
		if (GLMFLEDLPEK.Keys.Contains("key"))
		{
			lDBIMIFDKNJ.OMLJOLDNBOE = GLMFLEDLPEK.get_Item("key")?.ToString() ?? lDBIMIFDKNJ.OMLJOLDNBOE;
		}
		if (GLMFLEDLPEK.Keys.Contains("value"))
		{
			lDBIMIFDKNJ.PIGBKLHFGHF = true;
			JsonData jsonData = GLMFLEDLPEK.get_Item("value");
			int result;
			if (jsonData == null)
			{
				KHIJNOPHDOJ = false;
			}
			else if (jsonData.IsInt)
			{
				lDBIMIFDKNJ.DNKINNAGKKE = (int)jsonData;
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
					lDBIMIFDKNJ.DNKINNAGKKE = (int)num;
				}
			}
			else if (jsonData.IsString && int.TryParse((string)jsonData, out result))
			{
				lDBIMIFDKNJ.DNKINNAGKKE = result;
			}
			else
			{
				KHIJNOPHDOJ = false;
			}
		}
		return lDBIMIFDKNJ;
	}

	public static int CPHAJOBJLKL(IServiceProvider NAPOICNDPCB, JsonData EANBKMBGOBJ, out JFDFENAJDAL EKKHGACDHMG)
	{
		JFDFENAJDAL.LDBIMIFDKNJ lDBIMIFDKNJ = LNOMHKBHGLK(EANBKMBGOBJ, out var KHIJNOPHDOJ);
		if (string.IsNullOrEmpty(lDBIMIFDKNJ.OMLJOLDNBOE))
		{
			EKKHGACDHMG = null;
			return -1;
		}
		if (!KHIJNOPHDOJ || !lDBIMIFDKNJ.PIGBKLHFGHF)
		{
			EKKHGACDHMG = null;
			return -2;
		}
		EKKHGACDHMG = new JFDFENAJDAL(lDBIMIFDKNJ.OMLJOLDNBOE, lDBIMIFDKNJ.DNKINNAGKKE);
		return 0;
	}
}
