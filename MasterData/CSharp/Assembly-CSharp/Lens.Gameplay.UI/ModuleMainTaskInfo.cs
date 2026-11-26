using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModuleMainTaskInfo : ModuleTaskInfoBase
{
	private const string ACTIVE_PIC = "activePic";

	private const string TXT_NAME = "txtName";

	private const string TXT_MAP = "txtMap";

	private const string TXT_NAME_ON = "txtNameOn";

	private const string TARGET_LIST = "targetList";

	private const string TXT_DES = "txtDes";

	private const string TXT_SIGN = "txtSign";

	private const string ACTIVE_SIGN = "activeSign";

	private const string REWARD_LIST = "rewardList";

	private const string PIC_TASK = "picTask";

	private const string ACTIVE_REWARD_TAB = "activeRewardTab";

	private const string SELECTED_REWARD_TAB_ID = "selectedRewardTabId";

	private const string ACTIVE_MAP = "activeMap";

	private const string ACTIVE_NAME = "activeName";

	private const string ACTIVE_NAME_ON = "activeNameOn";

	private const string ACTIVE_TRACE_ICON = "activeTraceIcon";

	private const string ACTIVE_NO_TRACE_ICON = "activeNoTraceIcon";

	private const string ACTIVE_REWARD_TITLE = "activeRewardTitle";

	private const string TXT_REWARD_TITLE = "txtRewardTitle";

	private const string ACTIVE_REWARD = "activeReward";

	private const string ACTIVE_LIMIT = "activeLimit";

	private const string TXT_LIMIT = "txtLimit";

	private const string ON_SELECT_REWARD_TAB = "onSelectRewardTab";

	private GameObjectBinderWrapBool m_activePic;

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LTextMeshProUGUIBinderWrap<string> m_txtNameOn;

	private LTextMeshProUGUIBinderWrap<string> m_txtMap;

	private LListBinderModuleWrap<CellTaskTargetInfo> m_targetList;

	private LTextMeshProUGUIBinderWrap<string> m_txtDes;

	private LTextMeshProUGUIBinderWrap<string> m_txtSign;

	private GameObjectBinderWrapBool m_activeSign;

	private LListBinderModuleWrap<CellBasicItem> m_rewardList;

	private LImageBinderWrap<string> m_picTask;

	private GameObjectBinderWrapBool m_activeRewardTab;

	private LTabGroupBinderWrapInt m_selectedRewardTabId;

	private GameObjectBinderWrapBool m_activeMap;

	private GameObjectBinderWrapBool m_activeName;

	private GameObjectBinderWrapBool m_activeNameOn;

	private GameObjectBinderWrapBool m_activeTraceIcon;

	private GameObjectBinderWrapBool m_activeNoTraceIcon;

	private GameObjectBinderWrapBool m_activeRewardTitle;

	private LTextMeshProUGUIBinderWrap<string> m_txtRewardTitle;

	private GameObjectBinderWrapBool m_activeReward;

	private GameObjectBinderWrapBool m_activeLimit;

	private LTextMeshProUGUIBinderWrap<string> m_txtLimit;

	private LTabGroupBinderWrap<UnityAction<int>> m_onSelectRewardTab;

	private List<CellBasicItemParams> m_rewardListData = new List<CellBasicItemParams>();

	private List<CellTaskTargetInfoData> listDatas = new List<CellTaskTargetInfoData>();

	private const string REWARD_LIST_CONTENT = "rewardList";

	private const string ANIMATION = "animation";

	private const string CONTENT = "content";

	private LList m_rewardListContent;

	private Animation m_animation;

	private RectTransform m_content;

	protected int typeId;

	protected int taskId;

	protected int nodeId;

	protected long stepId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rewardListContent = bind.GetComponent<LList>("rewardList");
		m_animation = bind.GetComponent<Animation>("animation");
		m_content = bind.GetComponent<RectTransform>("content");
		m_activePic = new GameObjectBinderWrapBool("activePic", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txtName", bind);
		m_txtMap = new LTextMeshProUGUIBinderWrap<string>("txtMap", bind);
		m_txtNameOn = new LTextMeshProUGUIBinderWrap<string>("txtNameOn", bind);
		m_targetList = new LListBinderModuleWrap<CellTaskTargetInfo>("targetList", bind, this);
		m_txtDes = new LTextMeshProUGUIBinderWrap<string>("txtDes", bind);
		m_txtSign = new LTextMeshProUGUIBinderWrap<string>("txtSign", bind);
		m_activeSign = new GameObjectBinderWrapBool("activeSign", bind);
		m_rewardList = new LListBinderModuleWrap<CellBasicItem>("rewardList", bind, this);
		m_picTask = new LImageBinderWrap<string>("picTask", bind);
		m_activeRewardTab = new GameObjectBinderWrapBool("activeRewardTab", bind);
		m_selectedRewardTabId = new LTabGroupBinderWrapInt("selectedRewardTabId", bind);
		m_activeMap = new GameObjectBinderWrapBool("activeMap", bind);
		m_activeName = new GameObjectBinderWrapBool("activeName", bind);
		m_activeNameOn = new GameObjectBinderWrapBool("activeNameOn", bind);
		m_activeTraceIcon = new GameObjectBinderWrapBool("activeTraceIcon", bind);
		m_activeNoTraceIcon = new GameObjectBinderWrapBool("activeNoTraceIcon", bind);
		m_activeRewardTitle = new GameObjectBinderWrapBool("activeRewardTitle", bind);
		m_txtRewardTitle = new LTextMeshProUGUIBinderWrap<string>("txtRewardTitle", bind);
		m_activeReward = new GameObjectBinderWrapBool("activeReward", bind);
		m_activeLimit = new GameObjectBinderWrapBool("activeLimit", bind);
		m_txtLimit = new LTextMeshProUGUIBinderWrap<string>("txtLimit", bind);
		m_onSelectRewardTab = new LTabGroupBinderWrap<UnityAction<int>>("onSelectRewardTab", bind);
		m_rewardList.SetOnAddAction(OnRewardListItemAdd);
		m_targetList.SetOnAddAction(OnTargetListItemAdd);
	}

	private void OnRewardListItemAdd(GameObject go, int index, bool isReload, CellBasicItem cell)
	{
		if (index < m_rewardListData.Count)
		{
			cell.SetDataContent(m_rewardListData.get_Item(index), index);
		}
	}

	private void OnTargetListItemAdd(GameObject go, int index, bool isReload, CellTaskTargetInfo cell)
	{
		if (index < listDatas.Count)
		{
			cell.SetDataContent(listDatas.get_Item(index), index);
		}
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_rewardList.Dispose();
		m_targetList.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_onSelectRewardTab.Add = OnSelectRewardTabHandler;
	}

	public override void OnClose()
	{
		base.OnClose();
		m_onSelectRewardTab.Remove = OnSelectRewardTabHandler;
	}

	private void OnSelectRewardTabHandler(int tabId)
	{
		OnSelectRewardTab(tabId);
	}

	public override void ShowTask(int typeId, bool playAnim = false)
	{
		if (RefreshTaskByType(typeId))
		{
			gameObject.SetActive(value: true);
			if (playAnim)
			{
				PlayShowAnim();
			}
			isShow = true;
		}
		else if (playAnim)
		{
			isShow = false;
		}
		else
		{
			HideTask();
		}
	}

	public override void HideTask()
	{
		isShow = false;
		gameObject.SetActive(value: false);
	}

	protected virtual void PlayShowAnim()
	{
		m_animation.Stop();
		if (isShow)
		{
			m_animation.Play("anim_task_m1_fresh");
		}
		else
		{
			m_animation.Play("anim_task_m1_switch");
		}
	}

	public override bool RefreshTaskByType(int typeId)
	{
		this.typeId = typeId;
		List<int> curTaskIdsByTabType = AzurWorld.TaskMgr.GetTaskUIModule().GetCurTaskIdsByTabType(typeId);
		int num = 0;
		if (curTaskIdsByTabType != null && curTaskIdsByTabType.Count > 0)
		{
			num = curTaskIdsByTabType.get_Item(0);
		}
		if (num > 0)
		{
			RefreshTask(num);
			return true;
		}
		return false;
	}

	public override void RefreshTaskTraceInfo()
	{
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data.id != 0)
		{
			if (AzurWorld.TaskMgr.GetTraceTaskList().Contains(taskId))
			{
				m_txtNameOn.Value = data.name.value;
				m_activeName.Value = false;
				m_activeNameOn.Value = true;
				m_activeTraceIcon.Value = true;
				m_activeNoTraceIcon.Value = false;
			}
			else
			{
				m_txtName.Value = data.name.value;
				m_activeName.Value = true;
				m_activeNameOn.Value = false;
				m_activeTraceIcon.Value = false;
				m_activeNoTraceIcon.Value = true;
			}
		}
	}

	public override void RefreshTask(int taskId)
	{
		this.taskId = taskId;
		if (!TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			return;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		RefreshTaskTraceInfo();
		nodeId = AzurWorld.TaskMgr.GetExcuteNode(taskId);
		List<TaskMapTriggerData> taskNodeCommonData = AzurWorld.TaskMgr.GetTaskNodeCommonData(taskId);
		if (taskNodeCommonData != null && taskNodeCommonData.Count > 0)
		{
			m_txtMap.Value = AzurWorld.TaskMgr.GetCityBorthData(taskNodeCommonData.get_Item(0).sceneId, taskNodeCommonData.get_Item(0).birthId, cancat: true, out var _);
		}
		else
		{
			m_txtMap.Value = "";
		}
		m_activeMap.Value = !string.IsNullOrEmpty(m_txtMap.Value);
		m_txtDes.Value = "";
		TaskInfoData taskInfoData = default;
		if (nodeId >= 0)
		{
			List<TaskInfoData> nodeInfoParam = AzurWorld.TaskMgr.GetNodeInfoParam(taskId, nodeId);
			if (nodeInfoParam != null && nodeInfoParam.Count > 0)
			{
				_ = nodeInfoParam.Count;
				taskInfoData = nodeInfoParam.get_Item(0);
			}
		}
		TDTaskStep? tDTaskStep = null;
		string text = null;
		string text2 = null;
		if (taskInfoData.conditionInfoId != 0L)
		{
			if (TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetInstance().HasKey(taskInfoData.conditionInfoId))
			{
				stepId = TDBaseTable<TDTaskTargetTable, TDTaskTarget, long>.GetData(taskInfoData.conditionInfoId).stepId;
				if (TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().HasKey(stepId))
				{
					tDTaskStep = TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetData(stepId);
					text = tDTaskStep.Value.sign.value;
					m_txtDes.Value = tDTaskStep.Value.desc.value;
					text2 = GetStepRewards(stepId);
				}
			}
		}
		else if ((taskId <= 0 || taskId != AzurWorld.TaskMgr.GetTaskUIModule().GetNextTaskId()) && nodeId >= 0)
		{
			AzurWorld.TaskMgr.GetNodeType(taskId, nodeId);
		}
		m_activeSign.Value = !string.IsNullOrEmpty(text);
		m_txtSign.Value = text ?? "";
		string taskReward = data.taskReward;
		if (!string.IsNullOrEmpty(text2))
		{
			m_activeReward.Value = true;
			if (!string.IsNullOrEmpty(taskReward))
			{
				m_activeRewardTab.Value = true;
				m_activeRewardTitle.Value = false;
				m_selectedRewardTabId.Value = 1;
			}
			else
			{
				m_activeRewardTab.Value = false;
				m_activeRewardTitle.Value = true;
				m_txtRewardTitle.Value = TDWordsTable.GetValue("ui_task_finishstagereward");
			}
			ShowRewards(text2);
		}
		else if (!string.IsNullOrEmpty(taskReward))
		{
			m_activeReward.Value = true;
			m_activeRewardTab.Value = false;
			m_activeRewardTitle.Value = true;
			m_txtRewardTitle.Value = TDWordsTable.GetValue("ui_task_finishtotalreward");
			ShowRewards(taskReward);
		}
		else
		{
			m_activeReward.Value = false;
		}
		m_targetList.Count = 0;
		if (tDTaskStep.HasValue)
		{
			List<TaskInfoData> nodeInfoParam2 = AzurWorld.TaskMgr.GetNodeInfoParam(taskId, nodeId);
			if (tDTaskStep.Value.isLimitStep != 0)
			{
				m_activeLimit.Value = true;
				tDTaskStep = TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetData(stepId);
				text = tDTaskStep.Value.sign.value;
				m_txtDes.Value = tDTaskStep.Value.desc.value;
				if (nodeInfoParam2 != null)
				{
					for (int i = 0; i < nodeInfoParam2.Count; i++)
					{
						if (!nodeInfoParam2.get_Item(i).isComplate)
						{
							string pageTaskNodeTargetText = AzurWorld.TaskMgr.GetTaskUIModule().GetPageTaskNodeTargetText(nodeInfoParam2.get_Item(i), showProgress: false);
							m_txtLimit.Value = TDWordsTable.GetValue("ui_task_unlock_text") + pageTaskNodeTargetText;
							break;
						}
					}
				}
			}
			else
			{
				m_activeLimit.Value = false;
				listDatas.Clear();
				if (nodeInfoParam2 != null)
				{
					for (int j = 0; j < nodeInfoParam2.Count; j++)
					{
						TaskInfoData taskInfoData2 = nodeInfoParam2.get_Item(j);
						string pageTaskNodeTargetText2 = AzurWorld.TaskMgr.GetTaskUIModule().GetPageTaskNodeTargetText(taskInfoData2, showProgress: true);
						listDatas.Add(new CellTaskTargetInfoData
						{
							txt_info = pageTaskNodeTargetText2,
							toggle_isDone = taskInfoData2.isComplate,
							isSecondary = taskInfoData2.isUnneed
						});
					}
				}
				m_targetList.Count = listDatas.Count;
			}
		}
		if (parent is PageTask pageTask)
		{
			pageTask.OnShowTask(taskId);
		}
		if (taskId > 0 && taskId == AzurWorld.TaskMgr.GetTaskUIModule().GetNextTaskId() && !StoreManager.GetStore<TaskStore>().IsExecuteTask(taskId) && TDBaseTable<TDTaskTable, TDTask, int>.GetInstance().HasKey(taskId))
		{
			TDTask data2 = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
			m_txtDes.Value = data2.desc.value;
		}
		string[] pic = data.pic;
		if (pic == null || pic.Length == 0)
		{
			m_activePic.Value = false;
			return;
		}
		m_picTask.Value = pic[0];
		m_activePic.Value = true;
	}

	public override void OnSelectRewardTab(int tabId)
	{
		switch (tabId)
		{
		case 1:
		{
			string stepRewards = GetStepRewards(stepId);
			ShowRewards(stepRewards);
			break;
		}
		case 2:
			ShowRewards(TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId).taskReward);
			break;
		}
	}

	protected string GetStepRewards(long stepId)
	{
		if (stepId == 0L)
		{
			return null;
		}
		if (TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetInstance().HasKey(stepId))
		{
			return TDBaseTable<TDTaskStepTable, TDTaskStep, long>.GetData(stepId).rewardShow;
		}
		return null;
	}

	protected void ShowRewards(string rewards)
	{
		m_rewardListData.Clear();
		if (!string.IsNullOrEmpty(rewards))
		{
			List<RewardData> list = DataUtil.ParseRewardConfig(rewards);
			for (int i = 0; i < list.Count; i++)
			{
				RewardData rewardData = list.get_Item(i);
				m_rewardListData.Add(new CellBasicItemParams
				{
					itemType = rewardData.itemType,
					itemId = rewardData.itemId,
					itemNum = rewardData.itemNum,
					qualityLineActive = true
				});
			}
			m_rewardList.Count = m_rewardListData.Count;
			if (m_content != null)
			{
				m_content.localPosition = Vector3.zero;
				LayoutRebuilder.ForceRebuildLayoutImmediate(m_content);
			}
		}
	}

	public override void RefreshTrace()
	{
		RefreshTaskTraceInfo();
	}
}
