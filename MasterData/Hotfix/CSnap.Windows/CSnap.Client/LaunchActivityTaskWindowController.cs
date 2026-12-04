#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class LaunchActivityTaskWindowController : ActivityWindowBase
{
	private MonoLaunchActivityTaskWindowController monoData;

	private ModelTask _modelTask;

	private int _actId;

	private readonly Dictionary<TaskRefreshType, int> TaskTypeToGroupId = new Dictionary<TaskRefreshType, int>();

	private List<int> actList = new List<int>();

	private List<LaunchActivityTaskTabData> _taskGroupCellData = new List<LaunchActivityTaskTabData>();

	private TaskRefreshType _tabType;

	private readonly List<TaskRefreshType> _tabTypes = new List<TaskRefreshType>
	{
		TaskRefreshType.Everyday,
		TaskRefreshType.None
	};

	private readonly Dictionary<TaskRefreshType, ulong> TaskTypeToStringId = new Dictionary<TaskRefreshType, ulong>
	{
		{
			TaskRefreshType.Everyday,
			8006uL
		},
		{
			TaskRefreshType.Weekly,
			8007uL
		},
		{
			TaskRefreshType.None,
			8008uL
		}
	};

	private readonly Dictionary<TaskRefreshType, string> TaskTypeToIconPath = new Dictionary<TaskRefreshType, string>
	{
		{
			TaskRefreshType.Everyday,
			"Assets/GameRes/UI/Lobby/Atlas/LaunchActivity/IconLaunchActivity/Icon_LaunchActivity_Tab02.png"
		},
		{
			TaskRefreshType.Weekly,
			"Assets/GameRes/UI/Lobby/Atlas/LaunchActivity/IconLaunchActivity/Icon_LaunchActivity_Tab01.png"
		},
		{
			TaskRefreshType.None,
			"Assets/GameRes/UI/Lobby/Atlas/LaunchActivity/IconLaunchActivity/Icon_LaunchActivity_Tab01.png"
		}
	};

	private int _defSelect;

	protected override void OnOpen()
	{
		base.OnOpen();
		if (Data != null)
		{
			ActivityParamData activityParamData = (ActivityParamData)Data;
			_actId = activityParamData.actId;
			if (activityParamData.param != 0)
			{
				_actId = activityParamData.param;
			}
			actList = _modelActivity.GetFatherAndChildByPlay(_actId, ActivityPlay.Task);
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		RefreshTitleBar();
		RefreshTaskTabItem();
		Signals.Get<UpdateTaskEndSignal>().AddListener(RefreshTaskTabItem);
		AudioManager.Instance.PostVFXEvent("play_ui_entertype_big");
		monoData.ComTitleBar.SetTitle(8645);
		monoData.ComTitleBar.SetFuncDesId(95);
	}

	protected override void OnClose()
	{
		Signals.Get<UpdateTaskEndSignal>().RemoveListener(RefreshTaskTabItem);
		_defSelect = 0;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	private void ClearTabData()
	{
		_taskGroupCellData.Clear();
		TaskTypeToGroupId.Clear();
	}

	private void RefreshTaskTabItem()
	{
		monoData.scrollLeftTab.Clear();
		actList = _modelActivity.GetFatherAndChildByPlay(_actId, ActivityPlay.Task);
		List<int> list = new List<int>();
		if (actList.Count <= 0)
		{
			CloseRequest(this);
			return;
		}
		foreach (int act in actList)
		{
			if (_modelActivity.GetActState(act) != ACTIVITY_STATE.Running)
			{
				continue;
			}
			foreach (int item in _modelTask.GetTaskGroupListByActId(act))
			{
				list.Add(item);
			}
		}
		ClearTabData();
		for (int i = 0; i < list.Count; i++)
		{
			ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(list.get_Item(i));
			TaskTypeToGroupId.set_Item((TaskRefreshType)activityTaskGroup.RefreshType, activityTaskGroup.Id);
		}
		_tabTypes.Clear();
		foreach (KeyValuePair<TaskRefreshType, int> item2 in TaskTypeToGroupId)
		{
			_tabTypes.Add(item2.Key);
		}
		_tabTypes.Sort(SortTabType);
		for (int j = 0; j < _tabTypes.Count; j++)
		{
			if (!TaskTypeToGroupId.ContainsKey(_tabTypes.get_Item(j)))
			{
				continue;
			}
			TaskRefreshType taskType = _tabTypes.get_Item(j);
			if (TaskTypeToStringId.TryGetValue(taskType, out var value))
			{
				LaunchActivityTaskTabData launchActivityTaskTabData = new LaunchActivityTaskTabData((int)taskType, value);
				launchActivityTaskTabData.iconPath = TaskTypeToIconPath.get_Item(taskType);
				launchActivityTaskTabData.actId = _actId;
				launchActivityTaskTabData.SetRedDotFunc(() => _modelTask.GetTaskGroupRedDot(TaskTypeToGroupId.get_Item(taskType)) > 0);
				_taskGroupCellData.Add(launchActivityTaskTabData);
			}
			else
			{
				CSnapLogInstance.Error($"Unknown task type: {taskType}");
			}
		}
		monoData.scrollLeftTab.SetSelectChangeCallback(OnClickTab);
		monoData.scrollLeftTab.UpdateScrollView(_taskGroupCellData, _defSelect);
		OnClickTab(-1, _defSelect);
	}

	private int SortTabType(TaskRefreshType x, TaskRefreshType y)
	{
		if (x == TaskRefreshType.None)
		{
			return 1;
		}
		if (y == TaskRefreshType.None)
		{
			return -1;
		}
		return x - y;
	}

	private void OnClickTab(int oldIndex, int newIndex)
	{
		if (newIndex >= 0 && _tabTypes.Count >= newIndex + 1)
		{
			_tabType = _tabTypes.get_Item(newIndex);
			_defSelect = newIndex;
			RefreshTask();
		}
	}

	private void RefreshTask()
	{
		monoData.scrollTask.Clear();
		List<int> list = null;
		list = _modelTask.GetTaskListByTaskGroupId(TaskTypeToGroupId.get_Item(_tabType));
		list.Sort(_modelTask.NormalTaskSort);
		if (list != null)
		{
			monoData.scrollTask.UpdateScrollView(list);
		}
	}

	private void RefreshTitleBar()
	{
		List<int> fatherAndChildByPlay = _modelActivity.GetFatherAndChildByPlay(_actId, ActivityPlay.Shop);
		if (fatherAndChildByPlay.Count <= 0)
		{
			return;
		}
		int activityShopId = ModelFacade4Lobby.GetModel<ModelShop>().GetActivityShopId(fatherAndChildByPlay.get_Item(0), ShopUIStyle.Normal);
		if (activityShopId > 0)
		{
			ShopList shopList = PbConfigManager.GetTables().TbShopList.Get(activityShopId);
			if (shopList != null)
			{
				monoData.ComTitleBar.SetResourceBarId(shopList.ResourceId);
			}
		}
	}

	protected override void __RefreshId(int id, int param)
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoLaunchActivityTaskWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
