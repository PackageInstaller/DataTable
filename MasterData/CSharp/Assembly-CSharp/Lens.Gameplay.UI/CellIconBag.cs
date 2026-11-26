using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using XLua;

namespace Lens.Gameplay.UI;

public class CellIconBag : UILuaModule
{
	public class CellIconBagParams : UIOptions
	{
		public int itemType;

		public int itemId;

		public int itemNum;

		public int petSpecialType;

		public int petSpecialColor;

		public string itemNumTxt;

		public bool notShowAccess;

		public bool isReceived;

		public override void OnReset()
		{
			base.OnReset();
			itemType = 0;
			itemId = 0;
			itemNum = 0;
			petSpecialType = 0;
			petSpecialColor = 0;
			itemNumTxt = null;
			notShowAccess = false;
			isReceived = false;
		}
	}

	public override void SetUiName()
	{
		uiName = "cellIconBag";
	}

	public void SetGeneralContent(int type, int id, int num, Action callback = null, Action longPressCallback = null, bool noTip = false)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemNum", num);
		if (callback != null)
		{
			luaTable.Set("callback", callback);
		}
		if (longPressCallback != null)
		{
			luaTable.Set("longPressCallback", longPressCallback);
		}
		luaTable.Set("noTip", noTip);
		scriptObject.DoAction("setGeneralContent", type, id, luaTable);
	}

	public void SetGeneralContentWithCustomNumText(int type, int id, string itemTxt)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemNumTxt", itemTxt);
		scriptObject.DoAction("setGeneralContent", type, id, luaTable);
	}

	public void SetGeneralContentWithCustomNumText(int type, int id, string itemTxt, Action callback, bool noTip = false)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemNumTxt", itemTxt);
		if (callback != null)
		{
			luaTable.Set("callback", callback);
		}
		luaTable.Set("noTip", noTip);
		scriptObject.DoAction("setGeneralContent", type, id, luaTable);
	}

	public void SetGeneralContentWithNoAccess(int type, int id, int num)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("itemNum", num);
		luaTable.Set("notShowAccess", value: true);
		scriptObject.DoAction("setGeneralContent", type, id, luaTable);
	}

	public void SetDataContent(int type, int id, LuaTable paramTable)
	{
		scriptObject.DoAction("setGeneralContent", type, id, paramTable);
	}

	public void SetContentActive(bool active)
	{
		scriptObject.DoAction("setContentActive", active, LuaCallMode.Self);
	}

	public void SetReceiveActive(bool active)
	{
		scriptObject.DoAction("setReceiveActive", active, LuaCallMode.Self);
	}

	public void SetSelect(bool isSelect)
	{
		scriptObject.DoAction("setSel", isSelect, LuaCallMode.Self);
	}

	public void PlayFx(string animName)
	{
		scriptObject.DoAction("playFx", animName);
	}

	public int GetItemId()
	{
		return scriptObject.DoFunc<int>("getId");
	}

	public void SetQualityLevel(int quality)
	{
		scriptObject.DoAction("setQualityLevel", quality);
	}
}
