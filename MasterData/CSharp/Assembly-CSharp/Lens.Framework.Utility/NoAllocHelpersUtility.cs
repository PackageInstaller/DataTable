using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Lens.Framework.Utility;

public class NoAllocHelpersUtility
{
	private static Type s_TypeNoAllocHelpers = null;

	private static MethodInfo s_MethodExtractArrayFromListT = null;

	private static MethodInfo s_MethodResizeList = null;

	private static readonly Dictionary<Type, Delegate> s_ExtractArrayFromListTDelegates = new Dictionary<Type, Delegate>();

	private static readonly Dictionary<Type, Delegate> s_ResizeListDelegates = new Dictionary<Type, Delegate>();

	private static Type TypeTypeNoAllocHelpers
	{
		get
		{
			if (s_TypeNoAllocHelpers == null)
			{
				s_TypeNoAllocHelpers = Assembly.GetAssembly(typeof(Mesh)).GetType("UnityEngine.NoAllocHelpers");
			}
			return s_TypeNoAllocHelpers;
		}
	}

	public static T[] ExtractArrayFromListT<T>(List<T> list)
	{
		if (!s_ExtractArrayFromListTDelegates.TryGetValue(typeof(T), out var value))
		{
			if (s_MethodExtractArrayFromListT == null)
			{
				s_MethodExtractArrayFromListT = TypeTypeNoAllocHelpers.GetMethod("ExtractArrayFromListT", BindingFlags.Static | BindingFlags.Public);
			}
			MethodInfo method = s_MethodExtractArrayFromListT.MakeGenericMethod(typeof(T));
			value = Delegate.CreateDelegate(typeof(Func<List<T>, T[]>), method);
			s_ExtractArrayFromListTDelegates.set_Item(typeof(T), value);
		}
		return ((Func<List<T>, T[]>)value)(list);
	}

	public static void ResizeList<T>(List<T> list, int size)
	{
		if (!s_ResizeListDelegates.TryGetValue(typeof(T), out var value))
		{
			if (s_MethodResizeList == null)
			{
				s_MethodResizeList = TypeTypeNoAllocHelpers.GetMethod("ResizeList", BindingFlags.Static | BindingFlags.Public);
			}
			MethodInfo method = s_MethodResizeList.MakeGenericMethod(typeof(T));
			value = Delegate.CreateDelegate(typeof(Action<List<T>, int>), method);
			s_ResizeListDelegates.set_Item(typeof(T), value);
		}
		((Action<List<T>, int>)value)(list, size);
	}
}
