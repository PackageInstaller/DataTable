using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class EventCenter
{
	private struct RegisterInfo
	{
		public object register;

		public string method;
	}

	private readonly Dictionary<string, List<RegisterInfo>> eventHandlers = new Dictionary<string, List<RegisterInfo>>();

	public void AddListener(object register, string eventName, string method)
	{
		if (!eventHandlers.TryGetValue(eventName, out var value))
		{
			value = new List<RegisterInfo>();
			eventHandlers.set_Item(eventName, value);
		}
		value.Add(new RegisterInfo
		{
			register = register,
			method = method
		});
	}

	public void RemoveListener(object register, string eventName, string method)
	{
		if (eventHandlers.TryGetValue(eventName, out var value))
		{
			value.RemoveAll((RegisterInfo info) => info.register == register && info.method == method);
		}
	}

	public void Invoke(string eventName, params object[] args)
	{
		if (!eventHandlers.TryGetValue(eventName, out var value))
		{
			return;
		}
		for (int num = value.Count - 1; num >= 0; num--)
		{
			RegisterInfo registerInfo = value.get_Item(num);
			if (registerInfo.register == null)
			{
				value.RemoveAt(num);
			}
			else
			{
				MethodInfo method = registerInfo.register.GetType().GetMethod(registerInfo.method);
				if (method == null)
				{
					Debug.LogError($"{registerInfo.register} : {registerInfo.method} is null !");
				}
				else
				{
					method.Invoke(registerInfo.register, args);
				}
			}
		}
	}
}
