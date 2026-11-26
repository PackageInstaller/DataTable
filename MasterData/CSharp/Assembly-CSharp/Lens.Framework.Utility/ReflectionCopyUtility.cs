using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Lens.Framework.Utility;

public static class ReflectionCopyUtility
{
	private static readonly Dictionary<Type, FieldInfo[]> s_fieldCache;

	static ReflectionCopyUtility()
	{
		s_fieldCache = new Dictionary<Type, FieldInfo[]>();
	}

	public static T CopyObject<T>(T source, T replacement = default(T), int depth = 0)
	{
		if (source == null)
		{
			return default;
		}
		Type type = source.GetType();
		if (type.IsArray)
		{
			return (T)(object)CopyArray(source as Array, replacement as Array, depth);
		}
		if (type.IsValueType || type == typeof(string) || typeof(UnityEngine.Object).IsAssignableFrom(type))
		{
			return source;
		}
		object obj = ((replacement?.GetType() == type) ? ((object)replacement) : Activator.CreateInstance(type));
		if (!s_fieldCache.TryGetValue(type, out var value))
		{
			value = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			s_fieldCache.set_Item(type, value);
		}
		FieldInfo[] array = value;
		foreach (FieldInfo obj2 in array)
		{
			object value2 = obj2.GetValue(source);
			object value3 = obj2.GetValue(obj);
			obj2.SetValue(obj, (depth > 0) ? CopyObject(value2, value3, depth - 1) : value2);
		}
		return (T)obj;
	}

	private static Array CopyArray(Array source, Array replacement = null, int depth = 0)
	{
		if (source == null)
		{
			return null;
		}
		Type type = source.GetType();
		if (source.Rank != 1)
		{
			throw new NotSupportedException("Only one-dimensional arrays are supported.");
		}
		Type elementType = type.GetElementType();
		int length = source.Length;
		Array array = ((!(replacement?.GetType() == type) || replacement.Length != length) ? Array.CreateInstance(elementType, length) : replacement);
		for (int i = 0; i < length; i++)
		{
			object value = source.GetValue(i);
			object value2 = array.GetValue(i);
			object value3 = ((depth > 0) ? CopyObject(value, value2, depth - 1) : value);
			array.SetValue(value3, i);
		}
		return array;
	}
}
