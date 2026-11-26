using System;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageScenarioSettlementFailurePopup")]
public class PageScenarioSettlementFailurePopup : Page
{
	private const string BTN_CONTINUE = "btn_continue";

	private LButtonBinderWrap<UnityAction> m_btnContinue;

	private Action _onClose;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnContinue = new LButtonBinderWrap<UnityAction>("btn_continue", bind);
	}

	public override void Created()
	{
		m_btnContinue.Add = OnCloseBtn;
		if (options is PageScenarioSettlementFailurePopupOption pageScenarioSettlementFailurePopupOption)
		{
			_onClose = pageScenarioSettlementFailurePopupOption.onClose;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		_onClose?.Invoke();
	}

	private void OnCloseBtn()
	{
		UIManager.Close(name);
	}
}
