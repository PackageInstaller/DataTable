using CommonFrameWork;
using LogEngine;

public class ABJOBFFEDIH
{
	public static string OBEOMPAHBIM => FFHMEDHDOCG.OHOMLCBIACF("Battle", "GF2.acf");

	public static string BGCJIJBJKHA => FFHMEDHDOCG.EBCIFAMLMLI("GF2.acf");

	public static string CKKLMEPGEBC => FFHMEDHDOCG.OHOMLCBIACF(string.Empty, "tkv_test_GF2.acf");

	public static byte[] NMIIGLJAAIG(string LJOKKHADJFE)
	{
		byte[] array = Singleton<JIHMNDGPNMF>.Instance.AMOCLINJIKO(LJOKKHADJFE);
		if (array == null)
		{
			LoggerHelper.Error("音频资源不存在·：" + LJOKKHADJFE);
		}
		return array;
	}

	public ABJOBFFEDIH()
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

	public static byte[] OCLFFPJOALG()
	{
		return NMIIGLJAAIG("Sound/UI.acb");
	}

	public static byte[] AMAHHAKKDPF()
	{
		return NMIIGLJAAIG("Sound/Girls_Frontline_ADX2_Project.acf");
	}

	public static byte[] BNKGAJBHGGB(string KAILFNFONHF)
	{
		return NMIIGLJAAIG("Voice/Ja_vo/" + KAILFNFONHF + ".acb");
	}

	public static string IHKKOLBCFLJ(string JPBPABAALBD, string EMMOGKMBEIP, string DCBMCEFFOAN = "", bool GCKPICGHAPN = false)
	{
		return FFHMEDHDOCG.OHOMLCBIACF(JPBPABAALBD, EMMOGKMBEIP + ".awb", DCBMCEFFOAN, GCKPICGHAPN);
	}

	public static byte[] PIIELNFEGCI(string KAILFNFONHF)
	{
		return NMIIGLJAAIG("Sound/" + KAILFNFONHF + ".acb");
	}

	public static byte[] GGONGHPPANF()
	{
		return NMIIGLJAAIG("Battle/Battle.acb");
	}

	public static byte[] FNBMFDKLDEH()
	{
		return NMIIGLJAAIG("Sound/AVG.acb");
	}

	public static string KMBLLHONBBA(string CJHDNFLENHD, string EMMOGKMBEIP, string DCBMCEFFOAN = "", bool GCKPICGHAPN = false)
	{
		return FFHMEDHDOCG.OHOMLCBIACF(CJHDNFLENHD, EMMOGKMBEIP + ".acb", DCBMCEFFOAN, GCKPICGHAPN);
	}

	public static string FJPFILDLKHD(string KAILFNFONHF, string NGKJKFEJOLI)
	{
		return FFHMEDHDOCG.EBCIFAMLMLI(KAILFNFONHF + NGKJKFEJOLI);
	}
}
