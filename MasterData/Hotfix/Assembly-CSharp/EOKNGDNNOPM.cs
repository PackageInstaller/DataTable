using System.Collections.Generic;
using System.Globalization;

public static class EOKNGDNNOPM
{
	private static bool ICJANPIPHMB(string IMBDBDFDNLH, out float PLDNADKNAIA)
	{
		if (!float.TryParse(IMBDBDFDNLH?.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out PLDNADKNAIA))
		{
			return float.TryParse(IMBDBDFDNLH?.Trim(), NumberStyles.Float, CultureInfo.CurrentCulture, out PLDNADKNAIA);
		}
		return true;
	}

	public static bool FOAONKGEGFK(string IMBDBDFDNLH, out List<JHJKNJPLOHO> JMAFPFLOEDO, out string PGJKIKKCAPJ)
	{
		JMAFPFLOEDO = new List<JHJKNJPLOHO>();
		PGJKIKKCAPJ = string.Empty;
		if (string.IsNullOrWhiteSpace(IMBDBDFDNLH))
		{
			return true;
		}
		float num = 0f;
		string[] array = IMBDBDFDNLH.Split('|');
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i]?.Trim() ?? string.Empty;
			if (string.IsNullOrEmpty(text))
			{
				PGJKIKKCAPJ = $"第 {i + 1} 个表情为空";
				return false;
			}
			string[] array2 = text.Split(',');
			if (array2.Length > 2)
			{
				PGJKIKKCAPJ = $"第 {i + 1} 个表情格式错误: {text}";
				return false;
			}
			string text2 = array2[0].Trim();
			if (string.IsNullOrEmpty(text2))
			{
				PGJKIKKCAPJ = $"第 {i + 1} 个 Pattern 为空";
				return false;
			}
			float PLDNADKNAIA = 0f;
			if (array2.Length == 2 && !ICJANPIPHMB(array2[1], out PLDNADKNAIA))
			{
				PGJKIKKCAPJ = $"第 {i + 1} 个开始时间无效: {array2[1]}";
				return false;
			}
			if (PLDNADKNAIA < 0f)
			{
				PGJKIKKCAPJ = $"第 {i + 1} 个开始时间不能小于 0: {PLDNADKNAIA}";
				return false;
			}
			if (i > 0 && PLDNADKNAIA < num)
			{
				PGJKIKKCAPJ = $"第 {i + 1} 个开始时间不能早于前一个表情: {PLDNADKNAIA} < {num}";
				return false;
			}
			JMAFPFLOEDO.Add(new JHJKNJPLOHO(text2, PLDNADKNAIA));
			num = PLDNADKNAIA;
		}
		return true;
	}

	public static string NHLEDIGHAPC(string IMBDBDFDNLH)
	{
		if (!FOAONKGEGFK(IMBDBDFDNLH, out var JMAFPFLOEDO, out var _) || JMAFPFLOEDO.Count <= 0)
		{
			return string.Empty;
		}
		return JMAFPFLOEDO.get_Item(0).LOPIOJPHBAN;
	}

	public static string NDOOMPLEEBK(IList<JHJKNJPLOHO> JMAFPFLOEDO)
	{
		if (JMAFPFLOEDO == null || JMAFPFLOEDO.Count == 0)
		{
			return string.Empty;
		}
		string[] array = new string[JMAFPFLOEDO.Count];
		for (int i = 0; i < JMAFPFLOEDO.Count; i++)
		{
			array[i] = JMAFPFLOEDO.get_Item(i).LOPIOJPHBAN + "," + JMAFPFLOEDO.get_Item(i).OLFFCCHBKAN.ToString("0.###", CultureInfo.InvariantCulture);
		}
		return string.Join("|", array);
	}
}
