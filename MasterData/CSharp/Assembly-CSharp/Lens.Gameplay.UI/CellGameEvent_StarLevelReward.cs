using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellGameEvent_StarLevelReward : UIModule
{
	protected const string GO_SHOW = "go_show";

	protected const string TXT_LEVEL = "txt_level";

	protected const string TXT_RECEIVE_LEVEL = "txt_receive_level";

	protected const string TXT_FINISH_LEVEL = "txt_finish_level";

	protected const string GO_REWARD = "go_reward";

	protected const string GO_PROCESS = "go_process";

	protected const string GO_RECEIVE = "go_receive";

	protected const string GO_FINISH = "go_finish";

	protected const string ON_CLICK_REWARD = "onClick_Reward";

	protected const string ON_CLICK_GAMEPAD = "onClick_Gamepad";

	protected const string GAMEPAD_CROSS_ICON_ROOT = "go_vts_gamepad_cross_icon_root";

	protected const string GO_BTN_GAMEPAD = "go_vts_btn_gamepad";

	protected GameObjectBinderWrapBool m_goShow;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtReceiveLevel;

	protected LTextMeshProUGUIBinderWrap<string> m_txtFinishLevel;

	protected GameObjectBinderWrapBool m_goReward;

	protected GameObjectBinderWrapBool m_goProcess;

	protected GameObjectBinderWrapBool m_goReceive;

	protected GameObjectBinderWrapBool m_goFinish;

	protected LButtonBinderWrap<UnityAction> m_onClickReward;

	protected LButtonBinderWrap<UnityAction> m_onClickGamepad;

	protected GameObjectBinderWrapBool m_gamepadCrossIconRoot;

	protected GameObjectBinderWrapBool m_goGamepadBtn;

	protected const string CELL_ICON_REWARD = "cellIcon_reward";

	protected const string ANIMATOR_CELL = "anim_cell";

	protected LTableView m_cellIconReward;

	protected Animator m_animatorCell;

	private List<RewardData> m_rewardData;

	private GameEventRewardState m_eventReawardState;

	private TableComponent<CellIconBag> m_cellBasicItems;

	private uint[] m_canRewardIdList;

	private bool m_isGetReward;

	private Dictionary<int, CellIconBag> m_itemDic;

	private ActivityRewardState m_lastRewardState;

	private Action<int> m_onClickRewardCallBack;

	private bool isWaitPlayRewardAnim;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellIconReward = bind.GetComponent<LTableView>("cellIcon_reward");
		m_animatorCell = bind.GetComponent<Animator>("anim_cell");
		m_goShow = new GameObjectBinderWrapBool("go_show", bind);
		m_txtLevel = new LTextMeshProUGUIBinderWrap<string>("txt_level", bind);
		m_txtReceiveLevel = new LTextMeshProUGUIBinderWrap<string>("txt_receive_level", bind);
		m_txtFinishLevel = new LTextMeshProUGUIBinderWrap<string>("txt_finish_level", bind);
		m_goReward = new GameObjectBinderWrapBool("go_reward", bind);
		m_goProcess = new GameObjectBinderWrapBool("go_process", bind);
		m_goReceive = new GameObjectBinderWrapBool("go_receive", bind);
		m_goFinish = new GameObjectBinderWrapBool("go_finish", bind);
		m_onClickReward = new LButtonBinderWrap<UnityAction>("onClick_Reward", bind);
		m_onClickGamepad = new LButtonBinderWrap<UnityAction>("onClick_Gamepad", bind);
		m_gamepadCrossIconRoot = new GameObjectBinderWrapBool("go_vts_gamepad_cross_icon_root", bind);
		m_goGamepadBtn = new GameObjectBinderWrapBool("go_vts_btn_gamepad", bind);
	}

	private void RegistEvent()
	{
		m_cellBasicItems = AddComponent<TableComponent<CellIconBag>>();
		LTableView cellIconReward = m_cellIconReward;
		cellIconReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(cellIconReward.cellOnUseDelegate, new CellOnUseDelegate(OnRewardListAdd));
		m_onClickReward.Add = onClick_Reward;
	}

	private void UnregistEvent()
	{
		LTableView cellIconReward = m_cellIconReward;
		cellIconReward.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(cellIconReward.cellOnUseDelegate, new CellOnUseDelegate(OnRewardListAdd));
		m_onClickReward.Remove = onClick_Reward;
	}

	public override void Created()
	{
		m_itemDic = new Dictionary<int, CellIconBag>();
		RegistEvent();
		m_onClickGamepad.Add = onClick_Gamepad;
		LButton obj = m_onClickGamepad.bindData.obj as LButton;
		obj.onSelected.AddListener(OnSelectGamepad);
		obj.onDeselected.AddListener(OnDeselectGamepad);
		m_goGamepadBtn.Value = InputManager.IsEnableGamePad;
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnClose()
	{
		m_itemDic.Clear();
		UnregistEvent();
		base.OnClose();
		m_onClickGamepad.Remove = onClick_Gamepad;
		LButton obj = m_onClickGamepad.bindData.obj as LButton;
		obj.onSelected.RemoveListener(OnSelectGamepad);
		obj.onDeselected.RemoveListener(OnDeselectGamepad);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public void SetData(GameEventRewardState rewardState, Action<int> onClickReward)
	{
		m_onClickRewardCallBack = onClickReward;
		OnRefreshUI(rewardState, isRefresh: false);
		TDGameEventsReward data = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(m_eventReawardState.reward_id);
		if (!(data == null))
		{
			m_rewardData = DataUtil.ParseRewardConfig(data.rewardShow);
			int para = data.para;
			m_txtLevel.Value = para.ToString();
			m_txtReceiveLevel.Value = para.ToString();
			m_txtFinishLevel.Value = para.ToString();
			RefreshRewardList();
		}
	}

	public void OnRefreshUI(GameEventRewardState rewardState, bool isRefresh)
	{
		if (isRefresh)
		{
			if (isWaitPlayRewardAnim || (m_lastRewardState == ActivityRewardState.ArsFinish && rewardState.reward_state == ActivityRewardState.ArsRewarded))
			{
				isWaitPlayRewardAnim = true;
			}
		}
		else
		{
			isWaitPlayRewardAnim = false;
		}
		m_eventReawardState = rewardState;
		m_lastRewardState = rewardState.reward_state;
		m_isGetReward = false;
		if (m_lastRewardState == ActivityRewardState.ArsRewarded)
		{
			m_isGetReward = true;
		}
		if (!isWaitPlayRewardAnim)
		{
			foreach (KeyValuePair<int, CellIconBag> item in m_itemDic)
			{
				item.Value.SetReceiveActive(m_isGetReward);
			}
			RefreshBg(m_eventReawardState.reward_state);
			m_goReward.Value = m_eventReawardState.reward_state == ActivityRewardState.ArsFinish;
		}
		m_gamepadCrossIconRoot.Value = m_eventReawardState.reward_state == ActivityRewardState.ArsFinish;
	}

	private void RefreshRewardList()
	{
		m_cellIconReward.totalCount = m_rewardData.Count;
		m_cellIconReward.ReloadData();
	}

	private void RefreshBg(ActivityRewardState state)
	{
		switch (state)
		{
		case ActivityRewardState.ArsNone:
			m_animatorCell.SetBool("process", value: true);
			m_animatorCell.SetBool("receive", value: false);
			m_animatorCell.SetBool("finish", value: false);
			m_animatorCell.Play("process");
			break;
		case ActivityRewardState.ArsRewarded:
			m_animatorCell.SetBool("process", value: false);
			m_animatorCell.SetBool("receive", value: false);
			m_animatorCell.SetBool("finish", value: true);
			m_animatorCell.Play("finish");
			break;
		default:
			m_animatorCell.SetBool("process", value: false);
			m_animatorCell.SetBool("receive", value: true);
			m_animatorCell.SetBool("finish", value: false);
			m_animatorCell.Play("receive");
			break;
		}
		m_animatorCell.SetBool("finish_in", value: false);
	}

	public void HideInitShow()
	{
		m_goShow.Value = false;
	}

	public void PlayShowAnim()
	{
		m_goShow.Value = true;
		switch (m_eventReawardState.reward_state)
		{
		case ActivityRewardState.ArsNone:
			m_animatorCell.SetBool("process", value: true);
			m_animatorCell.SetBool("receive", value: false);
			m_animatorCell.SetBool("finish", value: false);
			m_animatorCell.Play("process", 0, 0f);
			break;
		case ActivityRewardState.ArsRewarded:
			m_animatorCell.SetBool("process", value: false);
			m_animatorCell.SetBool("receive", value: false);
			m_animatorCell.SetBool("finish", value: true);
			m_animatorCell.Play("finish", 0, 0f);
			break;
		default:
			m_animatorCell.SetBool("process", value: false);
			m_animatorCell.SetBool("receive", value: true);
			m_animatorCell.SetBool("finish", value: false);
			m_animatorCell.Play("receive", 0, 0f);
			break;
		}
		m_animatorCell.SetBool("finish_in", value: false);
	}

	public void OnDoRewardFinishIn()
	{
		if (isWaitPlayRewardAnim)
		{
			foreach (KeyValuePair<int, CellIconBag> item in m_itemDic)
			{
				item.Value.SetReceiveActive(m_isGetReward);
			}
			m_goReward.Value = m_eventReawardState.reward_state == ActivityRewardState.ArsFinish;
			m_animatorCell.SetBool("finish_in", value: true);
			m_animatorCell.Play("finish_in");
		}
		isWaitPlayRewardAnim = false;
	}

	private void OnRewardListAdd(LTableViewCell cell, bool isStart, bool isReload)
	{
		int id = cell.id;
		CellIconBag cellIconBag = m_cellBasicItems.Spawn(cell.gameObject, id);
		if (m_rewardData != null && id >= 0 && id < m_rewardData.Count)
		{
			cellIconBag.SetGeneralContent(m_rewardData.get_Item(id).itemType, m_rewardData.get_Item(id).itemId, m_rewardData.get_Item(id).itemNum);
			cellIconBag.SetReceiveActive(m_isGetReward);
			m_itemDic.set_Item(id, cellIconBag);
		}
	}

	private void onClick_Reward()
	{
		m_onClickRewardCallBack?.Invoke(m_eventReawardState.reward_group_id);
	}

	private void onClick_Gamepad()
	{
		if (m_eventReawardState.reward_state != ActivityRewardState.ArsNone && m_eventReawardState.reward_state != ActivityRewardState.ArsRewarded)
		{
			onClick_Reward();
		}
	}

	private void OnSelectGamepad()
	{
		if (inputActionBinding != null)
		{
			inputActionBinding.enabled = true;
		}
		if (navigationBinding != null)
		{
			navigationBinding.enabled = true;
		}
		_ = m_eventReawardState.reward_state;
	}

	private void OnDeselectGamepad()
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

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		m_goGamepadBtn.Value = InputManager.IsEnableGamePad;
	}
}
