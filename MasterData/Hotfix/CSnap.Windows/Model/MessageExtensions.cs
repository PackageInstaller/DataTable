#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using System.Reflection;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;

namespace Model;

public static class MessageExtensions
{
	private static readonly Dictionary<Type, PropertyInfo> ErrorCodeProperties = new Dictionary<Type, PropertyInfo>();

	public static bool TryGetMessage<T>(this IMessage message, out T result) where T : class, IMessage
	{
		result = message as T;
		if (result == null)
		{
			CSnapLogInstance.Error(typeof(T).Name + " Error : msg == null");
			return false;
		}
		Type typeFromHandle = typeof(T);
		if (!ErrorCodeProperties.TryGetValue(typeFromHandle, out var value))
		{
			value = typeFromHandle.GetProperty("ErrorCode");
			ErrorCodeProperties.set_Item(typeFromHandle, value);
		}
		if (value != null)
		{
			int num = (int)value.GetValue(result);
			if (num != 0)
			{
				MonoSingleton<UIViewManager>.Instance.ShowErrorTips(num);
				return false;
			}
		}
		return true;
	}
}
