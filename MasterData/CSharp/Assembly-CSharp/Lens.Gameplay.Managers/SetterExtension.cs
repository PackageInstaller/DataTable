using System;

namespace Lens.Gameplay.Managers;

public static class SetterExtension
{
	public static TVal GetMinVal<TVal, TLayer>(this Setter<TVal, TLayer> setter) where TVal : IComparable<TVal>
	{
		if (setter.conflictCount == 0)
		{
			return setter.value;
		}
		TVal val = setter.value;
		foreach (SetterData<TVal, TLayer> conflict in setter.conflicts)
		{
			TVal value = conflict.value;
			if (value.CompareTo(val) < 0)
			{
				val = value;
			}
		}
		return val;
	}

	public static void AttachValueComparablePriority<TVal, TLayer>(this Setter<TVal, TLayer> setter, EPriority p) where TVal : IComparable<TVal>
	{
		if (p == EPriority.HighPriorityAndValueDesc)
		{
			setter.compareFunc = ConflictResolverUtil.CompareValueDesc;
		}
	}

	public static float ResolveFloatMultiplyFinal<TLayer>(this Setter<float, TLayer> setter, float defaultValue)
	{
		if (!setter.isValid)
		{
			return defaultValue;
		}
		int priority = setter.priority;
		float num = defaultValue;
		num *= setter.value;
		if (setter.conflictCount > 0)
		{
			foreach (SetterData<float, TLayer> conflict in setter.conflicts)
			{
				if (conflict.priority == priority)
				{
					num *= conflict.value;
				}
			}
		}
		return num;
	}

	public static bool ResolveBoolTruePreferredFinal<TLayer>(this Setter<bool, TLayer> setter, bool defaultValue)
	{
		if (!setter.isValid)
		{
			return defaultValue;
		}
		int priority = setter.priority;
		if (setter.value)
		{
			return true;
		}
		if (setter.conflictCount > 0)
		{
			foreach (SetterData<bool, TLayer> conflict in setter.conflicts)
			{
				if (conflict.priority == priority && conflict.value)
				{
					return true;
				}
			}
		}
		return defaultValue;
	}

	public static bool ResolveBoolFalsePreferredFinal<TLayer>(this Setter<bool, TLayer> setter, bool defaultValue)
	{
		if (!setter.isValid)
		{
			return defaultValue;
		}
		int priority = setter.priority;
		if (!setter.value)
		{
			return false;
		}
		if (setter.conflictCount > 0)
		{
			foreach (SetterData<bool, TLayer> conflict in setter.conflicts)
			{
				if (conflict.priority == priority && !conflict.value)
				{
					return false;
				}
			}
		}
		return defaultValue;
	}
}
