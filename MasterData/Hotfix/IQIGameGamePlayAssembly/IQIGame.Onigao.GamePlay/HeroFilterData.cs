using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class HeroFilterData : IReusableClass
{
	public HashSet<HeroClassType> classTypes = new HashSet<HeroClassType>();

	public HashSet<HeroElementType> elementTypes = new HashSet<HeroElementType>();

	public uint MaxStore => 5u;

	public void OnReset()
	{
		classTypes.Clear();
		elementTypes.Clear();
	}

	public bool IsEmpty()
	{
		if (classTypes.Count == 0)
		{
			return elementTypes.Count == 0;
		}
		return false;
	}

	public HeroFilterData CloneFromPool()
	{
		HeroFilterData heroFilterData = ClassPool<HeroFilterData>.Get();
		heroFilterData.classTypes.AddRange(classTypes);
		heroFilterData.elementTypes.AddRange(elementTypes);
		return heroFilterData;
	}
}
