using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using UnityEngine.Events;
using XLua;

namespace Azur.Gameplay.UI;

[CSPage("pageMonthCardBuff")]
public class PageMonthCardBuff : Page
{
	private const string BTN_CLOSE_PAGE = "btn_closePage";

	private const string TEXT_TITLE = "text_title";

	private const string TEXT_CONTENT = "text_content";

	private LButtonBinderWrap<UnityAction> m_btnClosePage;

	private LTextMeshProUGUIBinderWrap<string> m_textTitle;

	private LRichTextBinderWrap<string> m_textContent;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClosePage = new LButtonBinderWrap<UnityAction>("btn_closePage", bind);
		m_textTitle = new LTextMeshProUGUIBinderWrap<string>("text_title", bind);
		m_textContent = new LRichTextBinderWrap<string>("text_content", bind);
	}

	public override void Created()
	{
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_btnClosePage.Add = OnClick_Close;
		GameAudioManager.PlaySound("Play_SFX_System_UI_MonthlyPass_Signing_Email");
		m_textTitle.Value = TDWordsTable.GetValue("ui_monthlycard_homeexchange_title");
		IReadOnlyList<IReadOnlyList<int>> readOnlyList = TDMallGameTable.GetData("MONTHLY_CADR_HOME_BUFF_ITEM").listListVal();
		string arg = LuaShitManager.L_ItemTplManager.DoFunc<int, int, LuaTable>("getItemConfig", readOnlyList.get_Item(0).get_Item(0), readOnlyList.get_Item(0).get_Item(1)).Get<string, string>("icon");
		IReadOnlyList<int> readOnlyList2 = TDMallGameExtend.listVal(TDMallGameTable.GetData("MONTHLY_CADR_HOME_BUFF_VALUE"));
		string arg2 = $"<p={arg} w=62 h=64/>";
		string arg3 = $"<color=#e6a557><size=32>{readOnlyList2.get_Item(0) / 100}%</size></color>";
		m_textContent.Value = TDWordsTable.Get("ui_monthlycard_homeexchange_desc", arg2, arg3);
	}

	private void OnClick_Close()
	{
		UIManager.Close(name);
	}
}
