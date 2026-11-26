using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellActivityCondition : UIModule
{
	protected const string TXT_LOCK_DESC = "txt_lockDesc";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string ACTIVE_UNLOCK = "active_unlock";

	protected const string TXT_UNLOCK_DESC = "txt_unlockDesc";

	protected const string ON_CLICK_CELL = "on_click_cell";

	protected LTextMeshProUGUIBinderWrap<string> m_txtLockDesc;

	protected GameObjectBinderWrapBool m_activeLock;

	protected GameObjectBinderWrapBool m_activeUnLock;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnLockDesc;

	protected LButtonBinderWrap<UnityAction> m_onClickCell;

	private int m_lockJumpId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtLockDesc = new LTextMeshProUGUIBinderWrap<string>("txt_lockDesc", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_activeUnLock = new GameObjectBinderWrapBool("active_unlock", bind);
		m_txtUnLockDesc = new LTextMeshProUGUIBinderWrap<string>("txt_unlockDesc", bind);
		m_onClickCell = new LButtonBinderWrap<UnityAction>("on_click_cell", bind);
	}

	public override void Created()
	{
		m_onClickCell.Add = OnClickCell;
	}

	public override void OnClose()
	{
		m_onClickCell.Remove = OnClickCell;
	}

	public void OnRefreshData(List<int> condition, int lockJumpId)
	{
		m_lockJumpId = lockJumpId;
		int condId = AzurWorld.ConditionMgr.CreateCond(condition, null);
		string value = AzurWorld.ConditionMgr.GetCond(condId).ShowMsg();
		bool flag = !AzurWorld.ConditionMgr.CheckCond(condition);
		if (flag)
		{
			m_txtLockDesc.Value = value;
		}
		else
		{
			m_txtUnLockDesc.Value = value;
		}
		m_activeLock.Value = flag;
		m_activeUnLock.Value = !flag;
	}

	private void OnClickCell()
	{
		if (m_lockJumpId > 0)
		{
			AzurWorld.JumpMgr.JumpToCs(m_lockJumpId);
		}
	}
}
