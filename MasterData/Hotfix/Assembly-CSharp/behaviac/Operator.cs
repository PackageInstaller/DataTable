using System;
using System.Collections;
using System.Reflection;

namespace behaviac;

public static class Operator<T>
{
	public static T Add(T left, T right)
	{
		IComputeValue<T> computeValue = ComputerRegister.Get<T>();
		if (computeValue != null)
		{
			return computeValue.Add(left, right);
		}
		return default;
	}

	public static T Subtract(T left, T right)
	{
		IComputeValue<T> computeValue = ComputerRegister.Get<T>();
		if (computeValue != null)
		{
			return computeValue.Sub(left, right);
		}
		return default;
	}

	public static T Multiply(T left, T right)
	{
		IComputeValue<T> computeValue = ComputerRegister.Get<T>();
		if (computeValue != null)
		{
			return computeValue.Mul(left, right);
		}
		return default;
	}

	public static T Divide(T left, T right)
	{
		IComputeValue<T> computeValue = ComputerRegister.Get<T>();
		if (computeValue != null)
		{
			return computeValue.Div(left, right);
		}
		return default;
	}

	private static bool EqualByMember(T left, T right)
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
			ICompareValue compareValue = ComparerRegister.Get(fieldInfo.FieldType);
			if (compareValue != null)
			{
				if (!compareValue.MemberEqual(left, right, fieldInfo))
				{
					return false;
				}
				continue;
			}
			object value = fieldInfo.GetValue(left);
			object value2 = fieldInfo.GetValue(right);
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

	public static bool ClassEqual(T left, T right)
	{
		return ComparerRegister.Get<T>()?.Equal(left, right) ?? EqualByMember(left, right);
	}

	public static bool ListEqual(T left, T right)
	{
		if (left is IList list)
		{
			IList list2 = right as IList;
			if (list.Count != list2.Count)
			{
				return false;
			}
			ICompareValue compareValue = ComparerRegister.Get(typeof(T).GetGenericArguments()[0]);
			if (compareValue != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (!compareValue.ItemEqual(list, list2, i))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public static bool Equal(T left, T right)
	{
		ICompareValue<T> compareValue = ComparerRegister.Get<T>();
		if (compareValue == null)
		{
			if (typeof(T).IsValueType)
			{
				return left.Equals(right);
			}
			ICompareValue<object> compareValue2 = ComparerRegister.Get<object>();
			if (compareValue2 != null)
			{
				return compareValue2.Equal(left, right);
			}
		}
		return compareValue?.Equal(left, right) ?? false;
	}

	public static bool NotEqual(T left, T right)
	{
		ICompareValue<T> compareValue = ComparerRegister.Get<T>();
		if (compareValue == null)
		{
			if (typeof(T).IsValueType)
			{
				return !left.Equals(right);
			}
			ICompareValue<object> compareValue2 = ComparerRegister.Get<object>();
			if (compareValue2 != null)
			{
				return compareValue2.NotEqual(left, right);
			}
		}
		return compareValue?.NotEqual(left, right) ?? false;
	}

	public static bool GreaterThan(T left, T right)
	{
		return ComparerRegister.Get<T>()?.Greater(left, right) ?? false;
	}

	public static bool GreaterThanOrEqual(T left, T right)
	{
		return ComparerRegister.Get<T>()?.GreaterEqual(left, right) ?? false;
	}

	public static bool LessThan(T left, T right)
	{
		return ComparerRegister.Get<T>()?.Less(left, right) ?? false;
	}

	public static bool LessThanOrEqual(T left, T right)
	{
		return ComparerRegister.Get<T>()?.LessEqual(left, right) ?? false;
	}
}
