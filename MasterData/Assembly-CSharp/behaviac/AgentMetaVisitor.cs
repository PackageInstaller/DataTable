using System;
using System.Collections.Generic;
using System.Reflection;

namespace behaviac;

public class AgentMetaVisitor
{
	private static Dictionary<string, FieldInfo> _0024ie = new Dictionary<string, FieldInfo>();

	private static Dictionary<string, PropertyInfo> _0024Ie = new Dictionary<string, PropertyInfo>();

	private static Dictionary<string, MethodInfo> _0024je = new Dictionary<string, MethodInfo>();

	public static object _0024ec(Agent _1, string _1)
	{
		Type type = _1.GetType();
		string key = type.FullName + _1;
		if (_0024ie.ContainsKey(key))
		{
			return _0024ie.get_Item(key).GetValue(_1);
		}
		if (_0024Ie.ContainsKey(key))
		{
			return _0024Ie.get_Item(key).GetValue(_1, null);
		}
		while (type != typeof(object))
		{
			FieldInfo field = type.GetField(_1, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				_0024ie.set_Item(key, field);
				return field.GetValue(_1);
			}
			PropertyInfo property = type.GetProperty(_1, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (property != null)
			{
				_0024Ie.set_Item(key, property);
				return property.GetValue(_1, null);
			}
			type = type.BaseType;
		}
		return null;
	}

	public static void _0024Ec(Agent _1, string _1, object _1)
	{
		Type type = _1.GetType();
		string key = type.FullName + _1;
		if (_0024ie.ContainsKey(key))
		{
			_0024ie.get_Item(key).SetValue(_1, _1);
			return;
		}
		if (_0024Ie.ContainsKey(key))
		{
			_0024Ie.get_Item(key).SetValue(_1, _1, null);
			return;
		}
		while (type != typeof(object))
		{
			FieldInfo field = type.GetField(_1, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				_0024ie.set_Item(key, field);
				field.SetValue(_1, _1);
				break;
			}
			PropertyInfo property = type.GetProperty(_1, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (property != null)
			{
				_0024Ie.set_Item(key, property);
				property.SetValue(_1, _1, null);
				break;
			}
			type = type.BaseType;
		}
	}

	public static object _0024fc(Agent _1, string _1, object[] _1)
	{
		Type type = _1.GetType();
		string key = type.FullName + _1;
		if (_0024je.ContainsKey(key))
		{
			return _0024je.get_Item(key).Invoke(_1, _1);
		}
		while (type != typeof(object))
		{
			MethodInfo method = type.GetMethod(_1, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			if (method != null)
			{
				_0024je.set_Item(key, method);
				return method.Invoke(_1, _1);
			}
			type = type.BaseType;
		}
		return null;
	}
}
