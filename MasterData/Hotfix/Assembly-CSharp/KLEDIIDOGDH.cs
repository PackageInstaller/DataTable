using System;
using System.IO;
using LitJson;
using StaticTable;

public class KLEDIIDOGDH
{
	public static void FKJIANIIIII()
	{
		try
		{
			string path = GameSettingConfig.GetResourceCachePath() + "i18n.bin";
			if (!File.Exists(path))
			{
				return;
			}
			JsonData jsonData = JsonMapper.ToObject(File.ReadAllText(path));
			if (jsonData != null)
			{
				if (jsonData.get_Item("BlockI18nText") != null)
				{
					LanguageDataManager.Instance.MNKEFIKDDBH.JIAKGHDBDDL = jsonData.get_Item("BlockI18nText").Bool;
				}
				if (jsonData.get_Item("ShowOnlyI18nTextId") != null)
				{
					LanguageDataManager.Instance.MNKEFIKDDBH.FICGJGDOAKM = jsonData.get_Item("ShowOnlyI18nTextId").Bool;
				}
				if (jsonData.get_Item("ShowTextIdWhenNoTranslation") != null)
				{
					LanguageDataManager.Instance.MNKEFIKDDBH.GEGKHPGJLMF = jsonData.get_Item("ShowTextIdWhenNoTranslation").Bool;
				}
				if (jsonData.get_Item("AutoI18NCollect") != null)
				{
					LanguageDataManager.Instance.MNKEFIKDDBH.ANOKDAJGJND = jsonData.get_Item("AutoI18NCollect").Bool;
				}
				if (jsonData.get_Item("AutoSetI18NDefault") != null)
				{
					LanguageDataManager.Instance.MNKEFIKDDBH.DNDMNLIOGPB = jsonData.get_Item("AutoSetI18NDefault").Bool;
				}
			}
		}
		catch (Exception ex)
		{
			NKPCJIMOOLG.HCACLDKOOCC(ex.ToString());
		}
	}

	public KLEDIIDOGDH()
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
