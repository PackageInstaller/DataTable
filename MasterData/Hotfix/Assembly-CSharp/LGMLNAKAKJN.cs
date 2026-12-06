using CommonFrameWork;

public class LGMLNAKAKJN : FFLEMMJEGLM
{
	private readonly KHLHEMECDPM NEEBPPIPBBP;

	public int OLHCEDOOEKK()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public bool BFHMLMGBHHN()
	{
		for (int i = 0; i < NEEBPPIPBBP.PDIDJNMPIDF.Count; i++)
		{
			uint num = NEEBPPIPBBP.PDIDJNMPIDF[i];
			if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(num))
			{
				if (LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(num) == null)
				{
					break;
				}
				return false;
			}
		}
		return true;
	}

	public LGMLNAKAKJN(KHLHEMECDPM DMLAAAJAFLL)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
	}

	public string OBOGOBEOPPD()
	{
		for (int i = 0; i < NEEBPPIPBBP.PDIDJNMPIDF.Count; i++)
		{
			uint num = NEEBPPIPBBP.PDIDJNMPIDF[i];
			if (!Singleton<MGBNOPPFPEK>.Instance.ILHHHFJDEOA(num))
			{
				LMJGDLHMDPO dataById = LKPKEOCIFAI.DMMDEAKOMFH.GetDataById(num);
				if (dataById == null)
				{
					break;
				}
				uint num2 = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Achievement, num);
				string text = dataById.LFGKLDPELDJ.EFBNCCHMFCE;
				if (text != null && text.Contains("{0}/"))
				{
					text = string.Format(text, num2);
				}
				return text;
			}
		}
		return string.Empty;
	}
}
