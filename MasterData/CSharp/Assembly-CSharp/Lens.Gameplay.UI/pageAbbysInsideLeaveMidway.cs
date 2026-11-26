using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageAbbysInsideLeaveMidway")]
public class pageAbbysInsideLeaveMidway : Page
{
	private const string BTN_SETTLE = "btn_Settle";

	private const string BTN_LEAVE = "btn_Leave";

	private const string BTN_CLOSE = "btn_Close";

	private const string BTN_BG = "btn_bg";

	private const string TEXT_CONTENT = "txt_content";

	private LButtonBinderWrap<UnityAction> m_btnSettle;

	private LButtonBinderWrap<UnityAction> m_btnLeave;

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LButtonBinderWrap<UnityAction> m_btnBg;

	private LTextMeshProUGUIBinderWrap<string> m_txtContent;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnSettle = new LButtonBinderWrap<UnityAction>("btn_Settle", bind);
		m_btnLeave = new LButtonBinderWrap<UnityAction>("btn_Leave", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_Close", bind);
		m_btnBg = new LButtonBinderWrap<UnityAction>("btn_bg", bind);
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
	}

	public override void Created()
	{
		m_btnSettle.Add = OnClickSettle;
		m_btnClose.Add = AddClose;
		m_btnLeave.Add = AddClose;
		m_btnBg.Add = AddClose;
	}

	public override void OnPreOpen()
	{
		RefreshPage();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnSettle.Remove = OnClickSettle;
		m_btnClose.Remove = AddClose;
		m_btnLeave.Remove = AddClose;
		m_btnBg.Remove = AddClose;
		OnCloseCallback();
	}

	private void RefreshPage()
	{
		m_txtContent.Value = TDWordsTable.GetValue("residual_code_dungeonmanager_02");
	}

	private void OnClickSettle()
	{
		AbbysStore store = StoreManager.GetStore<AbbysStore>();
		store.PrepareAbyssQuitUIRestoreData();
		store.ReqAbyssChallengeQuit((int errorCode, object msgData) =>
		{
			UIManager.Close(name);
		});
	}

	private void AddClose()
	{
		UIManager.Close(name);
	}
}
