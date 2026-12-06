using MICASDK;

public class JNPNBDMGFKB
{
	public enum JEJPLLIPMBJ
	{
		NotSupport = 0,
		Mobile = 1,
		PlayStation = 2,
		NintendoSwitch = 4,
		PC = 8
	}

	public enum CFCLNGNLOPD
	{
		Simple_Chinese,
		Traditional_Chinese
	}

	public static uint EKOGONFOPIO = 2u;

	public static string PPLNJFDKLCL = "192.168.1.99";

	public static int EPMDIGEFOPN = 11001;

	public static string AHPGMHMLGHD = "GF2_Exilium";

	public static CFCLNGNLOPD BADFEHKMJGC = CFCLNGNLOPD.Simple_Chinese;

	public static JEJPLLIPMBJ MJHMIHKLABF
	{
		get
		{
			if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public static string HBNGBGCDAEO()
	{
		return "Girl Frontline 2";
	}

	public static int CJHKNBGCAFD()
	{
		return 1;
	}

	public static void OGJLOOLDAGM(ref string KEPLOJABKMO, ref int ECMOCKMILON)
	{
		if (GameRoot.Instance.LoginServerType == -1)
		{
			KEPLOJABKMO = PPLNJFDKLCL;
			ECMOCKMILON = EPMDIGEFOPN;
		}
		else if (GameRoot.Instance.LoginServerType == 0 && GameRoot.Instance.PlatformType == PlatformSetting.PlatformType.IOS)
		{
			KEPLOJABKMO = "Not Use This Value";
			ECMOCKMILON = int.MaxValue;
		}
	}

	public JNPNBDMGFKB()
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

	public static string KACLCFKLFBG()
	{
		return "1.0.0";
	}

	public static string OJGANDGPEJO()
	{
		return "com.sunborn.girlfrontline2";
	}

	public static string LJAODKNEAPE()
	{
		return "Sunborn Game";
	}

	public static string BIKMBCBOHLI()
	{
		if (GameRoot.Instance.LoginServerType == -1)
		{
			return "http://192.168.10.48/";
		}
		if (GameRoot.Instance.LoginServerType == 0 && GameRoot.Instance.PlatformType == PlatformSetting.PlatformType.IOS)
		{
			return "http://cdn.xx.com/apple_2/";
		}
		return "Null Path";
	}
}
