using System;
using System.Collections.Generic;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public static class PocoListenerUtils
{
	public static void SubscribePocoListeners(RPCParser _1, PocoListenersBase _1)
	{
		MethodInfo[] methods = _1.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public);
		HashSet<string> hashSet = new HashSet<string>();
		MethodInfo[] array = methods;
		foreach (MethodInfo methodInfo in array)
		{
			PocoMethodAttribute customAttribute = methodInfo.GetCustomAttribute<PocoMethodAttribute>();
			if (customAttribute != null)
			{
				_1.addListener(_1, customAttribute.Name, methodInfo);
				if (!hashSet.Add(customAttribute.Name))
				{
					Debug.LogError("Attempt to add non-unique Poco listener: `" + customAttribute.Name + "`, please check attributes of listeners at `" + _1.GetType().Name + "`");
				}
			}
		}
	}

	public static object HandleInvocation(Dictionary<string, (object instance, MethodInfo method)> _1, Dictionary<string, object> _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("listeners", "To use `poco.invoke()`, please assign object of class derived from PocoListenersBase to field at `PocoManager`");
		}
		JObject jObject = (JObject)_1.get_Item("params");
		string text = jObject.get_Item("listener").ToObject<string>();
		if (!_1.TryGetValue(text, out (object, MethodInfo) value))
		{
			throw new NotImplementedException("Listener method for `" + text + "` marked with `PocoMethodAttribute` was not found at `" + _1.GetType().Name + "`");
		}
		(object, MethodInfo) tuple = value;
		object item = tuple.Item1;
		MethodInfo item2 = tuple.Item2;
		object[] invocationArgs = GetInvocationArgs(jObject, item2);
		return item2.Invoke(item, invocationArgs);
	}

	private static object[] GetInvocationArgs(JObject _1, MethodInfo _1)
	{
		ParameterInfo[] parameters = _1.GetParameters();
		if (!_1.TryGetValue("data", out var value))
		{
			if (parameters.Length != 0)
			{
				throw new ArgumentException($"Signature mismatch of method `{_1}`: " + "expected 0 arguments in listener, " + $"received {parameters.Length} arguments");
			}
			return Array.Empty<object>();
		}
		List<object> list = new List<object>();
		HashSet<string> hashSet = new HashSet<string>(value.ToObject<Dictionary<string, object>>().Keys);
		ParameterInfo[] array = parameters;
		foreach (ParameterInfo parameterInfo in array)
		{
			string name = parameterInfo.Name;
			JToken jToken = value.get_Item((object)name);
			if (jToken == null)
			{
				throw new ArgumentException($"Signature mismatch of method `{_1}`: " + "excess parameter `" + name + "` in listener");
			}
			try
			{
				object item = jToken.ToObject(parameterInfo.ParameterType);
				list.Add(item);
				hashSet.Remove(name);
			}
			catch (JsonReaderException innerException)
			{
				throw new ArgumentException($"Signature mismatch of method `{_1}`: " + "parameter `" + name + "` type mismatch: " + $"tried to parse received value `{jToken}`, " + "with type `" + parameterInfo.ParameterType.Name + "` at listener", innerException);
			}
		}
		if (hashSet.Count > 0)
		{
			throw new ArgumentException($"Signature mismatch of method `{_1}`: " + "missing parameters in listener: `" + string.Join(", ", hashSet) + "`");
		}
		return list.ToArray();
	}
}
