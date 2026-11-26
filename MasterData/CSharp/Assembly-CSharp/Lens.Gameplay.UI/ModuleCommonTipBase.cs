using System;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleCommonTipBase : UILuaModule
{
	public class ModuleCommonTipBaseParams : UIOptions
	{
		public string txtTitle;

		public string txtCancel;

		public string txtConfirm;

		public bool hideConfirm;

		public bool hideCancel;

		public override void OnReset()
		{
			base.OnReset();
			txtTitle = null;
			txtCancel = null;
			txtConfirm = null;
			hideConfirm = false;
			hideCancel = false;
		}
	}

	public override void SetUiName()
	{
		uiName = "moduleCommonTipBase";
	}

	public void SetInitModule(ModuleCommonTipBaseParams param)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("txtTitle", param.txtTitle);
		luaTable.Set("txtCancel", param.txtCancel);
		luaTable.Set("txtConfirm", param.txtConfirm);
		luaTable.Set("hideConfirm", param.hideConfirm);
		luaTable.Set("hideCancel", param.hideCancel);
		scriptObject.DoAction("initModule", luaTable);
	}

	public void SetGeneralCallBack(Action onClick_bg, Action onClick_confirm, Action onClick_close, Action onClick_cancel = null)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("onClick_bg", onClick_bg);
		luaTable.Set("onClick_confirm", onClick_confirm);
		luaTable.Set("onClick_close", onClick_close);
		luaTable.Set("onClick_cancel", onClick_cancel);
		scriptObject.DoAction("setGeneralCallBack", luaTable);
	}
}
