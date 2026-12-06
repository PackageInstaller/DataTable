using System;
using System.Collections.Generic;
using System.Reflection;

namespace behaviac;

public class AgentMetaVisitor
{
	private static Dictionary<string, FieldInfo> _fields = new Dictionary<string, FieldInfo>();

	private static Dictionary<string, PropertyInfo> _properties = new Dictionary<string, PropertyInfo>();

	private static Dictionary<string, MethodInfo> _methods = new Dictionary<string, MethodInfo>();

	public static object GetProperty(Agent agent, string property)
	{
		Type type = agent.GetType();
		string key = type.FullName + property;
		if (_fields.ContainsKey(key))
		{
			return _fields.get_Item(key).GetValue(agent);
		}
		if (_properties.ContainsKey(key))
		{
			return _properties.get_Item(key).GetValue(agent, null);
		}
		while (type != typeof(object))
		{
			FieldInfo field = type.GetField(property, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				_fields.set_Item(key, field);
				return field.GetValue(agent);
			}
			PropertyInfo property2 = type.GetProperty(property, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (property2 != null)
			{
				_properties.set_Item(key, property2);
				return property2.GetValue(agent, null);
			}
			type = type.BaseType;
		}
		return null;
	}

	public static void SetProperty(Agent agent, string property, object value)
	{
		Type type = agent.GetType();
		string key = type.FullName + property;
		if (_fields.ContainsKey(key))
		{
			_fields.get_Item(key).SetValue(agent, value);
			return;
		}
		if (_properties.ContainsKey(key))
		{
			_properties.get_Item(key).SetValue(agent, value, null);
			return;
		}
		while (type != typeof(object))
		{
			FieldInfo field = type.GetField(property, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				_fields.set_Item(key, field);
				field.SetValue(agent, value);
				break;
			}
			PropertyInfo property2 = type.GetProperty(property, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (property2 != null)
			{
				_properties.set_Item(key, property2);
				property2.SetValue(agent, value, null);
				break;
			}
			type = type.BaseType;
		}
	}

	public static object ExecuteMethod(Agent agent, string method, object[] args)
	{
		Type type = agent.GetType();
		string key = type.FullName + method;
		if (_methods.ContainsKey(key))
		{
			return _methods.get_Item(key).Invoke(agent, args);
		}
		while (type != typeof(object))
		{
			MethodInfo method2 = type.GetMethod(method, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (method2 != null)
			{
				_methods.set_Item(key, method2);
				return method2.Invoke(agent, args);
			}
			type = type.BaseType;
		}
		return null;
	}
}
