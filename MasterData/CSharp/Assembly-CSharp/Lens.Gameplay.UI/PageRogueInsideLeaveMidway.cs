using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageRogueInsideLeaveMidway")]
public class PageRogueInsideLeaveMidway : Page
{
	private const string BTN_SETTLE = "btn_Settle";

	private const string BTN_LEAVE = "btn_Leave";

	private const string BTN_CLOSE = "btn_Close";

	private const string BTN_BG = "btn_bg";

	private LButtonBinderWrap<UnityAction> m_btnSettle;

	private LButtonBinderWrap<UnityAction> m_btnLeave;

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private LButtonBinderWrap<UnityAction> m_btnBg;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnSettle = new LButtonBinderWrap<UnityAction>("btn_Settle", bind);
		m_btnLeave = new LButtonBinderWrap<UnityAction>("btn_Leave", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_Close", bind);
		m_btnBg = new LButtonBinderWrap<UnityAction>("btn_bg", bind);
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
	}

	private void OnClickSettle()
	{
		AzurWorld.rogueMgr.netReq.ReqRogueQuit((int errorCode, object msgData) =>
		{
			UIManager.Close(name);
		});
	}

	private void AddClose()
	{
		UIManager.Close(name);
	}
}
