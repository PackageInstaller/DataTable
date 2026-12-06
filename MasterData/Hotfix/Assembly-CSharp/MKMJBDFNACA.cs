using System;
using System.Collections.Generic;
using System.Reflection;
using LogEngine;

public static class MKMJBDFNACA
{
	private static HashSet<string> LAOHGFDLNPD;

	public static List<FieldInfo> OJNLKLPCOEM(this Type PAPJDGEPNMB, Func<FieldInfo, bool> MODJLNFBHEH)
	{
		List<FieldInfo> list = new List<FieldInfo>();
		FieldInfo[] fields = PAPJDGEPNMB.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		for (int i = 0; i < fields.Length; i++)
		{
			if (MODJLNFBHEH(fields[i]))
			{
				list.Add(fields[i]);
			}
		}
		return list;
	}

	public static List<MethodInfo> FGCAGGJCFMC(this Type PAPJDGEPNMB, Func<MethodInfo, bool> MODJLNFBHEH)
	{
		List<MethodInfo> list = new List<MethodInfo>();
		MethodInfo[] methods = PAPJDGEPNMB.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		for (int i = 0; i < methods.Length; i++)
		{
			if (MODJLNFBHEH(methods[i]))
			{
				list.Add(methods[i]);
			}
		}
		return list;
	}

	public static List<PropertyInfo> HHFDGJNCPNO(this Type PAPJDGEPNMB, Func<PropertyInfo, bool> MODJLNFBHEH)
	{
		List<PropertyInfo> list = new List<PropertyInfo>();
		PropertyInfo[] properties = PAPJDGEPNMB.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		for (int i = 0; i < properties.Length; i++)
		{
			if (MODJLNFBHEH(properties[i]))
			{
				list.Add(properties[i]);
			}
		}
		return list;
	}

	public static List<Type> CFNACJKIFJE()
	{
		List<Type> list = new List<Type>();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			if (LAOHGFDLNPD.Contains(assemblies[i].GetName().Name))
			{
				list.AddRange(assemblies[i].GetTypes());
			}
		}
		return list;
	}

	public static Type COJEAIJEKND(string GIDBNECCLLE)
	{
		Type type = null;
		foreach (string item in LAOHGFDLNPD)
		{
			type = Type.GetType(GIDBNECCLLE + "," + item);
			if (type != null)
			{
				return type;
			}
		}
		LoggerHelper.Error("获取类型 " + GIDBNECCLLE + " 失败！当前运行时程序集中不存在此类型！");
		return null;
	}

	public static List<Type> PKOPDPPEPEL(Func<Type, bool> MODJLNFBHEH)
	{
		List<Type> list = new List<Type>();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			Type[] types = assemblies[i].GetTypes();
			foreach (Type type in types)
			{
				if (MODJLNFBHEH(type))
				{
					list.Add(type);
				}
			}
		}
		return list;
	}

	public static List<Type> CFNACJKIFJE(Func<Type, bool> MODJLNFBHEH)
	{
		List<Type> list = new List<Type>();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			if (!LAOHGFDLNPD.Contains(assemblies[i].GetName().Name))
			{
				continue;
			}
			Type[] types = assemblies[i].GetTypes();
			foreach (Type type in types)
			{
				if (MODJLNFBHEH(type))
				{
					list.Add(type);
				}
			}
		}
		return list;
	}

	public static List<Type> PKOPDPPEPEL()
	{
		List<Type> list = new List<Type>();
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		for (int i = 0; i < assemblies.Length; i++)
		{
			list.AddRange(assemblies[i].GetTypes());
		}
		return list;
	}

	static MKMJBDFNACA()
	{
		LAOHGFDLNPD = new HashSet<string> { "Assembly-CSharp", "HTFramework.RunTime", "HTFramework.AI.RunTime", "HTFramework.ILHotfix.RunTime", "HTFramework.GC.RunTime", "UnityEngine", "UnityEngine.CoreModule", "UnityEngine.UI", "UnityEngine.PhysicsModule" };
		List<Type> list = PKOPDPPEPEL();
		for (int i = 0; i < list.Count; i++)
		{
			FieldInfo[] fields = list.get_Item(i).GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			for (int j = 0; j < fields.Length; j++)
			{
				if (fields[j].FieldType == typeof(string) && fields[j].IsDefined(typeof(Attribute), inherit: false))
				{
					string text = fields[j].GetValue(null) as string;
					if (!string.IsNullOrEmpty(text) && !LAOHGFDLNPD.Contains(text))
					{
						LAOHGFDLNPD.Add(text);
					}
				}
			}
		}
	}
}
