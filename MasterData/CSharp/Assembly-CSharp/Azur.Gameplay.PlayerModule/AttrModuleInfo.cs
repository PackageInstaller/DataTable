using System.Collections.Generic;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class AttrModuleInfo
{
	public Dictionary<int, AttrModule> moduels { get; private set; } = new Dictionary<int, AttrModule>();

	public AttrModuleInfo(HeroAttrInfo info = null)
	{
		moduels.Clear();
		if (info != null)
		{
			RefreshModules(info);
		}
	}

	public void RefreshModules(HeroAttrInfo info)
	{
		if (info == null)
		{
			return;
		}
		foreach (HeroAttrModuleInfo module in info.modules)
		{
			RefreshModule(module);
		}
	}

	public void RefreshModules(PetAttrInfo info)
	{
		if (info == null)
		{
			return;
		}
		foreach (HeroAttrModuleInfo module in info.modules)
		{
			RefreshModule(module);
		}
	}

	private void RefreshModule(HeroAttrModuleInfo attrModule)
	{
		int moduleType = (int)attrModule.moduleType;
		if (!moduels.TryGetValue(moduleType, out var value))
		{
			value = new AttrModule(moduleType);
			moduels.Add(moduleType, value);
		}
		foreach (HeroAttrSubModuleInfo subModule in attrModule.subModules)
		{
			RefreshSubModule(moduleType, subModule);
		}
	}

	private void RefreshSubModule(int moduleType, HeroAttrSubModuleInfo subModule)
	{
		if (!moduels.TryGetValue(moduleType, out var value))
		{
			value = new AttrModule(moduleType);
			moduels.Add(moduleType, value);
		}
		value.RefreshSubModule((int)subModule.subModuleId, subModule);
	}
}
