using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace LogicTimeLineTools;

public static class LogToStringTool
{
	public enum EnumTypeType
	{
		Object,
		Value,
		ToJson,
		IList,
		IDic
	}

	public class ReflectionTypes
	{
		public Type _string = typeof(string);

		public Type ValueType = typeof(ValueType);

		public Type ScriptableObject = typeof(ScriptableObject);

		public Type Enum = typeof(Enum);

		public Type IDictionary = typeof(IDictionary<, >);

		public Type IList = typeof(IList);
	}

	private static ReflectionTypes types;

	public static ReflectionTypes Types
	{
		get
		{
			if (types == null)
			{
				types = new ReflectionTypes();
			}
			return types;
		}
	}

	public static EnumTypeType GetTypeType(Type type)
	{
		if (type == Types._string || type.IsSubclassOf(Types.ValueType) || type.IsSubclassOf(Types.Enum))
		{
			return EnumTypeType.Value;
		}
		if (Types.IList.IsAssignableFrom(type) || type.IsArray)
		{
			return EnumTypeType.IList;
		}
		if (Types.IDictionary.IsAssignableFrom(type))
		{
			return EnumTypeType.IDic;
		}
		if (type.IsSubclassOf(Types.ScriptableObject) || (type.GetCustomAttribute<SerializableAttribute>() != null && type.GetFields().Length > 1))
		{
			return EnumTypeType.ToJson;
		}
		return EnumTypeType.Object;
	}

	public static string GetGenArgumentStr(Type type)
	{
		StringBuilder stringBuilder = new StringBuilder(4);
		Type[] genericArguments = type.GetGenericArguments();
		foreach (Type type2 in genericArguments)
		{
			stringBuilder.Append(type2.Name).Append(",");
		}
		stringBuilder.Remove(stringBuilder.Length - 1, 1);
		return stringBuilder.ToString();
	}

	public static string GetObjString(object targetObj, Type type)
	{
		switch (GetTypeType(type))
		{
		case EnumTypeType.Value:
			return type.Name + " " + targetObj;
		case EnumTypeType.ToJson:
			return type.Name + "_" + JsonUtility.ToJson(targetObj);
		case EnumTypeType.IList:
		{
			IList iEStrs = targetObj as IList;
			string title = (type.IsGenericType ? ("List<" + GetGenArgumentStr(type) + ">") : $"{type.GetElementType()}[]");
			return iEStrs.IELogListStr(title, isLog: false);
		}
		case EnumTypeType.IDic:
		{
			StringBuilder stringBuilder = new StringBuilder(4);
			IDictionary dictionary = targetObj as IDictionary;
			stringBuilder.Append("dic ").Append(GetGenArgumentStr(type)).Append(type.Name)
				.Append("  ")
				.Append(dictionary.Count)
				.Append("\n");
			foreach (object key in dictionary.Keys)
			{
				stringBuilder.Append(key).Append(": ").Append(dictionary.get_Item(key))
					.Append("\n");
			}
			return stringBuilder.ToString();
		}
		default:
			return "";
		}
	}

	public static void LogObjectAll(object targetObj, Type type, int deep = 1, string proName = "")
	{
		bool flag = targetObj == null;
		if (!flag)
		{
			EnumTypeType typeType = GetTypeType(type);
			if (typeType != EnumTypeType.Object && deep == 1)
			{
				if (proName.IsEmpty())
				{
					proName = "Value";
				}
				GetObjString(targetObj, type).LogStr(typeType.ToString() + "_" + proName);
				return;
			}
		}
		Type typeFromHandle = typeof(ObsoleteAttribute);
		PropertyInfo[] array = (flag ? type.GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic) : type.GetProperties());
		foreach (PropertyInfo propertyInfo in array)
		{
			if (propertyInfo.GetCustomAttributes(typeFromHandle, inherit: true).Length != 0)
			{
				continue;
			}
			object obj = null;
			try
			{
				obj = propertyInfo.GetValue(targetObj);
			}
			catch (Exception)
			{
				continue;
			}
			if (obj == null)
			{
				continue;
			}
			Type propertyType = propertyInfo.PropertyType;
			EnumTypeType typeType2 = GetTypeType(propertyType);
			if (propertyType.IsGenericType || propertyType.IsArray)
			{
				if (typeType2 != EnumTypeType.Object)
				{
					GetObjString(obj, propertyType).LogStr(propertyInfo.Name);
				}
			}
			else if (obj != null && deep > 0)
			{
				LogObjectAll(obj, propertyType, deep - 1, propertyInfo.Name);
			}
		}
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.GetCustomAttributes(typeFromHandle, inherit: true).Length != 0)
			{
				continue;
			}
			object value = fieldInfo.GetValue(targetObj);
			if (value == null)
			{
				break;
			}
			Type fieldType = fieldInfo.FieldType;
			EnumTypeType typeType3 = GetTypeType(fieldType);
			if (fieldType.IsGenericType || fieldType.IsArray)
			{
				if (typeType3 != EnumTypeType.Object)
				{
					GetObjString(value, fieldType).LogStr(fieldInfo.Name);
				}
			}
			else if (value != null && deep > 0)
			{
				LogObjectAll(value, fieldType, deep - 1, fieldInfo.Name);
			}
		}
	}
}
