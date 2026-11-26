using System;
using System.Collections.Generic;
using System.Reflection;

namespace Lens.Gameplay.Managers.Avatar;

public static class ListSizeSetter
{
	private const string FieldName = "_size";

	private const BindingFlags GetFieldFlags = BindingFlags.Instance | BindingFlags.NonPublic;

	private static readonly Dictionary<Type, FieldInfo> itemsFields = new Dictionary<Type, FieldInfo>();

	public static void SetActiveSize<TElement>(this List<TElement> list, int size)
	{
		Type typeFromHandle = typeof(List<TElement>);
		if (!itemsFields.TryGetValue(typeFromHandle, out var value))
		{
			value = typeFromHandle.GetField("_size", BindingFlags.Instance | BindingFlags.NonPublic);
			itemsFields.Add(typeFromHandle, value);
		}
		int num = size;
		if (num < 0)
		{
			num = 0;
		}
		if (num > list.Capacity)
		{
			num = list.Capacity;
		}
		value.SetValue(list, num);
	}
}
