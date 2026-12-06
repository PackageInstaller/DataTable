using System.Runtime.CompilerServices;
using CommonFrameWork;

public sealed class EEGMCKBKKHH : HNFCJLGPKNG
{
	[CompilerGenerated]
	private sealed class NPFDAGMPGOK
	{
		public string hint;

		public NPFDAGMPGOK()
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

		internal void EPPGDBPBKGG(int errorCode)
		{
			if (errorCode == -1000001)
			{
				PDOCNHDPILG.DBMKKEFBMDF(hint);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		}
	}

	public override void PNOONBJFEGM(uint IHCHOJFOAAJ)
	{
		NPFDAGMPGOK CS_0024_003C_003E8__locals14 = new NPFDAGMPGOK();
		CS_0024_003C_003E8__locals14.hint = string.Empty;
		bool flag = LKPGKDIIPAL(IHCHOJFOAAJ);
		switch (IHCHOJFOAAJ)
		{
		case 110010u:
		case 110011u:
			if (!flag)
			{
				if (!Singleton<AFAFONNFOPA>.Instance.CFGBLENOMJM())
				{
					CS_0024_003C_003E8__locals14.hint = HOMJKCMHFCE.OEFJKLGKDEC(260058);
					break;
				}
				switch (Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF)
				{
				case INCOCGJCMFI.None:
					CS_0024_003C_003E8__locals14.hint = HOMJKCMHFCE.OEFJKLGKDEC(260058);
					break;
				case INCOCGJCMFI.AdvanceTwo:
					CS_0024_003C_003E8__locals14.hint = HOMJKCMHFCE.OEFJKLGKDEC(260055);
					break;
				case INCOCGJCMFI.AdvanceOne:
					CS_0024_003C_003E8__locals14.hint = HOMJKCMHFCE.OEFJKLGKDEC(260053);
					break;
				}
			}
			else if (IHCHOJFOAAJ == 110010)
			{
				CS_0024_003C_003E8__locals14.hint = HOMJKCMHFCE.OEFJKLGKDEC(260054);
			}
			else
			{
				CS_0024_003C_003E8__locals14.hint = HOMJKCMHFCE.OEFJKLGKDEC(260057);
			}
			break;
		case 110012u:
			if (!flag)
			{
				if (!Singleton<AFAFONNFOPA>.Instance.CFGBLENOMJM())
				{
					CS_0024_003C_003E8__locals14.hint = HOMJKCMHFCE.OEFJKLGKDEC(260058);
					break;
				}
				switch (Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF)
				{
				case INCOCGJCMFI.None:
					CS_0024_003C_003E8__locals14.hint = HOMJKCMHFCE.OEFJKLGKDEC(260058);
					break;
				case INCOCGJCMFI.AdvanceTwo:
					CS_0024_003C_003E8__locals14.hint = HOMJKCMHFCE.OEFJKLGKDEC(260055);
					break;
				case INCOCGJCMFI.Base:
					CS_0024_003C_003E8__locals14.hint = HOMJKCMHFCE.OEFJKLGKDEC(260056);
					break;
				}
			}
			else
			{
				CS_0024_003C_003E8__locals14.hint = HOMJKCMHFCE.OEFJKLGKDEC(260057);
			}
			break;
		}
		if (flag)
		{
			Singleton<EEDEOLNDCFF>.Instance.LELPHBHGCBL(IHCHOJFOAAJ, 1u, (int errorCode) =>
			{
				if (errorCode == -1000001)
				{
					PDOCNHDPILG.DBMKKEFBMDF(CS_0024_003C_003E8__locals14.hint);
					Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				}
			});
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(CS_0024_003C_003E8__locals14.hint);
		}
	}

	public override bool ENGPOFDJBNB(uint IHCHOJFOAAJ)
	{
		return true;
	}

	public override bool LKPGKDIIPAL(uint IHCHOJFOAAJ)
	{
		if (HOMJKCMHFCE.OMFPOKKFHHO(IHCHOJFOAAJ) == null)
		{
			return false;
		}
		bool result = false;
		if (Singleton<AFAFONNFOPA>.Instance.CFGBLENOMJM())
		{
			switch (IHCHOJFOAAJ)
			{
			case 110010u:
			case 110011u:
				result = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF == INCOCGJCMFI.Base;
				break;
			case 110012u:
				result = Singleton<AFAFONNFOPA>.Instance.OCJNIGJJBJF == INCOCGJCMFI.AdvanceOne;
				break;
			}
		}
		return result;
	}
}
