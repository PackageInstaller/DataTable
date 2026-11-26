using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Azur.Gameplay.Log;
using Cysharp.Text;

namespace Gameplay.Utility;

public class ProfilerNames
{
	private Dictionary<Type, string> _typeNames = new Dictionary<Type, string>();

	private Dictionary<string, Dictionary<Type, string>> _typeSampleName = new Dictionary<string, Dictionary<Type, string>>();

	private Dictionary<string, Dictionary<Type, Dictionary<long, string>>> _enumTypeSampleName = new Dictionary<string, Dictionary<Type, Dictionary<long, string>>>();

	public static ProfilerNames Instance => ProfilerTool.s_ProfilerNames;

	public string GetTypeName(Type type)
	{
		if (!_typeNames.TryGetValue(type, out var value))
		{
			value = type.Name;
			_typeNames.Add(type, value);
		}
		return value;
	}

	public string GetSampleName(string format, Type enumType)
	{
		if (!_typeSampleName.TryGetValue(format, out var value))
		{
			value = new Dictionary<Type, string>();
			_typeSampleName.Add(format, value);
		}
		if (!value.TryGetValue(enumType, out var value2))
		{
			value2 = ZString.Format(format, GetTypeName(enumType));
			value.Add(enumType, value2);
		}
		return value2;
	}

	public string GetSampleName(string format, Type enumType, long enumValue)
	{
		if (!_enumTypeSampleName.TryGetValue(format, out var value))
		{
			value = new Dictionary<Type, Dictionary<long, string>>();
			_enumTypeSampleName.Add(format, value);
		}
		if (!value.TryGetValue(enumType, out var value2))
		{
			value2 = new Dictionary<long, string>();
			value.Add(enumType, value2);
		}
		if (!value2.TryGetValue(enumValue, out var value3))
		{
			try
			{
				string name = Enum.GetName(enumType, enumValue);
				value3 = ZString.Format(format, name, GetTypeName(enumType));
				value2.Add(enumValue, value3);
			}
			catch (Exception)
			{
				return "Enum.GetNameError";
			}
		}
		return value3;
	}

	public static bool TryParseEnumToLong<T>(T value, out long result) where T : Enum
	{
		Type enumUnderlyingType = typeof(T).GetEnumUnderlyingType();
		if (enumUnderlyingType == typeof(int))
		{
			result = Unsafe.As<T, int>(ref value);
		}
		else if (enumUnderlyingType == typeof(uint))
		{
			result = Unsafe.As<T, uint>(ref value);
		}
		else if (enumUnderlyingType == typeof(long))
		{
			result = Unsafe.As<T, long>(ref value);
		}
		else if (enumUnderlyingType == typeof(ulong))
		{
			result = (long)Unsafe.As<T, ulong>(ref value);
		}
		else if (enumUnderlyingType == typeof(byte))
		{
			result = Unsafe.As<T, byte>(ref value);
		}
		else if (enumUnderlyingType == typeof(sbyte))
		{
			result = Unsafe.As<T, sbyte>(ref value);
		}
		else if (enumUnderlyingType == typeof(short))
		{
			result = Unsafe.As<T, short>(ref value);
		}
		else
		{
			if (!(enumUnderlyingType == typeof(ushort)))
			{
				MJLog.LogError("Unsupported enum type: {0}", typeof(T));
				result = 0L;
				return false;
			}
			result = Unsafe.As<T, ushort>(ref value);
		}
		return true;
	}
}
