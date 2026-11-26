using System;
using System.Collections;
using System.Reflection;
using Lens.Framework.Utility;

namespace Lens.Gameplay.Modules.BigWorld.BattleSimulator;

public class PlayerPrefsData
{
	public void SaveData(object data, string keyName)
	{
		Type type = data.GetType();
		FieldInfo[] fields = type.GetFields();
		string text = "";
		foreach (FieldInfo fieldInfo in fields)
		{
			text = keyName + "_" + type.Name + "_" + fieldInfo.FieldType.Name + "_" + fieldInfo.Name;
			SaveValue(fieldInfo.GetValue(data), text);
		}
		PlayerPrefsUtility.Save();
	}

	private void SaveValue(object value, string keyName)
	{
		Type type = value.GetType();
		if (type == typeof(int))
		{
			int num = (int)value;
			num += 10;
			PlayerPrefsUtility.SetInt(keyName, num, forceNoEncrypt: true);
			return;
		}
		if (type == typeof(float))
		{
			PlayerPrefsUtility.SetFloat(keyName, (float)value, forceNoEncrypt: true);
			return;
		}
		if (type == typeof(string))
		{
			PlayerPrefsUtility.SetString(keyName, value.ToString(), forceNoEncrypt: true);
			return;
		}
		if (type == typeof(bool))
		{
			PlayerPrefsUtility.SetInt(keyName, ((bool)value) ? 1 : 0, forceNoEncrypt: true);
			return;
		}
		if (typeof(IList).IsAssignableFrom(type))
		{
			IList list = value as IList;
			PlayerPrefsUtility.SetInt(keyName, list.Count, forceNoEncrypt: true);
			int num2 = 0;
			{
				foreach (object item in list)
				{
					SaveValue(item, keyName + num2);
					num2++;
				}
				return;
			}
		}
		if (typeof(IDictionary).IsAssignableFrom(type))
		{
			IDictionary dictionary = value as IDictionary;
			PlayerPrefsUtility.SetInt(keyName, dictionary.Count, forceNoEncrypt: true);
			int num3 = 0;
			{
				foreach (object key in dictionary.Keys)
				{
					SaveValue(key, keyName + "_key_" + num3);
					SaveValue(dictionary.get_Item(key), keyName + "_value_" + num3);
					num3++;
				}
				return;
			}
		}
		SaveData(value, keyName);
	}

	public object LoadData(Type type, string keyName)
	{
		object obj = Activator.CreateInstance(type);
		FieldInfo[] fields = type.GetFields();
		string text = "";
		foreach (FieldInfo fieldInfo in fields)
		{
			text = keyName + "_" + type.Name + "_" + fieldInfo.FieldType.Name + "_" + fieldInfo.Name;
			fieldInfo.SetValue(obj, LoadValue(fieldInfo.FieldType, text));
		}
		return obj;
	}

	private object LoadValue(Type fieldType, string keyName)
	{
		if (fieldType == typeof(int))
		{
			return PlayerPrefsUtility.GetInt(keyName, 0, forceNoEncrypt: true) - 10;
		}
		if (fieldType == typeof(float))
		{
			return PlayerPrefsUtility.GetFloat(keyName, 0f, forceNoEncrypt: true);
		}
		if (fieldType == typeof(string))
		{
			return PlayerPrefsUtility.GetString(keyName, "", forceNoEncrypt: true);
		}
		if (fieldType == typeof(bool))
		{
			return PlayerPrefsUtility.GetInt(keyName, 0, forceNoEncrypt: true) == 1;
		}
		if (typeof(IList).IsAssignableFrom(fieldType))
		{
			int num = PlayerPrefsUtility.GetInt(keyName, 0, forceNoEncrypt: true);
			IList list = Activator.CreateInstance(fieldType) as IList;
			for (int i = 0; i < num; i++)
			{
				list.Add(LoadValue(fieldType.GetGenericArguments()[0], keyName + i));
			}
			return list;
		}
		if (typeof(IDictionary).IsAssignableFrom(fieldType))
		{
			int num2 = PlayerPrefsUtility.GetInt(keyName, 0, forceNoEncrypt: true);
			IDictionary dictionary = Activator.CreateInstance(fieldType) as IDictionary;
			Type[] genericArguments = fieldType.GetGenericArguments();
			for (int j = 0; j < num2; j++)
			{
				dictionary.Add(LoadValue(genericArguments[0], keyName + "_key_" + j), LoadValue(genericArguments[1], keyName + "_value_" + j));
			}
			return dictionary;
		}
		return LoadData(fieldType, keyName);
	}

	public void DeleteData(Type type, string keyName)
	{
		Activator.CreateInstance(type);
		FieldInfo[] fields = type.GetFields();
		string text = "";
		foreach (FieldInfo fieldInfo in fields)
		{
			text = keyName + "_" + type.Name + "_" + fieldInfo.FieldType.Name + "_" + fieldInfo.Name;
			DeleteValue(fieldInfo.FieldType, text);
		}
	}

	private void DeleteValue(Type fieldType, string keyName)
	{
		if (fieldType == typeof(int) || fieldType == typeof(float) || fieldType == typeof(string) || fieldType == typeof(bool))
		{
			if (PlayerPrefsUtility.HasKey(keyName))
			{
				PlayerPrefsUtility.DeleteKey(keyName);
			}
		}
		else if (typeof(IList).IsAssignableFrom(fieldType))
		{
			if (PlayerPrefsUtility.HasKey(keyName))
			{
				int num = PlayerPrefsUtility.GetInt(keyName, 0, forceNoEncrypt: true);
				PlayerPrefsUtility.DeleteKey(keyName);
				for (int i = 0; i < num; i++)
				{
					DeleteValue(fieldType.GetGenericArguments()[0], keyName + i);
				}
			}
		}
		else if (typeof(IDictionary).IsAssignableFrom(fieldType))
		{
			if (PlayerPrefsUtility.HasKey(keyName))
			{
				int num2 = PlayerPrefsUtility.GetInt(keyName, 0, forceNoEncrypt: true);
				PlayerPrefsUtility.DeleteKey(keyName);
				Type[] genericArguments = fieldType.GetGenericArguments();
				for (int j = 0; j < num2; j++)
				{
					DeleteValue(genericArguments[0], keyName + "_key_" + j);
					DeleteValue(genericArguments[1], keyName + "_value_" + j);
				}
			}
		}
		else
		{
			DeleteData(fieldType, keyName);
		}
	}
}
