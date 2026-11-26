using Azur.Gameplay;
using Azur.Gameplay.UI;
using Lens.Gameplay.QTE;
using Lens.Gameplay.Story;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageQTEFailureSettlement")]
public class PageQTEFailureSettlement : Page, IEscSystem, IUISystem
{
	private const string BTN_YELLOW_CLICK = "BtnRestartClick";

	private const string BTN_WHITE_CLICK = "BtnExitClick";

	private const string BTN_YELLOW_ACTIVE = "BtnRestartActive";

	private LButtonBinderWrap<UnityAction> m_btnYellowClick;

	private LButtonBinderWrap<UnityAction> m_btnWhiteClick;

	private bool m_returnWorldOnly;

	private bool isExiting;

	private bool m_closeAsRetry;

	private bool m_closeForCleanup;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnYellowClick = new LButtonBinderWrap<UnityAction>("BtnRestartClick", bind);
		m_btnWhiteClick = new LButtonBinderWrap<UnityAction>("BtnExitClick", bind);
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		m_returnWorldOnly = options is PageQTEFailureSettlementOptions pageQTEFailureSettlementOptions && pageQTEFailureSettlementOptions.returnWorldOnly;
	}

	public override void Created()
	{
		m_btnYellowClick.Add = OnClickYellow;
		m_btnWhiteClick.Add = OnClickWhite;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		isExiting = false;
		m_closeAsRetry = false;
		QTEAudioHelper.PlayChallengeFailed();
		if (options is PageQTEFailureSettlementOptions pageQTEFailureSettlementOptions)
		{
			m_returnWorldOnly = pageQTEFailureSettlementOptions.returnWorldOnly;
		}
		bind.SetBool("BtnRestartActive", !m_returnWorldOnly);
	}

	private void OnClickYellow()
	{
		m_closeAsRetry = true;
		SetCloseUI();
		UIManager.Close(name);
	}

	private void OnClickWhite()
	{
		m_closeAsRetry = false;
		SetCloseUI();
		UIManager.Close(name);
	}

	public void OnEsc()
	{
	}

	private void SetCloseUI()
	{
		isExiting = true;
	}

	public void CloseForCleanup()
	{
		isExiting = true;
		m_closeForCleanup = true;
		UIManager.Close(name);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnYellowClick.Remove = OnClickYellow;
		m_btnWhiteClick.Remove = OnClickWhite;
		if (!m_closeForCleanup)
		{
			if (!isExiting)
			{
				UIManager.Open(name, options);
			}
			else if (m_closeAsRetry)
			{
				QTEBattleFailureHandler.NotifyRetryChallenge();
			}
			else
			{
				QTEBattleFailureHandler.NotifyFailureSettlementClosed();
			}
		}
	}
}
