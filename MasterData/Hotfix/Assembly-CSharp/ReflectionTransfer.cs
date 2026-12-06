using System.Collections.Generic;
using CommonFrameWork;
using LitJson;
using StaticTable;

public class ReflectionTransfer
{
	public static string GetLanguageStringContent(long id)
	{
		return LanguageDataManager.Instance.GetLanguageStringContent(id);
	}

	public static string GetHintById(int hint_id)
	{
		return HOMJKCMHFCE.OEFJKLGKDEC(hint_id);
	}

	public static long GetListAntiindulgedDatasCount()
	{
		return LKPKEOCIFAI.GHNGPGGBNPD.Count;
	}

	public static NCPMOGADLGO GetAntiindulgedDataByIndex(int index)
	{
		return LKPKEOCIFAI.GHNGPGGBNPD.GetDataByIndex(index);
	}

	public static uint GetAntiindulgedDataAgeByIndex(int index)
	{
		return LKPKEOCIFAI.GHNGPGGBNPD.GetDataByIndex(index)?.LGDMOBJGENG ?? 0;
	}

	public static string GetStartTime(NCPMOGADLGO data)
	{
		return data.BPEAEGBPKJH;
	}

	public static string GetEndTime(NCPMOGADLGO data)
	{
		return data.GINCOJIAGKC;
	}

	public static string GetStorePayProductList()
	{
		List<KHODDFICOIP> list = LKPKEOCIFAI.AILKEALDOHG.GetList();
		string[] array = new string[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			array[i] = list.get_Item(i).FPLAAHCJOOB;
		}
		return JsonMapper.ToJson(array);
	}

	public static List<string> GetHaoPlayConfigNameList()
	{
		return new List<string> { "intl", "jp", "kr", "tw" };
	}

	public static void ChangeLanguageType(string language)
	{
		int languageTypeByTag = ClientConfig.GetLanguageTypeByTag(language);
		GameRoot.Instance.LanguageType = (DMKMMCGGAKC)languageTypeByTag;
	}

	public static void SendChangeLanguage(string language)
	{
		Singleton<AccountNetCmdHandler>.Instance.DABIKKGCMNF(language);
	}

	public static bool GameSettingConfigCheckHasAttribute(string key)
	{
		return GameSettingConfig.CheckHasAttribute(key);
	}

	public static string GameSettingConfigGetString(string key)
	{
		return GameSettingConfig.GetString(key);
	}

	public static int GameSettingConfigGetInt(string key)
	{
		return GameSettingConfig.GetInt(key);
	}

	public static ulong GameSettingConfigGetUlong(string key)
	{
		return GameSettingConfig.GetULong(key, 0uL);
	}

	public ReflectionTransfer()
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
