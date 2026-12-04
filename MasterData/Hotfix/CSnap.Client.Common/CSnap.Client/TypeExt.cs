using System;
using System.Collections.Generic;

namespace CSnap.Client;

public static class TypeExt
{
	private static List<Type> subTypes = new List<Type>();

	public static List<Type> SubTypes(this Type aThis)
	{
		subTypes.Clear();
		Type[] types = aThis.Assembly.GetTypes();
		bool isInterface = aThis.IsInterface;
		foreach (Type type in types)
		{
			if (type == null)
			{
				continue;
			}
			if (isInterface)
			{
				Type[] interfaces = type.GetInterfaces();
				int num = 0;
				if (num < interfaces.Length && interfaces[num] == aThis)
				{
					subTypes.Add(type);
				}
			}
			else if (type.IsSubclassOf(aThis))
			{
				subTypes.Add(type);
			}
		}
		return subTypes;
	}
}
