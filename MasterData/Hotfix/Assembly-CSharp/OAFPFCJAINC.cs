using System;
using System.Diagnostics;
using System.Text;
using CommonFrameWork;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class OAFPFCJAINC
{
	public static string CKNMDPLLDHF = "http://192.168.62.100:3101/loki/api/v1/push";

	public OAFPFCJAINC()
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

	[Conditional("UNITY_EDITOR")]
	public static async void FIKBBOHLDGH(string NFIJPDDGGIH)
	{
		long num = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() * 1000000;
		ulong uID = Singleton<AccountNetCmdHandler>.Instance.GetUID();
		string text = Application.platform.ToString();
		string text2 = "Editor-load";
		string text3 = "Editor-load";
		if (GameRoot.Instance != null)
		{
			text2 = GameRoot.Instance.DefaultBranch;
			text3 = GameRoot.Instance.ClientVersion;
		}
		NFIJPDDGGIH = JsonConvert.ToString(NFIJPDDGGIH);
		string s = $"\r\n{{\r\n  \"streams\": [\r\n    {{\r\n      \"stream\": {{\r\n        \"service\": \"unity3d-gf2-artResouce\",\r\n        \"job\": \"gf2_artResource_hub\",\r\n        \"platform\": \"{text}\",\r\n        \"branch\": \"{text2}\",\r\n        \"uid\": \"{uID}\",\r\n        \"clientVersion\": \"{text3}\"\r\n      }},\r\n      \"values\": [\r\n        [ \"{num}\", {NFIJPDDGGIH} ]\r\n      ]\r\n    }}\r\n  ]\r\n}}";
		using UnityWebRequest request = new UnityWebRequest(CKNMDPLLDHF, "POST");
		byte[] bytes = Encoding.UTF8.GetBytes(s);
		request.uploadHandler = new UploadHandlerRaw(bytes);
		request.downloadHandler = new DownloadHandlerBuffer();
		request.SetRequestHeader("Content-Type", "application/json");
		await request.SendWebRequest();
		if (request.isNetworkError || request.isHttpError)
		{
			UnityEngine.Debug.LogError("Failed to send log to Loki: " + request.error + "\nResponse: " + request.downloadHandler.text);
		}
	}
}
