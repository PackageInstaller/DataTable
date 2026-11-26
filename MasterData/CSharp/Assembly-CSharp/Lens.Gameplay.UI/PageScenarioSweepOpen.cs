using Azur.Gameplay;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("PageScenarioSweepOpen")]
public class PageScenarioSweepOpen : Page
{
	private const string BTN_CLOSE = "btn_close";

	private LButtonBinderWrap<UnityAction> m_btnClose;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
	}

	public override void Created()
	{
		m_btnClose.Add = () =>
		{
			UIManager.Close(name);
		};
	}
}
