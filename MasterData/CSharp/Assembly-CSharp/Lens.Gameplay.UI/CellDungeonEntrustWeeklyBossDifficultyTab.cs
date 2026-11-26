using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellDungeonEntrustWeeklyBossDifficultyTab : UIModule
{
	protected const string TXT_UNSELECT_NAME = "txt_unselect_name";

	protected const string ACTIVE_SELECT = "active_select";

	protected const string TXT_SELECT_NAME = "txt_select_name";

	protected const string ON_CLICK_LOCK = "on_click_lock";

	protected const string ON_CLICK = "on_click";

	protected const string GO_LOCK = "go_lock";

	protected const string GO_UNSELECT = "go_unselect";

	protected const string GO_LINE = "go_line";

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnselectName;

	protected GameObjectBinderWrapBool m_activeSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectName;

	protected LButtonBinderWrap<UnityAction> m_onClickLock;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_goLock;

	protected GameObjectBinderWrapBool m_goUnselect;

	protected GameObjectBinderWrapBool m_goLine;

	protected const string BTN_ITEM = "btn_item";

	protected const string BTN_LOCK = "btn_lock";

	protected const string REDDOT = "reddot";

	protected LButton m_btnItem;

	protected LButton m_btnLock;

	protected RectTransform m_reddot;

	private int m_index;

	private TDDungeonWeekly m_config;

	private Action<int> m_onSelect;

	private bool m_selected;

	private int m_lockedCondId;

	private bool m_condDirty;

	private string m_reddotName = "";

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnItem = bind.GetComponent<LButton>("btn_item");
		m_btnLock = bind.GetComponent<LButton>("btn_lock");
		m_reddot = bind.GetComponent<RectTransform>("reddot");
		m_txtUnselectName = new LTextMeshProUGUIBinderWrap<string>("txt_unselect_name", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_txtSelectName = new LTextMeshProUGUIBinderWrap<string>("txt_select_name", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("on_click_lock", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("on_click", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_goUnselect = new GameObjectBinderWrapBool("go_unselect", bind);
		m_goLine = new GameObjectBinderWrapBool("go_line", bind);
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
		AzurWorld.RedDotMgr.UnBindRedDotRenderer(m_reddotName);
		_FreeLockCond();
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_condDirty)
		{
			_RefreshLockState();
			m_condDirty = false;
		}
	}

	public void Refresh(int index, TDDungeonWeekly config, Action<int> onSelect, bool showLine)
	{
		if (!(config == null))
		{
			m_index = index;
			m_config = config;
			m_onSelect = onSelect;
			m_goLine.Value = showLine;
			_RefreshLockState(forceRefresh: true);
			_RefreshConfigContent();
			_RefreshRedDot();
		}
	}

	public void Select(bool select)
	{
		m_selected = select;
		m_activeSelect.Value = select;
	}

	private void _RefreshLockState(bool forceRefresh = false)
	{
		if (m_config == null || (m_lockedCondId > 0 && !AzurWorld.ConditionMgr.GetCond(m_lockedCondId).CheckCond() && !forceRefresh))
		{
			return;
		}
		_FreeLockCond();
		List<List<int>> unlockCondition = m_config.GetUnlockCondition();
		for (int i = 0; i < unlockCondition.Count; i++)
		{
			if (!AzurWorld.ConditionMgr.CheckCond(unlockCondition.get_Item(i)))
			{
				m_lockedCondId = AzurWorld.ConditionMgr.CreateCond(unlockCondition.get_Item(i), _OnCondChange);
				m_goLock.Value = true;
				m_goUnselect.Value = false;
				return;
			}
		}
		m_lockedCondId = 0;
		m_goLock.Value = false;
		m_goUnselect.Value = true;
	}

	private void _RefreshConfigContent()
	{
		string value = AzurWorld.DungeonEntrustManager.IntToRoman(m_config.difficulty);
		m_txtSelectName.Value = value;
		m_txtUnselectName.Value = value;
	}

	private void _RefreshRedDot()
	{
		m_reddotName = AzurWorld.DungeonEntrustManager.GetWeeklyRedDotName(m_config.id);
		AzurWorld.RedDotMgr.BindRedDotRenderer(m_reddotName, m_reddot.gameObject);
	}

	private void _FreeLockCond()
	{
		if (m_lockedCondId > 0)
		{
			AzurWorld.ConditionMgr.Free(m_lockedCondId);
			m_lockedCondId = 0;
		}
	}

	private void _OnClick()
	{
		if (!m_selected)
		{
			m_onSelect?.Invoke(m_index);
		}
	}

	private void _OnClickLock()
	{
		if (!(m_config == null) && m_lockedCondId > 0)
		{
			AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", AzurWorld.ConditionMgr.GetCond(m_lockedCondId)?.ShowMsg(), isChangeSceneClear: true);
		}
	}

	private void _OnCondChange(int condId)
	{
		if (condId == m_lockedCondId && AzurWorld.ConditionMgr.GetCond(condId).CheckCond())
		{
			AzurWorld.ConditionMgr.Free(condId);
			m_lockedCondId = 0;
			if (bShow)
			{
				_RefreshLockState();
			}
			else
			{
				m_condDirty = true;
			}
		}
	}

	public bool GetIsLocked()
	{
		return m_goLock.Value;
	}

	public int GetIndex()
	{
		return m_index;
	}

	public void PerformClick()
	{
		if (m_goLock.Value)
		{
			m_btnLock?.PerformClick();
		}
		else
		{
			m_btnItem?.PerformClick();
		}
	}
}
