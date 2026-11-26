using Azur.Gameplay;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageAbbysAwayTips")]
public class pageAbbysAwayTips : Page, IModuleEventSystem<EModuleCommonTipEvent>, IUISystem, IEscSystem
{
	protected const string TXT_CONTENT = "txt_content";

	protected const string TXT_PROGRESS = "txt_progress";

	protected LTextMeshProUGUIBinderWrap<string> m_txtContent;

	protected LTextMeshProUGUIBinderWrap<string> m_txtProgress;

	protected const string MODULE_COMMON_TIP_SMALL = "moduleCommonTipSmall";

	protected RectTransform m_moduleCommonTipSmall;

	private ModuleCommonTip m_moduleCommonTip;

	private PageCommonTipParams m_options;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonTipSmall = bind.GetComponent<RectTransform>("moduleCommonTipSmall");
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
		m_txtProgress = new LTextMeshProUGUIBinderWrap<string>("txt_progress", bind);
	}

	public override void Created()
	{
		m_moduleCommonTip = AddModule<ModuleCommonTip, GameObject>(this, m_moduleCommonTipSmall.gameObject);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		if (options is PageCommonTipParams)
		{
			m_options = options as PageCommonTipParams;
			if (m_options != null)
			{
				m_moduleCommonTip.InitModule(m_options);
				m_txtProgress.Value = m_options.txtSubContent;
			}
		}
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonTipEvent eventId, BaseModuleEventArgs args)
	{
		switch (eventId)
		{
		case EModuleCommonTipEvent.ClickConfirm:
			OnConfirm();
			break;
		case EModuleCommonTipEvent.ClickCancel:
			OnCancel();
			break;
		case EModuleCommonTipEvent.ClickClose:
			OnClose_Click();
			break;
		case EModuleCommonTipEvent.ClickBg:
			OnClose_Click();
			break;
		}
		UIManager.Close(name);
	}

	private void OnConfirm()
	{
		m_options?.confirmCallback?.Invoke();
	}

	private void OnCancel()
	{
		m_options?.cancelCallback?.Invoke();
	}

	private void OnClose_Click()
	{
		m_options?.closeCallback?.Invoke();
	}

	public void OnEsc()
	{
		UIManager.Close(name);
		m_options?.closeCallback?.Invoke();
	}
}
