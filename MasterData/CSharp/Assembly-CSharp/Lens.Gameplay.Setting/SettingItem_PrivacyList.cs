using System;
using Lens.Framework.Managers;
using MJUnionSDK;
using XLua;

namespace Lens.Gameplay.Setting;

public class SettingItem_PrivacyList : SettingItemButton
{
	public override void ApplyCommon()
	{
		string value = MJSDKManager.GetPersonalInfoList();
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		if (string.IsNullOrEmpty(value))
		{
			value = "https://www.manjuu.com";
		}
		luaTable.Set("url", value);
		luaTable.Set("resolution", 0.7f);
		LuaManager.UIOpen("pageCommonWeb", luaTable);
	}

	public override bool GetCanShow()
	{
		return MJSDKManager.IsPersonalInfoListEnable();
	}

	public override void GetCanShowAsync(Action<bool> callback)
	{
		callback?.Invoke(MJSDKManager.IsPersonalInfoListEnable());
	}
}
