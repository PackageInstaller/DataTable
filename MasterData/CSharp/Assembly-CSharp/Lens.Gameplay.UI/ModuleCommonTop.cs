using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleCommonTop : UILuaModule
{
	public string preCloseName;

	public Action onClickClose;

	public override void SetUiName()
	{
		uiName = "moduleCommonTop";
	}

	public void SetClosePageName(string name)
	{
		preCloseName = name;
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		string value = TDWordsTable.GetValue("notice_pageBigMap_02");
		luaTable.Set("name", value);
		if (onClickClose != null)
		{
			luaTable.Set("closeCurPage", onClickClose);
		}
		else
		{
			luaTable.Set<string, Action>("closeCurPage", OnClick_Close);
		}
		scriptObject.DoAction("initModule", luaTable);
		luaTable.Dispose();
	}

	public void InitModule(LuaTable paramTable)
	{
		scriptObject.DoAction("initModule", paramTable);
	}

	public void ShowAnimation()
	{
		gameObject.GetComponent<Animation>()?.Play("anim_commontop_show");
	}

	private void OnClick_Close()
	{
		if (!string.IsNullOrEmpty(preCloseName))
		{
			UIManager.Close(preCloseName);
		}
	}
}
