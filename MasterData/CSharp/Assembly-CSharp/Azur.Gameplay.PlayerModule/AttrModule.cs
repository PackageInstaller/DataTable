using System.Collections.Generic;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class AttrModule
{
	public int moduleType;

	public Dictionary<int, HeroAttrSubModuleInfo> subModules { get; private set; } = new Dictionary<int, HeroAttrSubModuleInfo>();

	public AttrModule(int moduleType)
	{
		this.moduleType = moduleType;
	}

	public void RefreshSubModule(int subModuleType, HeroAttrSubModuleInfo subModule)
	{
		if (subModules.ContainsKey(subModuleType))
		{
			subModules.Remove(subModuleType);
		}
		subModules.Add(subModuleType, subModule);
	}
}
