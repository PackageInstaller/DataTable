using System;
using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Utils;
using UnityEngine;

namespace BlackJack.BJFramework.Runtime.UI;

public class UIManager
{
	public enum UITaskNotifyType
	{
		Custom,
		UpdateViewComplete
	}

	private class UITaskRegItem
	{
		public int m_taskGroup;

		public string m_taskName;

		public TypeDNName m_taskTypeDnName;

		public string m_luaModuleName;

		public List<string> m_tagList = new List<string>();
	}

	public enum FullScreenActionPriority
	{
		SimpleNpcDialog,
		QuestAcceptDialog
	}

	public class UIActionQueueItem
	{
		public int m_priority;

		public int m_typeId;

		public string m_name;

		public object m_ctx;

		public Func<bool> m_cbCanStart;

		public Action m_cbOnStart;

		public Action m_cbOnEnd;

		public int m_waitTimeOut;

		public DateTime? m_waitTimeOutTime;

		public int m_processTimeOut;

		public bool m_onlyTryOnce = true;

		public bool m_blockGlobalUIInputForWaiting;

		public bool m_blockGlobalUIInputForProcessing;

		public bool m_ignoreBlockGlobalUIInputForWaitingInProcessing;

		public void OnEnd()
		{
			Instance.OnUIActionEnd(this);
			if (m_cbOnEnd != null)
			{
				m_cbOnEnd();
			}
		}
	}

	private static UIManager m_instance;

	protected Dictionary<string, int> m_globalUIInputBlockDict = new Dictionary<string, int>();

	private List<UIIntent> m_uiIntentStack = new List<UIIntent>();

	private Dictionary<string, UITaskBase> m_uiTaskDict = new Dictionary<string, UITaskBase>();

	private Dictionary<string, UITaskRegItem> m_uiTaskRegDict = new Dictionary<string, UITaskRegItem>();

	private List<UITaskBase> m_taskList4Stop = new List<UITaskBase>();

	private List<List<int>> m_uiTaskGroupConflictList = new List<List<int>>();

	protected DateTime m_lastTickPauseTimeOutTime = DateTime.MinValue;

	protected DelayExecHelper m_delayExecHelper = new DelayExecHelper();

	protected bool m_isTaskStopDuringPrepare;

	public const double UITaskPauseTimeOut = 120.0;

	private DateTime m_nextPrintBlockStateTime = DateTime.MinValue;

	private const double UIBlockStatePrintTime = 15000.0;

	protected bool m_inFullScreenAction;

	protected FullScreenActionPriority m_currFullScreenActionPriority;

	protected Action<Action> m_currFullScreenActionOnInterrupt;

	protected List<UIActionQueueItem> m_uiActionQueue = new List<UIActionQueueItem>();

	protected UIActionQueueItem m_currRuningUIAction;

	protected DateTime? m_currRuningUIActionTimeOut;

	protected List<Func<UIActionQueueItem, bool>> m_uiActionQueueBlockerList = new List<Func<UIActionQueueItem, bool>>();

	protected bool m_blockGlobalUIInputForWaitingItem;

	public static UIManager Instance => m_instance;

	public event Action<UITaskBase, string, string> EventOnUITaskNotify;

	public event Action<bool> EventReturnToLoginUI;

	public event Action EventAndroidBackKeyUp;

	private UIManager()
	{
	}

	public static UIManager CreateUIManager()
	{
		if (m_instance == null)
		{
			m_instance = new UIManager();
		}
		return m_instance;
	}

	public bool Initlize()
	{
		Debug.Log("UIManager.Initlize start");
		return true;
	}

	public void Uninitlize()
	{
		List<string> list = new List<string>();
		list.AddRange(m_uiTaskDict.Keys);
		foreach (string item in list)
		{
			StopUITask(item);
		}
		Debug.Log("UIManager.Uninitlize");
	}

	public UITaskBase StartUITask(UIIntent _1, bool _1 = false, bool _1 = false, Action _1 = null, Action<bool> _1 = null)
	{
		Debug.Log($"StartUITask task={_1.TargetTaskName}");
		if (!m_uiTaskRegDict.ContainsKey(_1.TargetTaskName))
		{
			Debug.LogError($"StartUITask fail for Unregisted TargetTaskName={_1.TargetTaskName}");
			return null;
		}
		UITaskBase orCreateUITask = GetOrCreateUITask(_1.TargetTaskName);
		if (orCreateUITask == null)
		{
			Debug.LogError($"StartUITask fail for GetOrCreateUITask null TargetTaskName={_1.TargetTaskName}");
			return null;
		}
		if (_1)
		{
			m_uiIntentStack.Clear();
		}
		if (_1 != null)
		{
			orCreateUITask.RedirectPipLineOnAllResReady(_1);
		}
		if (!StartUITaskInternal(orCreateUITask, _1, _1, _1))
		{
			Debug.LogError($"StartUITask fail for StartUITaskInternal fail TargetTaskName={_1.TargetTaskName}");
			return null;
		}
		return orCreateUITask;
	}

	public void StartUITaskWithPrepare(UIIntent _1, Action<bool> _1, bool _1 = false, Action<bool> _1 = null, Action _1 = null)
	{
		Debug.Log($"StartUITaskWithPrepare task={_1.TargetTaskName}");
		if (!m_uiTaskRegDict.ContainsKey(_1.TargetTaskName))
		{
			Debug.LogError($"StartUITask fail for Unregisted TargetTaskName={_1.TargetTaskName}");
			if (_1 != null)
			{
				_1(obj: false);
			}
			return;
		}
		UITaskBase targetTask = GetOrCreateUITask(_1.TargetTaskName);
		m_isTaskStopDuringPrepare = false;
		targetTask.EventOnStop += OnUITaskStopDuringPrepare;
		targetTask.PrepareForStartOrResume(_1, (bool flag) =>
		{
			targetTask.EventOnStop -= OnUITaskStopDuringPrepare;
			if (m_isTaskStopDuringPrepare)
			{
				flag = false;
			}
			if (!flag)
			{
				if (_1 != null)
				{
					_1(obj: false);
				}
				if (targetTask.State == Task.TaskState.Init)
				{
					m_uiTaskDict.Remove(targetTask.Name);
				}
			}
			else
			{
				if (_1 != null)
				{
					_1(obj: true);
				}
				if (_1 != null)
				{
					targetTask.RedirectPipLineOnAllResReady(_1);
				}
				StartUITaskInternal(targetTask, _1, _1, _1);
			}
		});
	}

	public UITaskBase ReturnUITask(UIIntent _1, Action<bool> _1 = null)
	{
		Debug.Log($"ReturnUITask task={_1.TargetTaskName}");
		UITaskBase uITaskBase = GetOrCreateUITask(_1.TargetTaskName);
		if (!PopIntentUntilReturnTarget(_1))
		{
			Debug.LogError($"ReturnUITask fail intent not in stack task={_1.TargetTaskName}");
			_1?.Invoke(obj: false);
			return null;
		}
		if (!StartUITaskInternal(uITaskBase, _1, _1: false, _1))
		{
			uITaskBase = null;
		}
		return uITaskBase;
	}

	public UITaskBase ReturnUITaskWithTaskName(string _1)
	{
		Debug.Log($"ReturnToUITaskWithName task={_1}");
		UIIntent uIIntent = null;
		for (int num = m_uiIntentStack.Count - 1; num >= 0; num--)
		{
			if (m_uiIntentStack.get_Item(num).TargetTaskName == _1)
			{
				uIIntent = m_uiIntentStack.get_Item(num);
				break;
			}
		}
		if (uIIntent == null)
		{
			Debug.LogError($"ReturnUITaskWithTaskName fail intent not in stack task={_1}");
			return null;
		}
		return ReturnUITask(uIIntent);
	}

	public UITaskBase ReturnUITaskToLast()
	{
		return ReturnUITaskByStackIndex(-1);
	}

	public UITaskBase ReturnUITaskByStackIndex(int _1)
	{
		Debug.Log($"ReturnUITaskByStackIndex index={_1}");
		if (m_uiIntentStack.Count <= 0)
		{
			Debug.LogError("ReturnUITaskByStackIndex IntentStack is empty");
			return null;
		}
		if (m_uiIntentStack.Count - 1 + _1 < 0)
		{
			return null;
		}
		UIIntent uIIntent = m_uiIntentStack.get_Item(m_uiIntentStack.Count - 1 + _1);
		if (uIIntent == null)
		{
			Debug.LogError($"ReturnUITaskByStackIndex fail intent not in stack index={_1}");
			return null;
		}
		return ReturnUITask(uIIntent);
	}

	public void ReturnUITaskWithPrepare(UIIntent _1, Action<bool> _1)
	{
		Debug.Log($"ReturnUITaskWithPrepare task={_1.TargetTaskName}");
		UITaskBase targetTask = GetOrCreateUITask(_1.TargetTaskName);
		targetTask.PrepareForStartOrResume(_1, (bool flag) =>
		{
			if (!flag)
			{
				_1(obj: false);
			}
			else
			{
				_1(obj: true);
				if (!PopIntentUntilReturnTarget(_1))
				{
					Debug.LogError($"ReturnUITask fail intent not in stack task={_1.TargetTaskName}");
					_1(obj: false);
				}
				else
				{
					StartUITaskInternal(targetTask, _1, false);
				}
			}
		});
	}

	public void PauseUITask(string _1)
	{
		UITaskBase uITaskBase = FindUITaskWithName(_1);
		if (uITaskBase != null)
		{
			Debug.Log($"PauseUITask task={_1}");
			uITaskBase.Pause();
		}
	}

	public void StopUITask(string _1)
	{
		UITaskBase uITaskBase = FindUITaskWithName(_1);
		if (uITaskBase != null)
		{
			Debug.Log($"StopUITask task={_1}");
			uITaskBase.Stop();
		}
	}

	private UITaskBase GetOrCreateUITask(string _1)
	{
		if (m_uiTaskDict.TryGetValue(_1, out var value))
		{
			return value;
		}
		if (!m_uiTaskRegDict.TryGetValue(_1, out var value2))
		{
			Debug.LogError($"GetOrCreateUITask fail taskName={_1} not registed");
			return null;
		}
		if (!(ClassLoader.Instance.CreateInstance(value2.m_taskTypeDnName, _1) is UITaskBase uITaskBase))
		{
			Debug.LogError($"GetOrCreateUITask CreateInstance fail taskName={_1}");
			return null;
		}
		GameObjectInstanteUtil.AddGameObjectToCache(uITaskBase);
		if (value2.m_tagList != null)
		{
			foreach (string tag in value2.m_tagList)
			{
				uITaskBase.SetTag(tag);
			}
		}
		uITaskBase.InitlizeBeforeManagerStartIt();
		m_uiTaskDict.set_Item(_1, uITaskBase);
		return uITaskBase;
	}

	public UITaskBase FindUITaskWithName(string _1, bool _1 = true)
	{
		if (!m_uiTaskDict.TryGetValue(_1, out var value))
		{
			if (_1)
			{
				Debug.Log($"FindUITaskWithName Fail task={_1}");
			}
			return null;
		}
		return value;
	}

	private bool StartUITaskInternal<TTaskType>(TTaskType _1, UIIntent _1, bool _1, Action<bool> _1 = null) where TTaskType : UITaskBase
	{
		CloseAllConflictUITask(_1.TargetTaskName);
		if (_1)
		{
			m_uiIntentStack.Add(_1);
		}
		if (!StartOrResumeTask(_1, _1, _1))
		{
			Debug.LogError($"StartUITask fail task={_1.Name}");
			return false;
		}
		return true;
	}

	private bool StartOrResumeTask(UITaskBase _1, UIIntent _1, Action<bool> _1)
	{
		switch (_1.State)
		{
		case Task.TaskState.Init:
			_1.EventOnStop += OnUITaskStop;
			return _1.Start(_1, _1);
		case Task.TaskState.Running:
			return _1.OnNewIntent(_1, _1);
		case Task.TaskState.Paused:
			return _1.Resume(_1, _1);
		case Task.TaskState.Stopped:
			Debug.LogError($"StartOrResumeTask fail in TaskState.Stopped task={_1.Name}");
			return false;
		default:
			return false;
		}
	}

	private bool PopIntentUntilReturnTarget(UIIntent _1)
	{
		if (!m_uiIntentStack.Contains(_1))
		{
			return false;
		}
		for (int num = m_uiIntentStack.Count - 1; num >= 0; num--)
		{
			UIIntent uIIntent = m_uiIntentStack.get_Item(num);
			if (uIIntent == _1)
			{
				break;
			}
			m_uiIntentStack.Remove(uIIntent);
		}
		return true;
	}

	public void RemoveIntentFromStack(UIIntent _1)
	{
		foreach (UIIntent item in m_uiIntentStack)
		{
			if (item == _1)
			{
				m_uiIntentStack.Remove(item);
				break;
			}
		}
	}

	private void OnUITaskStop(Task _1)
	{
		Debug.Log("UIManager::OnUITaskStop " + _1.Name);
		if (m_uiTaskDict.ContainsKey(_1.Name))
		{
			m_uiTaskDict.Remove(_1.Name);
		}
	}

	private void OnUITaskStopDuringPrepare(Task _1)
	{
		m_isTaskStopDuringPrepare = true;
		if (m_uiTaskDict.ContainsKey(_1.Name))
		{
			m_uiTaskDict.Remove(_1.Name);
		}
	}

	public void OnUITaskNotify(UITaskBase _1, UITaskNotifyType _1, string _1)
	{
		if (EventOnUITaskNotify != null)
		{
			EventOnUITaskNotify(_1, _1.ToString(), _1);
		}
	}

	private void CloseAllConflictUITask(string _1)
	{
		if (!m_uiTaskRegDict.TryGetValue(_1, out var value))
		{
			return;
		}
		int taskGroup = value.m_taskGroup;
		List<int> list = null;
		if (m_uiTaskGroupConflictList.Count > taskGroup)
		{
			list = m_uiTaskGroupConflictList.get_Item(taskGroup);
		}
		if (list == null || list.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, UITaskBase> item in m_uiTaskDict)
		{
			if (m_uiTaskRegDict.TryGetValue(item.Value.Name, out var value2))
			{
				int taskGroup2 = value2.m_taskGroup;
				if (list.Contains(taskGroup2))
				{
					m_taskList4Stop.Add(item.Value);
				}
			}
		}
		if (m_taskList4Stop.Count == 0)
		{
			return;
		}
		foreach (UITaskBase item2 in m_taskList4Stop)
		{
			item2.Stop();
		}
		m_taskList4Stop.Clear();
	}

	public void StopUITaskByGroup(int _1)
	{
		foreach (KeyValuePair<string, UITaskBase> item in m_uiTaskDict)
		{
			if (m_uiTaskRegDict.TryGetValue(item.Value.Name, out var value) && value.m_taskGroup == _1)
			{
				m_taskList4Stop.Add(item.Value);
			}
		}
		if (m_taskList4Stop.Count == 0)
		{
			return;
		}
		foreach (UITaskBase item2 in m_taskList4Stop)
		{
			item2.Stop();
		}
		m_taskList4Stop.Clear();
	}

	public void PauseUITaskByGroup(int _1)
	{
		foreach (KeyValuePair<string, UITaskBase> item in m_uiTaskDict)
		{
			if (m_uiTaskRegDict.TryGetValue(item.Value.Name, out var value) && value.m_taskGroup == _1)
			{
				m_taskList4Stop.Add(item.Value);
			}
		}
		if (m_taskList4Stop.Count == 0)
		{
			return;
		}
		foreach (UITaskBase item2 in m_taskList4Stop)
		{
			item2.Pause();
		}
		m_taskList4Stop.Clear();
	}

	public void PauseUITaskByTag(string _1, bool _1 = false)
	{
		foreach (KeyValuePair<string, UITaskBase> item in m_uiTaskDict)
		{
			if (!_1)
			{
				if (item.Value.HasTag(_1))
				{
					m_taskList4Stop.Add(item.Value);
				}
			}
			else if (!item.Value.HasTag(_1))
			{
				m_taskList4Stop.Add(item.Value);
			}
		}
		if (m_taskList4Stop.Count == 0)
		{
			return;
		}
		foreach (UITaskBase item2 in m_taskList4Stop)
		{
			item2.Pause();
		}
		m_taskList4Stop.Clear();
	}

	public void StopUITaskByTag(string _1, bool _1)
	{
		foreach (KeyValuePair<string, UITaskBase> item in m_uiTaskDict)
		{
			if (!_1)
			{
				if (item.Value.HasTag(_1))
				{
					m_taskList4Stop.Add(item.Value);
				}
			}
			else if (!item.Value.HasTag(_1))
			{
				m_taskList4Stop.Add(item.Value);
			}
		}
		if (m_taskList4Stop.Count == 0)
		{
			return;
		}
		foreach (UITaskBase item2 in m_taskList4Stop)
		{
			item2.Stop();
		}
		m_taskList4Stop.Clear();
	}

	public void RegisterUITaskWithGroup(string _1, TypeDNName _1, int _1, string _1 = null)
	{
		if (!m_uiTaskRegDict.TryGetValue(_1, out var value))
		{
			value = new UITaskRegItem();
			m_uiTaskRegDict.Add(_1, value);
		}
		value.m_taskName = _1;
		value.m_taskTypeDnName = _1;
		value.m_taskGroup = _1;
		value.m_luaModuleName = _1;
	}

	public void RegisterUITaskTag(string _1, string _1)
	{
		if (!m_uiTaskRegDict.TryGetValue(_1, out var value))
		{
			value = new UITaskRegItem();
			value.m_taskName = _1;
			m_uiTaskRegDict.Add(_1, value);
			Debug.LogWarning("<color=red>UIManager::RegisterUITaskTag-Not Find UITaskRegItem, Get A New !</color>");
		}
		else if (value.m_tagList != null)
		{
			value.m_tagList.Add(_1);
		}
		else
		{
			value.m_tagList = new List<string>();
			value.m_tagList.Add(_1);
		}
	}

	public void SetUITaskGroupConflict(uint _1, uint _1)
	{
		if (_1 != _1)
		{
			while (m_uiTaskGroupConflictList.Count < _1 + 1)
			{
				m_uiTaskGroupConflictList.Add(new List<int>());
			}
			while (m_uiTaskGroupConflictList.Count < _1 + 1)
			{
				m_uiTaskGroupConflictList.Add(new List<int>());
			}
			m_uiTaskGroupConflictList.get_Item((int)_1).Add((int)_1);
			m_uiTaskGroupConflictList.get_Item((int)_1).Add((int)_1);
		}
	}

	public void ReturnToLoginUI()
	{
		m_globalUIInputBlockDict.Clear();
		if (EventReturnToLoginUI != null)
		{
			EventReturnToLoginUI(obj: false);
		}
	}

	public bool IsGlobalUIInputEnable()
	{
		return m_globalUIInputBlockDict.Count == 0;
	}

	public void GlobalUIInputEnable(string _1, bool _1)
	{
		int value2;
		if (_1)
		{
			if (m_globalUIInputBlockDict.TryGetValue(_1, out var value))
			{
				if (value == 1)
				{
					m_globalUIInputBlockDict.Remove(_1);
					Debug.Log($"UITaskBase::GlobalUIInputEnable, enableInput ,srcName = {_1}, count = 0");
				}
				else
				{
					m_globalUIInputBlockDict.set_Item(_1, value - 1);
					Debug.Log($"UITaskBase::GlobalUIInputEnable, enableInput, srcName = {_1}, count = {(value - 1).ToString()}");
				}
			}
		}
		else if (m_globalUIInputBlockDict.TryGetValue(_1, out value2))
		{
			m_globalUIInputBlockDict.set_Item(_1, value2 + 1);
			Debug.Log($"UITaskBase::GlobalUIInputEnable, disableInput, srcName = {_1}, count = {(value2 + 1).ToString()}");
		}
		else
		{
			m_globalUIInputBlockDict.set_Item(_1, 1);
			Debug.Log($"UITaskBase::GlobalUIInputEnable, disableInput, srcName = {_1}, count = 1");
		}
		SceneManager.Instance.EnableEventSystem(IsGlobalUIInputEnable());
	}

	public void GlobalUIInputBlockClear(string _1)
	{
		m_globalUIInputBlockDict.Remove(_1);
		SceneManager.Instance.EnableEventSystem(IsGlobalUIInputEnable());
	}

	public void GlobalUIInputClearForReLogin()
	{
		m_globalUIInputBlockDict.Clear();
		SceneManager.Instance.EnableEventSystem(_1: true);
	}

	public void GlobalUIInputBlockForTicks(int _1)
	{
		GlobalUIInputEnable(GetType().Name, _1: false);
		m_delayExecHelper.DelayExec(() =>
		{
			GlobalUIInputEnable(GetType().Name, _1: true);
		}, _1, (uint)Timer.m_currTick);
	}

	public void Tick()
	{
		m_delayExecHelper.Tick((uint)Timer.m_currTick);
		TickPauseTimeOut();
		TickUIActionQueue();
		ProcessAndroidBackKey();
		PrintUIBlockState();
	}

	public void OutputUITaskInfo()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("@@@@    UI Task Info");
		foreach (KeyValuePair<string, UITaskBase> item in m_uiTaskDict)
		{
			stringBuilder.AppendFormat("@@@@    MemUseage Check:                uiTask name : {0} \r\n", item.Key);
		}
		stringBuilder.AppendLine("@@@@    UI Task Info End");
		Debug.LogWarning(stringBuilder.ToString());
	}

	private void ProcessAndroidBackKey()
	{
		if (Application.platform == RuntimePlatform.Android && Input.GetKeyUp(KeyCode.Escape) && EventAndroidBackKeyUp != null)
		{
			EventAndroidBackKeyUp();
		}
	}

	protected void TickPauseTimeOut()
	{
		if ((Timer.m_currTime - m_lastTickPauseTimeOutTime).TotalSeconds < 5.0)
		{
			return;
		}
		m_lastTickPauseTimeOutTime = Timer.m_currTime;
		DateTime dateTime = Timer.m_currTime.AddSeconds(-120.0);
		foreach (KeyValuePair<string, UITaskBase> item in m_uiTaskDict)
		{
			UITaskBase task = item.Value;
			if (task.IsNeedPauseTimeOut && task.State == Task.TaskState.Paused && task.PauseStartTime <= dateTime && m_uiIntentStack.Find((UIIntent uIIntent) => uIIntent.TargetTaskName == task.Name) == null)
			{
				m_taskList4Stop.Add(item.Value);
			}
		}
		if (m_taskList4Stop.Count == 0)
		{
			return;
		}
		foreach (UITaskBase item2 in m_taskList4Stop)
		{
			item2.Stop();
		}
		m_taskList4Stop.Clear();
	}

	private void PrintUIBlockState()
	{
		if (!(m_nextPrintBlockStateTime <= Timer.m_currTime))
		{
			return;
		}
		if (m_globalUIInputBlockDict.Count == 0)
		{
			Debug.Log("[UI锁]-界面解锁状态");
		}
		else
		{
			Debug.Log("[UI锁]-界面锁定状态");
			int num = 1;
			foreach (KeyValuePair<string, int> item in m_globalUIInputBlockDict)
			{
				Debug.Log($"[UI锁]-序号: {num}. 锁定名字: {item.Key}, 锁定次数: {item.Value}");
				num++;
			}
		}
		Debug.Log($"[UI锁]-EventSystem 状态: Active: {SceneManager.Instance.GetEventSystemActiveState()}, Enable: {SceneManager.Instance.GetEventSystemEnableState()}");
		m_nextPrintBlockStateTime = Timer.m_currTime.AddMilliseconds(15000.0);
	}

	public bool StartFullScreenAction(Action _1, Action<Action> _1, FullScreenActionPriority _1)
	{
		if (m_inFullScreenAction)
		{
			if (m_currFullScreenActionPriority > _1)
			{
				return false;
			}
			if (m_currFullScreenActionOnInterrupt == null)
			{
				return false;
			}
			m_currFullScreenActionOnInterrupt(() =>
			{
				StartFullScreenAction(_1, _1, _1);
			});
			return true;
		}
		m_inFullScreenAction = true;
		m_currFullScreenActionPriority = _1;
		m_currFullScreenActionOnInterrupt = _1;
		_1();
		return true;
	}

	public void OnFullScreenActionEnd()
	{
		ClearFullScreenActionInfo();
	}

	public void ClearFullScreenActionInfo()
	{
		m_inFullScreenAction = false;
		m_currFullScreenActionPriority = FullScreenActionPriority.SimpleNpcDialog;
		m_currFullScreenActionOnInterrupt = null;
	}

	public void RegisterUIAction(UIActionQueueItem _1)
	{
		m_uiActionQueue.Add(_1);
		if (_1.m_waitTimeOut != 0)
		{
			_1.m_waitTimeOutTime = Timer.m_currTime.AddMilliseconds(_1.m_waitTimeOut);
		}
		m_uiActionQueue.Sort(UIActionQueueComparsion);
		UpdateBlockGlobalUIInputForActionQueue();
	}

	public void UnregisterUIAction(UIActionQueueItem _1)
	{
		if (m_uiActionQueue.Remove(_1))
		{
			UpdateBlockGlobalUIInputForActionQueue();
		}
	}

	public void ClearCurrRunningUIAction()
	{
		if (m_currRuningUIAction != null)
		{
			OnUIActionEnd(m_currRuningUIAction);
		}
	}

	public void ClearActionQueue()
	{
		m_uiActionQueueBlockerList.Clear();
		m_uiActionQueue.Clear();
		m_currRuningUIAction = null;
		m_currRuningUIActionTimeOut = null;
		m_blockGlobalUIInputForWaitingItem = false;
	}

	protected void TickUIActionQueue()
	{
		bool flag = false;
		DateTime currTime = Timer.m_currTime;
		if (m_currRuningUIAction != null)
		{
			if (m_currRuningUIActionTimeOut.HasValue && m_currRuningUIActionTimeOut.Value < currTime)
			{
				m_currRuningUIAction.OnEnd();
			}
		}
		else
		{
			if (m_uiActionQueue.Count == 0)
			{
				return;
			}
			for (int num = m_uiActionQueue.Count - 1; num >= 0; num--)
			{
				m_currRuningUIAction = m_uiActionQueue.get_Item(num);
				bool onlyTryOnce = m_currRuningUIAction.m_onlyTryOnce;
				if (m_currRuningUIAction.m_waitTimeOutTime.HasValue && m_currRuningUIAction.m_waitTimeOutTime < currTime)
				{
					m_currRuningUIAction = null;
					m_uiActionQueue.RemoveAt(num);
					flag = true;
				}
				else
				{
					if (m_currRuningUIAction != null && m_currRuningUIAction.m_cbCanStart != null && !m_currRuningUIAction.m_cbCanStart())
					{
						m_currRuningUIAction = null;
						if (onlyTryOnce)
						{
							m_uiActionQueue.RemoveAt(num);
							flag = true;
						}
					}
					else
					{
						m_uiActionQueue.RemoveAt(num);
						flag = true;
					}
					if (m_currRuningUIAction != null)
					{
						if (m_currRuningUIAction.m_processTimeOut != 0)
						{
							m_currRuningUIActionTimeOut = Timer.m_currTime.AddMilliseconds(m_currRuningUIAction.m_processTimeOut);
						}
						m_currRuningUIAction.m_cbOnStart();
						if (m_currRuningUIAction != null && m_currRuningUIAction.m_blockGlobalUIInputForProcessing)
						{
							GlobalUIInputEnable(m_currRuningUIAction.ToString(), _1: false);
						}
						break;
					}
				}
			}
			if (flag)
			{
				UpdateBlockGlobalUIInputForActionQueue();
			}
		}
	}

	protected void OnUIActionEnd(UIActionQueueItem _1)
	{
		if (m_currRuningUIAction == _1)
		{
			m_currRuningUIAction = null;
			m_currRuningUIActionTimeOut = null;
		}
		if (_1.m_blockGlobalUIInputForProcessing)
		{
			GlobalUIInputEnable(_1.ToString(), _1: true);
		}
		UpdateBlockGlobalUIInputForActionQueue();
	}

	private void UpdateBlockGlobalUIInputForActionQueue()
	{
		bool flag = false;
		foreach (UIActionQueueItem item in m_uiActionQueue)
		{
			if (item.m_blockGlobalUIInputForWaiting)
			{
				flag = true;
				break;
			}
		}
		if (flag && !m_blockGlobalUIInputForWaitingItem)
		{
			m_blockGlobalUIInputForWaitingItem = true;
			GlobalUIInputEnable("UpdateBlockGlobalUIInputForActionQueue", _1: false);
		}
		else if (!flag && m_blockGlobalUIInputForWaitingItem)
		{
			m_blockGlobalUIInputForWaitingItem = false;
			GlobalUIInputEnable("UpdateBlockGlobalUIInputForActionQueue", _1: true);
		}
		bool flag2 = m_currRuningUIAction != null && m_currRuningUIAction.m_ignoreBlockGlobalUIInputForWaitingInProcessing;
		if (m_blockGlobalUIInputForWaitingItem & flag2)
		{
			m_blockGlobalUIInputForWaitingItem = false;
			GlobalUIInputEnable("UpdateBlockGlobalUIInputForActionQueue", _1: true);
		}
	}

	public bool IsUIActionQueueItemExist(string _1)
	{
		if (m_currRuningUIAction != null && m_currRuningUIAction.m_name == _1)
		{
			return true;
		}
		foreach (UIActionQueueItem item in m_uiActionQueue)
		{
			if (item.m_name == _1)
			{
				return true;
			}
		}
		return false;
	}

	private static int UIActionQueueComparsion(UIActionQueueItem _1, UIActionQueueItem _1)
	{
		if (_1.m_priority < _1.m_priority)
		{
			return -1;
		}
		if (_1.m_priority == _1.m_priority)
		{
			return 0;
		}
		return 1;
	}
}
