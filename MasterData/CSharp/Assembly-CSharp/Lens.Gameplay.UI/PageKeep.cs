using Azur.Gameplay;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageKeep")]
public class PageKeep : Page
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
}
