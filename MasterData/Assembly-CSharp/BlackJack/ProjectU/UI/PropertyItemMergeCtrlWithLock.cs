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

	public void SetLock(bool _1)
	{
		mbLock = _1;
		m_locstate.SetToUIStateExtra(_1 ? "Lock" : "Unlock");
	}

	public void ShowLock(bool _1)
	{
		if (!_1)
		{
			SetLock(_1: false);
		}
		m_btnLock.gameObject.SetActiveSafely(_1);
	}

	public void OnLockSwitch()
	{
		if (onLockSwitch != null)
		{
			onLockSwitch(this);
		}
	}
}
