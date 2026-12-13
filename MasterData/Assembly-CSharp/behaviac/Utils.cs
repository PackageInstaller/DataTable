using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using _0024a;
using UnityEngine;

namespace behaviac;

public static class Utils
{
	private static Dictionary<string, bool> _0024se;

	private static Dictionary<string, string> _0024Se = new Dictionary<string, string>
	{
		{ "Boolean", "bool" },
		{ "System.Boolean", "bool" },
		{ "Int32", "int" },
		{ "System.Int32", "int" },
		{ "UInt32", "uint" },
		{ "System.UInt32", "uint" },
		{ "Int16", "short" },
		{ "System.Int16", "short" },
		{ "UInt16", "ushort" },
		{ "System.UInt16", "ushort" },
		{ "Int8", "sbyte" },
		{ "System.Int8", "sbyte" },
		{ "SByte", "sbyte" },
		{ "System.SByte", "sbyte" },
		{ "UInt8", "ubyte" },
		{ "System.UInt8", "ubyte" },
		{ "Byte", "ubyte" },
		{ "System.Byte", "ubyte" },
		{ "Char", "char" },
		{ "System.Char", "char" },
		{ "Int64", "long" },
		{ "System.Int64", "long" },
		{ "UInt64", "ulong" },
		{ "System.UInt64", "ulong" },
		{ "Single", "float" },
		{ "System.Single", "float" },
		{ "Double", "double" },
		{ "System.Double", "double" },
		{ "String", "string" },
		{ "System.String", "string" },
		{ "Void", "void" },
		{ "System.Void", "void" }
	};

	private static Dictionary<string, bool> _0024a
	{
		get
		{
			if (_0024se == null)
			{
				_0024se = new Dictionary<string, bool>();
			}
			return _0024se;
		}
	}

	public static bool _0024BC(object _1)
	{
		return _1 == null;
	}

	public static bool _0024cC(Type _1)
	{
		if (_1 != null && _1.IsAbstract)
		{
			return _1.IsSealed;
		}
		return false;
	}

	public static void _0024dC(Type _1)
	{
		if (_0024cC(_1))
		{
			_0024a.set_Item(_1.FullName, true);
		}
	}

	public static bool _0024DC(string _1)
	{
		return _0024a.ContainsKey(_1);
	}

	public static Agent _0024eC(Agent _1, string _1)
	{
		Agent agent = _1;
		if (!string.IsNullOrEmpty(_1) && _1 != "Self")
		{
			agent = Agent.GetInstance(_1, agent?.GetContextId() ?? 0);
			if (_1 != null && agent == null && !_0024DC(_1))
			{
				agent = _1.GetVariable<Agent>(_1);
				if (agent == null)
				{
					string text = $"[instance] The instance \"{_1}\" can not be found, so please check the Agent.BindInstance(...) method has been called for this instance.\n";
					LogManager.Instance._0024xb(text);
					UnityEngine.Debug.LogError(text);
				}
			}
		}
		return agent;
	}

	public static bool _0024EC<T>(T _1)
	{
		return EqualityComparer<T>.Default.Equals(_1, default);
	}

	public static uint _0024fC(string _1)
	{
		return global::_0024a._0024a._0024tb(_1);
	}

	public static int _0024FC<T>()
	{
		return 0;
	}

	public static void _0024gC<T>(int _1, ref T _1)
	{
	}

	public static uint _0024GC<T>(T _1)
	{
		return 0u;
	}

	public static Type _0024hC(string _1)
	{
		Type type = Type.GetType(_1);
		if (type != null)
		{
			return type;
		}
		for (int i = 0; i < AppDomain.CurrentDomain.GetAssemblies().Length; i++)
		{
			type = AppDomain.CurrentDomain.GetAssemblies()[i].GetType(_1);
			if (type != null)
			{
				return type;
			}
		}
		if (_1.StartsWith("System.Collections.Generic.List"))
		{
			int num = _1.IndexOf("[[");
			if (num > -1)
			{
				int num2 = _1.IndexOf(",");
				if (num2 < 0)
				{
					num2 = _1.IndexOf("]]");
				}
				if (num2 > num)
				{
					type = _0024hC(_1.Substring(num + 2, num2 - num - 2));
					if (type != null)
					{
						return typeof(List<>).MakeGenericType(type);
					}
				}
			}
		}
		return null;
	}

	private static object _0024HC(Type _1)
	{
		if (_1.IsValueType)
		{
			return Activator.CreateInstance(_1);
		}
		return null;
	}

	public static object _0024iC(Type _1, string _1)
	{
		if (_1 != null)
		{
			if (_1 == typeof(string) && !string.IsNullOrEmpty(_1) && _1.Length > 1 && _1.get_Chars(0) == '"' && _1.get_Chars(_1.Length - 1) == '"')
			{
				_1 = _1.Substring(1, _1.Length - 2);
			}
			try
			{
				return TypeDescriptor.GetConverter(_1).ConvertFromString(_1);
			}
			catch
			{
				if (_1 == typeof(bool))
				{
					if (bool.TryParse(_1, out var result))
					{
						return result;
					}
				}
				else if (_1 == typeof(int))
				{
					if (int.TryParse(_1, out var result2))
					{
						return result2;
					}
				}
				else if (_1 == typeof(uint))
				{
					if (uint.TryParse(_1, out var result3))
					{
						return result3;
					}
				}
				else if (_1 == typeof(short))
				{
					if (short.TryParse(_1, out var result4))
					{
						return result4;
					}
				}
				else if (_1 == typeof(ushort))
				{
					if (ushort.TryParse(_1, out var result5))
					{
						return result5;
					}
				}
				else if (_1 == typeof(char))
				{
					if (char.TryParse(_1, out var result6))
					{
						return result6;
					}
				}
				else if (_1 == typeof(sbyte))
				{
					if (sbyte.TryParse(_1, out var result7))
					{
						return result7;
					}
				}
				else if (_1 == typeof(byte))
				{
					if (byte.TryParse(_1, out var result8))
					{
						return result8;
					}
				}
				else if (_1 == typeof(long))
				{
					if (long.TryParse(_1, out var result9))
					{
						return result9;
					}
				}
				else if (_1 == typeof(ulong))
				{
					if (ulong.TryParse(_1, out var result10))
					{
						return result10;
					}
				}
				else if (_1 == typeof(float))
				{
					if (float.TryParse(_1, out var result11))
					{
						return result11;
					}
				}
				else if (_1 == typeof(double))
				{
					if (double.TryParse(_1, out var result12))
					{
						return result12;
					}
				}
				else
				{
					if (_1 == typeof(string))
					{
						return _1;
					}
					if (_1.IsEnum)
					{
						return Enum.Parse(_1, _1, ignoreCase: true);
					}
				}
			}
		}
		return _0024HC(_1);
	}

	public static Type _0024IC(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return null;
		}
		switch (_1)
		{
		case "bool":
		case "Boolean":
			return typeof(bool);
		case "int":
		case "Int32":
			return typeof(int);
		case "uint":
		case "UInt32":
			return typeof(uint);
		case "short":
		case "Int16":
			return typeof(short);
		case "ushort":
		case "UInt16":
			return typeof(ushort);
		case "char":
		case "Char":
			return typeof(char);
		case "sbyte":
		case "SByte":
			return typeof(sbyte);
		case "ubyte":
		case "Ubyte":
		case "byte":
		case "Byte":
			return typeof(byte);
		case "long":
		case "llong":
		case "Int64":
			return typeof(long);
		case "ulong":
		case "ullong":
		case "UInt64":
			return typeof(ulong);
		case "float":
		case "Single":
			return typeof(float);
		case "double":
		case "Double":
			return typeof(double);
		case "string":
		case "String":
			return typeof(string);
		default:
			return _0024hC(_1);
		}
	}

	public static Type _0024jC(string _1)
	{
		bool flag = false;
		if (_1.StartsWith("vector<"))
		{
			flag = true;
		}
		if (flag)
		{
			int num = _1.IndexOf('<');
			int length = _1.IndexOf('>') - num - 1;
			return _0024JC(_1.Substring(num + 1, length));
		}
		return null;
	}

	public static Type _0024JC(string _1)
	{
		if (_1 == "void*")
		{
			return typeof(Agent);
		}
		Type type = AgentMeta._0024FB(_1);
		if (type == null)
		{
			type = _0024IC(_1);
			if (type == null)
			{
				Type type2 = _0024jC(_1);
				if (type2 != null)
				{
					return typeof(List<>).MakeGenericType(type2);
				}
				_1 = _1.Replace("::", ".");
				type = _0024hC(_1);
			}
		}
		return type;
	}

	public static Type _0024kC(string _1, ref bool _1)
	{
		Type type = _0024jC(_1);
		if (type != null)
		{
			_1 = true;
			return type;
		}
		return _0024JC(_1);
	}

	public static string _0024KC(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			return string.Empty;
		}
		if (_1.StartsWith("vector<"))
		{
			return _1;
		}
		bool flag = false;
		string key;
		if (_1.EndsWith("&"))
		{
			key = _1.Substring(0, _1.Length - 1);
			flag = true;
		}
		else
		{
			key = _1;
		}
		if (_0024Se.ContainsKey(key))
		{
			if (flag)
			{
				return _0024Se.get_Item(key) + "&";
			}
			return _0024Se.get_Item(key);
		}
		return _1;
	}

	public static string _0024lC(Type _1)
	{
		if (_0024MC(_1))
		{
			Type type = _1.GetGenericArguments()[0];
			return $"vector<{_0024lC(type)}>";
		}
		return _0024KC(_1.FullName);
	}

	public static bool _0024LC(Type _1)
	{
		return _1 == typeof(string);
	}

	public static bool _0024mC(Type _1)
	{
		if (_1 != null)
		{
			return _1.IsEnum;
		}
		return false;
	}

	public static bool _0024MC(Type _1)
	{
		if (_1 != null && _1.IsGenericType)
		{
			return _1.GetGenericTypeDefinition() == typeof(List<>);
		}
		return false;
	}

	public static bool _0024nC(Type _1)
	{
		if (_1 != null && !_1.IsByRef && (_1.IsClass || _1.IsValueType) && _1 != typeof(void) && !_1.IsEnum && !_1.IsPrimitive && !_0024LC(_1))
		{
			return !_0024MC(_1);
		}
		return false;
	}

	public static bool _0024NC(Type _1)
	{
		if (_1 != null && !_1.IsByRef && _1.IsValueType && _1 != typeof(void) && !_1.IsEnum && !_1.IsPrimitive && !_0024LC(_1))
		{
			return !_0024MC(_1);
		}
		return false;
	}

	public static bool _0024oC(Type _1)
	{
		if (!(_1 == typeof(Agent)))
		{
			return _1.IsSubclassOf(typeof(Agent));
		}
		return true;
	}

	public static bool _0024OC(Type _1)
	{
		if (!(_1 == typeof(GameObject)))
		{
			return _1.IsSubclassOf(typeof(GameObject));
		}
		return true;
	}

	public static bool _0024pC(Type _1)
	{
		if (_1 != null && _1.IsClass)
		{
			return _1 != typeof(string);
		}
		return false;
	}

	public static bool _0024PC(object _1, object _1)
	{
		if (_1 == _1)
		{
			return true;
		}
		if (_1 == null || _1 == null)
		{
			return false;
		}
		Type type = _1.GetType();
		if (type != _1.GetType())
		{
			return false;
		}
		if (_0024MC(type))
		{
			IList list = (IList)_1;
			IList list2 = (IList)_1;
			if (list.Count != list2.Count)
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				object obj = list.get_Item(i);
				object obj2 = list2.get_Item(i);
				if (!_0024PC(obj, obj2))
				{
					return false;
				}
			}
			return true;
		}
		if (_0024nC(type))
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo obj3 in fields)
			{
				object value = obj3.GetValue(_1);
				object value2 = obj3.GetValue(_1);
				if (!_0024PC(value, value2))
				{
					return false;
				}
			}
			return true;
		}
		return object.Equals(_1, _1);
	}

	public static void _0024qC<T>(ref T _1, T _1)
	{
		if (_1 == null)
		{
			_1 = default;
			return;
		}
		Type typeFromHandle = typeof(T);
		if (typeFromHandle.IsPrimitive || typeFromHandle.IsEnum || typeFromHandle.IsValueType)
		{
			_1 = _1;
			return;
		}
		if (typeFromHandle == typeof(string))
		{
			_1 = _1;
			return;
		}
		if (typeFromHandle.IsArray)
		{
			Type type = typeFromHandle.GetElementType();
			if (type == null)
			{
				type = Type.GetType(typeFromHandle.FullName.Replace("[]", string.Empty));
			}
			Array array = _1 as Array;
			Array array2 = Array.CreateInstance(type, array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				object _2 = null;
				_0024qC(ref _2, array.GetValue(i));
				array2.SetValue(_2, i);
			}
			if (_1 == null)
			{
				_1 = (T)Convert.ChangeType(array2, typeFromHandle);
			}
			return;
		}
		if (_0024MC(typeFromHandle))
		{
			if (typeFromHandle.GetElementType() == null)
			{
				Type.GetType(typeFromHandle.FullName.Replace("[]", string.Empty));
			}
			IList list = _1 as IList;
			_1 = (T)Activator.CreateInstance(typeFromHandle);
			for (int j = 0; j < list.Count; j++)
			{
				object _3 = null;
				_0024qC(ref _3, list.get_Item(j));
				((IList)(object)_1).Add(_3);
			}
			return;
		}
		bool isClass = typeFromHandle.IsClass;
		if (isClass && _0024pC(typeFromHandle))
		{
			_1 = _1;
			return;
		}
		bool isValueType = typeFromHandle.IsValueType;
		if (_1 == null)
		{
			_1 = (T)Activator.CreateInstance(typeFromHandle);
		}
		if (isValueType | isClass)
		{
			FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (!fieldInfo.IsLiteral)
				{
					object value = fieldInfo.GetValue(_1);
					object _4 = null;
					_0024qC(ref _4, value);
					fieldInfo.SetValue(_1, _4);
				}
			}
		}
		else
		{
			_1 = _1;
		}
	}
}
