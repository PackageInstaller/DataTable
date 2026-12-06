using UnityEngine;
using UnityEngine.UI;

public class ABTestUrl : HotBehaviour
{
	public Text TextUrl;

	public static void Show()
	{
		if (!HotApp.inst.IsEditor)
		{
			return;
		}
		string text = string.Empty;
		if (Startup.versionConfig.dllVersion != 0)
		{
			text = "DLL_VERSION：" + Startup.versionConfig.dllVersion;
		}
		if (!string.IsNullOrEmpty(Startup.versionConfig.bundleUrl))
		{
			if (text != string.Empty)
			{
				text += "\n";
			}
			text = text + "AB_URL：" + Startup.versionConfig.bundleUrl;
		}
		if (!string.IsNullOrEmpty(text))
		{
			Debug.LogError("hot tips: " + text);
		}
	}

	private void Init(string tips)
	{
		TextUrl.text = tips;
	}
}
