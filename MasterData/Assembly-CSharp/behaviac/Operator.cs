using System;
using System.Collections;
using System.Reflection;

namespace behaviac;

public static class Operator<T>
{
	public static T _0024Kc(T _1, T _1)
	{
		IComputeValue<T> computeValue = ComputerRegister._0024kc<T>();
		if (computeValue != null)
		{
			return computeValue._0024huc(_1, _1);
		}
		return default;
	}

	public static T _0024lc(T _1, T _1)
	{
		IComputeValue<T> computeValue = ComputerRegister._0024kc<T>();
		if (computeValue != null)
		{
			return computeValue._0024Huc(_1, _1);
		}
		return default;
	}

	public static T _0024Lc(T _1, T _1)
	{
		IComputeValue<T> computeValue = ComputerRegister._0024kc<T>();
		if (computeValue != null)
		{
			return computeValue._0024iuc(_1, _1);
		}
		return default;
	}

	public static T _0024mc(T _1, T _1)
	{
		IComputeValue<T> computeValue = ComputerRegister._0024kc<T>();
		if (computeValue != null)
		{
			return computeValue._0024Iuc(_1, _1);
		}
		return default;
	}

	private static bool _0024Mc(T _1, T _1)
	{
		Type typeFromHandle = typeof(T);
		BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		FieldInfo[] fields = typeFromHandle.GetFields(bindingAttr);
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.IsLiteral || fieldInfo.IsInitOnly)
			{
				continue;
			}
			ICompareValue compareValue = ComparerRegister._0024ic(fieldInfo.FieldType);
			if (compareValue != null)
			{
				if (!compareValue._0024Guc(_1, _1, fieldInfo))
				{
					return false;
				}
				continue;
			}
			object value = fieldInfo.GetValue(_1);
			object value2 = fieldInfo.GetValue(_1);
			if (value != null || value2 != null)
			{
				if (value == null || value2 == null)
				{
					return false;
				}
				if (!value.Equals(value2))
				{
					return false;
				}
			}
		}
		return true;
	}

	public static bool _0024nc(T _1, T _1)
	{
		return ComparerRegister._0024Hc<T>()?._0024HTc(_1, _1) ?? _0024Mc(_1, _1);
	}

	public static bool _0024Nc(T _1, T _1)
	{
		if (_1 is IList list)
		{
			IList list2 = _1 as IList;
			if (list.Count != list2.Count)
			{
				return false;
			}
			ICompareValue compareValue = ComparerRegister._0024ic(typeof(T).GetGenericArguments()[0]);
			if (compareValue != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (!compareValue._0024guc(list, list2, i))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public static bool _0024oc(T _1, T _1)
	{
		ICompareValue<T> compareValue = ComparerRegister._0024Hc<T>();
		if (compareValue == null)
		{
			if (typeof(T).IsValueType)
			{
				return _1.Equals(_1);
			}
			ICompareValue<object> compareValue2 = ComparerRegister._0024Hc<object>();
			if (compareValue2 != null)
			{
				return compareValue2._0024HTc(_1, _1);
			}
		}
		return compareValue?._0024HTc(_1, _1) ?? false;
	}

	public static bool _0024Oc(T _1, T _1)
	{
		ICompareValue<T> compareValue = ComparerRegister._0024Hc<T>();
		if (compareValue == null)
		{
			if (typeof(T).IsValueType)
			{
				return !_1.Equals(_1);
			}
			ICompareValue<object> compareValue2 = ComparerRegister._0024Hc<object>();
			if (compareValue2 != null)
			{
				return compareValue2._0024iTc(_1, _1);
			}
		}
		return compareValue?._0024iTc(_1, _1) ?? false;
	}

	public static bool _0024pc(T _1, T _1)
	{
		return ComparerRegister._0024Hc<T>()?._0024ITc(_1, _1) ?? false;
	}

	public static bool _0024Pc(T _1, T _1)
	{
		return ComparerRegister._0024Hc<T>()?._0024jTc(_1, _1) ?? false;
	}

	public static bool _0024qc(T _1, T _1)
	{
		return ComparerRegister._0024Hc<T>()?._0024JTc(_1, _1) ?? false;
	}

	public static bool _0024Qc(T _1, T _1)
	{
		return ComparerRegister._0024Hc<T>()?._0024kTc(_1, _1) ?? false;
	}
}
