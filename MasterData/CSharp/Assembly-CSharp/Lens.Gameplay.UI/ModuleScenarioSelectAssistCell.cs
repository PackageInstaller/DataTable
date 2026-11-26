using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleScenarioSelectAssistCell : UIModule
{
	public enum AssistCellState
	{
		None,
		Default,
		Quit,
		Enter,
		Locked,
		DisplayOnly
	}

	protected const string TXT_ATTR_1 = "txt_attr_1";

	protected const string TXT_ATTR_2 = "txt_attr_2";

	protected const string GO_ENTER = "go_enter";

	protected const string GO_QUIT = "go_quit";

	protected const string BTN_ENTER = "btn_enter";

	protected const string BTN_QUIT = "btn_quit";

	protected const string GO_LOCK = "go_lock";

	protected const string HEAD = "head";

	protected const string TXT_NAME = "txt_name";

	protected const string GO_CONTENT = "go_content";

	protected const string GO_BTN = "go_btn";

	protected const string TXT_LOCK_DESC = "txt_lock_desc";

	protected const string GO_ATTR_2 = "go_attr_2";

	protected LTextMeshProUGUIBinderWrap<string> m_txtAttr1;

	protected LTextMeshProUGUIBinderWrap<string> m_txtAttr2;

	protected GameObjectBinderWrapBool m_goEnter;

	protected GameObjectBinderWrapBool m_goQuit;

	protected LButtonBinderWrap<UnityAction> m_btnEnter;

	protected LButtonBinderWrap<UnityAction> m_btnQuit;

	protected GameObjectBinderWrapBool m_goLock;

	protected UIBindingBinderWrap<ModuleScenarioSelectAssistHead> m_head;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected GameObjectBinderWrapBool m_goContent;

	protected GameObjectBinderWrapBool m_goBtn;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLockDesc;

	protected GameObjectBinderWrapBool m_goAttr2;

	private int m_heroId;

	private Action<int> m_enterAction;

	private Action<int> m_quitAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtAttr1 = new LTextMeshProUGUIBinderWrap<string>("txt_attr_1", bind);
		m_txtAttr2 = new LTextMeshProUGUIBinderWrap<string>("txt_attr_2", bind);
		m_goEnter = new GameObjectBinderWrapBool("go_enter", bind);
		m_goQuit = new GameObjectBinderWrapBool("go_quit", bind);
		m_btnEnter = new LButtonBinderWrap<UnityAction>("btn_enter", bind);
		m_btnQuit = new LButtonBinderWrap<UnityAction>("btn_quit", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_head = new UIBindingBinderWrap<ModuleScenarioSelectAssistHead>("head", bind, this);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_goContent = new GameObjectBinderWrapBool("go_content", bind);
		m_goBtn = new GameObjectBinderWrapBool("go_btn", bind);
		m_txtLockDesc = new LTextMeshProUGUIBinderWrap<string>("txt_lock_desc", bind);
		m_goAttr2 = new GameObjectBinderWrapBool("go_attr_2", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_head.Dispose();
	}

	public override void Created()
	{
		m_btnEnter.Add = OnEnterCall;
		m_btnQuit.Add = OnQuitCall;
		m_goAttr2.Value = false;
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Destroy()
	{
		m_enterAction = null;
		m_quitAction = null;
		m_btnEnter.Remove = OnEnterCall;
		m_btnQuit.Remove = OnQuitCall;
		base.Destroy();
	}

	public void RefreshAssistInfo(string attr1, string attr2, int assistId, AssistCellState state)
	{
		RefreshAssistInfo(attr1, attr2, assistId, state, showBondProgress: false);
	}

	public void RefreshAssistInfo(string attr1, string attr2, int assistId, AssistCellState state, bool showBondProgress)
	{
		m_heroId = assistId;
		int level = 0;
		if (AzurWorld.scenarioManager.RuntimeData.assistCharData.TryGetValue(assistId, out var value))
		{
			level = value.level;
		}
		TDGameEventsCulAssistlevel data = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(m_heroId, level);
		if (data != null)
		{
			m_txtAttr1.Value = data.desc.value;
		}
		TDGameEventsCulAssist data2 = TDBaseTable<TDGameEventsCulAssistTable, TDGameEventsCulAssist, int>.GetData(assistId);
		if (data2 != null)
		{
			m_txtLockDesc.Value = data2.unlockdesc.value;
		}
		RefreshState(state);
		SetHead(assistId, state, showBondProgress);
		RefreshName(assistId, level);
	}

	public void SetState(AssistCellState state)
	{
		RefreshState(state);
	}

	public void SetAllAction(Action<int> enterAction, Action<int> quitAction)
	{
		m_enterAction = null;
		m_quitAction = null;
		m_enterAction = enterAction;
		m_quitAction = quitAction;
	}

	public int GetAssistId()
	{
		return m_heroId;
	}

	private void RefreshState(AssistCellState state)
	{
		switch (state)
		{
		case AssistCellState.Locked:
			SetLockState(isShow: true);
			SetEnterState(isShow: false);
			SetQuitState(isShow: false);
			SetBtnState(isShow: false);
			SetAttrState(isShow: false);
			break;
		case AssistCellState.Enter:
			SetLockState(isShow: false);
			SetEnterState(isShow: true);
			SetQuitState(isShow: false);
			SetAttrState(isShow: true);
			SetBtnState(isShow: true);
			break;
		case AssistCellState.Quit:
			SetLockState(isShow: false);
			SetEnterState(isShow: false);
			SetQuitState(isShow: true);
			SetAttrState(isShow: true);
			SetBtnState(isShow: true);
			break;
		case AssistCellState.Default:
		case AssistCellState.DisplayOnly:
			SetLockState(isShow: false);
			SetEnterState(isShow: false);
			SetQuitState(isShow: false);
			SetAttrState(isShow: true);
			SetBtnState(isShow: false);
			break;
		}
	}

	private void RefreshName(int assistId, int level)
	{
		TDGameEventsCulAssistlevel data = TDBaseTable<TDGameEventsCulAssistlevelTable, TDGameEventsCulAssistlevel, int>.GetInstance().GetData(assistId, level);
		if (data != null)
		{
			SetName(data.name.value);
		}
	}

	private void RefreshAttr(string attr1, string attr2)
	{
		if (!string.IsNullOrEmpty(attr1))
		{
			m_txtAttr1.Value = attr1;
		}
		if (!string.IsNullOrEmpty(attr2))
		{
			m_txtAttr2.Value = attr2;
		}
	}

	private void SetEnterState(bool isShow)
	{
		m_goEnter.Value = isShow;
	}

	private void SetQuitState(bool isShow)
	{
		m_goQuit.Value = isShow;
	}

	private void SetLockState(bool isShow)
	{
		m_goLock.Value = isShow;
	}

	private void SetHead(int heroId, AssistCellState state, bool showBondProgress)
	{
		m_head.Value?.RefreshIcon(heroId, state, showBondProgress);
	}

	private void SetName(string name)
	{
		m_txtName.Value = name;
	}

	private void SetBtnState(bool isShow)
	{
		m_goBtn.Value = isShow;
	}

	private void SetAttrState(bool isShow)
	{
		m_goContent.Value = isShow;
	}

	private void OnEnterCall()
	{
		m_enterAction?.Invoke(m_heroId);
	}

	private void OnQuitCall()
	{
		m_quitAction?.Invoke(m_heroId);
	}

	private void OnSelected()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.enabled = true;
		}
		if (navigationBinding != null)
		{
			navigationBinding.enabled = true;
		}
	}

	private void OnDeselected()
	{
		if (!UIPageAreaStateMachine.instance.isPushing)
		{
			if (inputActionBinding != null)
			{
				inputActionBinding.enabled = false;
			}
			if (navigationBinding != null)
			{
				navigationBinding.enabled = false;
			}
		}
	}
}
