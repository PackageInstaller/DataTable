using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class HallRestItemController : HallSceneBaseItemController
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_ctrl;

	public void ShowItem(HallCharSlotSetting _1)
	{
		m_slot = _1;
		ShowInternal();
	}

	protected override void ShowInternal()
	{
		m_ctrl.SetToUIStateExtra("Tea");
	}

	protected override void OnBindFiledsCompleted()
	{
		m_panelState = m_ctrl;
		base.OnBindFiledsCompleted();
	}
}
