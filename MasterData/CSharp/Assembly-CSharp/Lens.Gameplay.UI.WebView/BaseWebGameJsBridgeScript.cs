using System;
using System.Collections.Generic;
using System.Text;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using MJUnionSDK;
using UnityEngine;

namespace Lens.Gameplay.UI.WebView;

public abstract class BaseWebGameJsBridgeScript
{
	private static string s_sessionId;

	protected abstract string script { get; }

	public string GetScript()
	{
		return script;
	}

	public virtual void GetScript(Action<string> callback)
	{
		callback?.Invoke(script);
	}

	protected string GetConfigJson()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("{");
		stringBuilder.Append("\"role-token\":").Append(Quote(GetRoleToken())).Append(",");
		stringBuilder.Append("\"role-id\":").Append(Quote(GetRoleId())).Append(",");
		stringBuilder.Append("\"device-id\":").Append(Quote(GetDeviceId())).Append(",");
		stringBuilder.Append("\"trace-id\":").Append(Quote(GetTraceId())).Append(",");
		stringBuilder.Append("\"app-id\":").Append(Quote(GetAppId())).Append(",");
		stringBuilder.Append("\"channel-code\":").Append(Quote(GetChannelCode())).Append(",");
		stringBuilder.Append("\"lang\":").Append(Quote(GetLang())).Append(",");
		stringBuilder.Append("\"device-info\":").Append(GetDeviceInfoJson()).Append(",");
		stringBuilder.Append("\"device-model\":").Append(Quote(GeDeviceModel())).Append(",");
		stringBuilder.Append("\"sessionid\":").Append(Quote(GetSessionId())).Append(",");
		stringBuilder.Append("\"platform\":").Append(Quote(GetPlatform())).Append(",");
		stringBuilder.Append("\"ui-platform\":").Append(Quote(GetUiPlatform())).Append(",");
		stringBuilder.Append("\"input-mode\":").Append(Quote(GetInputMode())).Append(",");
		stringBuilder.Append("\"inapp\":").Append(Quote(GetInApp())).Append(",");
		stringBuilder.Append("\"serverid\":").Append(Quote(GetServerId()));
		stringBuilder.Append("}");
		return stringBuilder.ToString();
	}

	protected void GetConfigJson(Action<string> callback)
	{
		MJSDKManager.GetDeviceInfo((MJSDKDeviceInfo info) =>
		{
			if (info == null)
			{
				info = new MJSDKDeviceInfo();
			}
			string value;
			try
			{
				value = JsonUtility.ToJson(info);
			}
			catch
			{
				value = "{}";
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{");
			stringBuilder.Append("\"role-token\":").Append(Quote(GetRoleToken())).Append(",");
			stringBuilder.Append("\"role-id\":").Append(Quote(GetRoleId())).Append(",");
			stringBuilder.Append("\"device-id\":").Append(Quote(info.device_id ?? string.Empty)).Append(",");
			stringBuilder.Append("\"trace-id\":").Append(Quote(info.current_trace_id ?? string.Empty)).Append(",");
			stringBuilder.Append("\"app-id\":").Append(Quote(GetAppId())).Append(",");
			stringBuilder.Append("\"channel-code\":").Append(Quote(GetChannelCode())).Append(",");
			stringBuilder.Append("\"lang\":").Append(Quote(GetLang())).Append(",");
			stringBuilder.Append("\"device-info\":").Append(value).Append(",");
			stringBuilder.Append("\"device-model\":").Append(Quote(info.device_model ?? string.Empty)).Append(",");
			stringBuilder.Append("\"sessionid\":").Append(Quote(GetSessionId())).Append(",");
			stringBuilder.Append("\"platform\":").Append(Quote(info.platform ?? string.Empty)).Append(",");
			stringBuilder.Append("\"ui-platform\":").Append(Quote(GetUiPlatform())).Append(",");
			stringBuilder.Append("\"input-mode\":").Append(Quote(GetInputMode())).Append(",");
			stringBuilder.Append("\"inapp\":").Append(Quote(GetInApp())).Append(",");
			stringBuilder.Append("\"serverid\":").Append(Quote(GetServerId()));
			stringBuilder.Append("}");
			callback?.Invoke(stringBuilder.ToString());
		});
	}

	protected string GetShareListJson()
	{
		return BuildShareListJson(GetShareList());
	}

	protected void GetShareListJson(Action<string> callback)
	{
		GetShareList((List<int> shareList) =>
		{
			callback?.Invoke(BuildShareListJson(shareList));
		});
	}

	private static string BuildShareListJson(List<int> shareList)
	{
		if (shareList == null || shareList.Count == 0)
		{
			return "[]";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		for (int i = 0; i < shareList.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(shareList.get_Item(i));
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	protected string GetCanIUseListJson()
	{
		List<string> canIUseList = GetCanIUseList();
		if (canIUseList == null || canIUseList.Count == 0)
		{
			return "[]";
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("[");
		for (int i = 0; i < canIUseList.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(",");
			}
			stringBuilder.Append(Quote(canIUseList.get_Item(i)));
		}
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}

	protected string GetDeviceInfoJson()
	{
		MJSDKDeviceInfo deviceInfo = GetDeviceInfo();
		if (deviceInfo == null)
		{
			return "{}";
		}
		try
		{
			return JsonUtility.ToJson(deviceInfo);
		}
		catch
		{
			return "{}";
		}
	}

	protected void GetDeviceInfoJson(Action<string> callback)
	{
		MJSDKManager.GetDeviceInfo((MJSDKDeviceInfo info) =>
		{
			if (info == null)
			{
				callback?.Invoke("{}");
				return;
			}
			try
			{
				callback?.Invoke(JsonUtility.ToJson(info));
			}
			catch
			{
				callback?.Invoke("{}");
			}
		});
	}

	protected string Quote(string value)
	{
		string value2 = value ?? string.Empty;
		return "\"" + EscapeJsonString(value2) + "\"";
	}

	protected string EscapeJsonString(string value)
	{
		return value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n")
			.Replace("\r", "\\r")
			.Replace("\t", "\\t");
	}

	public string GetVersion()
	{
		return InfoManager.AppVersion;
	}

	public string GetRoleToken()
	{
		return MJSDKManager.userInfo?.token;
	}

	public string GetRoleId()
	{
		return LuaShitManager.L_PlayerStore.DoFunc<int>("getPlayerId").ToString();
	}

	public string GetDeviceId()
	{
		return MJSDKManager.GetDeviceInfo().device_id;
	}

	public void GetDeviceId(Action<string> callback)
	{
		MJSDKManager.GetDeviceInfo((MJSDKDeviceInfo info) =>
		{
			callback?.Invoke(info?.device_id ?? string.Empty);
		});
	}

	public string GetTraceId()
	{
		return MJSDKManager.GetDeviceInfo().current_trace_id;
	}

	public void GetTraceId(Action<string> callback)
	{
		MJSDKManager.GetDeviceInfo((MJSDKDeviceInfo info) =>
		{
			callback?.Invoke(info?.current_trace_id ?? string.Empty);
		});
	}

	public string GetAppId()
	{
		return MJSDKManager.GetAppId().ToString();
	}

	public void GetAppId(Action<string> callback)
	{
		MJSDKManager.GetAppId((int val) =>
		{
			callback?.Invoke(val.ToString());
		});
	}

	public void GetChannelCode(Action<string> callback)
	{
		MJSDKManager.GetChannelCode((string val) =>
		{
			callback?.Invoke(val);
		});
	}

	public string GetChannelCode()
	{
		return MJSDKManager.GetChannelCode();
	}

	public string GetLang()
	{
		return "";
	}

	public MJSDKDeviceInfo GetDeviceInfo()
	{
		return MJSDKManager.GetDeviceInfo();
	}

	public void GetDeviceInfo(Action<MJSDKDeviceInfo> callback)
	{
		MJSDKManager.GetDeviceInfo(callback);
	}

	public string GeDeviceModel()
	{
		return MJSDKManager.GetDeviceInfo().device_model;
	}

	public void GeDeviceModel(Action<string> callback)
	{
		MJSDKManager.GetDeviceInfo((MJSDKDeviceInfo info) =>
		{
			callback?.Invoke(info?.device_model ?? string.Empty);
		});
	}

	public string GetSessionId()
	{
		if (string.IsNullOrWhiteSpace(s_sessionId))
		{
			s_sessionId = Guid.NewGuid().ToString("N");
		}
		return s_sessionId;
	}

	public static void ResetSessionId()
	{
		s_sessionId = null;
	}

	public string GetPlatform()
	{
		return MJSDKManager.GetDeviceInfo().platform;
	}

	public void GetPlatform(Action<string> callback)
	{
		MJSDKManager.GetDeviceInfo((MJSDKDeviceInfo info) =>
		{
			callback?.Invoke(info?.platform ?? string.Empty);
		});
	}

	protected string GetUiPlatform()
	{
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			return "mobile";
		}
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			return "console";
		}
		return "pc";
	}

	protected string GetInputMode()
	{
		return RuntimeConfigurationManager.GetRuntimeInputMode() switch
		{
			RuntimeInputMode.KeyboardMouse => "keyboard_mouse", 
			RuntimeInputMode.Gamepad => "gamepad", 
			RuntimeInputMode.Touch => "touch", 
			_ => "auto", 
		};
	}

	public string GetInApp()
	{
		return "true";
	}

	public string GetServerId()
	{
		return InfoManager.SelectServer.tag;
	}

	public List<int> GetShareList()
	{
		return MJSDKManager.GetShareList(MJSDKManager.ShareEnum.Image) ?? new List<int>();
	}

	public void GetShareList(Action<List<int>> callback)
	{
		MJSDKManager.GetShareList(MJSDKManager.ShareEnum.Image, (List<int> list) =>
		{
			callback?.Invoke(list ?? new List<int>());
		});
	}

	public virtual List<string> GetCanIUseList()
	{
		return null;
	}
}
