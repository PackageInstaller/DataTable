using LogEngine;
using UnityEngine;

public static class JFEDNJNHILL
{
	private static string IEMBJCPPONO = "CommanderInfo/CardTheme/";

	public const string KDAKEGHPGBH = "Assets/_UI/CommanderInfo/CardTheme/";

	public static void AKCGLEODELE(Transform IIHMKDNGOAA, uint LCHBIFICKIB)
	{
		if (!(IIHMKDNGOAA == null))
		{
			UIReplaceSkin component = IIHMKDNGOAA.GetComponent<UIReplaceSkin>();
			if (!(component == null))
			{
				AKCGLEODELE(component, LCHBIFICKIB);
			}
		}
	}

	public static uint KEEFBDCJBCN()
	{
		KDJHIPKDKBJ dataById = LKPKEOCIFAI.FCLAIGHBDGM.GetDataById(1L);
		if (dataById != null && dataById.BJHIGAPDGBP.Count > 0)
		{
			return dataById.BJHIGAPDGBP[0];
		}
		return 0u;
	}

	public static void JBCNALADBHC(Transform GEEAGJKNEPL, uint LCHBIFICKIB)
	{
		if (GEEAGJKNEPL == null)
		{
			return;
		}
		if (LCHBIFICKIB == 0)
		{
			LIDHFIKMHGB.CCMJGBPBCGI(GEEAGJKNEPL, MHCNEIAEAKH.Default);
			return;
		}
		IKHLLNMKHGP dataById = LKPKEOCIFAI.CENANFMKJCH.GetDataById(LCHBIFICKIB);
		if (dataById == null)
		{
			LoggerHelper.Error($"[PlayerCard]没有给定主题({LCHBIFICKIB})的配置。");
			return;
		}
		switch (dataById.KBACEINNKIC)
		{
		case 0u:
			LIDHFIKMHGB.CCMJGBPBCGI(GEEAGJKNEPL, MHCNEIAEAKH.Black);
			break;
		case 1u:
			LIDHFIKMHGB.CCMJGBPBCGI(GEEAGJKNEPL, MHCNEIAEAKH.Default);
			break;
		default:
			LoggerHelper.Error($"没有支持配置的按钮颜色：{dataById.KBACEINNKIC}, themeId={LCHBIFICKIB}");
			break;
		}
	}

	public static void AKCGLEODELE(UIReplaceSkin IJANCPEJPBA, uint LCHBIFICKIB)
	{
		if (IJANCPEJPBA == null || LCHBIFICKIB == 0)
		{
			return;
		}
		IKHLLNMKHGP dataById = LKPKEOCIFAI.CENANFMKJCH.GetDataById(LCHBIFICKIB);
		if (dataById == null)
		{
			LoggerHelper.Error($"[PlayerCard]没有给定主题({LCHBIFICKIB})的配置。");
			return;
		}
		IJANCPEJPBA.HIANLHCBBAF("Theme", IEMBJCPPONO + dataById.DHFDLIIJLKP + "/");
		IJANCPEJPBA.HIANLHCBBAF("ThemeBg", IEMBJCPPONO + dataById.DHFDLIIJLKP + "/Bg/");
		DLGFIMBMOHD dataById2 = LKPKEOCIFAI.GEBIAIMJJPM.GetDataById(LCHBIFICKIB);
		if (dataById2 == null)
		{
			return;
		}
		for (int i = 0; i < dataById2.BJHIGAPDGBP.Count; i++)
		{
			OMLACPFCGCC dataById3 = LKPKEOCIFAI.CMKAEFMOKOO.GetDataById(dataById2.BJHIGAPDGBP[i]);
			if (!string.IsNullOrEmpty(dataById3.DEMILDDLMBN))
			{
				IJANCPEJPBA.CKNMBAJGBDJ((int)dataById3.KCIPJFKDOHH, BJELBPNBMGF.JPDCCPKBBJJ(dataById3.DEMILDDLMBN));
			}
		}
	}
}
