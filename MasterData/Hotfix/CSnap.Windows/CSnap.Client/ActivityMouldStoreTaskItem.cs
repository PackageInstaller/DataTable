#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ActivityMouldStoreTaskItem : ActivityMouldBase
{
	private enum LanguageID
	{
		Daily = 8006,
		Challenge = 439,
		UnLockTime = 474,
		Store = 245
	}

	private MonoActivityMouldStoreTaskItem _monoData;

	private ModelShop _modelShop;

	private ModelTask _modelTask;

	private const int _storeTopId = -999;

	private List<CommonTabData> _topGroup = new List<CommonTabData>();

	private List<ActivityTaskGroupCellItem> _taskGroupItem = new List<ActivityTaskGroupCellItem>();

	private int _selGrpId;

	private List<int> _taskList = new List<int>();

	private List<int> _productList = new List<int>();

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityMouldStoreTaskItem>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().AddListener(OnUpdateSelectActDaysTaskGroupSignal);
		Signals.Get<UpdateTaskBelongActSignal>().AddListener(OnUpdateTaskBelongActSignal);
		Signals.Get<ProductDataRefreshSignal>().AddListener(OnProductRefresh);
	}

	protected override void OnMouldDispose()
	{
		base.OnMouldDispose();
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().RemoveListener(OnUpdateSelectActDaysTaskGroupSignal);
		Signals.Get<UpdateTaskBelongActSignal>().RemoveListener(OnUpdateTaskBelongActSignal);
		Signals.Get<ProductDataRefreshSignal>().RemoveListener(OnProductRefresh);
		for (int i = 0; i < _taskGroupItem.Count; i++)
		{
			_taskGroupItem.get_Item(i).DisposeCell();
		}
		_monoData.listTaskGroup.Clear();
	}

	public override void __RefreshUI()
	{
		RefreshTaskGroup();
	}

	private void RefreshTaskGroup()
	{
		_topGroup.Clear();
		_monoData.listTaskGroup.IdleAll();
		int arg = 0;
		_topGroup.Add(new CommonTabData(-999, Util.EnumValue(LanguageID.Store)));
		if (_modelActivity.GetActState(_actId) == ACTIVITY_STATE.Running)
		{
			List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
			for (int i = 0; i < taskGroupListByActId.Count; i++)
			{
				ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(i));
				if (activityTaskGroup.OpenType == 1 && activityTaskGroup.Params.Count > 0)
				{
					_topGroup.Add(new CommonTabData(taskGroupListByActId.get_Item(i), Util.EnumValue(LanguageID.Daily)));
				}
			}
			for (int j = 0; j < taskGroupListByActId.Count; j++)
			{
				if (PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(j)).OpenType == 0)
				{
					_topGroup.Add(new CommonTabData(taskGroupListByActId.get_Item(j), Util.EnumValue(LanguageID.Challenge)));
				}
			}
		}
		for (int k = 0; k < _topGroup.Count; k++)
		{
			GameObject gameObject = _monoData.listTaskGroup.AddListItem();
			_taskGroupItem.Add(gameObject.GetComponent<ActivityTaskGroupCellItem>());
			_taskGroupItem.get_Item(k).InitCell(_topGroup, k);
		}
		Signals.Get<UpdateSelectActDaysTaskGroupSignal>().Dispatch(arg);
	}

	private void OnUpdateSelectActDaysTaskGroupSignal(int index)
	{
		if (index >= 0)
		{
			_selGrpId = _topGroup.get_Item(index).index;
			if (_topGroup.get_Item(index).index == -999)
			{
				UIUtils.SetActive(_monoData.goStore, flag: true);
				UIUtils.SetActive(_monoData.goTask, flag: false);
				RefreshProductList();
			}
			else
			{
				UIUtils.SetActive(_monoData.goStore, flag: false);
				UIUtils.SetActive(_monoData.goTask, flag: true);
				RefreshTaskList();
			}
		}
	}

	private void OnProductRefresh(int _)
	{
		if (_selGrpId == -999)
		{
			RefreshProductList();
		}
	}

	private void OnUpdateTaskBelongActSignal(int actId)
	{
		if (_selGrpId != -999 && _actId == actId)
		{
			if (_modelActivity.GetActState(_actId) == ACTIVITY_STATE.Running)
			{
				RefreshTaskList();
			}
			else
			{
				RefreshTaskGroup();
			}
		}
	}

	private void RefreshProductList()
	{
		_monoData.scrollStore.Clear();
		int activityShopId = _modelShop.GetActivityShopId(_actId, ShopUIStyle.Normal);
		if (_modelShop.TryGetProductList(activityShopId, out _productList))
		{
			_productList.Sort(_modelShop.ProductListSort);
			_monoData.scrollStore.UpdateScrollView(_productList);
		}
	}

	private void RefreshTaskList()
	{
		_monoData.scrollTask.Clear();
		if (_modelActivity.GetActState(_actId) != ACTIVITY_STATE.Running)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(468uL);
			return;
		}
		_taskList = _modelTask.GetTaskListByTaskGroupId(_selGrpId);
		if (_taskList.Count <= 0)
		{
			CSnapLogInstance.Error("！！！当前任务组任务列表为空：" + _selGrpId);
			return;
		}
		_taskList.Sort(_modelTask.NormalTaskSort);
		List<ActivityMouldTaskParam> list = new List<ActivityMouldTaskParam>(_taskList.Count);
		for (int i = 0; i < _taskList.Count; i++)
		{
			list.Add(new ActivityMouldTaskParam(_selGrpId, _taskList.get_Item(i)));
		}
		_monoData.scrollTask.UpdateScrollView(list);
		_monoData.scrollTask.ScrollToBegin();
	}
}
