using System;
using System.Collections.Generic;
using Lens.Framework.Managers;

namespace Lens.Gameplay.UI.WebView;

public sealed class XiaoyuJsBridgeScript : BaseWebGameJsBridgeScript
{
	private static readonly List<string> s_mobileCanIUseList = new List<string> { "getVersion", "getConfig", "canIUse", "invokeShare", "closeWindow", "getShareList", "saveImg", "send" };

	private static readonly List<string> s_pcCanIUseList = new List<string> { "getVersion", "getConfig", "canIUse", "closeWindow", "saveImg", "send" };

	protected override string script => BuildXiaoyuScript();

	public override List<string> GetCanIUseList()
	{
		if (!AppConfigManager.IsMobilePlatformForUI)
		{
			return s_pcCanIUseList;
		}
		return s_mobileCanIUseList;
	}

	public override void GetScript(Action<string> callback)
	{
		callback?.Invoke(BuildXiaoyuScript());
	}

	private string BuildXiaoyuScript()
	{
		string shareListJson = GetShareListJson();
		return BuildXiaoyuScriptWithShareList(shareListJson);
	}

	private string BuildXiaoyuScriptWithShareList(string shareListJson)
	{
		string configJson = GetConfigJson();
		return BuildXiaoyuScriptWithData(configJson, shareListJson);
	}

	private string BuildXiaoyuScriptWithData(string configJson, string shareListJson)
	{
		string text = Quote(GetVersion());
		string canIUseListJson = GetCanIUseListJson();
		return "(function(){\n    if (window.jsBridge) { return; }\n    var _version = " + text + ";\n    var _config = " + configJson + ";\n    var _shareList = " + shareListJson + ";\n    var _canIUseList = " + canIUseListJson + ";\n    function post(message) {\n        if (window.vuplex && window.vuplex.postMessage) {\n            window.vuplex.postMessage(message);\n        }\n    }\n    function send(type, payload) {\n        var message = type;\n        if (payload !== undefined) {\n            try {\n                message = type + ':' + JSON.stringify(payload);\n            } catch (e) {\n                message = type + ':' + String(payload);\n            }\n        }\n        post(message);\n    }\n    window.jsBridge = {\n        getVersion: function() { return _version; },\n        getConfig: function() { return _config; },\n        canIUse: function(name) {\n            if (_canIUseList && _canIUseList.length > 0) {\n                return _canIUseList.indexOf(name) >= 0;\n            }\n            return typeof window.jsBridge[name] === 'function';\n        },\n        invokeShare: function(options) {\n            send('invokeShare', options || {});\n            return Promise.resolve(true);\n        },\n        closeWindow: function() { send('closeWindow'); },\n        getShareList: function() { return _shareList; },\n        logReport: function(data) { send('logReport', data || {}); },\n        saveImg: function(url) { send('saveImg', url || ''); },\n        send: send\n    };\n    send('log', 'jsbridge_ready');\n})();";
	}
}
