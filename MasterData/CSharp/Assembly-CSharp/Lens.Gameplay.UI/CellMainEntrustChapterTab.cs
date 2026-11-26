using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMainEntrustChapterTab : UIModule
{
	protected const string TXT_UNSELECT_NAME = "txt_unselect_name";

	protected const string ACTIVE_SELECT = "active_select";

	protected const string TXT_SELECT_NAME = "txt_select_name";

	protected const string ON_CLICK_LOCK = "on_click_lock";

	protected const string ON_CLICK = "on_click";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string ACTIVE_LINE = "active_line";

	protected const string TEXT_LOCK_NAME = "text_lock_name";

	protected const string ACTIVE_UNSELECT = "active_unselect";

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnselectName;

	protected GameObjectBinderWrapBool m_activeSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectName;

	protected LButtonBinderWrap<UnityAction> m_onClickLock;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_activeLock;

	protected GameObjectBinderWrapBool m_activeLine;

	protected LTextMeshProUGUIBinderWrap<string> m_textLockName;

	protected GameObjectBinderWrapBool m_activeUnselect;

	protected const string BTN_ITEM = "btn_item";

	protected const string BTN_LOCK = "btn_lock";

	protected const string REDDOT = "reddot";

	protected const string REDDOT_CHAPTER_UNLOCK = "reddot_chapterUnlock";

	protected const string TRAN_MODULE_REWARD_UP = "tran_moduleRewardUp";

	protected LButton m_btnItem;

	protected LButton m_btnLock;

	protected RectTransform m_reddot;

	protected RectTransform m_reddotChapterUnlock;

	protected UIBinding m_tranModuleRewardUp;

	private ModuleRewardUp m_moduleRewardUp;

	private int m_index;

	private TDDungeonEntrustGroup m_config;

	private Action<int> m_onSelect;

	private bool m_selected;

	private int m_lockedCondId;

	private bool m_condDirty;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnItem = bind.GetComponent<LButton>("btn_item");
		m_btnLock = bind.GetComponent<LButton>("btn_lock");
		m_reddot = bind.GetComponent<RectTransform>("reddot");
		m_reddotChapterUnlock = bind.GetComponent<RectTransform>("reddot_chapterUnlock");
		m_tranModuleRewardUp = bind.GetComponent<UIBinding>("tran_moduleRewardUp");
		m_txtUnselectName = new LTextMeshProUGUIBinderWrap<string>("txt_unselect_name", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_txtSelectName = new LTextMeshProUGUIBinderWrap<string>("txt_select_name", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("on_click_lock", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("on_click", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_activeLine = new GameObjectBinderWrapBool("active_line", bind);
		m_textLockName = new LTextMeshProUGUIBinderWrap<string>("text_lock_name", bind);
		m_activeUnselect = new GameObjectBinderWrapBool("active_unselect", bind);
	}

	public override void Created()
	{
		m_moduleRewardUp = AddModule<ModuleRewardUp, GameObject>(this, m_tranModuleRewardUp.gameObject);
		m_onClick.Add = _OnClick;
		m_onClickLock.Add = _OnClickLock;
	}

	public override void OnClose()
	{
		m_onClick.Remove = _OnClick;
		m_onClickLock.Remove = _OnClickLock;
		List<int> list = TDDungeonEntrustRewardTable.TryGetMainStoryGroupIdList();
		if (list != null && list.Count > 0)
		{
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(AzurWorld.DungeonEntrustManager.GetMainStoryEntranceTabRedName(m_config.id));
		}
		if (m_config != null)
		{
			string mainStoryChapterUnlockRedName = AzurWorld.DungeonEntrustManager.GetMainStoryChapterUnlockRedName(m_config.id);
			AzurWorld.RedDotMgr.UnBindRedDotRenderer(mainStoryChapterUnlockRedName);
		}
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

	public void Refresh(int index, TDDungeonEntrustGroup config, Action<int> onSelect, bool isLast)
	{
		if (!(config == null))
		{
			m_index = index;
			m_config = config;
			m_onSelect = onSelect;
			m_activeLine.Value = !isLast;
			m_moduleRewardUp?.SetMainStoryGroup(EGameEvent.DoubleDrop, m_config.id);
			_BindRedDot();
			_RefreshLockState();
			_RefreshConfigContent();
		}
	}

	private void _BindRedDot()
	{
		if (m_config != null)
		{
			string mainStoryChapterUnlockRedName = AzurWorld.DungeonEntrustManager.GetMainStoryChapterUnlockRedName(m_config.id);
			AzurWorld.RedDotMgr.BindRedDotRenderer(mainStoryChapterUnlockRedName, m_reddotChapterUnlock.gameObject);
		}
		List<int> list = TDDungeonEntrustRewardTable.TryGetMainStoryGroupIdList();
		if (list != null && list.Count > 0)
		{
			AzurWorld.RedDotMgr.BindRedDotRenderer(AzurWorld.DungeonEntrustManager.GetMainStoryEntranceTabRedName(m_config.id), m_reddot.gameObject);
		}
		else
		{
			m_reddot.SetActive(_active: false);
		}
	}

	public void Select(bool select)
	{
		m_selected = select;
		m_activeSelect.Value = select;
		m_activeUnselect.Value = !select;
		if (select)
		{
			string mainStoryChapterUnlockRedName = AzurWorld.DungeonEntrustManager.GetMainStoryChapterUnlockRedName(m_config.id);
			if (!string.IsNullOrEmpty(mainStoryChapterUnlockRedName))
			{
				AzurWorld.DungeonEntrustManager.SetLocalMainStoryGroupUnlock(m_config.id);
				AzurWorld.RedDotMgr.MarkDirty(mainStoryChapterUnlockRedName);
			}
		}
	}

	public void PerformClick()
	{
		if (InputManager.IsEnableGamePad)
		{
			if (m_activeLock.Value)
			{
				m_btnLock?.PerformClick();
			}
			else
			{
				m_btnItem?.PerformClick();
			}
		}
	}

	private void _RefreshLockState()
	{
		if (m_config == null || (m_lockedCondId > 0 && !AzurWorld.ConditionMgr.GetCond(m_lockedCondId).CheckCond()))
		{
			return;
		}
		_FreeLockCond();
		int count = m_config.unlock.Count;
		for (int i = 0; i < count; i++)
		{
			if (!AzurWorld.ConditionMgr.CheckCond(m_config.unlock.get_Item(i)))
			{
				m_lockedCondId = AzurWorld.ConditionMgr.CreateCond(m_config.unlock.get_Item(i), _OnCondChange);
				m_activeLock.Value = true;
				m_activeUnselect.Value = false;
				return;
			}
		}
		m_lockedCondId = 0;
		m_activeLock.Value = false;
	}

	private void _RefreshConfigContent()
	{
		string value = m_config.chpname.value + " " + m_config.name.value;
		m_txtSelectName.Value = value;
		m_txtUnselectName.Value = value;
		m_textLockName.Value = value;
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
}
