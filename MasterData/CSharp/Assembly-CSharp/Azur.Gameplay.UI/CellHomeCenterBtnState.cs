using Lens.Framework.UI;

namespace Azur.Gameplay.UI;

public class CellHomeCenterBtnState : UIModule
{
	protected const string ACTIVE_MASK_BG = "active_maskBg";

	protected const string ACTIVE_MASK_LOGO = "active_maskLogo";

	protected const string ACTIVE_MASK_LOCK = "active_maskLock";

	protected GameObjectBinderWrapBool m_activeMaskBg;

	protected GameObjectBinderWrapBool m_activeMaskLogo;

	protected GameObjectBinderWrapBool m_activeMaskLock;

	protected const string MASK_STATUS_CTRL = "maskStatusCtrl";

	protected LStatusCtrl m_maskStatusCtrl;

	public override void BindComponent()
	{
		base.BindComponent();
		m_maskStatusCtrl = bind.GetComponent<LStatusCtrl>("maskStatusCtrl");
		m_activeMaskBg = new GameObjectBinderWrapBool("active_maskBg", bind);
		m_activeMaskLogo = new GameObjectBinderWrapBool("active_maskLogo", bind);
		m_activeMaskLock = new GameObjectBinderWrapBool("active_maskLock", bind);
	}

	public override void Created()
	{
	}

	public void SetActive(bool active)
	{
		m_maskStatusCtrl.Bind(bind);
		m_maskStatusCtrl.ChangeStatus(active ? 1 : 0);
	}
}
