using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleHeroShow : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "moduleHeroShow";
	}

	public void InitData(HeroShowData data)
	{
		if (data.Id != 0)
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			luaTable.Set("id", data.Id);
			luaTable.Set("clothingId", data.ClothingId);
			luaTable.Set<string, Action>("finishAction", () =>
			{
				data.FinishCallback?.Invoke();
			});
			if (!string.IsNullOrEmpty(data.PosName))
			{
				luaTable.Set("posName", data.PosName);
			}
			luaTable.Set("playerId", data.PlayerId);
			scriptObject.DoAction("initData", luaTable);
		}
	}

	public void SetHide(bool isHide)
	{
		scriptObject.DoAction("setHide", isHide, LuaCallMode.Self);
	}
}
