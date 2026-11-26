using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMultipleTeamDiffItem : UIModule
{
	private const string ON_CLICK = "on_click";

	private const string ACTIVE_SELECT = "active_select";

	private const string ACTIVE_LOCK = "active_lock";

	private const string ON_CLICK_LOCK = "on_click_lock";

	private const string ACTIVE_UNSELECT = "active_unselect";

	private const string TEXT_UNSELECT_NAME = "text_unselect_name";

	private const string TEXT_SELECT_NAME = "text_select_name";

	private LButtonBinderWrap<UnityAction> m_onClick;

	private GameObjectBinderWrapBool m_activeSelect;

	private GameObjectBinderWrapBool m_activeLock;

	private LButtonBinderWrap<UnityAction> m_onClickLock;

	private GameObjectBinderWrapBool m_activeUnselect;

	private LTextMeshProUGUIBinderWrap<string> m_textUnselectName;

	private LTextMeshProUGUIBinderWrap<string> m_textSelectName;

	private CellMultipleTeamDiffItemParam m_param;

	private Action<int> m_onSelect;

	private bool m_selected;

	private int m_condId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_onClick = new LButtonBinderWrap<UnityAction>("on_click", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("on_click_lock", bind);
		m_activeUnselect = new GameObjectBinderWrapBool("active_unselect", bind);
		m_textUnselectName = new LTextMeshProUGUIBinderWrap<string>("text_unselect_name", bind);
		m_textSelectName = new LTextMeshProUGUIBinderWrap<string>("text_select_name", bind);
	}

	public override void Created()
	{
		m_onClick.Add = _OnClick;
		m_onClickLock.Add = _OnClickLock;
	}

	public override void OnClose()
	{
		m_onClick.Remove = _OnClick;
		m_onClickLock.Remove = _OnClickLock;
		_TryFreeCond();
		base.OnClose();
	}

	public void Refresh(CellMultipleTeamDiffItemParam param, Action<int> onSelect)
	{
		if (param != null)
		{
			m_param = param;
			m_onSelect = onSelect;
			m_textUnselectName.Value = m_param.diffStr;
			m_textSelectName.Value = m_param.diffStr;
			_RefreshLockState();
		}
	}

	public void SetSelect(bool selected)
	{
		if (m_condId <= 0)
		{
			m_selected = selected;
			m_activeSelect.Value = selected;
			m_activeUnselect.Value = !selected;
		}
	}

	private void _RefreshLockState()
	{
		_TryFreeCond();
		for (int i = 0; i < m_param.unlockCondition.Count; i++)
		{
			if (!AzurWorld.ConditionMgr.CheckCond(m_param.unlockCondition.get_Item(i)))
			{
				m_condId = AzurWorld.ConditionMgr.CreateCond(m_param.unlockCondition.get_Item(i), null);
				m_activeLock.Value = true;
				m_activeSelect.Value = false;
				m_activeUnselect.Value = true;
				return;
			}
		}
		m_activeLock.Value = false;
	}

	private void _TryFreeCond()
	{
		if (m_condId > 0)
		{
			AzurWorld.ConditionMgr.Free(m_condId);
			m_condId = 0;
		}
	}

	private void _OnClick()
	{
		if (!m_selected && m_condId <= 0 && m_param != null)
		{
			m_onSelect?.Invoke(m_param.index);
		}
	}

	private void _OnClickLock()
	{
		if (m_condId > 0)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", AzurWorld.ConditionMgr.GetCond(m_condId)?.ShowMsg(), isChangeSceneClear: true);
		}
	}
}
