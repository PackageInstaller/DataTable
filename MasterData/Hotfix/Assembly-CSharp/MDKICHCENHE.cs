using System;
using System.Collections.Generic;
using System.Globalization;

public static class MDKICHCENHE
{
	public const uint BLBDGJHKKMC = 1u;

	public const float BOKBGCHFEJF = 500f;

	public const float IDIMGABAFDP = 100f;

	public const float AEHJFIOKNNG = 5f;

	public static bool PCIJPJDDJFC(IList<uint> HMCKGIABEOB, uint NDJODELPCEN)
	{
		//IL_0009: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000b: Stack underflow*/ <= 37)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_000c: Stack underflow*// /*Error near IL_000c: Stack underflow*/;
			_ = null;
			/*Error near IL_000d: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
		if (/*Error near IL_0024: Stack underflow*/ <= /*Error near IL_0024: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public static bool OEMDCOFJMCG(string IMBDBDFDNLH, out float EBHHIOPELPO, out string PGJKIKKCAPJ)
	{
		EBHHIOPELPO = 5f;
		PGJKIKKCAPJ = string.Empty;
		if (!float.TryParse(IMBDBDFDNLH, NumberStyles.Float, CultureInfo.InvariantCulture, out var result) || float.IsNaN(result) || float.IsInfinity(result) || result <= 0f)
		{
			PGJKIKKCAPJ = "范围不是有效正数: '" + IMBDBDFDNLH + "'";
			return false;
		}
		EBHHIOPELPO = result / 100f;
		return true;
	}

	public static bool HBCDDMPCHMC(IList<uint> HMCKGIABEOB, string KEPLKDJBGPA, uint NDJODELPCEN, string LDBICHJMHNB, string IFBMJCBDLOC, out string IMBDBDFDNLH, out string PGJKIKKCAPJ)
	{
		IMBDBDFDNLH = string.Empty;
		PGJKIKKCAPJ = string.Empty;
		if (HMCKGIABEOB == null || HMCKGIABEOB.Count == 0)
		{
			PGJKIKKCAPJ = "事件效果列表为空";
			return false;
		}
		int num = -1;
		for (int i = 0; i < HMCKGIABEOB.Count; i++)
		{
			if (HMCKGIABEOB.get_Item(i) == NDJODELPCEN)
			{
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			PGJKIKKCAPJ = $"事件不包含效果 {NDJODELPCEN}";
			return false;
		}
		string[] array = (KEPLKDJBGPA ?? string.Empty).Split(new char[1] { ':' }, StringSplitOptions.None);
		if (array.Length != HMCKGIABEOB.Count)
		{
			PGJKIKKCAPJ = $"效果数量 {HMCKGIABEOB.Count} 与参数组数量 {array.Length} 不一致";
			return false;
		}
		string[] array2 = (LDBICHJMHNB ?? string.Empty).Split(new char[1] { ';' }, StringSplitOptions.None);
		int num2 = -1;
		for (int j = 0; j < array2.Length; j++)
		{
			string text = array2[j].Trim();
			if (text.Length != 0)
			{
				int num3 = text.IndexOf(':');
				if (string.Equals(((num3 >= 0) ? text.Substring(0, num3) : text).Trim(), IFBMJCBDLOC, StringComparison.Ordinal))
				{
					num2 = j;
					break;
				}
			}
		}
		if (num2 < 0)
		{
			PGJKIKKCAPJ = $"效果 {NDJODELPCEN} 的 schema 缺少参数 {IFBMJCBDLOC}";
			return false;
		}
		string[] array3 = array[num].Split(new char[1] { ';' }, StringSplitOptions.None);
		if (num2 >= array3.Length)
		{
			PGJKIKKCAPJ = $"效果 {NDJODELPCEN} 的参数 {IFBMJCBDLOC} 缺失";
			return false;
		}
		IMBDBDFDNLH = array3[num2].Trim();
		if (IMBDBDFDNLH.Length == 0)
		{
			PGJKIKKCAPJ = $"效果 {NDJODELPCEN} 的参数 {IFBMJCBDLOC} 为空";
			return false;
		}
		return true;
	}

	public static bool DGLNFLPOBGO(string IMBDBDFDNLH, List<uint> JNPKKNPHAOK, out string PGJKIKKCAPJ)
	{
		JNPKKNPHAOK?.Clear();
		PGJKIKKCAPJ = string.Empty;
		if (JNPKKNPHAOK == null)
		{
			PGJKIKKCAPJ = "ID 列表输出为空";
			return false;
		}
		string[] array = (IMBDBDFDNLH ?? string.Empty).Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < array.Length; i++)
		{
			if (!uint.TryParse(array[i].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) || result == 0)
			{
				PGJKIKKCAPJ = "ID 列表包含非法值: '" + array[i] + "'";
				JNPKKNPHAOK.Clear();
				return false;
			}
			JNPKKNPHAOK.Add(result);
		}
		if (JNPKKNPHAOK.Count == 0)
		{
			PGJKIKKCAPJ = "ID 列表为空: '" + IMBDBDFDNLH + "'";
			return false;
		}
		return true;
	}
}
