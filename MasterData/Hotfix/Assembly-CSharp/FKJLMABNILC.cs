using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public static class FKJLMABNILC
{
	[Serializable]
	private class Wrapper
	{
		public List<string> keys;

		public List<string> values;

		public Wrapper()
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

		public Dictionary<string, string> KBFLBPNCODD()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			for (int i = 0; i < keys.Count; i++)
			{
				dictionary.set_Item(keys.get_Item(i), values.get_Item(i));
			}
			return dictionary;
		}
	}

	private static Dictionary<string, string> PAGIAAHKENG;

	private const string FPELJHKEJKG = "Assets/AVG3D/Config/Result/PlotIdPathMappingData.json";

	public static string GPNHMLGEKCM(string BHOGADKFOCF)
	{
		return HDMCKINPHDN(BHOGADKFOCF, "Assets/AVG3D/Config/Result/Bytes", ".bytes");
	}

	private static string HDMCKINPHDN(string BHOGADKFOCF, string CKFANJEMOPD, string KAELJBIOLBB)
	{
		NMIOIHNAHIA();
		if (PAGIAAHKENG.TryGetValue(BHOGADKFOCF, out var value))
		{
			return CKFANJEMOPD + "/" + value + "/" + BHOGADKFOCF + KAELJBIOLBB;
		}
		DIOLHIBEPLC.HCACLDKOOCC("PlotIdPathMappingData.json 未找到剧情ID。PlotId=" + BHOGADKFOCF);
		return null;
	}

	public static bool CADKMNDGKFK(string BHOGADKFOCF, out string LJOKKHADJFE)
	{
		NMIOIHNAHIA();
		if (PAGIAAHKENG.TryGetValue(BHOGADKFOCF, out var value))
		{
			LJOKKHADJFE = "Assets/AVG3D/Config/Result/" + value + "/" + BHOGADKFOCF;
			return true;
		}
		DIOLHIBEPLC.HCACLDKOOCC("PlotIdPathMappingData.json 未找到剧情ID。PlotId=" + BHOGADKFOCF);
		LJOKKHADJFE = null;
		return false;
	}

	public static string JKPCAMPMOLF(string BHOGADKFOCF)
	{
		return HDMCKINPHDN(BHOGADKFOCF, "Assets/AVG3D/Config/Result/Json", ".json");
	}

	private static void NMIOIHNAHIA()
	{
		if (PAGIAAHKENG == null)
		{
			TextAsset textAsset = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<TextAsset>("Assets/AVG3D/Config/Result/PlotIdPathMappingData.json");
			if (textAsset == null)
			{
				Debug.LogError("找不到映射文件：Assets/AVG3D/Config/Result/PlotIdPathMappingData.json");
				return;
			}
			PAGIAAHKENG = JsonUtility.FromJson<Wrapper>(textAsset.text).KBFLBPNCODD();
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(textAsset);
		}
	}

	public static string HPBLDDJAHLP(string BHOGADKFOCF)
	{
		return HDMCKINPHDN(BHOGADKFOCF, "Assets/AVG3D/Config/Prefabs", ".prefab");
	}
}
