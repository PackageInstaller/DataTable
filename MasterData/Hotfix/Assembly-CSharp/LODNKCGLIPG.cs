public class LODNKCGLIPG
{
	public static string KKADIAIBFPI()
	{
		return GameRoot.Instance.AdapterPlatform switch
		{
			JNPNBDMGFKB.JEJPLLIPMBJ.Mobile => "MemoryControl_Mobile", 
			JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch => "MemoryControl_Switch", 
			JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation => "MemoryControl_PS", 
			_ => "MemoryControl_PC", 
		};
	}

	public static string MHFBCLFGHEA()
	{
		switch (GameRoot.Instance.AdapterPlatform)
		{
		case JNPNBDMGFKB.JEJPLLIPMBJ.PC:
			return "KeyConverter_PC";
		case JNPNBDMGFKB.JEJPLLIPMBJ.PlayStation:
		case JNPNBDMGFKB.JEJPLLIPMBJ.NintendoSwitch:
			return "KeyConverter_Gamepad";
		default:
			return "";
		}
	}

	public LODNKCGLIPG()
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
