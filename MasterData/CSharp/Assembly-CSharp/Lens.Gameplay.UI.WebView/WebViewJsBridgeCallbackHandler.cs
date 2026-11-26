using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Setting;
using MJUnionSDK;
using UnityEngine;
using UnityEngine.Networking;

namespace Lens.Gameplay.UI.WebView;

public static class WebViewJsBridgeCallbackHandler
{
	public static void HandleMessage(string message)
	{
		if (string.IsNullOrWhiteSpace(message))
		{
			return;
		}
		string text = ExtractMessageKey(message);
		if (!string.IsNullOrWhiteSpace(text))
		{
			switch (text)
			{
			case "invokeShare":
				InvokeShare(ExtractMessageBody(message));
				break;
			case "closeWindow":
				CloseWindow();
				break;
			case "logReport":
				LogReport(ExtractMessageBody(message));
				break;
			case "saveImg":
				SaveImg(ExtractMessageBody(message));
				break;
			default:
				HandleUnhandledMessage(text, message);
				break;
			}
		}
	}

	private static void HandleUnhandledMessage(string messageKey, string message)
	{
	}

	private static string ExtractMessageKey(string message)
	{
		int num = message.IndexOf(':');
		if (num <= 0)
		{
			return message;
		}
		return message.Substring(0, num);
	}

	public static async void InvokeShare(string shareInfoStr)
	{
		try
		{
			if (!(MJMiniJsonMapper.Deserialize(shareInfoStr) is Dictionary<string, object> dictionary))
			{
				return;
			}
			int channelId = Convert.ToInt32(dictionary.get_Item("channel"));
			string title = ((!dictionary.ContainsKey("title")) ? string.Empty : dictionary.get_Item("title")?.ToString());
			string desc = ((!dictionary.ContainsKey("desc")) ? string.Empty : dictionary.get_Item("desc")?.ToString());
			string text = ((!dictionary.ContainsKey("img")) ? string.Empty : dictionary.get_Item("img")?.ToString());
			if (string.IsNullOrWhiteSpace(text))
			{
				return;
			}
			string text2 = text.Trim();
			if (text2.Length >= 2 && ((text2.StartsWith("\"") && text2.EndsWith("\"")) || (text2.StartsWith("'") && text2.EndsWith("'"))))
			{
				text2 = text2.Substring(1, text2.Length - 2);
			}
			string text3 = text2;
			if (text2.StartsWith("http", StringComparison.OrdinalIgnoreCase))
			{
				using UnityWebRequest request = UnityWebRequest.Get(text2);
				await request.SendWebRequest();
				if (request.result != UnityWebRequest.Result.Success)
				{
					return;
				}
				byte[] data = request.downloadHandler.data;
				if (data == null || data.Length == 0)
				{
					return;
				}
				text3 = WebViewImageUtil.BuildPhotoTempSavePath();
				File.WriteAllBytes(text3, data);
			}
			Lens.Gameplay.Managers.ShareManager.Share(channelId, MJSDKManager.ShareEnum.Image, title, desc, text3, 0);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public static void CloseWindow()
	{
		UIManager.Close("pageFullScreenWeb");
		UIManager.Close("pageCommonWeb");
		GameSettingUtil.RevertMute();
	}

	public static void LogReport(string message)
	{
	}

	public static void SaveImg(string imgUrl)
	{
		if (!string.IsNullOrWhiteSpace(imgUrl))
		{
			string text = imgUrl.Trim();
			if (text.Length >= 2 && ((text.StartsWith("\"") && text.EndsWith("\"")) || (text.StartsWith("'") && text.EndsWith("'"))))
			{
				text = text.Substring(1, text.Length - 2);
			}
			if (text.StartsWith("http", StringComparison.OrdinalIgnoreCase))
			{
				WebViewImageUtil.SaveImgFromUrlAsync(text);
			}
		}
	}

	private static string ExtractMessageBody(string message)
	{
		int num = message.IndexOf(':');
		if (num < 0 || num + 1 >= message.Length)
		{
			return string.Empty;
		}
		return message.Substring(num + 1);
	}
}
