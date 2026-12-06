using CommonFrameWork;

public class JOPBBADAPEG
{
	public JOPBBADAPEG()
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

	public static void HJCPPFBMDMO(uint IHCHOJFOAAJ, ref string PGBJEGKDNEF, ref string GHBOBCJFIOO)
	{
		DDFBCBCFPEC dataById = LKPKEOCIFAI.OEJADHNKMHD.GetDataById(IHCHOJFOAAJ);
		if (dataById.FPGEFLMBLHH == 0 && dataById.CHBKGJDCMGI == 0)
		{
			return;
		}
		HBNAENDIDKG dataById2;
		if (dataById.CHBKGJDCMGI != 0)
		{
			dataById2 = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(dataById.CHBKGJDCMGI);
		}
		else
		{
			KIGIFPPMDJM dataById3 = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(dataById.FPGEFLMBLHH);
			if (dataById3 == null)
			{
				return;
			}
			dataById2 = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(dataById3.DMNKAJIIKHO);
		}
		PGBJEGKDNEF = Singleton<JIHMNDGPNMF>.Instance.JECEFMFGDIA(dataById2, 0u);
		GHBOBCJFIOO = Singleton<JIHMNDGPNMF>.Instance.NEHMCPEMAEC(dataById2.EIGPALCHFJA);
	}

	public static void LCHIBLKADFF()
	{
	}
}
