using System;
using System.Collections;
using System.Reflection;

namespace behaviac;

public static class Operator<T>
{
	public static T _0024Kc(T p1, T p2)
	{
		IComputeValue<T> computeValue = ComputerRegister._0024kc<T>();
		if (computeValue != null)
		{
			return computeValue._0024yzc(p1, p2);
		}
		return default;
	}

	public static T _0024lc(T p1, T p2)
	{
		IComputeValue<T> computeValue = ComputerRegister._0024kc<T>();
		if (computeValue != null)
		{
			return computeValue._0024Yzc(p1, p2);
		}
		return default;
	}

	public static T _0024Lc(T p1, T p2)
	{
		IComputeValue<T> computeValue = ComputerRegister._0024kc<T>();
		if (computeValue != null)
		{
			return computeValue._0024zzc(p1, p2);
		}
		return default;
	}

	public static T _0024mc(T p1, T p2)
	{
		IComputeValue<T> computeValue = ComputerRegister._0024kc<T>();
		if (computeValue != null)
		{
			return computeValue._0024Zzc(p1, p2);
		}
		return default;
	}

	private static bool _0024Mc(T p1, T p2)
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
				if (!compareValue._0024Xzc(p1, p2, fieldInfo))
				{
					return false;
				}
				continue;
			}
			object value = fieldInfo.GetValue(p1);
			object value2 = fieldInfo.GetValue(p2);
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

	public static bool _0024nc(T p1, T p2)
	{
		return ComparerRegister._0024Hc<T>()?._0024YYc(p1, p2) ?? _0024Mc(p1, p2);
	}

	public static bool _0024Nc(T p1, T p2)
	{
		if (p1 is IList list)
		{
			IList list2 = p2 as IList;
			if (list.Count != list2.Count)
			{
				return false;
			}
			ICompareValue compareValue = ComparerRegister._0024ic(typeof(T).GetGenericArguments()[0]);
			if (compareValue != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (!compareValue._0024xzc(list, list2, i))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public static bool _0024oc(T p1, T p2)
	{
		ICompareValue<T> compareValue = ComparerRegister._0024Hc<T>();
		if (compareValue == null)
		{
			if (typeof(T).IsValueType)
			{
				return p1.Equals(p2);
			}
			ICompareValue<object> compareValue2 = ComparerRegister._0024Hc<object>();
			if (compareValue2 != null)
			{
				return compareValue2._0024YYc(p1, p2);
			}
		}
		return compareValue?._0024YYc(p1, p2) ?? false;
	}

	public static bool _0024Oc(T p1, T p2)
	{
		ICompareValue<T> compareValue = ComparerRegister._0024Hc<T>();
		if (compareValue == null)
		{
			if (typeof(T).IsValueType)
			{
				return !p1.Equals(p2);
			}
			ICompareValue<object> compareValue2 = ComparerRegister._0024Hc<object>();
			if (compareValue2 != null)
			{
				return compareValue2._0024zYc(p1, p2);
			}
		}
		return compareValue?._0024zYc(p1, p2) ?? false;
	}

	public static bool _0024pc(T p1, T p2)
	{
		return ComparerRegister._0024Hc<T>()?._0024ZYc(p1, p2) ?? false;
	}

	public static bool _0024Pc(T p1, T p2)
	{
		return ComparerRegister._0024Hc<T>()?._0024azc(p1, p2) ?? false;
	}

	public static bool _0024qc(T p1, T p2)
	{
		return ComparerRegister._0024Hc<T>()?._0024Azc(p1, p2) ?? false;
	}

	public static bool _0024Qc(T p1, T p2)
	{
		return ComparerRegister._0024Hc<T>()?._0024bzc(p1, p2) ?? false;
	}
}
