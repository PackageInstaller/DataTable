using System;
using System.Reflection;

namespace IQIGame.Onigao.Framework;

public static class ReflectionUtility
{
	private static string GetAssemblyPath(string assemblyName)
	{
		return "";
	}

	private static Type GetType(string assemblyName, string classFullName)
	{
		return Assembly.LoadFile(GetAssemblyPath(assemblyName)).GetType(classFullName);
	}

	public static void CallStaticMethod(string assemblyName, string classFullName, string methodName, params object[] parameters)
	{
		GetType(assemblyName, classFullName).GetMethod(methodName, BindingFlags.Static | BindingFlags.Public).Invoke(null, parameters);
	}

	public static void NewObjAndCallMethod(string assemblyName, string classFullName, string methodName, params object[] parameters)
	{
		Type type = GetType(assemblyName, classFullName);
		object obj = Activator.CreateInstance(type);
		type.GetMethod(methodName).Invoke(obj, parameters);
	}
}
