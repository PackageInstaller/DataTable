using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using XLua;

namespace Lens.Gameplay.UI;

public class CellPetExpItem : UILuaModule
{
	public class CellPetExpItemParams : UIOptions
	{
		public ulong guid;

		public int oldLevel;

		public int nowLevel;

		public int oldExp;

		public int nowExp;

		public override void OnReset()
		{
			base.OnReset();
			guid = 0uL;
			oldLevel = 0;
			nowLevel = 0;
			oldExp = 0;
			nowExp = 0;
		}
	}

	public override void SetUiName()
	{
		uiName = "cellPetExpItem";
	}

	public void SetGeneralContent(int type, int id, int num, Action callback = null, bool noTip = false)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemNum", num);
		if (callback != null)
		{
			luaTable.Set("callback", callback);
		}
		luaTable.Set("noTip", noTip);
		scriptObject.DoAction("setPetContent", type, id, luaTable);
	}

	public void SetReceiveActive(bool active)
	{
		scriptObject.DoAction("setReceiveActive", active, LuaCallMode.Self);
	}
}
