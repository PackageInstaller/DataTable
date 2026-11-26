using System;
using System.Reflection;

namespace Azur.Core.VM;

public class VirtualMachineAfterHotfix
{
	public static void Init()
	{
		ReflectionTargetTypesAfterHotfix.Init();
	}

	public static void AddGM()
	{
	}

	private static void GetAllAssemblies()
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			GetAssembly(assemblies[i]);
		}
	}

	private static void GetAssembly(Assembly assembly)
	{
		Type[] types = assembly.GetTypes();
		foreach (Type c in types)
		{
			typeof(object).IsAssignableFrom(c);
		}
	}
}
