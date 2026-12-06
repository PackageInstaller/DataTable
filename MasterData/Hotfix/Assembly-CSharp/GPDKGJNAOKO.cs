public class GPDKGJNAOKO
{
	public uint KGKGMBEKGAO;

	public uint MMABGJHKGAM;

	public uint IPEKHAONMNO;

	public uint CBGMJKOMMPB;

	public GPDKGJNAOKO(uint HCGPJEEKLPB)
	{
		KADCAENJOCG(HCGPJEEKLPB);
	}

	public GPDKGJNAOKO()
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

	public void KADCAENJOCG(uint HCGPJEEKLPB)
	{
		KGKGMBEKGAO = HCGPJEEKLPB;
		MMABGJHKGAM = HCGPJEEKLPB >> 16;
		IPEKHAONMNO = (HCGPJEEKLPB >> 8) & 0xFF;
		CBGMJKOMMPB = HCGPJEEKLPB & 0xFF;
	}

	public uint GMLPDEGJOFB()
	{
		return GMLPDEGJOFB(MMABGJHKGAM, IPEKHAONMNO, CBGMJKOMMPB);
	}

	public static uint GMLPDEGJOFB(uint OEFOFOENJAE, uint PCBGAALPLEI, uint HBEALIHDADG)
	{
		uint num = 255u;
		if (PCBGAALPLEI > num)
		{
			PCBGAALPLEI = num;
		}
		if (HBEALIHDADG > num)
		{
			HBEALIHDADG = num;
		}
		return (OEFOFOENJAE << 16) | (PCBGAALPLEI << 8) | HBEALIHDADG;
	}
}
