using System;
using System.Reflection;

public static class HarmonyHookHelper
{
	private const string BackendTypeName = "HarmonyHook.Editor.HarmonyHookEditorBackend, HarmonyHook.Editor";

	public static void HookSetter(Type type, string propertyName, Type prefixType = null, Action<object[]> onCalled = null)
	{
		InvokeEditorOnly("HookSetter", type, propertyName, prefixType, onCalled);
	}

	public static void HookGetter(Type type, string propertyName, Type prefixType = null, Action<object[]> onCalled = null)
	{
		InvokeEditorOnly("HookGetter", type, propertyName, prefixType, onCalled);
	}

	public static void HookMethod(Type type, string methodName, Type prefixType = null, Action<object[]> onCalled = null)
	{
		InvokeEditorOnly("HookMethod", type, methodName, prefixType, onCalled);
	}

	public static void HookMethod(MethodInfo method, Action<object[]> onCalled = null)
	{
		InvokeEditorOnly("HookMethod", method, onCalled);
	}

	public static void Unhook(Type type, string memberName)
	{
		InvokeEditorOnly("Unhook", type, memberName);
	}

	public static bool IsHooked(MethodBase method)
	{
		object obj = InvokeEditorOnly("IsHooked", method);
		bool flag = default;
		int num;
		if (obj is bool)
		{
			flag = (bool)obj;
			num = 1;
		}
		else
		{
			num = 0;
		}
		return (byte)((uint)num & (flag ? 1u : 0u)) != 0;
	}

	public static void UnhookAll()
	{
		InvokeEditorOnly("UnhookAll");
	}

	private static object InvokeEditorOnly(string methodName, params object[] args)
	{
		return null;
	}

	private static MethodInfo FindMethod(Type type, string methodName, int argCount)
	{
		if (type == null)
		{
			return null;
		}
		MethodInfo[] methods = type.GetMethods(BindingFlags.Static | BindingFlags.Public);
		foreach (MethodInfo methodInfo in methods)
		{
			if (methodInfo.Name == methodName && methodInfo.GetParameters().Length == argCount)
			{
				return methodInfo;
			}
		}
		return null;
	}
}
