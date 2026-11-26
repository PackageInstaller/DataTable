using Lens.Framework.UI;

namespace Azur.Gameplay.UI;

public class CellLinearProgress : UIModule
{
	protected const string IMG_OFF = "imgOff";

	protected const string IMG_ON = "imgOn";

	protected GameObjectBinderWrapBool m_imgOff;

	protected GameObjectBinderWrapBool m_imgOn;

	protected const string STATE_CTRL = "stateCtrl";

	protected LStatusCtrl m_stateCtrl;

	public override void BindComponent()
	{
		base.BindComponent();
		m_stateCtrl = bind.GetComponent<LStatusCtrl>("stateCtrl");
		m_imgOff = new GameObjectBinderWrapBool("imgOff", bind);
		m_imgOn = new GameObjectBinderWrapBool("imgOn", bind);
	}

	public override void Created()
	{
		m_stateCtrl.Bind(bind);
	}

	public void SetState(int state)
	{
		m_stateCtrl.ChangeStatus(state);
	}

	public override void OnClose()
	{
	}
}
