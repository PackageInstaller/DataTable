using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

internal class HotCommon
{
	public static void RefreshVersion(Text TextVersion)
	{
		string text = Startup.buildConfig.version + "." + Startup.versionConfig.loadedDllVersion;
		int bundleVer = Startup.versionConfig.bundleVer;
		int staticLibVersion = Startup.versionConfig.staticLibVersion;
		TextVersion.text = "Ver:" + text;
		TextVersion.text = TextVersion.text + "  r" + staticLibVersion;
		if (bundleVer != 0)
		{
			TextVersion.text = TextVersion.text + "." + bundleVer;
		}
	}

	public static void Request(string rpcCmd, Dictionary<string, object> dicSend, CallBackobject cbSuccess, CallBackString cbFail)
	{
		if (dicSend == null)
		{
			dicSend = new Dictionary<string, object>();
		}
		string uuid = AlertManager.ShowLoading();
		string text = ((!Startup.buildConfig.version.Split('.')[1].Equals("10")) ? ("http://" + Startup.buildConfig.versionAddresses[0]) : ("https://" + Startup.buildConfig.versionAddresses[0]));
		WMHttpClient.GetInstance().wwwPostForm(text + "/rpc/" + rpcCmd, dicSend, (string rstText, int rstSize) =>
		{
			AlertManager.HideLoading(uuid);
			Dictionary<string, object> dictionary = WMJson.Deserialize(rstText) as Dictionary<string, object>;
			string value = dictionary.get_Item("errmsg").ToString();
			if (!string.IsNullOrEmpty(value))
			{
				cbFail?.Invoke(value);
			}
			else
			{
				cbSuccess?.Invoke(dictionary.get_Item("data"));
			}
		}, (string errmsg) =>
		{
			Debug.LogError("请求版本信息失败，2秒后重试获取，此次错误信息：" + errmsg);
			HotApp.inst.DelayCall(2f, () =>
			{
				AlertManager.HideLoading(uuid);
				Request(rpcCmd, dicSend, cbSuccess, cbFail);
			});
		});
	}
}
