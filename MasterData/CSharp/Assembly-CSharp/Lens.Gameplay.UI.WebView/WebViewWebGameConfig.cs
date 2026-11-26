using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.UI.WebView;

public static class WebViewWebGameConfig
{
	private static readonly Dictionary<WebViewManager.WebGameType, WebGameConfig> s_webGameConfigMap = new Dictionary<WebViewManager.WebGameType, WebGameConfig>
	{
		{
			WebViewManager.WebGameType.Xiaoyu,
			new WebGameConfig
			{
				url = GetXiaoyuUrl(),
				cookies = null,
				jsBridgeScript = new XiaoyuJsBridgeScript().GetScript(),
				injectBeforeLoad = true,
				isFullScreen = true,
				appendTimestampToUrl = true,
				resolutionScale = 0.67f,
				engineThrottle = new WebViewEngineThrottleConfig
				{
					enabled = true
				},
				injectAutoplayScript = true
			}
		},
		{
			WebViewManager.WebGameType.Empty,
			new WebGameConfig
			{
				url = BuildEmptyUrl(),
				cookies = null,
				jsBridgeScript = null,
				injectBeforeLoad = true,
				isFullScreen = false,
				appendTimestampToUrl = true
			}
		},
		{
			WebViewManager.WebGameType.WebScore,
			new WebGameConfig
			{
				url = BuildWebScoreUrl(),
				cookies = null,
				jsBridgeScript = null,
				injectBeforeLoad = true,
				isFullScreen = false,
				appendTimestampToUrl = true
			}
		}
	};

	public static bool TryGetConfig(WebViewManager.WebGameType webGameType, out WebGameConfig config)
	{
		return s_webGameConfigMap.TryGetValue(webGameType, out config);
	}

	public static float ClampResolutionScale(float scale, WebViewManager.WebGameType webGameType)
	{
		if (scale > 0f && scale <= 1f)
		{
			return scale;
		}
		return Mathf.Clamp(scale, 0.1f, 1f);
	}

	public static void TryGetConfigAsync(WebViewManager.WebGameType webGameType, Action<bool, WebGameConfig> callback)
	{
		if (!s_webGameConfigMap.TryGetValue(webGameType, out var value))
		{
			callback?.Invoke(arg1: false, null);
		}
		else
		{
			callback?.Invoke(arg1: true, value);
		}
	}

	private static string BuildWebScoreUrl()
	{
		return "https://web.basemark.com/";
	}

	private static string BuildEmptyUrl()
	{
		return "about:blank";
	}

	private static string BuildXiaoyuTestUrl()
	{
		return "https://azurpromilia-sha-pre.manjuu.com/game/";
	}

	private static string GetXiaoyuUrl()
	{
		return "https://azurpromilia.manjuu.com/game";
	}
}
