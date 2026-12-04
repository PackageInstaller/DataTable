#define LOG_PUBLISH
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CSnap.Core;
using CSnap.Gameplay;
using Model;

namespace CSnap.Client;

public class ManyDaysTaskItemCell : AUILoopCell
{
	private enum UIState
	{
		Lock = -1,
		AtsDoing,
		AtsComplete,
		AtsReceive
	}

	private MonoManyDaysTaskItem _monoData;

	private ModelTask _modelTask;

	private ComItem _itemView;

	private int _taskId;

	private UIState _uiState;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoManyDaysTaskItem>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_itemView == null)
		{
			_itemView = _monoData.transComItem.GetComponent<ComItem>();
		}
		_monoData.btnGoto.onClick.AddListener(OnBtnGoto);
		_monoData.btnReceive.onClick.AddListener(OnBtnReceive);
		_monoData.btnTaskHint.onClick.AddListener(OnBtnTaskHintClick);
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		_monoData.btnGoto.onClick.RemoveListener(OnBtnGoto);
		_monoData.btnReceive.onClick.RemoveListener(OnBtnReceive);
		_monoData.btnTaskHint.onClick.RemoveListener(OnBtnTaskHintClick);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		_taskId = (int)dataList.get_Item(index);
		name = "cell_" + _taskId;
		RefreshTask();
	}

	public void RefreshTask()
	{
		if (!_modelTask.TryGetTaskTBInfo(_taskId, out var taskUIInfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		if (!_modelTask.TryGetTaskInfo(_taskId, out var taskinfo))
		{
			_uiState = UIState.Lock;
		}
		else
		{
			_uiState = (UIState)taskinfo.state;
		}
		UIUtils.SetActive(_monoData.btnTaskHint.gameObject, taskUIInfo.table.Taskexplain > 0);
		_monoData.txtDes.SetText(taskUIInfo.content);
		int num = taskUIInfo.targets.Sum();
		int num2 = ((_uiState != UIState.Lock) ? taskinfo.taskProgress.Sum() : 0);
		_monoData.txtProgress.SetText($"{num2}/{num}");
		foreach (KeyValuePair<int, int> reward in taskUIInfo.rewards)
		{
			if (PbConfigManager.GetTables().TbItemsBase.Get(reward.Key).Type == 114)
			{
				_monoData.txtScore.SetText(IntToStringCache.ToStringCached(reward.Value));
				continue;
			}
			RewardData data = new RewardData
			{
				id = (uint)reward.Key,
				count = reward.Value,
				isGet = (_uiState == UIState.AtsReceive)
			};
			_itemView.ShowItemView(data, hideName: true);
		}
		RefreshState(_uiState);
	}

	private void RefreshState(UIState state)
	{
		UIUtils.SetActive(_monoData.btnGoto.gameObject, state == UIState.AtsDoing || state == UIState.Lock);
		UIUtils.SetActive(_monoData.btnReceive.gameObject, state == UIState.AtsComplete);
		UIUtils.SetActive(_monoData.goReceived.gameObject, state == UIState.AtsReceive);
		UIUtils.SetActive(_monoData.goLock.gameObject, state == UIState.Lock);
	}

	private void OnBtnGoto()
	{
		Signals.Get<UpdateActDaysTaskSkipSignal>().Dispatch();
		NavigateController.Instance.DoActivityNavigate(_taskId);
	}

	private void OnBtnReceive()
	{
		_modelTask.Req_GetActivityTaskRewardByTaskIdList(_taskId);
	}

	private void OnBtnTaskHintClick()
	{
		if (!_modelTask.TryGetTaskTBInfo(_taskId, out var taskUIInfo))
		{
			CSnapLogInstance.Error("！！！当前任务查询失败：" + _taskId);
			return;
		}
		MonoSingleton<UIViewManager>.Instance.SafeOpenScreen("ItemDetailsTipsPanelController", new ItemTipsParam(_monoData.btnTaskHint.transform));
		Signals.Get<ShowSimpleTipsWithObtainSignal>().Dispatch(711uL, (ulong)taskUIInfo.table.Taskexplain, taskUIInfo.table.ObtainId);
	}
}
