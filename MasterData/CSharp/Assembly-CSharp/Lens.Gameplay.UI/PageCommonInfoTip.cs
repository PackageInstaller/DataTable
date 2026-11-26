using Azur.Gameplay;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageCommonInfoTip")]
public class PageCommonInfoTip : Page, IEscSystem, IUISystem, IModuleEventSystem<EModuleCommonInfoTipEvent>
{
	protected const string MODULE_COMMON_INFO_TIP = "moduleCommonInfoTip";

	protected RectTransform m_moduleCommonInfoTip;

	private ModuleCommonInfoTip m_commonInfoTipModule;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleCommonInfoTip = bind.GetComponent<RectTransform>("moduleCommonInfoTip");
	}

	public override void Created()
	{
		m_commonInfoTipModule = AddModule<ModuleCommonInfoTip, GameObject>(this, m_moduleCommonInfoTip.gameObject);
	}

	public override void OnPreOpen()
	{
		RefreshPage();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Destroy()
	{
		m_commonInfoTipModule = null;
		base.Destroy();
	}

	public void OnEsc()
	{
		CloseSelf();
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		if (bind != null)
		{
			RefreshPage();
		}
	}

	public void OnModuleEvent(UIEntity sender, EModuleCommonInfoTipEvent eventId, BaseModuleEventArgs args)
	{
		if (eventId == EModuleCommonInfoTipEvent.ClickClose)
		{
			CloseSelf();
		}
	}

	private void RefreshPage()
	{
		m_commonInfoTipModule?.InitModule(options as CommonInfoTipParams);
	}

	private void CloseSelf()
	{
		if (options is CommonInfoTipParams { CloseCallback: { } closeCallback })
		{
			closeCallback();
		}
		UIManager.Close(name);
	}
}
