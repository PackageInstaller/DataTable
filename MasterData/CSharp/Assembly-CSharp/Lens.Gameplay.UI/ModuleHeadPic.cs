using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleHeadPic : UILuaModule
{
	public override void SetUiName()
	{
		uiName = "cellHeadPic";
	}

	public void SetHeadPic(ulong headPicId, Action callback, bool isGetNewBaseInfo = false)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("playerId", headPicId);
		luaTable.Set("callback", callback);
		if (isGetNewBaseInfo)
		{
			luaTable.Set("isGetNewBaseInfo", value: true);
		}
		scriptObject.DoAction("setHeadPicByPlayId", luaTable);
	}

	public void UpdateHeadPicInfoByPlayerId(ulong playerId)
	{
		scriptObject.DoAction("setInfoByPlayerId", playerId);
	}

	public void UpdateHeadPicInfoByPlayerCardDressId(int playerCardDressId)
	{
		scriptObject.DoAction("setInfoPlayerCardDressId", playerCardDressId);
	}

	public void ShowSelf()
	{
		scriptObject.DoAction("ShowSelf");
	}

	public void SetOnClickCallback(Action callback)
	{
		scriptObject.DoAction("SetOnClickCallback", callback);
	}

	public void RegisterBaseInfoChangedCallback(Action callback)
	{
		scriptObject.DoAction("SetOnRefreshPlayerBaseInfo", callback);
	}

	public void SetHeadPicByTpl(int headTplId, int frameTplId, bool hideFrame, bool hideHead)
	{
		scriptObject.DoAction("setHeadPicByTpl", headTplId, frameTplId, hideFrame, hideHead, LuaCallMode.Self);
	}
}
