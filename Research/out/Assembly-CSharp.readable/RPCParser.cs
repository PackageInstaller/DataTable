using System;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class RPCParser
{
	public delegate object RpcMethod(List<object> p1);

	protected Dictionary<string, RpcMethod> RPCHandler = new Dictionary<string, RpcMethod>();

	protected Dictionary<string, (object instance, MethodInfo method)> Listeners = new Dictionary<string, (object, MethodInfo)>();

	private JsonSerializerSettings settings = new JsonSerializerSettings
	{
		StringEscapeHandling = StringEscapeHandling.EscapeNonAscii
	};

	public string HandleMessage(string p1)
	{
		Dictionary<string, object> dictionary = JsonConvert.DeserializeObject<Dictionary<string, object>>(p1, settings);
		if (!dictionary.TryGetValue("method", out var value))
		{
			UnityEngine.Debug.Log("ignore message without method");
			return null;
		}
		string text = value.ToString();
		object p2 = (dictionary.TryGetValue("id", out var value2) ? value2 : null);
		try
		{
			object p3;
			if (text != null && text == "Invoke")
			{
				p3 = PocoListenerUtils.HandleInvocation(Listeners, dictionary);
			}
			else
			{
				List<object> p4 = null;
				if (dictionary.TryGetValue("params", out var value3))
				{
					p4 = ((JArray)value3).ToObject<List<object>>();
				}
				p3 = RPCHandler.get_Item(text)(p4);
			}
			return formatResponse(p2, p3);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError(ex);
			return formatResponseError(p2, null, ex);
		}
	}

	public string formatRequest(string p1, object p2, List<object> p3 = null)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("jsonrpc", (object)"2.0");
		dictionary.set_Item("method", (object)p1);
		if (p3 != null)
		{
			dictionary.set_Item("params", (object)JsonConvert.SerializeObject(p3, settings));
		}
		if (p2 != null)
		{
			dictionary.set_Item("id", p2);
		}
		return JsonConvert.SerializeObject(dictionary, settings);
	}

	public string formatResponse(object p1, object p2)
	{
		return JsonConvert.SerializeObject(new Dictionary<string, object>
		{
			["jsonrpc"] = "2.0",
			["id"] = p1,
			["result"] = p2
		}, settings);
	}

	public string formatResponseError(object p1, IDictionary<string, object> p2, Exception p3)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			["jsonrpc"] = "2.0",
			["id"] = p1
		};
		Dictionary<string, object> dictionary2 = new Dictionary<string, object>
		{
			["code"] = 1,
			["message"] = p3.ToString()
		};
		if (p2 != null)
		{
			dictionary2.set_Item("data", (object)p2);
		}
		dictionary.set_Item("error", (object)dictionary2);
		return JsonConvert.SerializeObject(dictionary, settings);
	}

	public void addRpcMethod(string p1, RpcMethod p2)
	{
		RPCHandler.set_Item(p1, p2);
	}

	public void addListener(object p1, string p2, MethodInfo p3)
	{
		Listeners.set_Item(p2, (p1, p3));
	}
}
