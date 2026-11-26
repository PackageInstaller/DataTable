using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using MJUnionSDK;
using UnityEngine;
using Vuplex.WebView;

namespace Lens.Gameplay.UI.WebView;

[DisallowMultipleComponent]
internal sealed class CloudGameWebInputBridge : MonoBehaviour, ICloudGamingTextInputTarget
{
	private const string OPEN_ACTION = "open";

	private const string RELEASE_ACTION = "release";

	private CanvasWebViewPrefab mPrefab;

	private IWebView mWebView;

	private string mDocumentToken = string.Empty;

	private string mText = string.Empty;

	private int mTargetToken;

	private int mCaretPosition;

	string ICloudGamingTextInputTarget.Text => mText;

	int ICloudGamingTextInputTarget.CaretPosition => mCaretPosition;

	internal void Attach(CanvasWebViewPrefab prefab)
	{
		if (mPrefab != null && mPrefab != prefab)
		{
			Detach();
		}
		mPrefab = prefab;
		if (!(mPrefab == null))
		{
			mPrefab.Initialized -= OnWebViewInitialized;
			mPrefab.Initialized += OnWebViewInitialized;
			if (mPrefab.WebView != null)
			{
				BindWebView(mPrefab.WebView);
			}
		}
	}

	internal void Detach()
	{
		ReleaseTarget();
		if (mPrefab != null)
		{
			mPrefab.Initialized -= OnWebViewInitialized;
		}
		UnbindWebView();
		mPrefab = null;
	}

	private void OnDisable()
	{
		ReleaseTarget();
	}

	private void OnDestroy()
	{
		Detach();
	}

	private void OnWebViewInitialized(object sender, EventArgs eventArgs)
	{
		if (mPrefab != null && mPrefab.WebView != null)
		{
			BindWebView(mPrefab.WebView);
		}
	}

	private void BindWebView(IWebView webView)
	{
		if (mWebView != webView)
		{
			UnbindWebView();
			mWebView = webView;
			mWebView.MessageEmitted += OnMessageEmitted;
			mWebView.LoadProgressChanged += OnLoadProgressChanged;
			if (!mWebView.PageLoadScripts.Contains("(function(){\n    if (window.__azurCloudGameInputInstalled) { return; }\n    window.__azurCloudGameInputInstalled = true;\n\n    var inputTypes = {\n        text: true,\n        search: true,\n        tel: true,\n        url: true,\n        email: true,\n        password: true,\n        number: true\n    };\n    var documentToken = String(Date.now()) + '-' + String(Math.random());\n    var nextTargetToken = 0;\n    var current = null;\n    var pendingOpen = null;\n    var pendingOpenTarget = null;\n\n    function canSend() {\n        return window.vuplex && typeof window.vuplex.postMessage === 'function';\n    }\n\n    function getTarget(node) {\n        if (!node || !node.closest) {\n            return null;\n        }\n\n        var target = node.closest('input, textarea');\n        if (!target || !target.isConnected || target.disabled || target.readOnly) {\n            return null;\n        }\n\n        if (target.tagName === 'INPUT' && !inputTypes[(target.type || 'text').toLowerCase()]) {\n            return null;\n        }\n\n        return target;\n    }\n\n    function read(target) {\n        var caretPosition = target.value.length;\n        try {\n            if (typeof target.selectionEnd === 'number') {\n                caretPosition = target.selectionEnd;\n            }\n        } catch (error) {\n        }\n\n        return {\n            text: target.value || '',\n            caretPosition: caretPosition\n        };\n    }\n\n    function send(action, binding, state) {\n        if (!canSend()) {\n            return;\n        }\n\n        var message = {\n            action: action,\n            documentToken: documentToken,\n            targetToken: binding.targetToken\n        };\n        if (state) {\n            message.text = state.text;\n            message.caretPosition = state.caretPosition;\n        }\n\n        window.vuplex.postMessage('cloudGameTextInput:' + JSON.stringify(message));\n    }\n\n    function release(binding) {\n        if (current !== binding) {\n            return;\n        }\n\n        current = null;\n        send('release', binding);\n    }\n\n    function open(target) {\n        if (!getTarget(target) || !canSend()) {\n            return;\n        }\n\n        if (document.activeElement !== target) {\n            target.focus();\n        }\n        if (document.activeElement !== target) {\n            return;\n        }\n\n        if (current && current.target !== target) {\n            release(current);\n        }\n\n        current = {\n            target: target,\n            targetToken: ++nextTargetToken\n        };\n        send('open', current, read(target));\n    }\n\n    function scheduleOpen(target) {\n        if (pendingOpen !== null) {\n            window.clearTimeout(pendingOpen);\n        }\n\n        pendingOpenTarget = target;\n        pendingOpen = window.setTimeout(function() {\n            pendingOpen = null;\n            pendingOpenTarget = null;\n            open(target);\n        }, 0);\n    }\n\n    function closeAfterBlur(target) {\n        window.setTimeout(function() {\n            if (current && current.target === target && document.activeElement !== target) {\n                if (pendingOpenTarget !== document.activeElement) {\n                    release(current);\n                }\n            }\n        }, 0);\n    }\n\n    document.addEventListener('click', function(event) {\n        if (!event.isTrusted || event.button !== 0) {\n            return;\n        }\n\n        var target = getTarget(event.target);\n        if (target) {\n            scheduleOpen(target);\n        }\n    }, true);\n\n    document.addEventListener('focusout', function(event) {\n        if (current && current.target === event.target) {\n            closeAfterBlur(event.target);\n        }\n    }, true);\n\n    window.addEventListener('pagehide', function() {\n        if (pendingOpen !== null) {\n            window.clearTimeout(pendingOpen);\n            pendingOpen = null;\n            pendingOpenTarget = null;\n        }\n        if (current) {\n            release(current);\n        }\n    });\n\n    window.__azurCloudGameInput = {\n        apply: function(expectedDocumentToken, expectedTargetToken, text, caretPosition) {\n            if (!current ||\n                expectedDocumentToken !== documentToken ||\n                expectedTargetToken !== current.targetToken ||\n                document.activeElement !== current.target) {\n                return;\n            }\n\n            var target = current.target;\n            var value = text || '';\n            var textChanged = target.value !== value;\n            var caret = Math.max(0, Math.min(value.length, Number(caretPosition) || 0));\n            if (caret > 0 && caret < value.length &&\n                value.charCodeAt(caret - 1) >= 0xD800 && value.charCodeAt(caret - 1) <= 0xDBFF &&\n                value.charCodeAt(caret) >= 0xDC00 && value.charCodeAt(caret) <= 0xDFFF) {\n                caret--;\n            }\n\n            var prototype = target.tagName === 'INPUT' ? HTMLInputElement.prototype : HTMLTextAreaElement.prototype;\n            Object.getOwnPropertyDescriptor(prototype, 'value').set.call(target, value);\n            try {\n                target.setSelectionRange(caret, caret);\n            } catch (error) {\n            }\n            if (textChanged) {\n                target.dispatchEvent(new Event('input', { bubbles: true }));\n            }\n        }\n    };\n})();"))
			{
				mWebView.PageLoadScripts.Add("(function(){\n    if (window.__azurCloudGameInputInstalled) { return; }\n    window.__azurCloudGameInputInstalled = true;\n\n    var inputTypes = {\n        text: true,\n        search: true,\n        tel: true,\n        url: true,\n        email: true,\n        password: true,\n        number: true\n    };\n    var documentToken = String(Date.now()) + '-' + String(Math.random());\n    var nextTargetToken = 0;\n    var current = null;\n    var pendingOpen = null;\n    var pendingOpenTarget = null;\n\n    function canSend() {\n        return window.vuplex && typeof window.vuplex.postMessage === 'function';\n    }\n\n    function getTarget(node) {\n        if (!node || !node.closest) {\n            return null;\n        }\n\n        var target = node.closest('input, textarea');\n        if (!target || !target.isConnected || target.disabled || target.readOnly) {\n            return null;\n        }\n\n        if (target.tagName === 'INPUT' && !inputTypes[(target.type || 'text').toLowerCase()]) {\n            return null;\n        }\n\n        return target;\n    }\n\n    function read(target) {\n        var caretPosition = target.value.length;\n        try {\n            if (typeof target.selectionEnd === 'number') {\n                caretPosition = target.selectionEnd;\n            }\n        } catch (error) {\n        }\n\n        return {\n            text: target.value || '',\n            caretPosition: caretPosition\n        };\n    }\n\n    function send(action, binding, state) {\n        if (!canSend()) {\n            return;\n        }\n\n        var message = {\n            action: action,\n            documentToken: documentToken,\n            targetToken: binding.targetToken\n        };\n        if (state) {\n            message.text = state.text;\n            message.caretPosition = state.caretPosition;\n        }\n\n        window.vuplex.postMessage('cloudGameTextInput:' + JSON.stringify(message));\n    }\n\n    function release(binding) {\n        if (current !== binding) {\n            return;\n        }\n\n        current = null;\n        send('release', binding);\n    }\n\n    function open(target) {\n        if (!getTarget(target) || !canSend()) {\n            return;\n        }\n\n        if (document.activeElement !== target) {\n            target.focus();\n        }\n        if (document.activeElement !== target) {\n            return;\n        }\n\n        if (current && current.target !== target) {\n            release(current);\n        }\n\n        current = {\n            target: target,\n            targetToken: ++nextTargetToken\n        };\n        send('open', current, read(target));\n    }\n\n    function scheduleOpen(target) {\n        if (pendingOpen !== null) {\n            window.clearTimeout(pendingOpen);\n        }\n\n        pendingOpenTarget = target;\n        pendingOpen = window.setTimeout(function() {\n            pendingOpen = null;\n            pendingOpenTarget = null;\n            open(target);\n        }, 0);\n    }\n\n    function closeAfterBlur(target) {\n        window.setTimeout(function() {\n            if (current && current.target === target && document.activeElement !== target) {\n                if (pendingOpenTarget !== document.activeElement) {\n                    release(current);\n                }\n            }\n        }, 0);\n    }\n\n    document.addEventListener('click', function(event) {\n        if (!event.isTrusted || event.button !== 0) {\n            return;\n        }\n\n        var target = getTarget(event.target);\n        if (target) {\n            scheduleOpen(target);\n        }\n    }, true);\n\n    document.addEventListener('focusout', function(event) {\n        if (current && current.target === event.target) {\n            closeAfterBlur(event.target);\n        }\n    }, true);\n\n    window.addEventListener('pagehide', function() {\n        if (pendingOpen !== null) {\n            window.clearTimeout(pendingOpen);\n            pendingOpen = null;\n            pendingOpenTarget = null;\n        }\n        if (current) {\n            release(current);\n        }\n    });\n\n    window.__azurCloudGameInput = {\n        apply: function(expectedDocumentToken, expectedTargetToken, text, caretPosition) {\n            if (!current ||\n                expectedDocumentToken !== documentToken ||\n                expectedTargetToken !== current.targetToken ||\n                document.activeElement !== current.target) {\n                return;\n            }\n\n            var target = current.target;\n            var value = text || '';\n            var textChanged = target.value !== value;\n            var caret = Math.max(0, Math.min(value.length, Number(caretPosition) || 0));\n            if (caret > 0 && caret < value.length &&\n                value.charCodeAt(caret - 1) >= 0xD800 && value.charCodeAt(caret - 1) <= 0xDBFF &&\n                value.charCodeAt(caret) >= 0xDC00 && value.charCodeAt(caret) <= 0xDFFF) {\n                caret--;\n            }\n\n            var prototype = target.tagName === 'INPUT' ? HTMLInputElement.prototype : HTMLTextAreaElement.prototype;\n            Object.getOwnPropertyDescriptor(prototype, 'value').set.call(target, value);\n            try {\n                target.setSelectionRange(caret, caret);\n            } catch (error) {\n            }\n            if (textChanged) {\n                target.dispatchEvent(new Event('input', { bubbles: true }));\n            }\n        }\n    };\n})();");
			}
			if (mWebView.IsInitialized && !mWebView.IsDisposed)
			{
				mWebView.ExecuteJavaScript("(function(){\n    if (window.__azurCloudGameInputInstalled) { return; }\n    window.__azurCloudGameInputInstalled = true;\n\n    var inputTypes = {\n        text: true,\n        search: true,\n        tel: true,\n        url: true,\n        email: true,\n        password: true,\n        number: true\n    };\n    var documentToken = String(Date.now()) + '-' + String(Math.random());\n    var nextTargetToken = 0;\n    var current = null;\n    var pendingOpen = null;\n    var pendingOpenTarget = null;\n\n    function canSend() {\n        return window.vuplex && typeof window.vuplex.postMessage === 'function';\n    }\n\n    function getTarget(node) {\n        if (!node || !node.closest) {\n            return null;\n        }\n\n        var target = node.closest('input, textarea');\n        if (!target || !target.isConnected || target.disabled || target.readOnly) {\n            return null;\n        }\n\n        if (target.tagName === 'INPUT' && !inputTypes[(target.type || 'text').toLowerCase()]) {\n            return null;\n        }\n\n        return target;\n    }\n\n    function read(target) {\n        var caretPosition = target.value.length;\n        try {\n            if (typeof target.selectionEnd === 'number') {\n                caretPosition = target.selectionEnd;\n            }\n        } catch (error) {\n        }\n\n        return {\n            text: target.value || '',\n            caretPosition: caretPosition\n        };\n    }\n\n    function send(action, binding, state) {\n        if (!canSend()) {\n            return;\n        }\n\n        var message = {\n            action: action,\n            documentToken: documentToken,\n            targetToken: binding.targetToken\n        };\n        if (state) {\n            message.text = state.text;\n            message.caretPosition = state.caretPosition;\n        }\n\n        window.vuplex.postMessage('cloudGameTextInput:' + JSON.stringify(message));\n    }\n\n    function release(binding) {\n        if (current !== binding) {\n            return;\n        }\n\n        current = null;\n        send('release', binding);\n    }\n\n    function open(target) {\n        if (!getTarget(target) || !canSend()) {\n            return;\n        }\n\n        if (document.activeElement !== target) {\n            target.focus();\n        }\n        if (document.activeElement !== target) {\n            return;\n        }\n\n        if (current && current.target !== target) {\n            release(current);\n        }\n\n        current = {\n            target: target,\n            targetToken: ++nextTargetToken\n        };\n        send('open', current, read(target));\n    }\n\n    function scheduleOpen(target) {\n        if (pendingOpen !== null) {\n            window.clearTimeout(pendingOpen);\n        }\n\n        pendingOpenTarget = target;\n        pendingOpen = window.setTimeout(function() {\n            pendingOpen = null;\n            pendingOpenTarget = null;\n            open(target);\n        }, 0);\n    }\n\n    function closeAfterBlur(target) {\n        window.setTimeout(function() {\n            if (current && current.target === target && document.activeElement !== target) {\n                if (pendingOpenTarget !== document.activeElement) {\n                    release(current);\n                }\n            }\n        }, 0);\n    }\n\n    document.addEventListener('click', function(event) {\n        if (!event.isTrusted || event.button !== 0) {\n            return;\n        }\n\n        var target = getTarget(event.target);\n        if (target) {\n            scheduleOpen(target);\n        }\n    }, true);\n\n    document.addEventListener('focusout', function(event) {\n        if (current && current.target === event.target) {\n            closeAfterBlur(event.target);\n        }\n    }, true);\n\n    window.addEventListener('pagehide', function() {\n        if (pendingOpen !== null) {\n            window.clearTimeout(pendingOpen);\n            pendingOpen = null;\n            pendingOpenTarget = null;\n        }\n        if (current) {\n            release(current);\n        }\n    });\n\n    window.__azurCloudGameInput = {\n        apply: function(expectedDocumentToken, expectedTargetToken, text, caretPosition) {\n            if (!current ||\n                expectedDocumentToken !== documentToken ||\n                expectedTargetToken !== current.targetToken ||\n                document.activeElement !== current.target) {\n                return;\n            }\n\n            var target = current.target;\n            var value = text || '';\n            var textChanged = target.value !== value;\n            var caret = Math.max(0, Math.min(value.length, Number(caretPosition) || 0));\n            if (caret > 0 && caret < value.length &&\n                value.charCodeAt(caret - 1) >= 0xD800 && value.charCodeAt(caret - 1) <= 0xDBFF &&\n                value.charCodeAt(caret) >= 0xDC00 && value.charCodeAt(caret) <= 0xDFFF) {\n                caret--;\n            }\n\n            var prototype = target.tagName === 'INPUT' ? HTMLInputElement.prototype : HTMLTextAreaElement.prototype;\n            Object.getOwnPropertyDescriptor(prototype, 'value').set.call(target, value);\n            try {\n                target.setSelectionRange(caret, caret);\n            } catch (error) {\n            }\n            if (textChanged) {\n                target.dispatchEvent(new Event('input', { bubbles: true }));\n            }\n        }\n    };\n})();", null);
			}
		}
	}

	private void UnbindWebView()
	{
		if (mWebView != null)
		{
			mWebView.MessageEmitted -= OnMessageEmitted;
			mWebView.LoadProgressChanged -= OnLoadProgressChanged;
			mWebView = null;
		}
	}

	private void OnLoadProgressChanged(object sender, ProgressChangedEventArgs eventArgs)
	{
		if (eventArgs.Type == ProgressChangeType.Started)
		{
			ReleaseTarget();
		}
	}

	private void OnMessageEmitted(object sender, EventArgs<string> eventArgs)
	{
		string value = eventArgs.Value;
		if (!WebViewManager.IsCloudGameInputMessage(value))
		{
			return;
		}
		int length = "cloudGameTextInput:".Length;
		if (value.Length <= length)
		{
			return;
		}
		Dictionary<string, object> dictionary;
		try
		{
			dictionary = MJMiniJson.Deserialize(value.Substring(length)) as Dictionary<string, object>;
		}
		catch (Exception)
		{
			return;
		}
		if (dictionary == null || !TryGetString(dictionary, "action", out var value2) || !TryGetString(dictionary, "documentToken", out var value3) || !TryGetInt(dictionary, "targetToken", out var value4))
		{
			return;
		}
		if (value2 == "open")
		{
			if (TryGetString(dictionary, "text", out var value5) && TryGetInt(dictionary, "caretPosition", out var value6))
			{
				mDocumentToken = value3;
				mTargetToken = value4;
				mText = value5;
				mCaretPosition = NormalizeCaret(value5, value6);
				CloudGamingTextInput.Activate(this);
			}
		}
		else if (value2 == "release" && string.Equals(mDocumentToken, value3, StringComparison.Ordinal) && mTargetToken == value4)
		{
			ReleaseTarget();
		}
	}

	private void ReleaseTarget()
	{
		CloudGamingTextInput.Deactivate(this);
		mDocumentToken = string.Empty;
		mTargetToken = 0;
		mText = string.Empty;
		mCaretPosition = 0;
	}

	void ICloudGamingTextInputTarget.ApplyState(CloudGamingTextInputState state)
	{
		if (state != null && CanApplyState())
		{
			mText = state.Text;
			if (mText == null)
			{
				mText = string.Empty;
			}
			mCaretPosition = NormalizeCaret(mText, state.CaretPosition);
			string javaScript = StringTool.Format("window.__azurCloudGameInput && window.__azurCloudGameInput.apply({0},{1},{2},{3});", MJMiniJson.Serialize(mDocumentToken), mTargetToken, MJMiniJson.Serialize(mText), mCaretPosition);
			mWebView.ExecuteJavaScript(javaScript, null);
		}
	}

	private bool CanApplyState()
	{
		if (mPrefab != null && mWebView != null && mPrefab.WebView == mWebView && mWebView.IsInitialized && !mWebView.IsDisposed)
		{
			return !string.IsNullOrEmpty(mDocumentToken);
		}
		return false;
	}

	private static bool TryGetString(Dictionary<string, object> data, string key, out string value)
	{
		value = null;
		if (!data.TryGetValue(key, out var value2))
		{
			return false;
		}
		value = value2 as string;
		return value != null;
	}

	private static bool TryGetInt(Dictionary<string, object> data, string key, out int value)
	{
		value = 0;
		if (!data.TryGetValue(key, out var value2))
		{
			return false;
		}
		if (value2 is long num && num >= int.MinValue && num <= int.MaxValue)
		{
			value = (int)num;
			return true;
		}
		if (value2 is double num2 && !double.IsNaN(num2) && !double.IsInfinity(num2) && num2 >= -2147483648.0 && num2 <= 2147483647.0 && Math.Truncate(num2) == num2)
		{
			value = (int)num2;
			return true;
		}
		return false;
	}

	private static int NormalizeCaret(string text, int caretPosition)
	{
		if (caretPosition < 0)
		{
			return 0;
		}
		if (caretPosition > text.Length)
		{
			return text.Length;
		}
		if (caretPosition > 0 && caretPosition < text.Length && char.IsHighSurrogate(text.get_Chars(caretPosition - 1)) && char.IsLowSurrogate(text.get_Chars(caretPosition)))
		{
			return caretPosition - 1;
		}
		return caretPosition;
	}
}
