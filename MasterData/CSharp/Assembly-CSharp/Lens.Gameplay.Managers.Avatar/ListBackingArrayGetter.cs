using System;
using System.Collections.Generic;
using System.Reflection;

namespace Lens.Gameplay.Managers.Avatar;

public static class ListBackingArrayGetter
{
	private const string FieldName = "_items";

	private const BindingFlags GetFieldFlags = BindingFlags.Instance | BindingFlags.NonPublic;

	private static readonly Dictionary<Type, FieldInfo> itemsFields = new Dictionary<Type, FieldInfo>();

	public static TElement[] GetBackingArray<TElement>(this List<TElement> list)
	{
		Type typeFromHandle = typeof(List<TElement>);
		if (!itemsFields.TryGetValue(typeFromHandle, out var value))
		{
			value = typeFromHandle.GetField("_items", BindingFlags.Instance | BindingFlags.NonPublic);
			itemsFields.Add(typeFromHandle, value);
		}
		return (TElement[])value.GetValue(list);
	}
}
