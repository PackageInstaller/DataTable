using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace UnityEngine.Rendering.Azur;

public class AssemblyUtils
{
	public static IEnumerable<Type> GetAllTypesAbstractFrom<T>() where T : class
	{
		List<Type> list = new List<Type>();
		foreach (Type item in from myType in Assembly.GetAssembly(typeof(T)).GetTypes()
			where myType.IsClass && !myType.IsAbstract && myType.IsSubclassOf(typeof(T))
			select myType)
		{
			list.Add(item);
		}
		return list;
	}
}
