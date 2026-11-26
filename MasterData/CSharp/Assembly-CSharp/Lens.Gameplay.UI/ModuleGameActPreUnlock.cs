using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleGameActPreUnlock : UIModule
{
	protected const string ON_CLICK_PRE_UNLOCK = "on_click_preUnlock";

	protected const string ON_CLICK_PRE_UNLOCK_HELP = "on_click_preUnlock_help";

	protected LButtonBinderWrap<UnityAction> m_onClickPreUnlock;

	protected LButtonBinderWrap<UnityAction> m_onClickPreUnlockHelp;

	protected int m_actId;

	protected bool m_isUnlcok;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClickPreUnlock = new LButtonBinderWrap<UnityAction>("on_click_preUnlock", bind);
		m_onClickPreUnlockHelp = new LButtonBinderWrap<UnityAction>("on_click_preUnlock_help", bind);
	}

	public override void Created()
	{
		m_onClickPreUnlock.Add = OnClickPreUnlock;
		m_onClickPreUnlockHelp.Add = OnClickPreUnlockHelp;
	}

	public override void OnClose()
	{
		m_onClickPreUnlock.Remove = OnClickPreUnlock;
		m_onClickPreUnlockHelp.Remove = OnClickPreUnlockHelp;
		base.OnClose();
	}

	public void OnRefreshData(int actId)
	{
		m_actId = actId;
	}

	private void OnClickPreUnlock()
	{
		UIManager.Open<PagePreUnlockConfirm>(new PagePreUnlockConfirmParams
		{
			activityId = m_actId
		});
	}

	private void OnClickPreUnlockHelp()
	{
		UIManager.Open<PagePreUnlockRule>(new PagePreUnlockConfirmParams
		{
			activityId = m_actId
		});
	}
}
