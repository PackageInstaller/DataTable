using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public class CellDungeonEntrustEntranceTower : CellDungeonEntrustEntrance
{
	protected override void BindRed()
	{
		string id = "DungeonEntrustCrisisCrusade";
		AzurWorld.RedDotMgr.BindRedDotRenderer(id, go_redDot.gameObject);
	}

	public override void OnClose()
	{
		AzurWorld.RedDotMgr.UnBindRedDotRenderer("DungeonEntrustCrisisCrusade");
		base.OnClose();
	}

	protected override void Enter(Action<bool> onOpened)
	{
		if (config == null)
		{
			onOpened?.Invoke(obj: false);
			return;
		}
		LuaUIOptions luaOptions = UIManager.luaMiddleware.GetLuaOptions();
		luaOptions.table.Set("entrustType", 6);
		UIManager.Open("pageEntrustChallenge", luaOptions, onOpened);
	}

	protected override void _RefreshNewRedDot()
	{
		if ((bool)tranNewRedDot)
		{
			tranNewRedDot.gameObject.SetActive(value: false);
		}
		AzurWorld.RedDotMgr.RefreshRedDot("DungeonEntrustCrisisCrusade");
	}
}
