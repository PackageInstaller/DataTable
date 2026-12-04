#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class BPTaskPanelController : APanelController
{
	private MonoBPTaskPanelController monoData;

	private ActivityBpInfos _bpData;

	private ModelTask _modelTask;

	private ModelActivity _modelActivity;

	private int _actId;

	private ModelBP _modelBP;

	private TaskRefreshType _tabType;

	private int _taskGroupId;

	private readonly List<TaskRefreshType> _tabTypes = new List<TaskRefreshType>
	{
		TaskRefreshType.Everyday,
		TaskRefreshType.Weekly,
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
			"Assets/GameRes/UI/Common/Atlas/TabIcon/Icon_BPTask_Tab_Mission_01.png"
		},
		{
			TaskRefreshType.Weekly,
			"Assets/GameRes/UI/Common/Atlas/TabIcon/Icon_BPTask_Tab_Mission_02.png"
		},
		{
			TaskRefreshType.None,
			"Assets/GameRes/UI/Common/Atlas/TabIcon/Icon_BPTask_Tab_Mission_03.png"
		}
	};

	private readonly Dictionary<TaskRefreshType, int> TaskTypeToGroupId = new Dictionary<TaskRefreshType, int>();

	private List<CommonTabData> _taskGroupCellData = new List<CommonTabData>();

	private uint _timerId;

	protected override void OnOpen()
	{
		if (_modelBP == null)
		{
			_modelBP = ModelFacade4Lobby.GetModel<ModelBP>();
		}
		if (_modelTask == null)
		{
			_modelTask = ModelFacade4Lobby.GetModel<ModelTask>();
		}
		if (_modelActivity == null)
		{
			_modelActivity = ModelFacade4Lobby.GetModel<ModelActivity>();
		}
		if (Data != null)
		{
			ActivityParamData activityParamData = Data as ActivityParamData;
			_actId = activityParamData.actId;
			_bpData = _modelBP.GetBPData(_actId);
			_tabType = TaskRefreshType.Everyday;
		}
		InitData();
		RefreshBPInfo();
		RefreshExp();
		RefreshTaskGroup();
		Signals.Get<BPLevelChange>().AddListener(OnLevelChange);
		Signals.Get<UpdateTaskEndSignal>().AddListener(OnUpdatTaskSignal);
		Signals.Get<MatchRoomWindowSignal>().AddListener(OnMatchRoom);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
		_timerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnRefreshTime, 0f, -1, 1f);
	}

	protected override void OnClose()
	{
		Signals.Get<BPLevelChange>().RemoveListener(OnLevelChange);
		Signals.Get<UpdateTaskEndSignal>().RemoveListener(OnUpdatTaskSignal);
		Signals.Get<MatchRoomWindowSignal>().RemoveListener(OnMatchRoom);
		if (_timerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_timerId);
			_timerId = 0u;
		}
	}

	private void InitData()
	{
		List<int> taskGroupListByActId = _modelTask.GetTaskGroupListByActId(_actId);
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			ActivityTaskGroup activityTaskGroup = PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(i));
			TaskTypeToGroupId.set_Item((TaskRefreshType)activityTaskGroup.RefreshType, activityTaskGroup.Id);
		}
	}

	private void RefreshTaskGroup()
	{
		_taskGroupCellData.Clear();
		int num = 0;
		for (int i = 0; i < _tabTypes.Count; i++)
		{
			TaskRefreshType taskType = _tabTypes.get_Item(i);
			if (TaskTypeToStringId.TryGetValue(taskType, out var value))
			{
				if (_tabType == taskType)
				{
					num = _taskGroupCellData.Count;
				}
				BPTaskTabData bPTaskTabData = new BPTaskTabData((int)taskType, value);
				bPTaskTabData.iconPath = TaskTypeToIconPath.get_Item(taskType);
				bPTaskTabData.actId = _actId;
				bPTaskTabData.SetRedDotFunc(() => _modelTask.GetTaskGroupRedDot(TaskTypeToGroupId.get_Item(taskType)) > 0);
				_taskGroupCellData.Add(bPTaskTabData);
			}
			else
			{
				CSnapLogInstance.Error($"Unknown task type: {taskType}");
			}
		}
		monoData.scrollLeftTab.SetSelectChangeCallback(OnClickTab);
		monoData.scrollLeftTab.UpdateScrollView(_taskGroupCellData, num);
		OnClickTab(-1, num);
	}

	private void OnClickTab(int oldIndex, int newIndex)
	{
		if (newIndex >= 0)
		{
			_tabType = _tabTypes.get_Item(newIndex);
			RefreshTask();
		}
	}

	private void RefreshBPInfo()
	{
	}

	private void RefreshExp()
	{
		BPLevel bPLevelConfig = _modelBP.GetBPLevelConfig(_actId);
		if (bPLevelConfig != null)
		{
			int needExp = bPLevelConfig.NeedExp;
			int levelUplimit = bPLevelConfig.LevelUplimit;
			int exp = _bpData.Exp;
			monoData.txtLv.text = IntToStringCache.ToStringCached(_bpData.Level);
			if (_bpData.Level >= levelUplimit)
			{
				monoData.txtExpNum.SetText(858uL);
				monoData.sliderProgress.Value = 1f;
			}
			else
			{
				monoData.txtExpNum.text = IntToStringCache.ToStringCached(exp) + "/" + IntToStringCache.ToStringCached(needExp);
				monoData.sliderProgress.Value = (float)exp / (float)needExp;
			}
			UIUtils.SetActive(monoData.btnBuyLv.gameObject, _bpData.Level < levelUplimit);
			UIUtils.SetActive(monoData.goWeekExp.gameObject, flag: false);
		}
	}

	private void RefreshTask()
	{
		List<int> list = null;
		_taskGroupId = TaskTypeToGroupId.get_Item(_tabType);
		list = _modelTask.GetTaskListByTaskGroupId(TaskTypeToGroupId.get_Item(_tabType));
		list.Sort(_modelTask.NormalTaskSort);
		if (list != null)
		{
			monoData.scrollRewardList.UpdateScrollView(list);
		}
		bool flag = _modelTask.GetTaskGroupRedDot(_taskGroupId) > 0;
		UIUtils.SetActive(monoData.btnReciveAll.gameObject, flag);
	}

	private void OnLevelChange(BPExpRefreshData data)
	{
		RefreshExp();
	}

	private void OnUpdatTaskSignal()
	{
		RefreshTask();
		RefreshExp();
		foreach (CommonTabData taskGroupCellDatum in _taskGroupCellData)
		{
			taskGroupCellDatum.RefreshCustomRedDot();
		}
	}

	private void OnRefreshTime()
	{
	}

	private void OnMatchRoom()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("MatchRoomPanelController", "LobbyMainWindowController");
	}

	private void OnBtnBuyLvClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BPPurchaseLvPanelController", new ActivityParamData(_actId));
	}

	private void OnBtnReciveAllClick()
	{
		if (_taskGroupId > 0)
		{
			_modelTask.Req_GetActivityTaskRewardByGroupIdList(_taskGroupId);
		}
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBPTaskPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnBuyLv.onClick.AddListener(OnBtnBuyLvClick);
		monoData.btnReciveAll.onClick.AddListener(OnBtnReciveAllClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnBuyLv.onClick.RemoveListener(OnBtnBuyLvClick);
		monoData.btnReciveAll.onClick.RemoveListener(OnBtnReciveAllClick);
	}
}
