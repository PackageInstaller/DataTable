public class HMPMFFELAPA
{
	public static void KPCECKEDIJD(uint AOFNGAPGDJK, uint LCNCFIPHIMH, out string NEIECDLMAOC, out string LIGKODKEHFE)
	{
		NEIECDLMAOC = string.Empty;
		LIGKODKEHFE = string.Empty;
		MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(LCNCFIPHIMH, ignoreEmpty: true);
		if (dataById != null)
		{
			uint num = dataById.CHNGIMPJNKH;
			if (num != 0)
			{
				EJNIMGOPKGL dataById2 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(num);
				if (dataById2 == null)
				{
					return;
				}
				MINFKMCIPBJ dataById3 = LKPKEOCIFAI.DPFJJIPLMEA.GetDataById(dataById2.GAOLLCBEAPP, ignoreEmpty: true);
				if (dataById3 != null)
				{
					NEIECDLMAOC = dataById3.JKHGACPNEMP;
					LIGKODKEHFE = dataById3.ELNHEKLHDIE;
					return;
				}
			}
			else
			{
				MINFKMCIPBJ dataById4 = LKPKEOCIFAI.DPFJJIPLMEA.GetDataById(dataById.IHCHOJFOAAJ, ignoreEmpty: true);
				if (dataById4 != null)
				{
					NEIECDLMAOC = dataById4.JKHGACPNEMP;
					LIGKODKEHFE = dataById4.ELNHEKLHDIE;
					return;
				}
			}
		}
		MINFKMCIPBJ dataById5 = LKPKEOCIFAI.DPFJJIPLMEA.GetDataById(AOFNGAPGDJK, ignoreEmpty: true);
		if (dataById5 != null)
		{
			NEIECDLMAOC = dataById5.JKHGACPNEMP;
			LIGKODKEHFE = dataById5.ELNHEKLHDIE;
		}
	}

	public static void BKNDLJMLFAO(uint OBPCDBEKMAJ, uint NBILAPPPOIN, out string MAIOGAJDLBD, out string GKEEAHPHADA)
	{
		MAIOGAJDLBD = string.Empty;
		GKEEAHPHADA = string.Empty;
		IPLKCKKPEBM dataById = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(NBILAPPPOIN, ignoreEmpty: true);
		if (dataById != null)
		{
			uint num = dataById.KDFAOOPHBDJ;
			if (num != 0)
			{
				uint num2 = HGMCBKNLAEM.KMNGLHEABGD(num);
				MINFKMCIPBJ dataById2 = LKPKEOCIFAI.DPFJJIPLMEA.GetDataById(num2, ignoreEmpty: true);
				if (dataById2 != null)
				{
					MAIOGAJDLBD = dataById2.JKHGACPNEMP;
					GKEEAHPHADA = dataById2.ELNHEKLHDIE;
					return;
				}
			}
			else
			{
				MINFKMCIPBJ dataById3 = LKPKEOCIFAI.DPFJJIPLMEA.GetDataById(dataById.IHCHOJFOAAJ, ignoreEmpty: true);
				if (dataById3 != null)
				{
					MAIOGAJDLBD = dataById3.JKHGACPNEMP;
					GKEEAHPHADA = dataById3.ELNHEKLHDIE;
					return;
				}
			}
		}
		MINFKMCIPBJ dataById4 = LKPKEOCIFAI.DPFJJIPLMEA.GetDataById(OBPCDBEKMAJ, ignoreEmpty: true);
		if (dataById4 != null)
		{
			MAIOGAJDLBD = dataById4.JKHGACPNEMP;
			GKEEAHPHADA = dataById4.ELNHEKLHDIE;
		}
	}

	public HMPMFFELAPA()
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
