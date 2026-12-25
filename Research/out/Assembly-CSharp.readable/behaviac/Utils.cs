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

	public static bool _0024BC(object p1)
	{
		return p1 == null;
	}

	public static bool _0024cC(Type p1)
	{
		if (p1 != null && p1.IsAbstract)
		{
			return p1.IsSealed;
		}
		return false;
	}

	public static void _0024dC(Type p1)
	{
		if (_0024cC(p1))
		{
			_0024a.set_Item(p1.FullName, true);
		}
	}

	public static bool _0024DC(string p1)
	{
		return _0024a.ContainsKey(p1);
	}

	public static Agent _0024eC(Agent p1, string p2)
	{
		Agent agent = p1;
		if (!string.IsNullOrEmpty(p2) && p2 != "Self")
		{
			agent = Agent.GetInstance(p2, agent?.GetContextId() ?? 0);
			if (p1 != null && agent == null && !_0024DC(p2))
			{
				agent = p1.GetVariable<Agent>(p2);
				if (agent == null)
				{
					string text = $"[instance] The instance \"{p2}\" can not be found, so please check the Agent.BindInstance(...) method has been called for this instance.\n";
					LogManager.Instance._0024xb(text);
					UnityEngine.Debug.LogError(text);
				}
			}
		}
		return agent;
	}

	public static bool _0024EC<T>(T p1)
	{
		return EqualityComparer<T>.Default.Equals(p1, default);
	}

	public static uint _0024fC(string p1)
	{
		return global::_0024a._0024a._0024tb(p1);
	}

	public static int _0024FC<T>()
	{
		return 0;
	}

	public static void _0024gC<T>(int p1, ref T p2)
	{
	}

	public static uint _0024GC<T>(T p1)
	{
		return 0u;
	}

	public static Type _0024hC(string p1)
	{
		Type type = Type.GetType(p1);
		if (type != null)
		{
			return type;
		}
		for (int i = 0; i < AppDomain.CurrentDomain.GetAssemblies().Length; i++)
		{
			type = AppDomain.CurrentDomain.GetAssemblies()[i].GetType(p1);
			if (type != null)
			{
				return type;
			}
		}
		if (p1.StartsWith("System.Collections.Generic.List"))
		{
			int num = p1.IndexOf("[[");
			if (num > -1)
			{
				int num2 = p1.IndexOf(",");
				if (num2 < 0)
				{
					num2 = p1.IndexOf("]]");
				}
				if (num2 > num)
				{
					type = _0024hC(p1.Substring(num + 2, num2 - num - 2));
					if (type != null)
					{
						return typeof(List<>).MakeGenericType(type);
					}
				}
			}
		}
		return null;
	}

	private static object _0024HC(Type p1)
	{
		if (p1.IsValueType)
		{
			return Activator.CreateInstance(p1);
		}
		return null;
	}

	public static object _0024iC(Type p1, string p2)
	{
		if (p2 != null)
		{
			if (p1 == typeof(string) && !string.IsNullOrEmpty(p2) && p2.Length > 1 && p2.get_Chars(0) == '"' && p2.get_Chars(p2.Length - 1) == '"')
			{
				p2 = p2.Substring(1, p2.Length - 2);
			}
			try
			{
				return TypeDescriptor.GetConverter(p1).ConvertFromString(p2);
			}
			catch
			{
				if (p1 == typeof(bool))
				{
					if (bool.TryParse(p2, out var result))
					{
						return result;
					}
				}
				else if (p1 == typeof(int))
				{
					if (int.TryParse(p2, out var result2))
					{
						return result2;
					}
				}
				else if (p1 == typeof(uint))
				{
					if (uint.TryParse(p2, out var result3))
					{
						return result3;
					}
				}
				else if (p1 == typeof(short))
				{
					if (short.TryParse(p2, out var result4))
					{
						return result4;
					}
				}
				else if (p1 == typeof(ushort))
				{
					if (ushort.TryParse(p2, out var result5))
					{
						return result5;
					}
				}
				else if (p1 == typeof(char))
				{
					if (char.TryParse(p2, out var result6))
					{
						return result6;
					}
				}
				else if (p1 == typeof(sbyte))
				{
					if (sbyte.TryParse(p2, out var result7))
					{
						return result7;
					}
				}
				else if (p1 == typeof(byte))
				{
					if (byte.TryParse(p2, out var result8))
					{
						return result8;
					}
				}
				else if (p1 == typeof(long))
				{
					if (long.TryParse(p2, out var result9))
					{
						return result9;
					}
				}
				else if (p1 == typeof(ulong))
				{
					if (ulong.TryParse(p2, out var result10))
					{
						return result10;
					}
				}
				else if (p1 == typeof(float))
				{
					if (float.TryParse(p2, out var result11))
					{
						return result11;
					}
				}
				else if (p1 == typeof(double))
				{
					if (double.TryParse(p2, out var result12))
					{
						return result12;
					}
				}
				else
				{
					if (p1 == typeof(string))
					{
						return p2;
					}
					if (p1.IsEnum)
					{
						return Enum.Parse(p1, p2, ignoreCase: true);
					}
				}
			}
		}
		return _0024HC(p1);
	}

	public static Type _0024IC(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return null;
		}
		switch (p1)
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
			return _0024hC(p1);
		}
	}

	public static Type _0024jC(string p1)
	{
		bool flag = false;
		if (p1.StartsWith("vector<"))
		{
			flag = true;
		}
		if (flag)
		{
			int num = p1.IndexOf('<');
			int length = p1.IndexOf('>') - num - 1;
			return _0024JC(p1.Substring(num + 1, length));
		}
		return null;
	}

	public static Type _0024JC(string p1)
	{
		if (p1 == "void*")
		{
			return typeof(Agent);
		}
		Type type = AgentMeta._0024FB(p1);
		if (type == null)
		{
			type = _0024IC(p1);
			if (type == null)
			{
				Type type2 = _0024jC(p1);
				if (type2 != null)
				{
					return typeof(List<>).MakeGenericType(type2);
				}
				p1 = p1.Replace("::", ".");
				type = _0024hC(p1);
			}
		}
		return type;
	}

	public static Type _0024kC(string p1, ref bool p2)
	{
		Type type = _0024jC(p1);
		if (type != null)
		{
			p2 = true;
			return type;
		}
		return _0024JC(p1);
	}

	public static string _0024KC(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			return string.Empty;
		}
		if (p1.StartsWith("vector<"))
		{
			return p1;
		}
		bool flag = false;
		string key;
		if (p1.EndsWith("&"))
		{
			key = p1.Substring(0, p1.Length - 1);
			flag = true;
		}
		else
		{
			key = p1;
		}
		if (_0024Se.ContainsKey(key))
		{
			if (flag)
			{
				return _0024Se.get_Item(key) + "&";
			}
			return _0024Se.get_Item(key);
		}
		return p1;
	}

	public static string _0024lC(Type p1)
	{
		if (_0024MC(p1))
		{
			Type p2 = p1.GetGenericArguments()[0];
			return $"vector<{_0024lC(p2)}>";
		}
		return _0024KC(p1.FullName);
	}

	public static bool _0024LC(Type p1)
	{
		return p1 == typeof(string);
	}

	public static bool _0024mC(Type p1)
	{
		if (p1 != null)
		{
			return p1.IsEnum;
		}
		return false;
	}

	public static bool _0024MC(Type p1)
	{
		if (p1 != null && p1.IsGenericType)
		{
			return p1.GetGenericTypeDefinition() == typeof(List<>);
		}
		return false;
	}

	public static bool _0024nC(Type p1)
	{
		if (p1 != null && !p1.IsByRef && (p1.IsClass || p1.IsValueType) && p1 != typeof(void) && !p1.IsEnum && !p1.IsPrimitive && !_0024LC(p1))
		{
			return !_0024MC(p1);
		}
		return false;
	}

	public static bool _0024NC(Type p1)
	{
		if (p1 != null && !p1.IsByRef && p1.IsValueType && p1 != typeof(void) && !p1.IsEnum && !p1.IsPrimitive && !_0024LC(p1))
		{
			return !_0024MC(p1);
		}
		return false;
	}

	public static bool _0024oC(Type p1)
	{
		if (!(p1 == typeof(Agent)))
		{
			return p1.IsSubclassOf(typeof(Agent));
		}
		return true;
	}

	public static bool _0024OC(Type p1)
	{
		if (!(p1 == typeof(GameObject)))
		{
			return p1.IsSubclassOf(typeof(GameObject));
		}
		return true;
	}

	public static bool _0024pC(Type p1)
	{
		if (p1 != null && p1.IsClass)
		{
			return p1 != typeof(string);
		}
		return false;
	}

	public static bool _0024PC(object p1, object p2)
	{
		if (p1 == p2)
		{
			return true;
		}
		if (p1 == null || p2 == null)
		{
			return false;
		}
		Type type = p1.GetType();
		if (type != p2.GetType())
		{
			return false;
		}
		if (_0024MC(type))
		{
			IList list = (IList)p1;
			IList list2 = (IList)p2;
			if (list.Count != list2.Count)
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				object p3 = list.get_Item(i);
				object p4 = list2.get_Item(i);
				if (!_0024PC(p3, p4))
				{
					return false;
				}
			}
			return true;
		}
		if (_0024nC(type))
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo obj in fields)
			{
				object value = obj.GetValue(p1);
				object value2 = obj.GetValue(p2);
				if (!_0024PC(value, value2))
				{
					return false;
				}
			}
			return true;
		}
		return object.Equals(p1, p2);
	}

	public static void _0024qC<T>(ref T p1, T p2)
	{
		if (p2 == null)
		{
			p1 = default;
			return;
		}
		Type typeFromHandle = typeof(T);
		if (typeFromHandle.IsPrimitive || typeFromHandle.IsEnum || typeFromHandle.IsValueType)
		{
			p1 = p2;
			return;
		}
		if (typeFromHandle == typeof(string))
		{
			p1 = p2;
			return;
		}
		if (typeFromHandle.IsArray)
		{
			Type type = typeFromHandle.GetElementType();
			if (type == null)
			{
				type = Type.GetType(typeFromHandle.FullName.Replace("[]", string.Empty));
			}
			Array array = p2 as Array;
			Array array2 = Array.CreateInstance(type, array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				object p3 = null;
				_0024qC(ref p3, array.GetValue(i));
				array2.SetValue(p3, i);
			}
			if (p1 == null)
			{
				p1 = (T)Convert.ChangeType(array2, typeFromHandle);
			}
			return;
		}
		if (_0024MC(typeFromHandle))
		{
			if (typeFromHandle.GetElementType() == null)
			{
				Type.GetType(typeFromHandle.FullName.Replace("[]", string.Empty));
			}
			IList list = p2 as IList;
			p1 = (T)Activator.CreateInstance(typeFromHandle);
			for (int j = 0; j < list.Count; j++)
			{
				object p4 = null;
				_0024qC(ref p4, list.get_Item(j));
				((IList)(object)p1).Add(p4);
			}
			return;
		}
		bool isClass = typeFromHandle.IsClass;
		if (isClass && _0024pC(typeFromHandle))
		{
			p1 = p2;
			return;
		}
		bool isValueType = typeFromHandle.IsValueType;
		if (p1 == null)
		{
			p1 = (T)Activator.CreateInstance(typeFromHandle);
		}
		if (isValueType | isClass)
		{
			FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (!fieldInfo.IsLiteral)
				{
					object value = fieldInfo.GetValue(p2);
					object p5 = null;
					_0024qC(ref p5, value);
					fieldInfo.SetValue(p1, p5);
				}
			}
		}
		else
		{
			p1 = p2;
		}
	}
}
