using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class JCDJGMKHCPD
{
	public static Dictionary<FOJGNLDHLAA, string> MADAFNMEMIF = new Dictionary<FOJGNLDHLAA, string>
	{
		{
			FOJGNLDHLAA.Normal,
			"_DISPLAYMODE_CURRENT_HP"
		},
		{
			FOJGNLDHLAA.Light,
			"_DISPLAYMODE_PRE_CAL_HP"
		},
		{
			FOJGNLDHLAA.Result,
			"_DISPLAYMODE_HIT_HP"
		}
	};

	public static Dictionary<HCEOKBFIEBH, string> FPLMOBNONGG = new Dictionary<HCEOKBFIEBH, string>
	{
		{
			HCEOKBFIEBH.Normal,
			"_ENEMYTYPE_NORMAL"
		},
		{
			HCEOKBFIEBH.Difficult,
			"_ENEMYTYPE_ELITE"
		},
		{
			HCEOKBFIEBH.Boss,
			"_ENEMYTYPE_BOSS"
		}
	};

	public static Dictionary<FOJGNLDHLAA, int> GNIHDIHGNPK = new Dictionary<FOJGNLDHLAA, int>
	{
		{
			FOJGNLDHLAA.Normal,
			Shader.PropertyToID("_CurrentHP")
		},
		{
			FOJGNLDHLAA.Light,
			Shader.PropertyToID("_PreCalHP")
		},
		{
			FOJGNLDHLAA.Result,
			Shader.PropertyToID("_HitHP")
		},
		{
			FOJGNLDHLAA.Limit,
			Shader.PropertyToID("_LimitHP")
		},
		{
			FOJGNLDHLAA.IsHitting,
			Shader.PropertyToID("_IsHitting")
		}
	};

	public static string[] CDPLICLJCCI = new string[4] { "55acde", "e84a49", "dca930", "47c692" };

	public static string[] PJMDDMEGNGH = new string[4] { "1E5460", "5E240B", "d6a738", "9ac24b" };

	public static string[] MGFFMEJPKON = new string[4] { "2D6B7B", "7D3518", "d6a738", "9ac24b" };

	public static string[] NOAAIGIPLIC = new string[4] { "88dbef", "f47675", "eeda4d", "72e5d2" };

	public static string[] FNLFIOPEMOC = new string[4] { "1c74c1", "c02423", "ca891c", "25a464" };

	public static string[] ENGCMNEOMBP = new string[3] { "e85356", "d12a2d", "ff7424" };

	public static string[] BFOLBIFNKMC = new string[2] { "F26C1C", "E8494C" };

	public static Color HIDGNPMNBNC = new Color(239f / 255f, 239f / 255f, 239f / 255f, 220f / 255f);

	public static Color MILJFPKDNCH = new Color(207f / 255f, 71f / 255f, 62f / 255f, 220f / 255f);

	public static string LDFNKPADKOD = "_DYNATTR_MODEL";

	public static int FOKGLPDHEIB = Shader.PropertyToID("_CurrentHPColor");

	public static int HJPJBCDOLFJ = Shader.PropertyToID("_HitHPColor1");

	public static int JHCPAAEKPLL = Shader.PropertyToID("_AddLimitHPColor");

	public static int MHHFJCNEPAK = Shader.PropertyToID("_GapWidth");

	public static int FGEHKPNIMHN = Shader.PropertyToID("_SegmentCount");

	public static float EAMKFKPCEBC(float NBDFPGJJKDD, float LCHFINGILBK, float BFEBCENKOJC)
	{
		if (BFEBCENKOJC < 0.001f || LCHFINGILBK < 0.001f)
		{
			return 0f;
		}
		if (LCHFINGILBK >= BFEBCENKOJC)
		{
			return NBDFPGJJKDD / LCHFINGILBK;
		}
		return NBDFPGJJKDD / BFEBCENKOJC;
	}

	public static void HDKIFICMIKD(Material GBHHJDCNCLH, string LCHEENAAGGA)
	{
		GBHHJDCNCLH?.DisableKeyword(LCHEENAAGGA);
	}

	public static string GKEEINIMGEP(int MOOIAKONNFG)
	{
		int num = MOOIAKONNFG % ENGCMNEOMBP.Length;
		return ENGCMNEOMBP[num];
	}

	public static string BPKBLOAJHHJ(StageSide OAGOCGIFFLP)
	{
		string result = string.Empty;
		switch (OAGOCGIFFLP)
		{
		case StageSide.Player1:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? NOAAIGIPLIC[0] : NOAAIGIPLIC[1]);
			break;
		case StageSide.Player2:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? NOAAIGIPLIC[0] : NOAAIGIPLIC[1]);
			break;
		case StageSide.Player3:
			result = NOAAIGIPLIC[2];
			break;
		case StageSide.Player4:
			result = NOAAIGIPLIC[3];
			break;
		}
		return result;
	}

	public static float IPBGANNMLMA(float LCHFINGILBK, float BFEBCENKOJC)
	{
		if (BFEBCENKOJC < 0.001f || LCHFINGILBK < 0.001f)
		{
			return 0f;
		}
		if (LCHFINGILBK >= BFEBCENKOJC)
		{
			return 1f;
		}
		return LCHFINGILBK / BFEBCENKOJC;
	}

	public static string EOCNDPKPPLO(StageSide OAGOCGIFFLP)
	{
		string result = string.Empty;
		switch (OAGOCGIFFLP)
		{
		case StageSide.Player1:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? PJMDDMEGNGH[0] : PJMDDMEGNGH[1]);
			break;
		case StageSide.Player2:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? PJMDDMEGNGH[0] : PJMDDMEGNGH[1]);
			break;
		case StageSide.Player3:
			result = CDPLICLJCCI[2];
			break;
		case StageSide.Player4:
			result = CDPLICLJCCI[3];
			break;
		}
		return result;
	}

	public static string AKKLJJFFNLF(StageSide OAGOCGIFFLP, bool CHBOGBJFMKI = true)
	{
		string result = string.Empty;
		switch (OAGOCGIFFLP)
		{
		case StageSide.Player1:
			if (CHBOGBJFMKI)
			{
				result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? CDPLICLJCCI[0] : CDPLICLJCCI[1]);
			}
			else
			{
				result = CDPLICLJCCI[0];
			}
			break;
		case StageSide.Player2:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? CDPLICLJCCI[0] : CDPLICLJCCI[1]);
			break;
		case StageSide.Player3:
			result = CDPLICLJCCI[2];
			break;
		case StageSide.Player4:
			result = CDPLICLJCCI[3];
			break;
		}
		return result;
	}

	public static void NJKFMGEGGHO(Material GBHHJDCNCLH, string LCHEENAAGGA)
	{
		GBHHJDCNCLH?.EnableKeyword(LCHEENAAGGA);
	}

	public JCDJGMKHCPD()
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

	public static float BHPDELIDIOP(Material GBHHJDCNCLH, int LCHEENAAGGA)
	{
		if (GBHHJDCNCLH == null)
		{
			return 0f;
		}
		return GBHHJDCNCLH.GetFloat(LCHEENAAGGA);
	}

	public static void LCADCPBFPPK(Material GBHHJDCNCLH, int LCHEENAAGGA, float IMBDBDFDNLH)
	{
		GBHHJDCNCLH?.SetFloat(LCHEENAAGGA, IMBDBDFDNLH);
	}

	public static void OKBGKKEHCIA(Material GBHHJDCNCLH, int LCHEENAAGGA, Color IMBDBDFDNLH)
	{
		GBHHJDCNCLH?.SetColor(LCHEENAAGGA, IMBDBDFDNLH);
	}

	public static string EFFLKINKJME(StageSide OAGOCGIFFLP)
	{
		string result = string.Empty;
		switch (OAGOCGIFFLP)
		{
		case StageSide.Player1:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? FNLFIOPEMOC[0] : FNLFIOPEMOC[1]);
			break;
		case StageSide.Player2:
			result = ((Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == OAGOCGIFFLP) ? FNLFIOPEMOC[0] : FNLFIOPEMOC[1]);
			break;
		case StageSide.Player3:
			result = FNLFIOPEMOC[2];
			break;
		case StageSide.Player4:
			result = FNLFIOPEMOC[3];
			break;
		}
		return result;
	}
}
