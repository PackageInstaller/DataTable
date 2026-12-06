using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using UnityEngine;

namespace behaviac;

public static class Utils
{
	private static Dictionary<string, bool> ms_staticClasses;

	private static Dictionary<string, string> ms_type_mapping = new Dictionary<string, string>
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

	private static Dictionary<string, bool> StaticClasses
	{
		get
		{
			if (ms_staticClasses == null)
			{
				ms_staticClasses = new Dictionary<string, bool>();
			}
			return ms_staticClasses;
		}
	}

	public static bool IsNull(object aObj)
	{
		return aObj == null;
	}

	public static bool IsStaticType(Type type)
	{
		if (type != null && type.IsAbstract)
		{
			return type.IsSealed;
		}
		return false;
	}

	public static void AddStaticClass(Type type)
	{
		if (IsStaticType(type))
		{
			StaticClasses.set_Item(type.FullName, true);
		}
	}

	public static bool IsStaticClass(string className)
	{
		return StaticClasses.ContainsKey(className);
	}

	public static Agent GetParentAgent(Agent pAgent, string instanceName)
	{
		Agent agent = pAgent;
		if (!string.IsNullOrEmpty(instanceName) && instanceName != "Self")
		{
			agent = Agent.GetInstance(instanceName, (agent != null) ? agent.GetContextId() : 0);
			if (pAgent != null && agent == null && !IsStaticClass(instanceName))
			{
				agent = pAgent.GetVariable<Agent>(instanceName);
				if (agent == null)
				{
					string text = $"[instance] The instance \"{instanceName}\" can not be found, so please check the Agent.BindInstance(...) method has been called for this instance.\n";
					LogManager.Instance.Log(text);
					UnityEngine.Debug.LogError(text);
				}
			}
		}
		return agent;
	}

	public static bool IsDefault<T>(T obj)
	{
		return EqualityComparer<T>.Default.Equals(obj, default);
	}

	public static uint MakeVariableId(string idstring)
	{
		return CRC32.CalcCRC(idstring);
	}

	public static int GetClassTypeNumberId<T>()
	{
		return 0;
	}

	public static void ConvertFromInteger<T>(int v, ref T ret)
	{
	}

	public static uint ConvertToInteger<T>(T v)
	{
		return 0u;
	}

	public static Type GetType(string typeName)
	{
		Type type = Type.GetType(typeName);
		if (type != null)
		{
			return type;
		}
		for (int i = 0; i < AppDomain.CurrentDomain.GetAssemblies().Length; i++)
		{
			type = AppDomain.CurrentDomain.GetAssemblies()[i].GetType(typeName);
			if (type != null)
			{
				return type;
			}
		}
		if (typeName.StartsWith("System.Collections.Generic.List"))
		{
			int num = typeName.IndexOf("[[");
			if (num > -1)
			{
				int num2 = typeName.IndexOf(",");
				if (num2 < 0)
				{
					num2 = typeName.IndexOf("]]");
				}
				if (num2 > num)
				{
					type = GetType(typeName.Substring(num + 2, num2 - num - 2));
					if (type != null)
					{
						return typeof(List<>).MakeGenericType(type);
					}
				}
			}
		}
		return null;
	}

	private static object GetDefaultValue(Type t)
	{
		if (t.IsValueType)
		{
			return Activator.CreateInstance(t);
		}
		return null;
	}

	public static object FromStringPrimitive(Type type, string valueStr)
	{
		if (valueStr != null)
		{
			if (type == typeof(string) && !string.IsNullOrEmpty(valueStr) && valueStr.Length > 1 && valueStr.get_Chars(0) == '"' && valueStr.get_Chars(valueStr.Length - 1) == '"')
			{
				valueStr = valueStr.Substring(1, valueStr.Length - 2);
			}
			try
			{
				return TypeDescriptor.GetConverter(type).ConvertFromString(valueStr);
			}
			catch
			{
				if (type == typeof(bool))
				{
					if (bool.TryParse(valueStr, out var result))
					{
						return result;
					}
				}
				else if (type == typeof(int))
				{
					if (int.TryParse(valueStr, out var result2))
					{
						return result2;
					}
				}
				else if (type == typeof(uint))
				{
					if (uint.TryParse(valueStr, out var result3))
					{
						return result3;
					}
				}
				else if (type == typeof(short))
				{
					if (short.TryParse(valueStr, out var result4))
					{
						return result4;
					}
				}
				else if (type == typeof(ushort))
				{
					if (ushort.TryParse(valueStr, out var result5))
					{
						return result5;
					}
				}
				else if (type == typeof(char))
				{
					if (char.TryParse(valueStr, out var result6))
					{
						return result6;
					}
				}
				else if (type == typeof(sbyte))
				{
					if (sbyte.TryParse(valueStr, out var result7))
					{
						return result7;
					}
				}
				else if (type == typeof(byte))
				{
					if (byte.TryParse(valueStr, out var result8))
					{
						return result8;
					}
				}
				else if (type == typeof(long))
				{
					if (long.TryParse(valueStr, out var result9))
					{
						return result9;
					}
				}
				else if (type == typeof(ulong))
				{
					if (ulong.TryParse(valueStr, out var result10))
					{
						return result10;
					}
				}
				else if (type == typeof(float))
				{
					if (float.TryParse(valueStr, out var result11))
					{
						return result11;
					}
				}
				else if (type == typeof(double))
				{
					if (double.TryParse(valueStr, out var result12))
					{
						return result12;
					}
				}
				else
				{
					if (type == typeof(string))
					{
						return valueStr;
					}
					if (type.IsEnum)
					{
						return Enum.Parse(type, valueStr, ignoreCase: true);
					}
				}
			}
		}
		return GetDefaultValue(type);
	}

	public static Type GetPrimitiveTypeFromName(string typeName)
	{
		if (string.IsNullOrEmpty(typeName))
		{
			return null;
		}
		switch (typeName)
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
			return GetType(typeName);
		}
	}

	public static Type GetElementTypeFromName(string typeName)
	{
		bool flag = false;
		if (typeName.StartsWith("vector<"))
		{
			flag = true;
		}
		if (flag)
		{
			int num = typeName.IndexOf('<');
			int length = typeName.IndexOf('>') - num - 1;
			return GetTypeFromName(typeName.Substring(num + 1, length));
		}
		return null;
	}

	public static Type GetTypeFromName(string typeName)
	{
		if (typeName == "void*")
		{
			return typeof(Agent);
		}
		Type type = AgentMeta.GetTypeFromName(typeName);
		if (type == null)
		{
			type = GetPrimitiveTypeFromName(typeName);
			if (type == null)
			{
				Type elementTypeFromName = GetElementTypeFromName(typeName);
				if (elementTypeFromName != null)
				{
					return typeof(List<>).MakeGenericType(elementTypeFromName);
				}
				typeName = typeName.Replace("::", ".");
				type = GetType(typeName);
			}
		}
		return type;
	}

	public static Type GetTypeFromName(string typeName, ref bool bIsArrayType)
	{
		Type elementTypeFromName = GetElementTypeFromName(typeName);
		if (elementTypeFromName != null)
		{
			bIsArrayType = true;
			return elementTypeFromName;
		}
		return GetTypeFromName(typeName);
	}

	public static string GetNativeTypeName(string typeName)
	{
		if (string.IsNullOrEmpty(typeName))
		{
			return string.Empty;
		}
		if (typeName.StartsWith("vector<"))
		{
			return typeName;
		}
		bool flag = false;
		string key;
		if (typeName.EndsWith("&"))
		{
			key = typeName.Substring(0, typeName.Length - 1);
			flag = true;
		}
		else
		{
			key = typeName;
		}
		if (ms_type_mapping.ContainsKey(key))
		{
			if (flag)
			{
				return ms_type_mapping.get_Item(key) + "&";
			}
			return ms_type_mapping.get_Item(key);
		}
		return typeName;
	}

	public static string GetNativeTypeName(Type type)
	{
		if (IsArrayType(type))
		{
			Type type2 = type.GetGenericArguments()[0];
			return $"vector<{GetNativeTypeName(type2)}>";
		}
		return GetNativeTypeName(type.FullName);
	}

	public static bool IsStringType(Type type)
	{
		return type == typeof(string);
	}

	public static bool IsEnumType(Type type)
	{
		if (type != null)
		{
			return type.IsEnum;
		}
		return false;
	}

	public static bool IsArrayType(Type type)
	{
		if (type != null && type.IsGenericType)
		{
			return type.GetGenericTypeDefinition() == typeof(List<>);
		}
		return false;
	}

	public static bool IsCustomClassType(Type type)
	{
		if (type != null && !type.IsByRef && (type.IsClass || type.IsValueType) && type != typeof(void) && !type.IsEnum && !type.IsPrimitive && !IsStringType(type))
		{
			return !IsArrayType(type);
		}
		return false;
	}

	public static bool IsCustomStructType(Type type)
	{
		if (type != null && !type.IsByRef && type.IsValueType && type != typeof(void) && !type.IsEnum && !type.IsPrimitive && !IsStringType(type))
		{
			return !IsArrayType(type);
		}
		return false;
	}

	public static bool IsAgentType(Type type)
	{
		if (!(type == typeof(Agent)))
		{
			return type.IsSubclassOf(typeof(Agent));
		}
		return true;
	}

	public static bool IsGameObjectType(Type type)
	{
		if (!(type == typeof(GameObject)))
		{
			return type.IsSubclassOf(typeof(GameObject));
		}
		return true;
	}

	public static bool IsRefNullType(Type type)
	{
		if (type != null && type.IsClass)
		{
			return type != typeof(string);
		}
		return false;
	}

	public static bool IfEquals(object l, object r)
	{
		if (l == r)
		{
			return true;
		}
		if (l == null || r == null)
		{
			return false;
		}
		Type type = l.GetType();
		if (type != r.GetType())
		{
			return false;
		}
		if (IsArrayType(type))
		{
			IList list = (IList)l;
			IList list2 = (IList)r;
			if (list.Count != list2.Count)
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				object l2 = list.get_Item(i);
				object r2 = list2.get_Item(i);
				if (!IfEquals(l2, r2))
				{
					return false;
				}
			}
			return true;
		}
		if (IsCustomClassType(type))
		{
			FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo obj in fields)
			{
				object value = obj.GetValue(l);
				object value2 = obj.GetValue(r);
				if (!IfEquals(value, value2))
				{
					return false;
				}
			}
			return true;
		}
		return object.Equals(l, r);
	}

	public static void Clone<T>(ref T o, T c)
	{
		if (c == null)
		{
			o = default;
			return;
		}
		Type typeFromHandle = typeof(T);
		if (typeFromHandle.IsPrimitive || typeFromHandle.IsEnum || typeFromHandle.IsValueType)
		{
			o = c;
			return;
		}
		if (typeFromHandle == typeof(string))
		{
			o = c;
			return;
		}
		if (typeFromHandle.IsArray)
		{
			Type type = typeFromHandle.GetElementType();
			if (type == null)
			{
				type = Type.GetType(typeFromHandle.FullName.Replace("[]", string.Empty));
			}
			Array array = c as Array;
			Array array2 = Array.CreateInstance(type, array.Length);
			for (int i = 0; i < array.Length; i++)
			{
				object o2 = null;
				Clone(ref o2, array.GetValue(i));
				array2.SetValue(o2, i);
			}
			if (o == null)
			{
				o = (T)Convert.ChangeType(array2, typeFromHandle);
			}
			return;
		}
		if (IsArrayType(typeFromHandle))
		{
			if (typeFromHandle.GetElementType() == null)
			{
				Type.GetType(typeFromHandle.FullName.Replace("[]", string.Empty));
			}
			IList list = c as IList;
			o = (T)Activator.CreateInstance(typeFromHandle);
			for (int j = 0; j < list.Count; j++)
			{
				object o3 = null;
				Clone(ref o3, list.get_Item(j));
				((IList)(object)o).Add(o3);
			}
			return;
		}
		bool isClass = typeFromHandle.IsClass;
		if (isClass && IsRefNullType(typeFromHandle))
		{
			o = c;
			return;
		}
		bool isValueType = typeFromHandle.IsValueType;
		if (o == null)
		{
			o = (T)Activator.CreateInstance(typeFromHandle);
		}
		if (isValueType | isClass)
		{
			FieldInfo[] fields = typeFromHandle.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (!fieldInfo.IsLiteral)
				{
					object value = fieldInfo.GetValue(c);
					object o4 = null;
					Clone(ref o4, value);
					fieldInfo.SetValue(o, o4);
				}
			}
		}
		else
		{
			o = c;
		}
	}
}
