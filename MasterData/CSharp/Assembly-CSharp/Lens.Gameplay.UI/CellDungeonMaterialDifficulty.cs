using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.DungeonEntrust;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellDungeonMaterialDifficulty : UIModule
{
	private const string ON_CLICK = "on_click";

	private const string TEXT_DIFFICULTY = "text_difficulty";

	private const string TEXT_SELECT_DIFFICULTY = "text_select_difficulty";

	private const string ACTIVE_SELECT = "active_select";

	private const string ACTIVE_LOCK = "active_lock";

	private const string ON_CLICK_LOCK = "on_click_lock";

	private const string IMG_TASK_TARGET = "img_task_target";

	private const string ACTIVE_TASK_TARGET = "active_task_target";

	private const string ACTIVE_UNSELECT = "active_unselect";

	private const string ACTIVE_LINE = "active_line";

	private LButtonBinderWrap<UnityAction> m_onClick;

	private LTextMeshProUGUIBinderWrap<string> m_textDifficulty;

	private LTextMeshProUGUIBinderWrap<string> m_textSelectDifficulty;

	private GameObjectBinderWrapBool m_activeSelect;

	private GameObjectBinderWrapBool m_activeLock;

	private LButtonBinderWrap<UnityAction> m_onClickLock;

	private LImageBinderWrap<string> m_imgTaskTarget;

	private GameObjectBinderWrapBool m_activeTaskTarget;

	private GameObjectBinderWrapBool m_activeUnselect;

	private GameObjectBinderWrapBool m_activeLine;

	private const string BTN_ITEM = "btn_item";

	private const string BTN_LOCK = "btn_lock";

	private const string TRAN_REDDOT = "tran_reddot";

	private LButton m_btnItem;

	private LButton m_btnLock;

	private RectTransform m_tranReddot;

	private Action<int> m_onSelect;

	private TDDungeonMaterial m_config;

	private TDDungeonWeekly m_weeklyConfig;

	private bool m_isWeekly;

	private int m_index;

	private bool m_selected;

	private bool m_unlockStateDirty;

	private int m_weeklyLockedCondId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnItem = bind.GetComponent<LButton>("btn_item");
		m_btnLock = bind.GetComponent<LButton>("btn_lock");
		m_tranReddot = bind.GetComponent<RectTransform>("tran_reddot");
		m_onClick = new LButtonBinderWrap<UnityAction>("on_click", bind);
		m_textDifficulty = new LTextMeshProUGUIBinderWrap<string>("text_difficulty", bind);
		m_textSelectDifficulty = new LTextMeshProUGUIBinderWrap<string>("text_select_difficulty", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("on_click_lock", bind);
		m_imgTaskTarget = new LImageBinderWrap<string>("img_task_target", bind);
		m_activeTaskTarget = new GameObjectBinderWrapBool("active_task_target", bind);
		m_activeUnselect = new GameObjectBinderWrapBool("active_unselect", bind);
		m_activeLine = new GameObjectBinderWrapBool("active_line", bind);
	}

	public override void Created()
	{
		m_onClick.Add = _OnClick;
		m_onClickLock.Add = _OnClickLock;
		AzurWorld.DungeonEntrustManager.RegisterEvent(EDungeonEntrustEvents.DungeonMaterialDiffUnlock, _OnDiffUnlock);
	}

	public override void OnClose()
	{
		m_onClick.Remove = _OnClick;
		m_onClickLock.Remove = _OnClickLock;
		AzurWorld.DungeonEntrustManager.UnregisterEvent(EDungeonEntrustEvents.DungeonMaterialDiffUnlock, _OnDiffUnlock);
		if (m_isWeekly)
		{
			_FreeWeeklyLockCond();
			if (m_weeklyConfig != null)
			{
				AzurWorld.RedDotMgr.UnBindRedDotRenderer(AzurWorld.DungeonEntrustManager.GetWeeklyRedDotName(m_weeklyConfig.id));
			}
		}
		else
		{
			_UnbindRedDot();
		}
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_unlockStateDirty)
		{
			if (m_isWeekly)
			{
				_RefreshWeeklyLockState();
			}
			else
			{
				_RefreshLockState();
			}
			m_unlockStateDirty = false;
		}
	}

	public void Refresh(int dungeonMaterialId, int index, Action<int> onSelect, bool bLast)
	{
		m_isWeekly = false;
		m_config = TDBaseTable<TDDungeonMaterialTable, TDDungeonMaterial, int>.GetData(dungeonMaterialId);
		if (!(m_config == null))
		{
			m_index = index;
			m_onSelect = onSelect;
			m_activeLine.Value = !bLast;
			TDDungeonMaterialDiff data = TDBaseTable<TDDungeonMaterialDiffTable, TDDungeonMaterialDiff, int>.GetData(m_config.diff);
			if (data != null)
			{
				m_textDifficulty.Value = data.name;
				m_textSelectDifficulty.Value = data.name;
			}
			if (_RefreshLockState())
			{
				_RefreshTaskTarget();
			}
			_BindRedDot();
		}
	}

	public void Refresh(int weeklyId, int index, Action<int> onSelect, bool bLast, bool isWeekly)
	{
		m_isWeekly = true;
		m_weeklyConfig = TDBaseTable<TDDungeonWeeklyTable, TDDungeonWeekly, int>.GetData(weeklyId);
		if (!(m_weeklyConfig == null))
		{
			m_index = index;
			m_onSelect = onSelect;
			m_activeLine.Value = !bLast;
			string value = AzurWorld.DungeonEntrustManager.IntToRoman(m_weeklyConfig.difficulty);
			m_textDifficulty.Value = value;
			m_textSelectDifficulty.Value = value;
			_RefreshWeeklyLockState();
			_BindWeeklyRedDot(weeklyId);
		}
	}

	private void _RefreshWeeklyLockState()
	{
		if (m_weeklyConfig == null)
		{
			return;
		}
		_FreeWeeklyLockCond();
		List<List<int>> unlockCondition = m_weeklyConfig.GetUnlockCondition();
		for (int i = 0; i < unlockCondition.Count; i++)
		{
			if (!AzurWorld.ConditionMgr.CheckCond(unlockCondition.get_Item(i)))
			{
				m_weeklyLockedCondId = AzurWorld.ConditionMgr.CreateCond(unlockCondition.get_Item(i), _OnWeeklyCondChange);
				m_activeLock.Value = true;
				m_activeUnselect.Value = false;
				return;
			}
		}
		m_weeklyLockedCondId = 0;
		m_activeLock.Value = false;
		m_activeUnselect.Value = true;
	}

	private void _FreeWeeklyLockCond()
	{
		if (m_weeklyLockedCondId > 0)
		{
			AzurWorld.ConditionMgr.Free(m_weeklyLockedCondId);
			m_weeklyLockedCondId = 0;
		}
	}

	private void _BindWeeklyRedDot(int weeklyId)
	{
		AzurWorld.RedDotMgr.BindRedDotRenderer(AzurWorld.DungeonEntrustManager.GetWeeklyRedDotName(weeklyId), m_tranReddot.gameObject);
	}

	private void _OnWeeklyCondChange(int condId)
	{
		if (condId == m_weeklyLockedCondId && AzurWorld.ConditionMgr.GetCond(condId).CheckCond())
		{
			AzurWorld.ConditionMgr.Free(condId);
			m_weeklyLockedCondId = 0;
			if (bShow)
			{
				_RefreshWeeklyLockState();
			}
			else
			{
				m_unlockStateDirty = true;
			}
		}
	}

	public void SetSelect(bool select)
	{
		m_selected = select;
		m_activeSelect.Value = select;
		if (select && !m_isWeekly)
		{
			AzurWorld.DungeonEntrustManager.OnCheckDungeonMaterial(m_config.id);
		}
	}

	public void PerformClick()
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

	private bool _RefreshLockState()
	{
		bool flag = AzurWorld.DungeonEntrustManager.IsDungeonMaterialCondComplete(m_config.id, EDungeonMaterialConditionType.DiffUnlock);
		m_activeLock.Value = !flag;
		m_activeUnselect.Value = flag;
		return flag;
	}

	private void _RefreshTaskTarget()
	{
		int taskTargetByDungeonMaterialId = PageDungeonMaterial.GetTaskTargetByDungeonMaterialId(m_config.id);
		if (taskTargetByDungeonMaterialId <= 0)
		{
			m_activeTaskTarget.Value = false;
			return;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskTargetByDungeonMaterialId);
		if (data != null)
		{
			TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(data.type);
			m_activeTaskTarget.Value = true;
			m_imgTaskTarget.Value = data2.mapIcon[0];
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
		if (m_isWeekly)
		{
			if (m_weeklyLockedCondId > 0)
			{
				AzurWorld.FlymsgManager.Enqueue("normalMsg_flyMsg", AzurWorld.ConditionMgr.GetCond(m_weeklyLockedCondId)?.ShowMsg());
			}
		}
		else if (!(m_config == null))
		{
			AzurWorld.DungeonEntrustManager.ShowDungeonMaterialConditionMsg(m_config.id, EDungeonMaterialConditionType.DiffUnlock);
		}
	}

	private void _OnDiffUnlock(EDungeonEntrustEvents type, VarList unlockDiff)
	{
		if (!(m_config == null) && m_config.id == unlockDiff.GetInt(0))
		{
			if (bShow)
			{
				_RefreshLockState();
			}
			else
			{
				m_unlockStateDirty = true;
			}
		}
	}

	private void _BindRedDot()
	{
		AzurWorld.RedDotMgr.BindRedDotRenderer(AzurWorld.DungeonEntrustManager.GetDungeonMaterialRedDotKey(m_config.id), m_tranReddot.gameObject);
	}

	private void _UnbindRedDot()
	{
		AzurWorld.RedDotMgr.UnBindRedDotRenderer(AzurWorld.DungeonEntrustManager.GetDungeonMaterialRedDotKey(m_config.id));
	}
}
