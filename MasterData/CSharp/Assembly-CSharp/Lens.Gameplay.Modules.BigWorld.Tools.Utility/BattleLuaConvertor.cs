using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Lens.Gameplay.Modules.BigWorld.Tools.Utility;

public static class BattleLuaConvertor
{
	private const int BUILDER_CAPACITY = 5000;

	public static string Encode(object lua, bool isLine = true)
	{
		StringBuilder stringBuilder = new StringBuilder(5000);
		if (!SerializeValue(lua, stringBuilder, isLine))
		{
			return null;
		}
		return stringBuilder.ToString();
	}

	private static bool SerializeValue(object value, StringBuilder builder, bool isLine = false)
	{
		bool result = true;
		if (value == null)
		{
			builder.Append("nil");
		}
		else if (value is string aString)
		{
			result = SerializeString(aString, builder);
		}
		else if (value is IDictionary anObject)
		{
			result = SerializeDictionary(anObject, builder, isLine);
		}
		else if (value is IList anArray)
		{
			result = SerializeArray(anArray, builder, isLine);
		}
		else if (value is bool && (bool)value)
		{
			builder.Append("true");
		}
		else if (value is bool && !(bool)value)
		{
			builder.Append("false");
		}
		else if (value is Enum)
		{
			result = SerializeNumber((int)value, builder);
		}
		else if (value is ValueType)
		{
			result = ((!float.TryParse(value.ToString(), out var result2)) ? SerializeObject(value, builder, isLine) : SerializeNumber(Convert.ToDouble(result2), builder));
		}
		else
		{
			if (value.GetType().IsGenericType)
			{
				Dictionary<object, object> dictionary = new Dictionary<object, object>();
				IList list = value.GetType().GetField("keys").GetValue(value) as IList;
				IList list2 = value.GetType().GetField("values").GetValue(value) as IList;
				for (int i = 0; i < list.Count; i++)
				{
					dictionary.Add(list.get_Item(i), list2.get_Item(i));
				}
				return SerializeValue(dictionary, builder, isLine);
			}
			result = SerializeObject(value, builder, isLine);
		}
		return result;
	}

	private static bool SerializeObject(object o, StringBuilder builder, bool isLine)
	{
		builder.Append("{");
		bool flag = true;
		FieldInfo[] fields = o.GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.IsStatic)
			{
				continue;
			}
			if (!flag)
			{
				builder.Append(", ");
				if (isLine)
				{
					builder.Append("\n ");
				}
			}
			else
			{
				flag = false;
			}
			builder.Append(fieldInfo.Name + "=");
			if (!SerializeValue(fieldInfo.GetValue(o), builder))
			{
				return false;
			}
		}
		builder.Append("}");
		return true;
	}

	private static bool SerializeString(string aString, StringBuilder builder)
	{
		builder.Append("\"");
		char[] array = aString.ToCharArray();
		foreach (char c in array)
		{
			switch (c)
			{
			case '"':
				builder.Append("\\\"");
				continue;
			case '\\':
				builder.Append("\\\\");
				continue;
			case '\b':
				builder.Append("\\b");
				continue;
			case '\f':
				builder.Append("\\f");
				continue;
			case '\n':
				builder.Append("\\n");
				continue;
			case '\r':
				builder.Append("\\r");
				continue;
			case '\t':
				builder.Append("\\t");
				continue;
			}
			int num = Convert.ToInt32(c);
			if (num >= 32 && num <= 126)
			{
				builder.Append(c);
			}
			else
			{
				builder.Append("\\u" + Convert.ToString(num, 16).PadLeft(4, '0'));
			}
		}
		builder.Append("\"");
		return true;
	}

	public static bool SerializeDictionary(IDictionary anObject, StringBuilder builder, bool isLine)
	{
		builder.Append("{\n");
		IDictionaryEnumerator enumerator = anObject.GetEnumerator();
		bool flag = true;
		while (enumerator.MoveNext())
		{
			if (!flag)
			{
				builder.Append(", ");
				if (isLine)
				{
					builder.Append("\n ");
				}
			}
			else
			{
				flag = false;
			}
			string text = enumerator.Key.ToString();
			if (enumerator.Key is ValueType)
			{
				builder.Append("[" + text + "]=");
			}
			else if (text.IndexOf(",", StringComparison.Ordinal) > -1)
			{
				builder.Append("[\"" + text + "\"]=");
			}
			else
			{
				builder.Append(text + "=");
			}
			if (!SerializeValue(enumerator.Value, builder, enumerator.Value is IDictionary))
			{
				return false;
			}
		}
		builder.Append("}");
		return true;
	}

	private static bool SerializeArray(IList anArray, StringBuilder builder, bool isLine)
	{
		builder.Append("{");
		bool flag = true;
		for (int i = 0; i < anArray.Count; i++)
		{
			object value = anArray.get_Item(i);
			if (!flag)
			{
				builder.Append(", ");
				if (isLine)
				{
					builder.Append("\n ");
				}
			}
			if (!SerializeValue(value, builder))
			{
				return false;
			}
			flag = false;
		}
		builder.Append("}");
		return true;
	}

	private static bool SerializeNumber(double number, StringBuilder builder)
	{
		builder.Append(Math.Round(number * 1000.0) / 1000.0);
		return true;
	}
}
