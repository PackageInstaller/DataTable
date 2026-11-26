using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using XLua;

namespace Lens.Gameplay.UI;

public class PetCatalogAttrProvider : IPetAttrProvider
{
	public PetAttrProviderType Type => PetAttrProviderType.Catalog;

	public void Calculate(PetAttrCalcContext ctx, Dictionary<int, AttrInfo> currentAttrs, PetAttrContributions contributions)
	{
		if (ctx.petData == null || ctx.isKiboArena)
		{
			return;
		}
		LuaTable l_CatalogStore = LuaShitManager.L_CatalogStore;
		if (l_CatalogStore == null)
		{
			return;
		}
		LuaTable luaTable = l_CatalogStore.DoFunc<int, LuaTable>("getPetAllAttr", ctx.configId);
		if (luaTable == null)
		{
			return;
		}
		foreach (int key in luaTable.GetKeys<int>())
		{
			float value = luaTable.Get<int, float>(key);
			contributions.AddExtra(key, value);
		}
	}
}
