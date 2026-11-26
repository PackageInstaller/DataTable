using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Azur.Gameplay.Core.Extension;

public static class ClassManagerExtension
{
	private static Dictionary<long, Type> s_TypeNameToHash = new Dictionary<long, Type>(32);

	public static IClass Get(string name)
	{
		if (!s_TypeNameToHash.TryGetValue(name.GetHashCode(), out var value))
		{
			value = Type.GetType(name);
			s_TypeNameToHash.Add(name.GetHashCode(), value);
		}
		if (value == null)
		{
			return null;
		}
		return ClassManager.Get(value);
	}
}
