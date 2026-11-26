using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellGameActReDungeonTask : UIModule
{
	private const string IMG_BG = "img_bg";

	private const string IMG_BG_EFFECT = "img_bg_effect";

	private const string TXT_NUM = "txt_num";

	private const string TASK_DESCRIBE = "taskDescribe";

	private const string SHOW_RECEIVE_BTN = "show_receiveBtn";

	private const string SHOW_GOTO = "show_goto";

	private const string SHOW_FINISH = "show_finish";

	private const string BTN_TASK = "btn_task";

	protected const string GAMEPAD_CROSS_ICON_ROOT = "go_vts_gamepad_cross_icon_root";

	private LImageBinderWrap<string> m_imgBg;

	private LImageBinderWrap<string> m_imgBgEffect;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum;

	private LTextMeshProUGUIBinderWrap<string> m_txtTaskDescribe;

	private GameObjectBinderWrapBool m_activeReceiveBtn;

	private GameObjectBinderWrapBool m_activeGoto;

	private GameObjectBinderWrapBool m_activeFinish;

	private LButtonBinderWrap<UnityAction> m_btnTask;

	protected GameObjectBinderWrapBool m_gamepadCrossIconRoot;

	private const string REWARD_LIST = "rewardList";

	private const string STATE_CONTROLLER = "sta_ctr";

	private const string ANIMATION = "animation";

	private LList m_listReward;

	private LUIStateController m_uiStateController;

	private Animation m_animation;

	private TableComponent<CellIconBag> m_cellItem;

	private int m_index;

	private int m_taskId;

	private EGameActTaskState m_taskState;

	private int m_curProcess;

	private int m_maxProcess;

	private List<RewardData> m_rewardList;

	private EGameActTaskState m_preTaskState;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBg = new LImageBinderWrap<string>("img_bg", bind);
		m_imgBgEffect = new LImageBinderWrap<string>("img_bg_effect", bind);
		m_txtNum = new LTextMeshProUGUIBinderWrap<string>("txt_num", bind);
		m_txtTaskDescribe = new LTextMeshProUGUIBinderWrap<string>("taskDescribe", bind);
		m_activeReceiveBtn = new GameObjectBinderWrapBool("show_receiveBtn", bind);
		m_activeGoto = new GameObjectBinderWrapBool("show_goto", bind);
		m_activeFinish = new GameObjectBinderWrapBool("show_finish", bind);
		m_btnTask = new LButtonBinderWrap<UnityAction>("btn_task", bind);
		m_listReward = bind.GetComponent<LList>("rewardList");
		m_uiStateController = bind.GetComponent<LUIStateController>("sta_ctr");
		m_animation = bind.GetComponent<Animation>("animation");
		m_gamepadCrossIconRoot = new GameObjectBinderWrapBool("go_vts_gamepad_cross_icon_root", bind);
	}

	public override void Created()
	{
		m_cellItem = AddComponent<TableComponent<CellIconBag>>();
		LList listReward = m_listReward;
		listReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listReward.onAddHandler, new Action<GameObject, int, bool>(OnListAddCellReward));
		m_btnTask.Add = OnClickTask;
		LButton obj = m_btnTask.bindData.obj as LButton;
		obj.onSelected.AddListener(OnSelectGamepad);
		obj.onDeselected.AddListener(OnDeselectGamepad);
	}

	public override void OnClose()
	{
		LList listReward = m_listReward;
		listReward.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listReward.onAddHandler, new Action<GameObject, int, bool>(OnListAddCellReward));
		m_btnTask.Remove = OnClickTask;
		base.OnClose();
		LButton obj = m_btnTask.bindData.obj as LButton;
		obj.onSelected.RemoveListener(OnSelectGamepad);
		obj.onDeselected.RemoveListener(OnDeselectGamepad);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_animation.Play("anim_cellGameActReDungeonTask_show");
	}

	public void OnRefresh(int index, int taskId)
	{
		ResetAnimState();
		m_index = index;
		m_taskId = taskId;
		TDGameEventsReward data = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(taskId);
		GameActTaskData taskData = StoreManager.GetStore<GameActReDungeonStore>().GetTaskData(m_taskId);
		m_taskState = taskData.state;
		m_curProcess = taskData.process;
		m_maxProcess = data.para;
		m_txtTaskDescribe.Value = data.description.value;
		m_txtNum.Value = $"{m_curProcess}/{m_maxProcess}";
		m_rewardList = DataUtil.ParseRewardConfig(data.rewardShow);
		m_listReward.totalCount = m_rewardList.Count;
		m_listReward.ReloadData();
		if (m_taskState == EGameActTaskState.GetReward)
		{
			m_activeReceiveBtn.Value = false;
			m_activeGoto.Value = false;
			m_activeFinish.Value = true;
			m_imgBg.Value = "UI/Texture/MultiTeamHubs/tex_repeat_event_mission_bg03.png";
			m_uiStateController.Apply("2");
		}
		else if (m_taskState == EGameActTaskState.Finish)
		{
			m_activeReceiveBtn.Value = true;
			m_activeGoto.Value = false;
			m_activeFinish.Value = false;
			m_imgBg.Value = "UI/Texture/MultiTeamHubs/tex_repeat_event_mission_bg01.png";
			m_uiStateController.Apply("0");
		}
		else
		{
			m_activeReceiveBtn.Value = false;
			m_activeGoto.Value = true;
			m_activeFinish.Value = false;
			m_imgBg.Value = "UI/Texture/MultiTeamHubs/tex_repeat_event_mission_bg02.png";
			m_uiStateController.Apply("1");
		}
		m_preTaskState = m_taskState;
		m_gamepadCrossIconRoot.Value = m_taskState == EGameActTaskState.Finish;
	}

	public bool CheckPlayGetRewardAnim()
	{
		GameActTaskData taskData = StoreManager.GetStore<GameActReDungeonStore>().GetTaskData(m_taskId);
		if (m_preTaskState != EGameActTaskState.GetReward && taskData.state == EGameActTaskState.GetReward)
		{
			m_preTaskState = taskData.state;
			m_activeReceiveBtn.Value = false;
			m_activeGoto.Value = false;
			m_activeFinish.Value = true;
			if (AppConfigManager.IsMobilePlatformForUI)
			{
				if (taskData.state == EGameActTaskState.GetReward)
				{
					m_imgBgEffect.Value = "UI/Texture/MultiTeamHubs/tex_repeat_event_mission_bg03_mobile.png";
				}
				else if (taskData.state == EGameActTaskState.Finish)
				{
					m_imgBgEffect.Value = "UI/Texture/MultiTeamHubs/tex_repeat_event_mission_bg01_mobile.png";
				}
				else
				{
					m_imgBgEffect.Value = "UI/Texture/MultiTeamHubs/tex_repeat_event_mission_bg02_mobile.png";
				}
			}
			else if (taskData.state == EGameActTaskState.GetReward)
			{
				m_imgBgEffect.Value = "UI/Texture/MultiTeamHubs/tex_repeat_event_mission_bg03.png";
			}
			else if (taskData.state == EGameActTaskState.Finish)
			{
				m_imgBgEffect.Value = "UI/Texture/MultiTeamHubs/tex_repeat_event_mission_bg01.png";
			}
			else
			{
				m_imgBgEffect.Value = "UI/Texture/MultiTeamHubs/tex_repeat_event_mission_bg02.png";
			}
			m_animation.Play("anim_cellGameActReDungeonTask_get");
			return true;
		}
		return false;
	}

	public void ResetAnimState()
	{
		m_animation.Stop("anim_cellGameActReDungeonTask_get");
		m_animation.GetClip("anim_cellGameActReDungeonTask_get_empty").SampleAnimation(m_animation.gameObject, 0f);
	}

	private void OnListAddCellReward(GameObject go, int index, bool isAnim)
	{
		CellIconBag cellIconBag = m_cellItem.Spawn(go, index);
		m_listReward.SetTableComponent(bAdd: true, index, cellIconBag);
		RewardData rewardData = m_rewardList.get_Item(index);
		cellIconBag.SetGeneralContent(rewardData.itemType, rewardData.itemId, rewardData.itemNum);
		cellIconBag.SetReceiveActive(m_taskState == EGameActTaskState.GetReward);
	}

	private void OnClickTask()
	{
		if (m_taskState == EGameActTaskState.Active)
		{
			TDGameEventsReward data = TDBaseTable<TDGameEventsRewardTable, TDGameEventsReward, int>.GetData(m_taskId);
			if (data.commonJump > 0)
			{
				AzurWorld.JumpMgr.JumpToCs(data.commonJump);
			}
		}
		else if (m_taskState == EGameActTaskState.Finish)
		{
			StoreManager.GetStore<GameActReDungeonStore>().ReqRepeatEventTaskReward();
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
}
