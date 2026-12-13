using System;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class RPCParser
{
	public delegate object RpcMethod(List<object> _1);

	protected Dictionary<string, RpcMethod> RPCHandler = new Dictionary<string, RpcMethod>();

	protected Dictionary<string, (object instance, MethodInfo method)> Listeners = new Dictionary<string, (object, MethodInfo)>();

	private JsonSerializerSettings settings = new JsonSerializerSettings
	{
		StringEscapeHandling = StringEscapeHandling.EscapeNonAscii
	};

	public string HandleMessage(string _1)
	{
		Dictionary<string, object> dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(_1, settings);
		if (!dictionary.TryGetValue("method", out var value))
		{
			UnityEngine.Debug.Log("ignore message without method");
			return null;
		}
		string text = value.ToString();
		object obj = (dictionary.TryGetValue("id", out var value2) ? value2 : null);
		try
		{
			object obj2;
			if (text != null && text == "Invoke")
			{
				obj2 = PocoListenerUtils.HandleInvocation(Listeners, dictionary);
			}
			else
			{
				List<object> list = null;
				if (dictionary.TryGetValue("params", out var value3))
				{
					list = ((JArray)value3).ToObject<List<object>>();
				}
				obj2 = RPCHandler.get_Item(text)(list);
			}
			return formatResponse(obj, obj2);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError(ex);
			return formatResponseError(obj, null, ex);
		}
	}

	public string formatRequest(string _1, object _1, List<object> _1 = null)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("jsonrpc", (object)"2.0");
		dictionary.set_Item("method", (object)_1);
		if (_1 != null)
		{
			dictionary.set_Item("params", (object)JsonConvert.SerializeObject(_1, settings));
		}
		if (_1 != null)
		{
			dictionary.set_Item("id", _1);
		}
		return JsonConvert.SerializeObject(dictionary, settings);
	}

	public string formatResponse(object _1, object _1)
	{
		return JsonConvert.SerializeObject(new Dictionary<string, object>
		{
			["jsonrpc"] = "2.0",
			["id"] = _1,
			["result"] = _1
		}, settings);
	}

	public string formatResponseError(object _1, IDictionary<string, object> _1, Exception _1)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			["jsonrpc"] = "2.0",
			["id"] = _1
		};
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>
		{
			["code"] = 1,
			["message"] = _1.ToString()
		};
		if (_1 != null)
		{
			dictionary2.set_Item("data", (object)_1);
		}
		dictionary.set_Item("error", (object)dictionary2);
		return JsonConvert.SerializeObject(dictionary, settings);
	}

	public void addRpcMethod(string _1, RpcMethod _1)
	{
		RPCHandler.set_Item(_1, _1);
	}

	public void addListener(object _1, string _1, MethodInfo _1)
	{
		Listeners.set_Item(_1, (_1, _1));
	}
}
