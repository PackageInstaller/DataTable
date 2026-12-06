using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class BattleMaskAdjust
{
	public float mapGridDark;

	public float battleUnitDark;

	public float dengerousDark;

	private static BattleMaskAdjust InitDefaultData()
	{
		BattleMaskAdjust battleMaskAdjust = new BattleMaskAdjust();
		battleMaskAdjust.mapGridDark = 0.465f;
		battleMaskAdjust.battleUnitDark = 0.516f;
		battleMaskAdjust.dengerousDark = 0.5f;
		return battleMaskAdjust;
	}

	public object Serialize()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("MASK_COLOR", (object)mapGridDark.ToString("0.00"));
		dictionary.set_Item("UNIT_MASK_COLOR", (object)battleUnitDark.ToString("0.00"));
		dictionary.set_Item("DENGEROUS_MASK_COLOR", (object)dengerousDark.ToString("0.00"));
		return dictionary;
	}

	public static BattleMaskAdjust Deserialize(object obj)
	{
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		BattleMaskAdjust battleMaskAdjust = new BattleMaskAdjust();
		battleMaskAdjust.mapGridDark = float.Parse(dictionary.get_Item("MASK_COLOR").ToString());
		battleMaskAdjust.battleUnitDark = float.Parse(dictionary.get_Item("UNIT_MASK_COLOR").ToString());
		battleMaskAdjust.dengerousDark = ((!dictionary.ContainsKey("DENGEROUS_MASK_COLOR")) ? 0.5f : float.Parse(dictionary.get_Item("DENGEROUS_MASK_COLOR").ToString()));
		return battleMaskAdjust;
	}

	public static void Save(float mapGridDark, float unitDark, float dengerousDark)
	{
		string text = null;
		try
		{
			BattleMaskAdjust battleMaskAdjust = new BattleMaskAdjust();
			battleMaskAdjust.mapGridDark = mapGridDark;
			battleMaskAdjust.battleUnitDark = unitDark;
			battleMaskAdjust.dengerousDark = dengerousDark;
			text = WMJson.Serialize(battleMaskAdjust.Serialize());
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
			AlertManager.ShowMini(ex.Message);
			return;
		}
		string text2 = Path.Combine(Application.dataPath, "./ResourcesHot/Battle/other/BattleMaskAdjust.json.txt");
		Debug.LogError("文件保存成功，请提交SVN即可。文件字符数：" + text.Length + "，文件路径：" + text2);
		WMUtilFile.IOWriteUTF8(text2, text);
		EditorHelper.RefreshDataBase();
		AlertManager.ShowMini("参数保存成功!");
	}

	public static BattleMaskAdjust Load()
	{
		string path = "Battle/other/BattleMaskAdjust.json.txt";
		TextAsset textAsset = WMResources.Load<TextAsset>(path, showErrorIfNotExisted: false);
		if (textAsset == null)
		{
			Debug.LogError("没有找到配置文件 BattleMaskAdjust, 使用默认数据");
			return InitDefaultData();
		}
		object obj = WMJson.Deserialize(textAsset.text);
		return Deserialize(obj);
	}
}
