using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellDungeonEntrustWeeklyBossTab : UIModule
{
	protected const string TXT_UNSELECT_NAME = "txt_unselect_name";

	protected const string ACTIVE_SELECT = "active_select";

	protected const string TXT_SELECT_NAME = "txt_select_name";

	protected const string ON_CLICK_LOCK = "on_click_lock";

	protected const string ON_CLICK = "on_click";

	protected const string GO_COMPLETED = "go_completed";

	protected const string IMG_BG = "img_bg";

	protected LTextMeshProUGUIBinderWrap<string> m_txtUnselectName;

	protected GameObjectBinderWrapBool m_activeSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSelectName;

	protected LButtonBinderWrap<UnityAction> m_onClickLock;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_goCompleted;

	protected LImageBinderWrap<string> m_imgBg;

	protected const string BTN_ITEM = "btn_item";

	protected const string BTN_LOCK = "btn_lock";

	protected const string ANIM = "anim";

	protected const string REDDOT = "reddot";

	protected LButton m_btnItem;

	protected LButton m_btnLock;

	protected Animation m_anim;

	protected RectTransform m_reddot;

	private int m_index;

	private TDDungeonWeekly m_config;

	private Action<int> m_onSelect;

	private bool m_selected;

	private int m_lockedCondId;

	private bool m_condDirty;

	private string m_reddotName;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnItem = bind.GetComponent<LButton>("btn_item");
		m_btnLock = bind.GetComponent<LButton>("btn_lock");
		m_anim = bind.GetComponent<Animation>("anim");
		m_reddot = bind.GetComponent<RectTransform>("reddot");
		m_txtUnselectName = new LTextMeshProUGUIBinderWrap<string>("txt_unselect_name", bind);
		m_activeSelect = new GameObjectBinderWrapBool("active_select", bind);
		m_txtSelectName = new LTextMeshProUGUIBinderWrap<string>("txt_select_name", bind);
		m_onClickLock = new LButtonBinderWrap<UnityAction>("on_click_lock", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("on_click", bind);
		m_goCompleted = new GameObjectBinderWrapBool("go_completed", bind);
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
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
		base.OnClose();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (m_condDirty)
		{
			_RefreshCompleteState();
			m_condDirty = false;
		}
	}

	public void Refresh(int index, TDDungeonWeekly config, Action<int> onSelect)
	{
		if (!(config == null))
		{
			m_index = index;
			m_config = config;
			m_onSelect = onSelect;
			_RefreshCompleteState();
			_RefreshConfigContent();
			_RefreshRedDot();
		}
	}

	public void Select(bool select)
	{
		m_selected = select;
		m_activeSelect.Value = select;
		string text = "anim_cellBossTab_select";
		AnimationState animationState = m_anim.get_Item(text);
		if (animationState != null)
		{
			m_anim.Stop(text);
			animationState.time = 0f;
		}
		if (select)
		{
			m_anim.Play(text);
		}
	}

	private void _RefreshCompleteState()
	{
		m_goCompleted.Value = false;
	}

	private void _RefreshConfigContent()
	{
		string value = m_config.name.ToString();
		m_txtSelectName.Value = value;
		m_txtUnselectName.Value = value;
		m_imgBg.Value = m_config.weeklyicon[0];
	}

	private void _RefreshRedDot()
	{
		m_reddotName = string.Format("{0}_{1}", "WeeklyBossDifficultyUnlock", m_config.dungeongroup);
		AzurWorld.RedDotMgr.BindRedDotRenderer(m_reddotName, m_reddot.gameObject);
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

	public int GetIndex()
	{
		return m_index;
	}

	public void PerformClick()
	{
		if (m_btnLock != null && m_btnLock.gameObject.activeSelf)
		{
			m_btnLock.PerformClick();
		}
		else
		{
			m_btnItem?.PerformClick();
		}
	}
}
