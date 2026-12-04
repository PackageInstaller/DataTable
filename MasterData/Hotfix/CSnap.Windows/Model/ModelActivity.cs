#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using ProtoObject;
using cfg.client;
using cfg.common;

namespace Model;

public class ModelActivity : ModelBase
{
	private Dictionary<int, ActivityTable> _activityTable = new Dictionary<int, ActivityTable>();

	private Dictionary<int, ActivityInfo> _activityInfo = new Dictionary<int, ActivityInfo>();

	private Dictionary<int, List<int>> _activityFather = new Dictionary<int, List<int>>();

	private HashSet<int> _activityUpdate = new HashSet<int>();

	private bool _isLoginShow;

	private bool _isActivityInfoInitEnd;

	private bool _isActivityTableInitEnd;

	public const long MilliDay = 86400000L;

	public const long MilliHour = 3600000L;

	public const int GameResetHour = 4;

	private int _timeNum;

	private const int timeCount = 5;

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_NotifyAllActivityTable), On_SC_NotifyAllActivityTable);
		BindServerMessage(typeof(SC_NotifyActivityTable), On_SC_NotifyActivityTable);
		BindServerMessage(typeof(SC_NotifyAllActivityInfo), On_SC_NotifyAllActivityInfo);
		BindServerMessage(typeof(SC_NotifyActivityInfo), On_SC_NotifyActivityInfo);
	}

	protected override void Dtor()
	{
	}

	protected override void OnReset()
	{
		_activityTable.Clear();
		_activityFather.Clear();
		_activityInfo.Clear();
		_activityUpdate.Clear();
		_isLoginShow = false;
		_isActivityInfoInitEnd = false;
		_isActivityTableInitEnd = false;
	}

	public override bool OnCheckNavigateUI(int tbId)
	{
		Navigate navigate = PbConfigManager.GetTables().TbNavigate.Get(tbId);
		if (navigate == null)
		{
			return false;
		}
		return CheckNavigateUI(navigate.IParam1, navigate.IParam2);
	}

	public bool CheckNavigateUI(int actId, int param = -1)
	{
		if (actId <= 0)
		{
			return false;
		}
		ActivityTable actTableInfo = GetActTableInfo(actId);
		if (actTableInfo == null)
		{
			return false;
		}
		if (!IsCheckActState(actId))
		{
			return false;
		}
		int entrance = actTableInfo.Entrance;
		if (entrance == 1 || entrance == 2)
		{
			ShowActivityWindow(actId);
			return true;
		}
		if (!TryGetActScreenId(actId, out var ScreenId))
		{
			CSnapLogInstance.Error("想要打开某个活动界面，但是未找到对应界面，actId:" + actId);
			return true;
		}
		if (MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen(ScreenId))
		{
			Signals.Get<UpdateUIActivityIdSignal>().Dispatch(actId, param);
			return true;
		}
		ActivityParamData activityParamData = new ActivityParamData(actId);
		activityParamData.param = param;
		if (actId == 1010)
		{
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("LobbyMainWindowController"))
			{
				MonoSingleton<UIViewManager>.Instance.ReturnToLobbyMain(clearChildPanel: false);
			}
			MonoSingleton<UIViewManager>.Instance.OpenScreen(ScreenId, activityParamData, "LobbyMainWindowController");
			return true;
		}
		MonoSingleton<UIViewManager>.Instance.OpenScreen(ScreenId, activityParamData);
		return true;
	}

	public void ShowActivityWindow(int actId)
	{
		if (MonoSingleton<FunctionController>.Instance.CheckFunctionOpen(FunctionConst.FunctionType.ActivityMain, showTips: true))
		{
			List<int> list = CollectionPool<List<int>, int>.Get();
			GetActList(ref list);
			int count = list.Count;
			CollectionPool<List<int>, int>.Release(list);
			if (count <= 0)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(550uL);
			}
			else if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("ActivityWindowController"))
			{
				ActivityParamData param = new ActivityParamData(actId);
				MonoSingleton<UIViewManager>.Instance.OpenScreen("ActivityWindowController", param);
			}
			else
			{
				Signals.Get<NavigateActivityIdSignal>().Dispatch(actId);
			}
		}
	}

	public void ShowActivityHintWindow(int actId)
	{
		ActivityTable actTableInfo = GetActTableInfo(actId);
		if (actTableInfo == null || actTableInfo.HintId == 0)
		{
			CSnapLogInstance.Error("这个活动没有帮助说明    " + actId);
		}
		else
		{
			MonoSingleton<UIViewManager>.Instance.ShowFunctionDescribe(actTableInfo.HintId);
		}
	}

	public List<int> GetFatherAndChildByPlay(int actId, ActivityPlay playType)
	{
		List<int> list = new List<int>();
		if (actId <= 0)
		{
			return list;
		}
		ActivityTable actTableInfo = GetActTableInfo(actId);
		if (actTableInfo == null)
		{
			return list;
		}
		if (!IsCheckActState(actId))
		{
			return list;
		}
		if (actTableInfo.ActivityPlay.Contains((int)playType) && (playType != ActivityPlay.Task || !actTableInfo.ActivityPlay.Contains(9)))
		{
			list.Add(actId);
		}
		if (!_activityFather.ContainsKey(actId))
		{
			return list;
		}
		foreach (int item in _activityFather.get_Item(actId))
		{
			ActivityTable actTableInfo2 = GetActTableInfo(item);
			if (actTableInfo2 != null && IsCheckActState(item) && actTableInfo2.ActivityPlay.Contains((int)playType) && (playType != ActivityPlay.Task || !actTableInfo2.ActivityPlay.Contains(9)))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<int> GetChildAct(int actId)
	{
		List<int> list = new List<int>();
		if (!IsCheckActState(actId))
		{
			return list;
		}
		if (!_activityFather.ContainsKey(actId))
		{
			return list;
		}
		foreach (int item in _activityFather.get_Item(actId))
		{
			if (GetActTableInfo(item) != null && IsCheckActState(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public bool TryGetActScreenId(int actId, out string ScreenId)
	{
		ScreenId = string.Empty;
		ActivityMould activityMould = PbConfigManager.GetTables().TbActivityMould.Get(actId);
		if (activityMould == null || string.IsNullOrEmpty(activityMould.ScreenId))
		{
			return false;
		}
		ScreenId = activityMould.ScreenId;
		return true;
	}

	public ActivityInfo GetActInfo(int actId)
	{
		if (_activityInfo.ContainsKey(actId))
		{
			return _activityInfo.get_Item(actId);
		}
		return null;
	}

	public ActivityTable GetActTableInfo(int actId)
	{
		if (_activityTable.ContainsKey(actId))
		{
			return _activityTable.get_Item(actId);
		}
		return null;
	}

	public void GetActList(ref List<int> list)
	{
		foreach (KeyValuePair<int, ActivityInfo> item in _activityInfo)
		{
			ActivityTable actTableInfo = GetActTableInfo(item.Key);
			if (actTableInfo != null && actTableInfo.Father == 0 && actTableInfo.Entrance <= 2 && IsCheckActState(item.Key))
			{
				list.Add(item.Key);
			}
		}
		list.Sort(ActListSort);
	}

	public bool HaveActList()
	{
		return _activityInfo.Count > 0;
	}

	public void GetOtherActList(ref List<int> list)
	{
		foreach (KeyValuePair<int, ActivityInfo> item in _activityInfo)
		{
			ActivityTable actTableInfo = GetActTableInfo(item.Key);
			if (actTableInfo != null && actTableInfo.Father == 0)
			{
				int entrance = actTableInfo.Entrance;
				if ((entrance == 2 || entrance == 3) && IsCheckActState(item.Key))
				{
					list.Add(item.Key);
				}
			}
		}
		list.Sort(ActListSort);
	}

	public void GetActListByEntranceType(ActivityEntranceType type, ref List<int> list)
	{
		foreach (KeyValuePair<int, ActivityTable> item in _activityTable)
		{
			ActivityTable actTableInfo = GetActTableInfo(item.Key);
			if (actTableInfo != null && actTableInfo.Father == 0 && actTableInfo.Entrance == (int)type && IsCheckActState(item.Key))
			{
				list.Add(item.Key);
			}
		}
		list.Sort(ActListSort);
	}

	public bool IsActivityTypeOpen(ActivityPlay type)
	{
		foreach (KeyValuePair<int, ActivityTable> item in _activityTable)
		{
			if (item.Value.ActivityPlay.Contains((int)type) && GetActState(item.Key) == ACTIVITY_STATE.Running)
			{
				return true;
			}
		}
		return false;
	}

	public ACTIVITY_STATE GetActState(int actId)
	{
		if (_activityInfo.ContainsKey(actId))
		{
			ACTIVITY_STATE state = (ACTIVITY_STATE)_activityInfo.get_Item(actId).State;
			if ((state == ACTIVITY_STATE.Running || state == ACTIVITY_STATE.End) && !CheckActivityPlayState(actId))
			{
				return ACTIVITY_STATE.Closed;
			}
			return state;
		}
		return ACTIVITY_STATE.NotStart;
	}

	public bool IsCheckActState(int actId)
	{
		ACTIVITY_STATE actState = GetActState(actId);
		if (GetActTableInfo(actId).TimeType == 4)
		{
			if (actState != ACTIVITY_STATE.Closed)
			{
				return true;
			}
		}
		else if (actState == ACTIVITY_STATE.Running || actState == ACTIVITY_STATE.End)
		{
			return true;
		}
		return false;
	}

	public bool CheckActivityPlayState(int actId)
	{
		if (GetActInfo(actId) == null)
		{
			return false;
		}
		ActivityTable actTableInfo = GetActTableInfo(actId);
		if (actTableInfo.ActivityPlay.Count <= 0)
		{
			return true;
		}
		int num = 0;
		if (num < actTableInfo.ActivityPlay.Count)
		{
			if (actTableInfo.ActivityPlay.get_Item(num) == 1)
			{
				if (actId == 1010 && ModelFacade4Lobby.GetModel<ModelTask>().IsCompletedByActId(actId))
				{
					return false;
				}
				return true;
			}
			return true;
		}
		return false;
	}

	public int GetMainActivityRedDot()
	{
		List<int> list = CollectionPool<List<int>, int>.Get();
		GetActList(ref list);
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			bool flag = false;
			if ((num & 1) == 0)
			{
				flag = true;
				if (GetActivityNewDot(list.get_Item(i)) > 0)
				{
					num |= 1;
				}
			}
			if ((num & 2) == 0)
			{
				flag = true;
				if (GetActivityPlayNewDot(list.get_Item(i)) > 0)
				{
					num |= 2;
				}
			}
			if ((num & 4) == 0 || (num & 8) == 0)
			{
				flag = true;
				int activityRedDot = GetActivityRedDot(list.get_Item(i));
				if (GetActivityRedDot(list.get_Item(i)) > 0)
				{
					num |= activityRedDot;
				}
			}
			if (!flag)
			{
				break;
			}
		}
		CollectionPool<List<int>, int>.Release(list);
		return num;
	}

	public int GetActivityNewDot(int actId)
	{
		ActivityInfo actInfo = GetActInfo(actId);
		if (actInfo == null)
		{
			return 0;
		}
		ACTIVITY_STATE actState = GetActState(actId);
		if (actState == ACTIVITY_STATE.Closed || actState == ACTIVITY_STATE.NotStart || actState == ACTIVITY_STATE.End)
		{
			return 0;
		}
		if (actInfo.IsNew)
		{
			return 1;
		}
		return 0;
	}

	public int GetActivityPlayNewDot(int actId)
	{
		ActivityTable actTableInfo = GetActTableInfo(actId);
		if (actTableInfo == null)
		{
			return 0;
		}
		for (int i = 0; i < actTableInfo.ActivityPlay.Count; i++)
		{
			if (actTableInfo.ActivityPlay.get_Item(i) == 1 && GetActState(actId) == ACTIVITY_STATE.Running && ModelFacade4Lobby.GetModel<ModelTask>().GetActivityTaskNewDot(actId) > 0)
			{
				return 1;
			}
		}
		List<int> childAct = GetChildAct(actId);
		for (int j = 0; j < childAct.Count; j++)
		{
			if (GetActivityPlayNewDot(childAct.get_Item(j)) > 0)
			{
				return 1;
			}
		}
		return 0;
	}

	public int GetActivityRedDot(int actId)
	{
		ACTIVITY_STATE actState = GetActState(actId);
		if (actState == ACTIVITY_STATE.Closed || actState == ACTIVITY_STATE.NotStart)
		{
			return 0;
		}
		ActivityTable actTableInfo = GetActTableInfo(actId);
		for (int i = 0; i < actTableInfo.ActivityPlay.Count; i++)
		{
			if (actTableInfo.ActivityPlay.get_Item(i) == 1 && actTableInfo.ActivityPlay.Contains(9))
			{
				continue;
			}
			switch ((ActivityPlay)actTableInfo.ActivityPlay.get_Item(i))
			{
			case ActivityPlay.Task:
				if (actState != ACTIVITY_STATE.End && ModelFacade4Lobby.GetModel<ModelTask>().GetActivityTaskRedDot(actId) > 0)
				{
					return 4;
				}
				break;
			case ActivityPlay.OnlineReward:
				if (ModelFacade4Lobby.GetModel<ModelActOnlineReward>().GetRedDot(actId) > 0)
				{
					return 4;
				}
				break;
			case ActivityPlay.BP:
				if (ModelFacade4Lobby.GetModel<ModelBP>().GetBPRewardRedDot(actId) > 0)
				{
					return 4;
				}
				break;
			case ActivityPlay.Sign:
				if (ModelFacade4Lobby.GetModel<ModelActivitySign>().GetRedDot(actId) > 0)
				{
					return 4;
				}
				break;
			case ActivityPlay.Subscribe:
				if (ModelFacade4Lobby.GetModel<ModelSubscribe>().GetRedDot(actId) > 0)
				{
					return 4;
				}
				break;
			case ActivityPlay.AT_SOCIAL_FISSION:
				if (ModelFacade4Lobby.GetModel<ModelInvite>().GetRedDot(actId) > 0)
				{
					return 4;
				}
				break;
			case ActivityPlay.CardCollect:
			{
				int redDot = ModelFacade4Lobby.GetModel<ModelCardCollect>().GetRedDot(actId);
				if (redDot > 0)
				{
					return redDot;
				}
				break;
			}
			case ActivityPlay.ExclusiveProps:
				if (ModelFacade4Lobby.GetModel<ModelAchievementActivity>().GetRedDot(actId) > 0)
				{
					return 4;
				}
				break;
			}
		}
		List<int> childAct = GetChildAct(actId);
		for (int j = 0; j < childAct.Count; j++)
		{
			if (GetActivityRedDot(childAct.get_Item(j)) > 0)
			{
				return 1;
			}
		}
		return 0;
	}

	public bool IsNeedActivityUpdate(int actId)
	{
		ActivityTable actTableInfo = GetActTableInfo(actId);
		if (actTableInfo == null)
		{
			return false;
		}
		if (actTableInfo.ActivityPlay.Contains(3))
		{
			return true;
		}
		return false;
	}

	public int ActListSort(int a, int b)
	{
		int num = -1;
		int num2 = -1;
		if (_activityTable.ContainsKey(a))
		{
			num = _activityTable.get_Item(a).Order;
		}
		if (_activityTable.ContainsKey(b))
		{
			num2 = _activityTable.get_Item(b).Order;
		}
		if (num != num2)
		{
			return num2 - num;
		}
		return b - a;
	}

	public long GetActStartTime(int actId)
	{
		long num = 0L;
		if (_activityTable.ContainsKey(actId))
		{
			num = _activityTable.get_Item(actId).StartTime;
		}
		if (num == 0L && _activityInfo.ContainsKey(actId))
		{
			num = _activityInfo.get_Item(actId).StartTime;
		}
		return num;
	}

	public long GetActEndTime(int actId)
	{
		long result = 0L;
		ActivityTable actTableInfo = GetActTableInfo(actId);
		if (actTableInfo == null)
		{
			return result;
		}
		result = actTableInfo.EndTime;
		if (result != 0L)
		{
			return result;
		}
		result = actTableInfo.DelayEndTime;
		if (result != 0L)
		{
			return result;
		}
		if (actTableInfo.TimeType == 2)
		{
			ActivityInfo actInfo = GetActInfo(actId);
			if (actInfo == null)
			{
				return result;
			}
			if (actInfo.StartTime <= 0)
			{
				return result;
			}
			result = actInfo.StartTime + (long)actTableInfo.During * 86400000L;
			if (Util.GetNextServerRefreshUtc(actInfo.StartTime / 1000) * 1000 - actInfo.StartTime < 14400000)
			{
				result += 86400000;
			}
			result = Util.GetNextServerRefreshUtc(result / 1000) * 1000 - 86400000;
		}
		return result;
	}

	public long GetActRemainingTime(int actId)
	{
		if (_activityTable.ContainsKey(actId))
		{
			long actEndTime = GetActEndTime(actId);
			long serverTimeStampMs = Util.GetServerTimeStampMs();
			return actEndTime - serverTimeStampMs;
		}
		return 0L;
	}

	public string GetActRemainingTimeStr(int actId, bool withOutDesc = false)
	{
		ACTIVITY_STATE actState = GetActState(actId);
		string language = LocalizationManager.Instance.GetLanguage(8016uL);
		switch (actState)
		{
		case ACTIVITY_STATE.NotStart:
		case ACTIVITY_STATE.Running:
		{
			long num = 0L;
			num = GetActRemainingTime(actId);
			if (num < 0)
			{
				num = 0L;
			}
			if (withOutDesc)
			{
				return UIUtils.TimeSpan2StringAbbreviations(TimeSpan.FromMilliseconds(num));
			}
			return language + UIUtils.TimeSpan2StringAbbreviations(TimeSpan.FromMilliseconds(num));
		}
		case ACTIVITY_STATE.End:
			return LocalizationManager.Instance.GetLanguage(468uL);
		case ACTIVITY_STATE.Closed:
			return LocalizationManager.Instance.GetLanguage(468uL);
		default:
			return string.Empty;
		}
	}

	public int GetActStartDay(int actId)
	{
		long actStartTime = GetActStartTime(actId);
		if (actStartTime <= 0)
		{
			return 0;
		}
		long serverTimeStampMs = Util.GetServerTimeStampMs();
		if (actStartTime == serverTimeStampMs)
		{
			return 1;
		}
		DateTime utcDateTime = DateTimeOffset.FromUnixTimeMilliseconds(actStartTime).UtcDateTime;
		return (int)Math.Ceiling((DateTimeOffset.FromUnixTimeMilliseconds(serverTimeStampMs).UtcDateTime - utcDateTime).TotalDays);
	}

	public void Req_LookActivityRedPoint(int actId)
	{
		ActivityInfo actInfo = GetActInfo(actId);
		if (actInfo != null && actInfo.IsNew)
		{
			actInfo.IsNew = false;
			CS_LookActivityRedPoint cS_LookActivityRedPoint = GenericPool<CS_LookActivityRedPoint>.Get();
			cS_LookActivityRedPoint.ActivityId = actId;
			NetManager.Instance.Send(cS_LookActivityRedPoint);
			GenericPool<CS_LookActivityRedPoint>.Release(cS_LookActivityRedPoint, collectionCheck: false);
			ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.MainActivity);
			Signals.Get<LookActivitySignal>().Dispatch();
		}
	}

	public void Req_LookActivityFuncOpen(int actId)
	{
		ActivityInfo actInfo = GetActInfo(actId);
		if (actInfo != null && actInfo.IsShow)
		{
			actInfo.IsShow = false;
			CS_LookActivityShow cS_LookActivityShow = GenericPool<CS_LookActivityShow>.Get();
			cS_LookActivityShow.ActivityId = actId;
			NetManager.Instance.Send(cS_LookActivityShow);
			GenericPool<CS_LookActivityShow>.Release(cS_LookActivityShow, collectionCheck: false);
		}
	}

	public void On_SC_NotifyAllActivityTable(IMessage iMsg)
	{
		SC_NotifyAllActivityTable sC_NotifyAllActivityTable = (SC_NotifyAllActivityTable)iMsg;
		_activityTable.Clear();
		_activityFather.Clear();
		foreach (ActivityTable item in sC_NotifyAllActivityTable.ActivityTable)
		{
			_activityTable.set_Item(item.ActivityId, item);
			if (item.Father != 0)
			{
				if (!_activityFather.ContainsKey(item.Father))
				{
					_activityFather.Add(item.Father, new List<int>());
				}
				_activityFather.get_Item(item.Father).Add(item.ActivityId);
			}
			Signals.Get<UpdateActivityTableSignal>().Dispatch(item.ActivityId);
		}
		_isActivityTableInitEnd = true;
		LoginShowCheck();
	}

	public void On_SC_NotifyActivityTable(IMessage iMsg)
	{
		SC_NotifyActivityTable sC_NotifyActivityTable = (SC_NotifyActivityTable)iMsg;
		if (_activityTable.ContainsKey(sC_NotifyActivityTable.ActivityTable.ActivityId))
		{
			_activityTable.set_Item(sC_NotifyActivityTable.ActivityTable.ActivityId, sC_NotifyActivityTable.ActivityTable);
		}
		else
		{
			_activityTable.Add(sC_NotifyActivityTable.ActivityTable.ActivityId, sC_NotifyActivityTable.ActivityTable);
		}
		ActivityTable activityTable = sC_NotifyActivityTable.ActivityTable;
		if (activityTable.Father != 0)
		{
			if (!_activityFather.ContainsKey(activityTable.Father))
			{
				_activityFather.Add(activityTable.Father, new List<int>());
			}
			_activityFather.get_Item(activityTable.Father).Add(activityTable.ActivityId);
		}
		Signals.Get<UpdateActivityTableSignal>().Dispatch(sC_NotifyActivityTable.ActivityTable.ActivityId);
	}

	public void On_SC_NotifyAllActivityInfo(IMessage iMsg)
	{
		SC_NotifyAllActivityInfo sC_NotifyAllActivityInfo = (SC_NotifyAllActivityInfo)iMsg;
		_activityInfo.Clear();
		foreach (ActivityInfo activityInfo in sC_NotifyAllActivityInfo.ActivityInfoList)
		{
			AddActivityInfo(activityInfo);
		}
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.MainActivity);
		Signals.Get<UpdateActivityInitSignal>().Dispatch();
		_isActivityInfoInitEnd = true;
		LoginShowCheck();
	}

	public void On_SC_NotifyActivityInfo(IMessage iMsg)
	{
		SC_NotifyActivityInfo sC_NotifyActivityInfo = (SC_NotifyActivityInfo)iMsg;
		AddActivityInfo(sC_NotifyActivityInfo.ActivityInfo);
		Signals.Get<UpdateActivityStatusSignal>().Dispatch(sC_NotifyActivityInfo.ActivityInfo.ActivityId);
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.MainActivity);
	}

	public void AddActivityInfo(ActivityInfo info)
	{
		_activityInfo.set_Item(info.ActivityId, info);
		if (info.State != 3)
		{
			if (info.ActivityId == 1010 && info.IsNew)
			{
				ActivityParamData data = new ActivityParamData(info.ActivityId);
				if (ModelFacade4All.GetModel<ModelCommand>().TryAddSingleCommand(CommandConst.CommandPriority.FirstRecharge, info.ActivityId))
				{
					ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandFaceFirstRecharge>().Init(data), CommandConst.CommandPriority.FirstRecharge);
				}
			}
			if (info.IsNew)
			{
				ShowActivityFuncOpen(info.ActivityId);
			}
			if (IsNeedActivityUpdate(info.ActivityId))
			{
				_activityUpdate.Add(info.ActivityId);
			}
		}
		else
		{
			Signals.Get<UpdateActivityClosedSignal>().Dispatch(info.ActivityId);
		}
	}

	public void ShowActivityFuncOpen(int actId)
	{
		ActivityTable actTableInfo = GetActTableInfo(actId);
		if (actTableInfo != null && actTableInfo.OpenTips)
		{
			ActivityInfo actInfo = GetActInfo(actId);
			if (actInfo != null && actInfo.IsShow && ModelFacade4All.GetModel<ModelCommand>().TryAddSingleCommand(CommandConst.CommandPriority.ActivityFuncOpen, actId))
			{
				ModelCommand.AddEasyCommand(new CommandActivityFuncOpenShow(actId), CommandConst.CommandPriority.ActivityFuncOpen);
			}
		}
	}

	public void SetLoginShowDirty(bool showDirty)
	{
		_isLoginShow = showDirty;
	}

	public void LoginShowCheck()
	{
		if (!_isLoginShow || !_isActivityInfoInitEnd || !_isActivityTableInitEnd)
		{
			return;
		}
		ModelActivitySign model = ModelFacade4Lobby.GetModel<ModelActivitySign>();
		if (model == null || !model.IsSignInit)
		{
			return;
		}
		_isLoginShow = false;
		int num = 1013;
		ACTIVITY_STATE actState = GetActState(num);
		if (string.IsNullOrEmpty(ModelFacade4All.GetModel<ModelPlayer>().RoleName))
		{
			PlayerPrefsManager.SetInt("TaskGroupNewLook1", 0);
		}
		switch (actState)
		{
		case ACTIVITY_STATE.NotStart:
			if (PlayerPrefsManager.GetInt("TaskGroupNewLook1", 0) == 0 && ModelFacade4All.GetModel<ModelCommand>().TryAddSingleCommand(CommandConst.CommandPriority.Activity, num))
			{
				ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandActivity>().Init(num), CommandConst.CommandPriority.Activity);
			}
			break;
		case ACTIVITY_STATE.Running:
			if (GetActivityRedDot(num) > 0 && ModelFacade4All.GetModel<ModelCommand>().TryAddSingleCommand(CommandConst.CommandPriority.Activity, num))
			{
				ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandActivity>().Init(num), CommandConst.CommandPriority.Activity);
			}
			break;
		}
	}

	public void UpdateActivity()
	{
		_timeNum++;
		if (_timeNum < 5)
		{
			return;
		}
		_timeNum = 0;
		foreach (int item in _activityUpdate)
		{
			ActivityTable actTableInfo = GetActTableInfo(item);
			if (actTableInfo == null)
			{
				continue;
			}
			foreach (int item2 in actTableInfo.ActivityPlay)
			{
				if (item2 == 3)
				{
					ModelFacade4Lobby.GetModel<ModelActOnlineReward>().UpdateActivity(item);
				}
			}
		}
	}

	public bool GetMouldImagePath(int actId, int funcIndex, int index, out string path)
	{
		path = string.Empty;
		ActivityMould activityMould = PbConfigManager.GetTables().TbActivityMould.Get(actId);
		if (activityMould == null)
		{
			return false;
		}
		switch (funcIndex)
		{
		case 0:
			if (activityMould.Func1PathParams.Count <= index)
			{
				return false;
			}
			path = activityMould.Func1PathParams.get_Item(index);
			break;
		case 1:
			if (activityMould.Func2PathParams.Count <= index)
			{
				return false;
			}
			path = activityMould.Func2PathParams.get_Item(index);
			break;
		default:
			return false;
		}
		return true;
	}

	public bool GetMouldColor(int actId, int funcIndex, int index, out string color)
	{
		color = string.Empty;
		ActivityMould activityMould = PbConfigManager.GetTables().TbActivityMould.Get(actId);
		if (activityMould == null)
		{
			return false;
		}
		switch (funcIndex)
		{
		case 0:
			if (activityMould.Func1ColorParams.Count <= index)
			{
				return false;
			}
			color = activityMould.Func1ColorParams.get_Item(index);
			break;
		case 1:
			if (activityMould.Func2ColorParams.Count <= index)
			{
				return false;
			}
			color = activityMould.Func2ColorParams.get_Item(index);
			break;
		default:
			return false;
		}
		return true;
	}

	public static int ValentineActItemSort(RewardData aData, RewardData bData)
	{
		uint id = aData.id;
		int id2 = (int)bData.id;
		return ValentineActItemSort((int)id, id2);
	}

	public static int ValentineActItemSort(int a, int b)
	{
		if (a == b)
		{
			return 0;
		}
		ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(a);
		ItemsBase itemsBase2 = PbConfigManager.GetTables().TbItemsBase.Get(b);
		if (itemsBase == null || itemsBase2 == null)
		{
			CSnapLogInstance.Error($"当前id查询不到配表，a:{a}  b:{b}");
			return a - b;
		}
		if (itemsBase.Order != itemsBase2.Order)
		{
			return itemsBase2.Order - itemsBase.Order;
		}
		if (itemsBase.Quality != itemsBase2.Quality)
		{
			return itemsBase2.Quality - itemsBase.Quality;
		}
		return a - b;
	}
}
