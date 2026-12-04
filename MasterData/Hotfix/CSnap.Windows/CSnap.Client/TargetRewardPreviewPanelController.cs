using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class TargetRewardPreviewPanelController : APanelController
{
	private enum LanguageID
	{
		ReceiveReward = 8088,
		NextTarget = 8089,
		Received = 70068,
		Completed = 350,
		NotCompleted = 70067,
		PreviewReward = ReceiveReward,
		ExploreLevel = 2005
	}

	private MonoTargetRewardPreviewPanelController monoData;

	private List<TaskRewardItemData> _rewardList;

	private ModelTask _taskModel;

	private const string PVE_HEAD_ICON = "Assets/GameRes/UI/Lobby/Atlas/lobby/Icon_Main_Integral2.png";

	private const int PVE_TARGET_FONTSIZE = 100;

	private const string PVP_HEAD_ICON = "Assets/GameRes/UI/Lobby/Atlas/lobby/Icon_Com_ExploreLevels.png";

	private const int PVP_TARGET_FONTSIZE = 60;

	private bool isPVP;

	public ModelTask TaskModel
	{
		get
		{
			if (_taskModel == null)
			{
				_taskModel = ModelFacade4Lobby.GetModel<ModelTask>();
			}
			return _taskModel;
		}
	}

	protected override void OnOpen()
	{
		CollectionPool<List<TaskRewardItemData>, TaskRewardItemData>.Get(out _rewardList);
		if (Data != null)
		{
			TargetRewardPreviewEnterData targetRewardPreviewEnterData = Data as TargetRewardPreviewEnterData;
			isPVP = targetRewardPreviewEnterData.PVPMode;
		}
		Signals.Get<ExplorRewardGainedSignal>().AddListener(OnExplorRewardGainedSignal);
	}

	protected override void OnClose()
	{
		if (_rewardList != null)
		{
			CollectionPool<List<TaskRewardItemData>, TaskRewardItemData>.Release(_rewardList);
			_rewardList = null;
		}
		Signals.Get<ExplorRewardGainedSignal>().RemoveListener(OnExplorRewardGainedSignal);
	}

	protected override void OnShow()
	{
		monoData.scrollRewardList.Clear();
		if (isPVP)
		{
			TaskRewardItemData.s_gameMode = E_Battle_Room_Type.PvP;
			if (TaskModel != null)
			{
				List<int> realTaskListByActId = TaskModel.GetRealTaskListByActId(ModelTask.PvpTargetActId);
				if (realTaskListByActId != null && realTaskListByActId.Count > 0)
				{
					bool flag = false;
					foreach (int item in realTaskListByActId)
					{
						if (!TaskModel.TryGetTaskInfo(item, out var taskinfo) || !TaskModel.TryGetTaskTBInfo(item, out var taskUIInfo))
						{
							continue;
						}
						TaskRewardItemData taskRewardItemData = new TaskRewardItemData();
						foreach (KeyValuePair<int, int> reward in taskUIInfo.rewards)
						{
							taskRewardItemData.ListRewardKV.Add(reward);
						}
						taskRewardItemData.State = taskinfo.state;
						if (taskUIInfo.targets.Count > 0)
						{
							taskRewardItemData.TaskTarget = taskUIInfo.targets.get_Item(0);
						}
						taskRewardItemData.TaskDescription = (int)taskUIInfo.content;
						taskRewardItemData.HeadIcon = "Assets/GameRes/UI/Lobby/Atlas/lobby/Icon_Com_ExploreLevels.png";
						taskRewardItemData.TargetFontSize = 60;
						if (!flag && taskRewardItemData.State == ACTIVITY_TASK_STATE.AtsDoing)
						{
							flag = true;
							taskRewardItemData.NeedHighLight = true;
						}
						_rewardList.Add(taskRewardItemData);
					}
				}
			}
			monoData.txtTitle.SetTBText((int)Util.EnumValue(LanguageID.ReceiveReward));
			monoData.scrollRewardList.UpdateScrollView(_rewardList);
			return;
		}
		TaskRewardItemData.s_gameMode = E_Battle_Room_Type.PvE;
		List<InfinityModeExporeLevel> dataList = PbConfigManager.GetTables().TbInfinityModeExporeLevel.DataList;
		ModelPlayer model = ModelFacade4All.GetModel<ModelPlayer>();
		bool flag2 = false;
		foreach (InfinityModeExporeLevel item2 in dataList)
		{
			if (item2.Reward.Count == 0)
			{
				continue;
			}
			TaskRewardItemData taskRewardItemData2 = new TaskRewardItemData();
			foreach (KeyValuePair<int, int> item3 in item2.Reward)
			{
				taskRewardItemData2.ListRewardKV.Add(item3);
			}
			taskRewardItemData2.State = (model.IsExploreGained(item2.Id) ? ACTIVITY_TASK_STATE.AtsReceive : ((model.UserData.ExploreLevel >= item2.Id) ? ACTIVITY_TASK_STATE.AtsComplete : ACTIVITY_TASK_STATE.AtsDoing));
			taskRewardItemData2.TaskTarget = item2.Id;
			taskRewardItemData2.TaskDescription = (int)Util.EnumValue(LanguageID.ExploreLevel);
			taskRewardItemData2.HeadIcon = "Assets/GameRes/UI/Lobby/Atlas/lobby/Icon_Main_Integral2.png";
			taskRewardItemData2.TargetFontSize = 100;
			if (!flag2 && taskRewardItemData2.State == ACTIVITY_TASK_STATE.AtsDoing)
			{
				flag2 = true;
				taskRewardItemData2.NeedHighLight = true;
			}
			_rewardList.Add(taskRewardItemData2);
		}
		monoData.txtTitle.SetTBText((int)Util.EnumValue(LanguageID.ReceiveReward));
		monoData.scrollRewardList.UpdateScrollView(_rewardList);
	}

	protected override void OnHide()
	{
	}

	private void OnExplorRewardGainedSignal(int level)
	{
		foreach (TaskRewardItemData reward in _rewardList)
		{
			if (reward.TaskTarget == level)
			{
				reward.State = ACTIVITY_TASK_STATE.AtsReceive;
			}
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTargetRewardPreviewPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
