using System;
using System.Text;

namespace IQIGame.Onigao.GamePlay;

public static class TypeExtends
{
	public static string GetFullNameWithoutDLL(this Type type)
	{
		string text = type.GetCSAliasFullName();
		int num = text.IndexOf("[");
		if (num != -1)
		{
			text = text.Substring(0, num);
		}
		return text;
	}

	public static string GetCSAliasName(this Type type)
	{
		if ((object)type != null)
		{
			if (type == typeof(int))
			{
				return "int";
			}
			if (type == typeof(long))
			{
				return "long";
			}
			if (type == typeof(short))
			{
				return "short";
			}
			if (type == typeof(byte))
			{
				return "byte";
			}
			if (type == typeof(float))
			{
				return "float";
			}
			if (type == typeof(double))
			{
				return "double";
			}
			if (type == typeof(decimal))
			{
				return "decimal";
			}
			if (type == typeof(bool))
			{
				return "bool";
			}
			if (type == typeof(char))
			{
				return "char";
			}
			if (type == typeof(string))
			{
				return "string";
			}
			if (type == typeof(object))
			{
				return "object";
			}
		}
		return type.Name;
	}

	private static string GetCSAliasFullName(this Type type)
	{
		if ((object)type != null)
		{
			if (type == typeof(int))
			{
				return "int";
			}
			if (type == typeof(long))
			{
				return "long";
			}
			if (type == typeof(short))
			{
				return "short";
			}
			if (type == typeof(byte))
			{
				return "byte";
			}
			if (type == typeof(float))
			{
				return "float";
			}
			if (type == typeof(double))
			{
				return "double";
			}
			if (type == typeof(decimal))
			{
				return "decimal";
			}
			if (type == typeof(bool))
			{
				return "bool";
			}
			if (type == typeof(char))
			{
				return "char";
			}
			if (type == typeof(string))
			{
				return "string";
			}
			if (type == typeof(object))
			{
				return "object";
			}
		}
		return type.FullName;
	}

	public static string GetFullyQualifiedName(this Type type)
	{
		return GetFullyQualifiedNameWithGeneric(type);
	}

	private static string GetFullyQualifiedNameWithGeneric(Type type)
	{
		string text = type.GetFullNameWithoutDLL().Replace('+', '.');
		if (type.IsGenericType)
		{
			Type[] genericArguments = type.GetGenericArguments();
			string text2 = string.Join(", ", Array.ConvertAll(genericArguments, GetFullyQualifiedNameWithGeneric));
			return text.Substring(0, text.IndexOf('`')) + "<" + text2 + ">";
		}
		return text;
	}

	public static string GetFullyQualifiedNameForFile(this Type type, int keepPartNum)
	{
		if (keepPartNum <= 0)
		{
			return string.Empty;
		}
		string fullyQualifiedNameForFile = type.GetFullyQualifiedNameForFile();
		string[] array = fullyQualifiedNameForFile.Split('.');
		if (array.Length <= 1)
		{
			return fullyQualifiedNameForFile;
		}
		if (keepPartNum >= array.Length)
		{
			return fullyQualifiedNameForFile.Replace(".", "_");
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = array.Length - keepPartNum; i < array.Length; i++)
		{
			stringBuilder.Append(array[i]);
			if (i < array.Length - 1)
			{
				stringBuilder.Append('_');
			}
		}
		return stringBuilder.ToString();
	}

	public static string GetFullyQualifiedNameForFile(this Type type)
	{
		string text = type.GetFullNameWithoutDLL().Replace('+', '.');
		if (type.IsGenericType)
		{
			Type[] genericArguments = type.GetGenericArguments();
			string text2 = string.Join("_", Array.ConvertAll(genericArguments, GetFullyQualifiedNameForFile));
			return text.Substring(0, text.IndexOf('`')) + "_" + text2;
		}
		return text;
	}
}
