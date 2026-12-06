using System;
using System.Text;
using CommonFrameWork;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class CELEEGHGJLK
{
	public static string CKNMDPLLDHF = "http://192.168.18.201:3100/loki/api/v1/push";

	public static async void KFODPNFNIIH(int NEJIDECLNML, string FGLIGEOLJLN, string LKCJLOJFMAI)
	{
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() * 1000000;
		ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		string text = Application.platform.ToString();
		string text2 = "";
		string text3 = "";
		if (GameRoot.Instance != null)
		{
			text2 = GameRoot.Instance.DefaultBranch;
			text3 = GameRoot.Instance.ClientVersion;
		}
		string text4 = JsonConvert.ToString($"Load Lua Panel UIType: {NEJIDECLNML} UIName: {FGLIGEOLJLN}  LuaPath: {LKCJLOJFMAI}");
		string s = $"\r\n{{\r\n  \"streams\": [\r\n    {{\r\n      \"stream\": {{\r\n        \"service\": \"unity3d-gf2-lua\",\r\n        \"job\": \"gf2_lua_hub\",\r\n        \"platform\": \"{text}\",\r\n        \"branch\": \"{text2}\",\r\n        \"uid\": \"{uID}\",\r\n        \"clientVersion\": \"{text3}\"\r\n      }},\r\n      \"values\": [\r\n        [ \"{num}\", {text4} ]\r\n      ]\r\n    }}\r\n  ]\r\n}}";
		using UnityWebRequest request = new UnityWebRequest(CKNMDPLLDHF, "POST");
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		request.uploadHandler = new UploadHandlerRaw(bytes);
		request.downloadHandler = new DownloadHandlerBuffer();
		request.SetRequestHeader("Content-Type", "application/json");
		await request.SendWebRequest();
		if (request.isNetworkError || request.isHttpError)
		{
			Debug.LogError("Failed to send log to Loki: " + request.error + "\nResponse: " + request.downloadHandler.text);
		}
	}

	public static async void DMIEEGLBEEI(string MCNJKAJFCBH)
	{
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() * 1000000;
		ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		string text = Application.platform.ToString();
		string text2 = "";
		string text3 = "";
		if (GameRoot.Instance != null)
		{
			text2 = GameRoot.Instance.DefaultBranch;
			text3 = GameRoot.Instance.ClientVersion;
		}
		string text4 = JsonConvert.ToString("LoadLuaFileName: " + MCNJKAJFCBH);
		string s = $"\r\n{{\r\n  \"streams\": [\r\n    {{\r\n      \"stream\": {{\r\n        \"service\": \"unity3d-gf2-lua\",\r\n        \"job\": \"gf2_lua_hub\",\r\n        \"platform\": \"{text}\",\r\n        \"branch\": \"{text2}\",\r\n        \"uid\": \"{uID}\",\r\n        \"clientVersion\": \"{text3}\"\r\n      }},\r\n      \"values\": [\r\n        [ \"{num}\", {text4} ]\r\n      ]\r\n    }}\r\n  ]\r\n}}";
		using UnityWebRequest request = new UnityWebRequest(CKNMDPLLDHF, "POST");
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		request.uploadHandler = new UploadHandlerRaw(bytes);
		request.downloadHandler = new DownloadHandlerBuffer();
		request.SetRequestHeader("Content-Type", "application/json");
		await request.SendWebRequest();
		if (request.isNetworkError || request.isHttpError)
		{
			Debug.LogError("Failed to send log to Loki: " + request.error + "\nResponse: " + request.downloadHandler.text);
		}
	}

	public CELEEGHGJLK()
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
