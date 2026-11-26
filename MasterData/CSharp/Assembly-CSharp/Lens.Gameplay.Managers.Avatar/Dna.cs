using System;

namespace Lens.Gameplay.Managers.Avatar;

public abstract class Dna : DnaBase
{
	public static string[] GetNames(Type dnaType)
	{
		if (dnaType == typeof(DnaHumanoid))
		{
			return DnaHumanoid.GetNames();
		}
		if (dnaType == typeof(DynamicDna))
		{
			return DynamicDna.GetNames();
		}
		return new string[0];
	}

	public static Type GetType(string className)
	{
		if ("DnaHumanoid" == className)
		{
			return typeof(DnaHumanoid);
		}
		if ("DynamicUMADna" == className)
		{
			return typeof(DynamicDna);
		}
		return null;
	}

	public static Type[] GetTypes()
	{
		return new Type[2]
		{
			typeof(DnaHumanoid),
			typeof(DynamicDna)
		};
	}

	public static DnaBase LoadInstance(Type dnaType, string data)
	{
		if (dnaType == typeof(DnaHumanoid))
		{
			return DnaHumanoid.LoadInstance(data);
		}
		if (dnaType == typeof(DynamicDna))
		{
			return DynamicDna.LoadInstance(data);
		}
		return null;
	}

	public static string SaveInstance(DnaBase instance)
	{
		Type type = instance.GetType();
		if (type == typeof(DnaHumanoid))
		{
			return DnaHumanoid.SaveInstance(instance as DnaHumanoid);
		}
		if (type == typeof(DynamicDna))
		{
			return DynamicDna.SaveInstance(instance as DynamicDna);
		}
		return null;
	}
}
