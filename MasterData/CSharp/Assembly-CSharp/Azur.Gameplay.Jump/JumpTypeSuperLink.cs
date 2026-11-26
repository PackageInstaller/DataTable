using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;
using XLua;

namespace Azur.Gameplay.Jump;

public class JumpTypeSuperLink : JumpTypeBase
{
	public override DataConst.CommonJumpType jumpType => DataConst.CommonJumpType.SuperLink;

	public override bool Jump(TDCommonJump jumpCfg, JumpParamBase extraParam, bool ignoreProxyType)
	{
		string url = jumpCfg.param.get_Item(0);
		JumpToWebView(url);
		return true;
	}

	public void JumpToWebView(string url)
	{
		LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		luaTable.Set("url", url);
		luaTable.Set("title", TDWordsTable.GetValue("ui_pageMail_02"));
		luaTable.Set("url", url);
		luaTable.Set("showLoading", value: true);
		UIManager.Open("pageCommonWeb", ClassManager.Get<LuaUIOptions>().SetTable(luaTable));
	}

	public void JumpToMailQuestionLink(ulong mailItemGuid)
	{
		StoreManager.GetStore<MailStore>().ReqQuestionLinkUrl(mailItemGuid, OnQuestionLinkBack);
	}

	private void OnQuestionLinkBack(string url)
	{
		JumpToWebView(url);
	}
}
