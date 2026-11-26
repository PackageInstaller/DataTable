using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellProductAccessoryDifficulty : UIModule
{
	protected const string ACTIVE_SELECT = "active_select";

	protected const string TXT_DIFFICULTY = "txt_difficulty";

	protected const string ACTIVE_LOCK = "active_lock";

	protected const string BTN_CLICK = "btn_click";

	protected const string TXT_NUM = "txt_Num";

	protected const string ACTIVE_LINE = "active_line";

	protected const string TXT_NUM_NORMAL = "txt_Num_normal";

	protected const string TXT_NUM_LOCK = "txt_Num_lock";

	protected GameObjectBinderWrapBool m_activeSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtDifficulty;

	protected GameObjectBinderWrapBool m_activeLock;

	protected LButtonBinderWrap<UnityAction> m_btnClick;

	protected LTextMeshProUGUIBinderWrapInt m_txtNum;

	protected GameObjectBinderWrapBool m_activeLine;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNumNormal;

	protected LTextMeshProUGUIBinderWrap<string> m_txtNumLock;

	protected const string TXT_NUM_STATUS_CTRL = "txtNumStatusCtrl";

	protected const string SELECT_ANIM = "select_anim";

	protected LStatusCtrl m_txtNumStatusCtrl;

	protected Animation m_selectAnim;

	private int m_difficulty;

	private bool m_isSelected;

	private bool m_isUnLock;

	public Action<int> OnClickCallback;

	private int m_animTimerId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtNumStatusCtrl = bind.GetComponent<LStatusCtrl>("txtNumStatusCtrl");
		m_selectAnim = bind.GetComponent<Animation>("select_anim");
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_txtDifficulty = new LTextMeshProUGUIBinderWrap<string>("txt_difficulty", bind);
		m_activeLock = new GameObjectBinderWrapBool("active_lock", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrapInt("txt_Num", bind);
		m_activeLine = new GameObjectBinderWrapBool("active_line", bind);
		m_txtNumNormal = new LTextMeshProUGUIBinderWrap<string>("txt_Num_normal", bind);
		m_txtNumLock = new LTextMeshProUGUIBinderWrap<string>("txt_Num_lock", bind);
	}

	public override void Created()
	{
		m_btnClick.Add = OnBtnClick;
	}

	public override void OnClose()
	{
		base.OnClose();
		OnClickCallback = null;
		if (m_animTimerId != 0)
		{
			TimerMgr.instance.Stop(m_animTimerId);
			m_animTimerId = 0;
		}
	}

	private void OnBtnClick()
	{
		if (OnClickCallback != null && m_difficulty > 0)
		{
			OnClickCallback(m_difficulty);
		}
	}

	public void SetCellData(int difficulty, bool isUnlock = false, bool isSelected = false, bool isLastIndex = false)
	{
		m_difficulty = difficulty;
		m_isUnLock = isUnlock;
		m_activeLine.Value = !isLastIndex;
		SetSelected(isSelected);
		RefreshModule();
	}

	private void RefreshNumState()
	{
		if (!(m_txtNumStatusCtrl == null))
		{
			m_txtNumStatusCtrl.ChangeStatus((int)GetECellState());
		}
	}

	private ECellState GetECellState()
	{
		if (!m_isUnLock)
		{
			return ECellState.Lock;
		}
		if (m_isSelected)
		{
			return ECellState.Select;
		}
		return ECellState.Normal;
	}

	private void RefreshModule()
	{
		if (bind != null)
		{
			string value = DataConst.Number2Roma.get_Item(m_difficulty);
			m_txtDifficulty.Value = value;
			m_txtNumLock.Value = value;
			m_txtNumNormal.Value = value;
			m_activeLock.Value = !m_isUnLock;
		}
	}

	public void SetSelected(bool isSelected)
	{
		m_isSelected = isSelected;
		if (bind == null)
		{
			return;
		}
		if (m_animTimerId > 0)
		{
			TimerMgr.instance.Stop(m_animTimerId, executeImmediately: true);
			m_animTimerId = 0;
		}
		if (m_activeSelect.Value && !isSelected)
		{
			m_selectAnim.Stop();
			m_selectAnim.Play("anim_ProductAccessoryDifficulty_out");
			m_animTimerId = TimerMgr.instance.Once((float t) =>
			{
				m_animTimerId = 0;
				if (bind != null)
				{
					m_activeSelect.Value = false;
				}
			}, 0.3f);
		}
		else
		{
			m_activeSelect.Value = isSelected;
		}
	}

	public int GetDifficulty()
	{
		return m_difficulty;
	}
}
