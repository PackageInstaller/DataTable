public class POFAAHAHKEF
{
	private const string BNMHIMFMCPI = "DarKovLocalSetting/QuickRelease/{0}";

	public static void BJEPMJNGKMM(uint GLMHFKJLMDP, bool JLCIFGFMKLI)
	{
		GameSettingConfig.SetBool($"DarKovLocalSetting/QuickRelease/{GLMHFKJLMDP}", JLCIFGFMKLI);
	}

	public POFAAHAHKEF()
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

	public static bool JKGIKKFLHCA(uint GLMHFKJLMDP, out bool PLDNADKNAIA)
	{
		string attr = $"DarKovLocalSetting/QuickRelease/{GLMHFKJLMDP}";
		if (GameSettingConfig.HasKey(attr))
		{
			PLDNADKNAIA = GameSettingConfig.GetBool(attr);
			return true;
		}
		PLDNADKNAIA = false;
		return false;
	}

	public static bool MDEKNMNLDME(uint GLMHFKJLMDP, uint MFEDIPDEJIO)
	{
		string attr = $"DarKovLocalSetting/QuickRelease/{GLMHFKJLMDP}";
		bool defaultInt = false;
		uint num = LBKIEKEGODH.OHNNAHEMAEK(GLMHFKJLMDP, MFEDIPDEJIO);
		if (num != 0)
		{
			AIDEPNELMKP dataById = LKPKEOCIFAI.NCGIKCIFDFP.GetDataById(num);
			if (dataById != null)
			{
				defaultInt = dataById.GNKENGDMLFL != 0;
			}
		}
		return GameSettingConfig.GetBool(attr, defaultInt);
	}
}
