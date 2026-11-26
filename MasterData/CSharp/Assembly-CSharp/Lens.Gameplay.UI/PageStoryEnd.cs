using Azur.Gameplay;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageStoryEnd")]
public class PageStoryEnd : Page, IEscSystem, IUISystem
{
	protected const string BTN_CLOSE = "btnClose";

	protected LButtonBinderWrap<UnityAction> m_btnClose;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btnClose", bind);
	}

	public override void Created()
	{
		m_btnClose.Add = OnClickClose;
	}

	public void OnClickClose()
	{
		UIManager.Close(name);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnClose.Remove = OnClickClose;
		UIManager.Open<PageKeep>();
	}

	public void OnEsc()
	{
		OnClickClose();
	}
}
