using System;
using UnityEngine;

namespace HttpProto;

[Serializable]
public class Proto_login : Proto_Base
{
	private delegate void delegateCreateForm(string in_extraParams, string in_version, string in_ssid, string in_deviceInfo, string in_ssidDevice, string in_ssidGY, int in_channel, string in_parentChannel, string in_os, string in_gsName);

	public string SESSION_ID;

	public int USER_ID;

	public string REPORT_ID;

	public int STATUS;

	public string ACCESS_TOKEN_REGEN;

	public string PLATFORMUID;

	public int TUTORIAL_FLAG;

	public string WEB_URL;

	public string GACHA_BANNER_URL;

	public string TOKEN;

	public string[] CHANNEL_LIST;

	public SDKBridge.PlatformData PLATFORM_DATA;

	public static string GetUrl(params object[] in_strArgs)
	{
		return string.Format("/user/login" + SessionVarify.Get() + "/{0}/{1}/{2}/{3}/{4}/{5}/{6}/{7}/{8}/{9}", in_strArgs);
	}

	public Proto_login()
	{
		_delegateCreateForm = new delegateCreateForm(createForm);
	}

	private void createForm(string in_extraParams, string in_version, string in_ssid, string in_deviceInfo, string in_ssidDevice, string in_ssidGY, int in_channel, string in_parentChannel, string in_os, string in_gsName)
	{
		_form = new WWWForm();
		AddValue("extParams", in_extraParams);
		AddValue("gameVer", in_version);
		AddValue("ssid", in_ssid);
		AddValue("ssidDevice", in_ssidDevice);
		AddValue("didGY", in_ssidGY);
		AddValue("deviceInfo", in_deviceInfo);
		AddValue("channel", in_channel);
		AddValue("parentChannel", in_parentChannel);
		AddValue("os", in_os);
		AddValue("gsName", in_gsName);
	}
}
