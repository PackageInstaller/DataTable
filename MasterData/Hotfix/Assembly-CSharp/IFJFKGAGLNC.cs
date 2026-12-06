using System.Collections.Generic;

internal static class IFJFKGAGLNC
{
	private static readonly List<HMNNDEOKFCD> DJLIILJKCOO = new List<HMNNDEOKFCD>();

	private unsafe static int DHCAACLBDJL(HMNNDEOKFCD OCHPJOOGPJG)
	{
		//IL_0028: Invalid comparison between Unknown and F8
		//IL_0008: Invalid comparison between Unknown and F4
		//IL_0011: Expected F4, but got I4
		//IL_000c->IL003d: Incompatible stack heights: 0 vs 1
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (!((float)/*Error near IL_000a: Stack underflow*/ <= (float)/*Error near IL_0008: Stack underflow*/))
			{
				if (/*Error near IL_000c: Stack underflow*/ != /*Error near IL_000c: Stack underflow*/)
				{
					if (5 == 0)
					{
						*(float*)(nint)/*Error near IL_0011: Stack underflow*/ = 8f;
						((long[])/*Error near IL_0012: Stack underflow*/)[/*Error near IL_0012: Stack underflow*/] = (long)/*Error near IL_0012: Stack underflow*/;
						/*Error near IL_0012: Invalid branch target*/;
					}
					if (/*Error near IL_0046: Stack underflow*/ <= /*Error near IL_0046: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0048: Stack underflow*/ > /*Error near IL_0048: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_004b: Stack underflow*/ >= /*Error near IL_004b: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = 33;
					return 4;
				}
			}
			else
			{
				_ = 2;
			}
			/*Error near IL_003d: Invalid field token*/;
		}
		if ((double)/*Error near IL_002d: Stack underflow*/ <= 4.81584401278086E-38)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0032: Stack underflow*/ <= /*Error near IL_0032: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0034: Stack underflow*/ <= /*Error near IL_0034: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0034: Invalid branch target*/;
	}

	public static bool HHFCLFHKGIM(HMNNDEOKFCD OCHPJOOGPJG)
	{
		if (OCHPJOOGPJG != null && OCHPJOOGPJG.AKFBPHIKGDJ != null)
		{
			return !string.IsNullOrEmpty(OCHPJOOGPJG.AKFBPHIKGDJ.HJANMMINPGN);
		}
		return false;
	}

	private static int KFFFOLPGEBE(HMNNDEOKFCD MDANKFBCFDK, HMNNDEOKFCD KOKKONFAHHP)
	{
		int num = DHCAACLBDJL(MDANKFBCFDK).CompareTo(DHCAACLBDJL(KOKKONFAHHP));
		if (num == 0)
		{
			return MDANKFBCFDK.MCECGOJNAPA.CompareTo(KOKKONFAHHP.MCECGOJNAPA);
		}
		return num;
	}

	private static void IEHIOEDNFAH(IList<HMNNDEOKFCD> EJPEBFLLLEB)
	{
		for (int i = 1; i < EJPEBFLLLEB.Count; i++)
		{
			HMNNDEOKFCD hMNNDEOKFCD = EJPEBFLLLEB.get_Item(i);
			int num = i - 1;
			while (num >= 0 && KFFFOLPGEBE(EJPEBFLLLEB.get_Item(num), hMNNDEOKFCD) > 0)
			{
				EJPEBFLLLEB.set_Item(num + 1, EJPEBFLLLEB.get_Item(num));
				num--;
			}
			EJPEBFLLLEB.set_Item(num + 1, hMNNDEOKFCD);
		}
	}

	private static void HCNAPBGDMOP(HMNNDEOKFCD OCHPJOOGPJG)
	{
	}

	public static void KHHAIAPMDAF(IList<HMNNDEOKFCD> EJPEBFLLLEB, APKDFHKGHHC AOOCEFJGDFA)
	{
		if (EJPEBFLLLEB == null)
		{
			return;
		}
		EJPEBFLLLEB.Clear();
		DJLIILJKCOO.Clear();
		AOOCEFJGDFA?.CPBNDLCFFPL(DJLIILJKCOO);
		for (int i = 0; i < DJLIILJKCOO.Count; i++)
		{
			HMNNDEOKFCD hMNNDEOKFCD = DJLIILJKCOO.get_Item(i);
			if (!HHFCLFHKGIM(hMNNDEOKFCD))
			{
				HCNAPBGDMOP(hMNNDEOKFCD);
			}
			else
			{
				EJPEBFLLLEB.Add(hMNNDEOKFCD);
			}
		}
		IEHIOEDNFAH(EJPEBFLLLEB);
	}
}
