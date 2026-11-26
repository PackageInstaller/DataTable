using System;
using AK.Wwise;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using Vuplex.WebView;
using XLua;

namespace Lens.Gameplay.UI.WebView;

public class WebViewManager
{
	public enum WebGameType
	{
		WebScore,
		Xiaoyu,
		Empty
	}

	internal const string CloudGameInputMessagePrefix = "cloudGameTextInput:";

	internal const string CloudGameInputPageLoadScript = "(function(){\n    if (window.__azurCloudGameInputInstalled) { return; }\n    window.__azurCloudGameInputInstalled = true;\n\n    var inputTypes = {\n        text: true,\n        search: true,\n        tel: true,\n        url: true,\n        email: true,\n        password: true,\n        number: true\n    };\n    var documentToken = String(Date.now()) + '-' + String(Math.random());\n    var nextTargetToken = 0;\n    var current = null;\n    var pendingOpen = null;\n    var pendingOpenTarget = null;\n\n    function canSend() {\n        return window.vuplex && typeof window.vuplex.postMessage === 'function';\n    }\n\n    function getTarget(node) {\n        if (!node || !node.closest) {\n            return null;\n        }\n\n        var target = node.closest('input, textarea');\n        if (!target || !target.isConnected || target.disabled || target.readOnly) {\n            return null;\n        }\n\n        if (target.tagName === 'INPUT' && !inputTypes[(target.type || 'text').toLowerCase()]) {\n            return null;\n        }\n\n        return target;\n    }\n\n    function read(target) {\n        var caretPosition = target.value.length;\n        try {\n            if (typeof target.selectionEnd === 'number') {\n                caretPosition = target.selectionEnd;\n            }\n        } catch (error) {\n        }\n\n        return {\n            text: target.value || '',\n            caretPosition: caretPosition\n        };\n    }\n\n    function send(action, binding, state) {\n        if (!canSend()) {\n            return;\n        }\n\n        var message = {\n            action: action,\n            documentToken: documentToken,\n            targetToken: binding.targetToken\n        };\n        if (state) {\n            message.text = state.text;\n            message.caretPosition = state.caretPosition;\n        }\n\n        window.vuplex.postMessage('cloudGameTextInput:' + JSON.stringify(message));\n    }\n\n    function release(binding) {\n        if (current !== binding) {\n            return;\n        }\n\n        current = null;\n        send('release', binding);\n    }\n\n    function open(target) {\n        if (!getTarget(target) || !canSend()) {\n            return;\n        }\n\n        if (document.activeElement !== target) {\n            target.focus();\n        }\n        if (document.activeElement !== target) {\n            return;\n        }\n\n        if (current && current.target !== target) {\n            release(current);\n        }\n\n        current = {\n            target: target,\n            targetToken: ++nextTargetToken\n        };\n        send('open', current, read(target));\n    }\n\n    function scheduleOpen(target) {\n        if (pendingOpen !== null) {\n            window.clearTimeout(pendingOpen);\n        }\n\n        pendingOpenTarget = target;\n        pendingOpen = window.setTimeout(function() {\n            pendingOpen = null;\n            pendingOpenTarget = null;\n            open(target);\n        }, 0);\n    }\n\n    function closeAfterBlur(target) {\n        window.setTimeout(function() {\n            if (current && current.target === target && document.activeElement !== target) {\n                if (pendingOpenTarget !== document.activeElement) {\n                    release(current);\n                }\n            }\n        }, 0);\n    }\n\n    document.addEventListener('click', function(event) {\n        if (!event.isTrusted || event.button !== 0) {\n            return;\n        }\n\n        var target = getTarget(event.target);\n        if (target) {\n            scheduleOpen(target);\n        }\n    }, true);\n\n    document.addEventListener('focusout', function(event) {\n        if (current && current.target === event.target) {\n            closeAfterBlur(event.target);\n        }\n    }, true);\n\n    window.addEventListener('pagehide', function() {\n        if (pendingOpen !== null) {\n            window.clearTimeout(pendingOpen);\n            pendingOpen = null;\n            pendingOpenTarget = null;\n        }\n        if (current) {\n            release(current);\n        }\n    });\n\n    window.__azurCloudGameInput = {\n        apply: function(expectedDocumentToken, expectedTargetToken, text, caretPosition) {\n            if (!current ||\n                expectedDocumentToken !== documentToken ||\n                expectedTargetToken !== current.targetToken ||\n                document.activeElement !== current.target) {\n                return;\n            }\n\n            var target = current.target;\n            var value = text || '';\n            var textChanged = target.value !== value;\n            var caret = Math.max(0, Math.min(value.length, Number(caretPosition) || 0));\n            if (caret > 0 && caret < value.length &&\n                value.charCodeAt(caret - 1) >= 0xD800 && value.charCodeAt(caret - 1) <= 0xDBFF &&\n                value.charCodeAt(caret) >= 0xDC00 && value.charCodeAt(caret) <= 0xDFFF) {\n                caret--;\n            }\n\n            var prototype = target.tagName === 'INPUT' ? HTMLInputElement.prototype : HTMLTextAreaElement.prototype;\n            Object.getOwnPropertyDescriptor(prototype, 'value').set.call(target, value);\n            try {\n                target.setSelectionRange(caret, caret);\n            } catch (error) {\n            }\n            if (textChanged) {\n                target.dispatchEvent(new Event('input', { bubbles: true }));\n            }\n        }\n    };\n})();";

	private static bool s_isMobileUserAgentApplied;

	private const string QuestionnaireOwnerPrefKey = "WebView_Questionnaire_OwnerUid";

	public static bool IsCloudGameInputEnabled => RuntimeConfigurationManager.IsCloudGame;

	internal static bool IsWebViewOpen
	{
		get
		{
			if (!UIManager.IsPageOpeningOrOpened("pageCommonWeb"))
			{
				return UIManager.IsPageOpeningOrOpened("pageFullScreenWeb");
			}
			return true;
		}
	}

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void ConfigureAutoplayPolicy()
	{
		try
		{
			Web.SetAutoplayEnabled(enabled: true);
		}
		catch (Exception)
		{
		}
		s_isMobileUserAgentApplied = false;
		RuntimeConfigurationManager.OnRuntimeContextChanged -= ApplyCloudGameUserAgent;
		RuntimeConfigurationManager.OnRuntimeContextChanged += ApplyCloudGameUserAgent;
	}

	private static void ApplyCloudGameUserAgent()
	{
		if (!s_isMobileUserAgentApplied && RuntimeConfigurationManager.IsCloudGame && AppConfigManager.IsMobilePlatformForUI)
		{
			Web.SetUserAgent(mobile: true);
			s_isMobileUserAgentApplied = true;
		}
	}

	public async void OpenWebGame(WebGameType webGameType)
	{
		try
		{
			if (!WebViewWebGameConfig.TryGetConfig(webGameType, out var config))
			{
				MJLog.LogError("[WebViewManager] WebGameType未配置: {0}", webGameType, ELogModule.WebView);
			}
			else
			{
				await OpenWebGameWithConfigAsync(config);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	private async UniTask OpenWebGameWithConfigAsync(WebGameConfig config)
	{
		if (string.IsNullOrWhiteSpace(config.url))
		{
			MJLog.LogError("[WebViewManager] WebGameType的url为空", ELogModule.WebView);
			return;
		}
		BaseWebGameJsBridgeScript.ResetSessionId();
		await ApplyCookiesAsync(config);
		string value = BuildRequestUrl(config);
		if (config.engineThrottle != null && config.engineThrottle.enabled)
		{
			WebViewEngineThrottle.Apply();
		}
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("url", value);
		if (!string.IsNullOrWhiteSpace(config.jsBridgeScript))
		{
			luaTable.Set("jsBridgeScript", config.jsBridgeScript);
			luaTable.Set("jsBridgeInjectBeforeLoad", config.injectBeforeLoad);
		}
		if (config.isFullScreen)
		{
			LuaManager.UIOpen("pageFullScreenWeb", luaTable);
		}
		else
		{
			LuaManager.UIOpen("pageCommonWeb", luaTable);
		}
		SetMuteGameAudio(mute: true);
	}

	public async void OpenWebGameByUrl(string url)
	{
		try
		{
			if (string.IsNullOrWhiteSpace(url))
			{
				MJLog.LogError("[WebViewManager] url为空", ELogModule.WebView);
				return;
			}
			BaseWebGameJsBridgeScript.ResetSessionId();
			WebGameConfig config = new WebGameConfig
			{
				url = url,
				cookies = null,
				jsBridgeScript = null,
				injectBeforeLoad = true,
				isFullScreen = false,
				appendTimestampToUrl = true
			};
			await ApplyCookiesAsync(config);
			string value = BuildRequestUrl(config);
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("url", value);
			if (!string.IsNullOrWhiteSpace(config.jsBridgeScript))
			{
				luaTable.Set("jsBridgeScript", config.jsBridgeScript);
				luaTable.Set("jsBridgeInjectBeforeLoad", config.injectBeforeLoad);
			}
			if (config.isFullScreen)
			{
				LuaManager.UIOpen("pageFullScreenWeb", luaTable);
			}
			else
			{
				LuaManager.UIOpen("pageCommonWeb", luaTable);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	private async UniTask ApplyCookiesAsync(WebGameConfig config)
	{
		if (config.cookies == null || config.cookies.Count == 0 || Web.CookieManager == null)
		{
			return;
		}
		foreach (Cookie cookie in config.cookies)
		{
			if (cookie != null && cookie.IsValid)
			{
				await Web.CookieManager.SetCookie(cookie);
			}
		}
	}

	private static string BuildRequestUrl(WebGameConfig config)
	{
		if (config == null || string.IsNullOrWhiteSpace(config.url) || !config.appendTimestampToUrl)
		{
			return config?.url;
		}
		string text = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
		try
		{
			UriBuilder uriBuilder = new UriBuilder(config.url);
			string text2 = uriBuilder.Query;
			if (!string.IsNullOrEmpty(text2) && text2.get_Chars(0) == '?')
			{
				text2 = text2.Substring(1);
			}
			uriBuilder.Query = (string.IsNullOrEmpty(text2) ? ("_wv_ts=" + text) : (text2 + "&_wv_ts=" + text));
			return uriBuilder.Uri.ToString();
		}
		catch (UriFormatException)
		{
			string text3 = (config.url.Contains("?") ? "&" : "?");
			return config.url + text3 + "_wv_ts=" + text;
		}
	}

	public static void HandleMessageEmitted(string message)
	{
		if (!IsCloudGameInputMessage(message))
		{
			WebViewJsBridgeCallbackHandler.HandleMessage(message);
		}
	}

	internal static bool IsCloudGameInputMessage(string message)
	{
		if (!string.IsNullOrEmpty(message))
		{
			return message.StartsWith("cloudGameTextInput:", StringComparison.Ordinal);
		}
		return false;
	}

	public static void AttachCloudGameInput(CanvasWebViewPrefab prefab)
	{
		if (IsCloudGameInputEnabled && !(prefab == null))
		{
			CloudGameWebInputBridge cloudGameWebInputBridge = prefab.GetComponent<CloudGameWebInputBridge>();
			if (cloudGameWebInputBridge == null)
			{
				cloudGameWebInputBridge = prefab.gameObject.AddComponent<CloudGameWebInputBridge>();
			}
			cloudGameWebInputBridge.Attach(prefab);
		}
	}

	public static void DetachCloudGameInput(CanvasWebViewPrefab prefab)
	{
		if (!(prefab == null))
		{
			CloudGameWebInputBridge component = prefab.GetComponent<CloudGameWebInputBridge>();
			if (component != null)
			{
				component.Detach();
			}
		}
	}

	public static bool ConsumeQuestionnaireAccountChanged()
	{
		string text = (AzurWorld.playerMgr?.myPlayerId ?? 0).ToString();
		string b = PlayerPrefsUtility.GetString("WebView_Questionnaire_OwnerUid", string.Empty, forceNoEncrypt: true);
		bool flag = !string.Equals(text, b, StringComparison.Ordinal);
		if (flag)
		{
			PlayerPrefsUtility.SetString("WebView_Questionnaire_OwnerUid", text, forceNoEncrypt: true);
			PlayerPrefsUtility.Save();
		}
		return flag;
	}

	public static void EnableRemoteDebugging()
	{
		Web.EnableRemoteDebugging();
	}

	public static void SetMuteGameAudio(bool mute)
	{
		try
		{
			float volume = (mute ? 0f : 100f);
			AudioManager.SetRTPCValue("RTPC_System_Volume_ALL", volume, 0uL);
		}
		catch (Exception)
		{
		}
	}
}
