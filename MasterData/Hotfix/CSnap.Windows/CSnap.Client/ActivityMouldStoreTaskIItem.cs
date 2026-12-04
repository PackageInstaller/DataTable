#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class ActivityMouldStoreTaskIItem : ActivityMouldBase
{
	private enum LanguageID
	{
		Daily = 8006,
		Challenge = 439,
		UnLockTime = 474,
		Store = 245
	}

	private MonoActivityMouldStoreTaskIItem _monoData;

	private ModelShop _modelShop;

	private ModelTask _modelTask;

	private const int _storeTopId = -999;

	private List<ActivityTabData> _topGroup = new List<ActivityTabData>();

	private int _selGrpId;

	private List<int> _taskList = new List<int>();

	private List<int> _productList = new List<int>();

	private UIListView _uiListView;

	protected override void OnMouldInit()
	{
		base.OnMouldInit();
		if (_monoData == null)
		{
			_monoData = GetComponent<MonoActivityMouldStoreTaskIItem>();
		}
		if (_modelShop == null)
		{
			_modelShop = ModelFacade4Lobby.GetModel<ModelShop>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_uiListView == null)
		{
			_uiListView = _monoData.UIListViewTaskGroup.GetComponent<UIListView>();
		}
		_uiListView.OnSelectedIndexChanged.AddListener(OnSelectedIndexChanged);
		Signals.Get<UpdatTaskSignal>().AddListener(OnUpdatTaskSignal);
		Signals.Get<ProductDataRefreshSignal>().AddListener(OnProductRefresh);
	}

	protected override void OnMouldDispose()
	{
		base.OnMouldDispose();
		Signals.Get<UpdatTaskSignal>().RemoveListener(OnUpdatTaskSignal);
		Signals.Get<ProductDataRefreshSignal>().RemoveListener(OnProductRefresh);
		_uiListView.OnSelectedIndexChanged.RemoveListener(OnSelectedIndexChanged);
	}

	public override void __RefreshUI()
	{
		RefreshTabGroup();
	}

	private void RefreshTabGroup()
	{
		_topGroup.Clear();
		if (_modelActivity.GetFatherAndChildByPlay(_actId, ActivityPlay.Shop).Count > 0)
		{
			ActivityTabData activityTabData = new ActivityTabData(-999, Util.EnumValue(LanguageID.Store));
			activityTabData.SetActData(_actId, FuncIndex);
			_topGroup.Add(activityTabData);
		}
		List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(i));
			if (activityTaskGroup.OpenType == 1 && activityTaskGroup.Params.Count > 0)
			{
				ActivityTabData activityTabData2 = new ActivityTabData(taskGroupListByActId.get_Item(i), Util.EnumValue(LanguageID.Daily));
				activityTabData2.SetActData(_actId, FuncIndex);
				_topGroup.Add(activityTabData2);
			}
		}
		for (int j = 0; j < taskGroupListByActId.Count; j++)
		{
			if (PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(j)).OpenType == 0)
			{
				ActivityTabData activityTabData3 = new ActivityTabData(taskGroupListByActId.get_Item(j), Util.EnumValue(LanguageID.Challenge));
				activityTabData3.SetActData(_actId, FuncIndex);
				_topGroup.Add(activityTabData3);
			}
		}
		int selectedIndex = 0;
		_uiListView.SetData(_topGroup, selectedIndex);
	}

	private void OnSelectedIndexChanged(int index)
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

	private void OnUpdatTaskSignal(int taskId)
	{
		if (_selGrpId == -999)
		{
			return;
		}
		for (int i = 0; i < _taskList.Count; i++)
		{
			if (_taskList.get_Item(i) == taskId)
			{
				RefreshTaskList();
				break;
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
			List<ActivityMouldStoreData> list = new List<ActivityMouldStoreData>();
			for (int i = 0; i < _productList.Count; i++)
			{
				ActivityMouldStoreData item = new ActivityMouldStoreData(_actId, FuncIndex, _productList.get_Item(i));
				list.Add(item);
			}
			_monoData.scrollStore.UpdateScrollView(list);
		}
	}

	private void RefreshTaskList()
	{
		_monoData.scrollTaskList.Clear();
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
			ActivityMouldTaskParam activityMouldTaskParam = new ActivityMouldTaskParam(_selGrpId, _taskList.get_Item(i));
			activityMouldTaskParam.actId = _actId;
			activityMouldTaskParam.FuncIndex = FuncIndex;
			list.Add(activityMouldTaskParam);
		}
		_monoData.scrollTaskList.UpdateScrollView(list);
		_monoData.scrollTaskList.ScrollToBegin();
	}
}
