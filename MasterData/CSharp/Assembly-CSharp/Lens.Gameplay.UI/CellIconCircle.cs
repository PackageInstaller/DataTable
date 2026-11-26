using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using XLua;

namespace Lens.Gameplay.UI;

public class CellIconCircle : UILuaModule
{
	public enum STATE
	{
		NORMAL = 1,
		SELECTED,
		CLAIMABLE,
		CLAIMED,
		LOCKED,
		EMPTY
	}

	public class CellIconCircleParams : UIOptions
	{
		public int itemType;

		public int itemId;

		public int itemNum;

		public int itemReduceNum;

		public bool hideReduceNum;

		public uint guid;

		public Action<LuaTable> callback;

		public Action<LuaTable> transCallback;

		public STATE state = STATE.NORMAL;

		public string itemNumTxt;

		public bool noTip;

		public string icon;

		public int quality;

		public override void OnReset()
		{
			base.OnReset();
			itemType = 0;
			itemId = 0;
			itemNum = 0;
			itemNumTxt = null;
			guid = 0u;
			callback = null;
			transCallback = null;
			state = STATE.NORMAL;
			noTip = false;
		}
	}

	public override void SetUiName()
	{
		uiName = "cellIconCircle";
	}

	public void SetGeneralContent(int type, int id, CellIconCircleParams param)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		if (param == null || param.itemNum != 0)
		{
			luaTable.Set("itemNum", param.itemNum);
			if (!param.hideReduceNum)
			{
				luaTable.Set("itemReduceNum", param.itemReduceNum);
			}
		}
		if (param != null && param.callback != null)
		{
			luaTable.Set("callback", param.callback);
		}
		luaTable.Set("state", (int)param.state);
		if (param != null && param.itemNumTxt != null)
		{
			luaTable.Set("itemNumTxt", param.itemNumTxt);
		}
		param.noTip = param?.noTip ?? false;
		scriptObject.DoAction("setGeneralContent", type, id, luaTable);
	}

	public void SetBtnTransActive(bool active)
	{
		scriptObject.DoAction("setBtnTransActive", active, LuaCallMode.Self);
	}

	public void setBtnTransCallback(Action<LuaTable> callback)
	{
		scriptObject.DoAction("setBtnTransCallback", callback);
	}

	public void SetHasFrame(bool hasFrame)
	{
		scriptObject.DoAction("setHasFrame", hasFrame, LuaCallMode.Self);
	}

	public void SetNoTip(bool active)
	{
		scriptObject.DoAction("setNoTip", active, LuaCallMode.Self);
	}

	public bool GetShowStar()
	{
		return scriptObject.DoFunc<bool>("getShowStar");
	}

	public void SetIconAndQuality(string icon, int quality)
	{
		scriptObject.DoAction("setIconAndQuality", icon, quality);
	}

	public void RefreshState(STATE state)
	{
		scriptObject.DoAction("refreshState", (int)state);
	}

	public void SetFixedNum()
	{
		scriptObject.DoAction("setFixedNum");
	}
}
