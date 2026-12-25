using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class PropertyItemMergeCtrlWithLock : PropertyItemMergeCtrl
{
	public Action<PropertyItemMergeCtrlWithLock> onLockSwitch;

	public bool mbLock;

	[AutoBind("./LockState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_locstate;

	[AutoBind("./LockState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnLock;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btnLock.AddClickListener(OnLockSwitch);
	}

	public void SetLock(bool p1)
	{
		mbLock = p1;
		m_locstate.SetToUIStateExtra(p1 ? "Lock" : "Unlock");
	}

	public void ShowLock(bool p1)
	{
		if (!p1)
		{
			SetLock(p1: false);
		}
		m_btnLock.gameObject.SetActiveSafely(p1);
	}

	public void OnLockSwitch()
	{
		if (onLockSwitch != null)
		{
			onLockSwitch(this);
		}
	}
}
