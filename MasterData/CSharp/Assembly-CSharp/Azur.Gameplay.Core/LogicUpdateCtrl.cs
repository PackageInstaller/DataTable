using System;
using System.Collections.Generic;
using System.Threading;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Monitor;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Core;

public class LogicUpdateCtrl : MonoBehaviour
{
	private struct ActionLogicUpdateEntry
	{
		public Action action;

		public LogicUpdate wrapper;
	}

	private static LogicUpdateCtrl _instance;

	private static double _aliveTime = 0.0;

	private static int _aliveCheckDelayFrame = 0;

	public static volatile bool isPaused = false;

	public static volatile bool isProfilerEnabled = false;

	public static volatile bool isFrameDebuggerEnabled = false;

	private UpdateMonitor _monitor;

	private byte _updateIndex;

	private List<LogicUpdate> _logicUpdates;

	private HashSet<LogicUpdate> _canRepeatLogicUpdates;

	private List<RenderUpdateEntry> _renderUpdates;

	private List<Action> _engineLateUpdates;

	private List<Action> _finalLateUpdates;

	private List<ActionLogicUpdateEntry> _actionLogicUpdates;

	private List<RenderUpdateEntry> _afterLogicUpdates;

	private GameplayConfig _config;

	private double _logicFramerateBudgetCreditTicks;

	private double _logicFramerateRoundCompletionCredit;

	private uint _logicFramerateActiveRound;

	private uint _logicFramerateCompletedRound;

	private long _logicFramerateEstimatedRoundCostTicks = LiteStopwatch._Milliseconds2Ticks(1.0);

	private long _logicFramerateCurrentRoundCostTicks;

	private float _lastLogicUpdateCtrlUpdateRealtime = -1f;

	private float _averageLogicUpdateCtrlUpdateDeltaTime;

	private bool _pendingLogicUpdateCtrlRoundSample = true;

	private const double LogicFramerateRoundCostLerp = 0.2;

	private const double LogicFramerateMinRoundCostMs = 0.1;

	private const double LogicFramerateMaxCreditRounds = 2.0;

	public static readonly Macro.AzurQualityConfig<float> azurQualityConfig_gameplayTimestop = new Macro.AzurQualityConfig<float>(0f, (float _v) =>
	{
		Instance.SetLogicUpdateLimit(_v);
	});

	public static readonly Macro.AzurQualityConfig<float> azurQualityConfig_azurplayTimestop = new Macro.AzurQualityConfig<float>(0f, (float _v) =>
	{
		AzurPlay.SetAzurPlayUpdateLimit(_v);
	});

	public static LogicUpdateCtrl Instance
	{
		get
		{
			if (_instance == null)
			{
				CreateInstance(null);
			}
			return _instance;
		}
	}

	public static bool IsCreated => _instance != null;

	public static double aliveTime
	{
		get
		{
			return Interlocked.CompareExchange(ref _aliveTime, 0.0, 0.0);
		}
		set
		{
			Interlocked.Exchange(ref _aliveTime, value);
		}
	}

	public static int aliveCheckDelayFrame
	{
		get
		{
			return Interlocked.CompareExchange(ref _aliveCheckDelayFrame, 0, 0);
		}
		set
		{
			Interlocked.Exchange(ref _aliveCheckDelayFrame, value);
		}
	}

	public float LogicUpdateCtrlUpdateAveDeltaTime => _averageLogicUpdateCtrlUpdateDeltaTime;

	public float LogicUpdateCtrlUpdateFrequency
	{
		get
		{
			if (!(_averageLogicUpdateCtrlUpdateDeltaTime > 0f))
			{
				return 0f;
			}
			return 1f / _averageLogicUpdateCtrlUpdateDeltaTime;
		}
	}

	public static event Action ApplicationResumed;

	public static LogicUpdateCtrl CreateInstance(Transform transform)
	{
		if (_instance == null)
		{
			GameObject gameObject = new GameObject("LogicUpdate");
			gameObject.transform.SetParent(transform);
			_instance = gameObject.AddComponent<LogicUpdateCtrl>();
			_instance.Ctor();
		}
		return _instance;
	}

	private void Ctor()
	{
		_monitor = new UpdateMonitor();
		_logicUpdates = new List<LogicUpdate>();
		_canRepeatLogicUpdates = new HashSet<LogicUpdate>();
		_renderUpdates = new List<RenderUpdateEntry>();
		_engineLateUpdates = new List<Action>();
		_finalLateUpdates = new List<Action>();
		_actionLogicUpdates = new List<ActionLogicUpdateEntry>();
		_afterLogicUpdates = new List<RenderUpdateEntry>();
		_updateIndex = 0;
		_config = new GameplayConfig();
		azurQualityConfig_gameplayTimestop.Active = true;
		azurQualityConfig_azurplayTimestop.Active = true;
	}

	private void OnApplicationPause(bool pause)
	{
		aliveTime = MonotonicTime.NowSeconds();
		aliveCheckDelayFrame = 0;
		bool flag = isPaused;
		isPaused = pause;
		if (flag && !pause)
		{
			NotifyApplicationResumed();
		}
	}

	private void OnApplicationFocus(bool focus)
	{
		aliveTime = MonotonicTime.NowSeconds();
		aliveCheckDelayFrame = 0;
		bool flag = isPaused;
		isPaused = !focus;
		if (flag & focus)
		{
			NotifyApplicationResumed();
		}
	}

	private static void NotifyApplicationResumed()
	{
		try
		{
			ApplicationResumed?.Invoke();
			EventAdapter<EWorldEvent>.instance?.Dispatch(EWorldEvent.OnApplicationResumed);
		}
		catch (Exception ex)
		{
			MJLog.LogException(ex);
		}
	}

	private void Update()
	{
		aliveTime = MonotonicTime.NowSeconds();
		aliveCheckDelayFrame = 0;
		for (byte b = 0; b < _renderUpdates.Count; b++)
		{
			try
			{
				_renderUpdates.get_Item((int)b).action();
			}
			catch (Exception ex)
			{
				MJLog.LogException(ex);
			}
		}
		_monitor.ExecutableTicks = ((_config.perLogicUpdateTicks <= 0) ? 999999999 : _config.perLogicUpdateTicks);
		if (IsLogicFramerateGateEnabled())
		{
			AccumulateDynamicLogicRoundBudget();
			BeginDynamicLogicRoundIfNeeded();
			_monitor.ExecutableTicks = Math.Min(_monitor.ExecutableTicks, GetCurrentDynamicLogicFrameBudgetTicks());
		}
		else
		{
			ResetDynamicLogicFramerateState();
			_monitor.ResetLogicFramerateContext(enabled: false, 0u, waitingCompletionCredit: false);
		}
		if (IsLogicFramerateGateEnabled())
		{
			RunSingleLogicFrameNoRepeat();
		}
		else
		{
			SampleLogicUpdateCtrlRoundStartIfNeeded();
			for (int i = 0; i < _logicUpdates.Count; i++)
			{
				LogicUpdate logicUpdate = _logicUpdates.get_Item(i);
				_monitor.StartUpdateMonitor();
				_monitor.complete = true;
				PrepareLogicFramerateMonitorContext();
				try
				{
					logicUpdate(_monitor);
				}
				catch (Exception arg)
				{
					MJLog.LogError("业务逻辑帧出错: {0}", arg);
					_monitor.complete = true;
				}
				_monitor.StopUpdateMonitor();
				FinalizeLogicFramerateMonitorContext();
				_monitor.ExecutableTicks -= _monitor.RunningTicks;
			}
			CompleteLogicUpdateCtrlRound();
		}
		if (_afterLogicUpdates.Count <= 0)
		{
			return;
		}
		for (int j = 0; j < _afterLogicUpdates.Count; j++)
		{
			try
			{
				_afterLogicUpdates.get_Item(j).action();
			}
			catch (Exception ex2)
			{
				MJLog.LogException(ex2);
			}
		}
	}

	private bool IsLogicFramerateGateEnabled()
	{
		return Macro.LOGIC_MAX_FRAMERATE > 0f;
	}

	private void PrepareLogicFramerateMonitorContext()
	{
		bool flag = IsLogicFramerateGateEnabled();
		if (flag)
		{
			BeginDynamicLogicRoundIfNeeded();
		}
		_monitor.ResetLogicFramerateContext(flag, flag ? _logicFramerateActiveRound : 0u, flag && IsWaitingCompletionCreditForCurrentDynamicLogicRound());
	}

	private void FinalizeLogicFramerateMonitorContext()
	{
		if (IsLogicFramerateGateEnabled())
		{
			ConsumeDynamicLogicRoundBudget(_monitor.RunningTicks);
		}
	}

	private void ResetDynamicLogicFramerateState()
	{
		_logicFramerateBudgetCreditTicks = 0.0;
		_logicFramerateRoundCompletionCredit = 0.0;
		_logicFramerateEstimatedRoundCostTicks = LiteStopwatch._Milliseconds2Ticks(1.0);
		_logicFramerateCurrentRoundCostTicks = 0L;
		_logicFramerateActiveRound = 0u;
		_logicFramerateCompletedRound = 0u;
	}

	private void BeginDynamicLogicRoundIfNeeded()
	{
		if (_logicFramerateActiveRound == 0)
		{
			_logicFramerateActiveRound = _logicFramerateCompletedRound + 1;
			_logicFramerateCurrentRoundCostTicks = 0L;
		}
	}

	private void AccumulateDynamicLogicRoundBudget()
	{
		double num = Macro.LOGIC_MAX_FRAMERATE;
		if (!(num <= 0.0))
		{
			double num2 = Time.unscaledDeltaTime;
			if (!(num2 <= 0.0))
			{
				double num3 = 1.0 / num;
				double num4 = num2 / num3;
				_logicFramerateRoundCompletionCredit = Math.Min(2.0, _logicFramerateRoundCompletionCredit + num4);
				_logicFramerateBudgetCreditTicks = Math.Min((double)_logicFramerateEstimatedRoundCostTicks * 2.0, _logicFramerateBudgetCreditTicks + (double)_logicFramerateEstimatedRoundCostTicks * num4);
			}
		}
	}

	private long GetCurrentDynamicLogicFrameBudgetTicks()
	{
		if (_logicFramerateBudgetCreditTicks <= 0.0)
		{
			return 0L;
		}
		return (long)_logicFramerateBudgetCreditTicks;
	}

	private void ConsumeDynamicLogicRoundBudget(long consumedTicks)
	{
		if (consumedTicks > 0)
		{
			_logicFramerateBudgetCreditTicks = Math.Max(0.0, _logicFramerateBudgetCreditTicks - (double)consumedTicks);
			_logicFramerateCurrentRoundCostTicks += consumedTicks;
		}
	}

	private bool IsWaitingCompletionCreditForCurrentDynamicLogicRound()
	{
		return _logicFramerateRoundCompletionCredit + 1E-09 < 1.0;
	}

	private void CompleteDynamicLogicRound(long roundCostTicks)
	{
		long val = LiteStopwatch._Milliseconds2Ticks(0.1);
		if (roundCostTicks > 0)
		{
			double num = (double)_logicFramerateEstimatedRoundCostTicks * 0.8 + (double)roundCostTicks * 0.2;
			_logicFramerateEstimatedRoundCostTicks = Math.Max(val, (long)num);
		}
		else
		{
			_logicFramerateEstimatedRoundCostTicks = Math.Max(val, _logicFramerateEstimatedRoundCostTicks);
		}
		_logicFramerateCompletedRound = _logicFramerateActiveRound;
		_logicFramerateActiveRound = 0u;
		_logicFramerateCurrentRoundCostTicks = 0L;
		_logicFramerateRoundCompletionCredit = Math.Max(0.0, _logicFramerateRoundCompletionCredit - 1.0);
	}

	private void SampleLogicUpdateCtrlUpdateDeltaTime()
	{
		float unscaledTime = Time.unscaledTime;
		if (_lastLogicUpdateCtrlUpdateRealtime >= 0f)
		{
			float num = unscaledTime - _lastLogicUpdateCtrlUpdateRealtime;
			_averageLogicUpdateCtrlUpdateDeltaTime = ((_averageLogicUpdateCtrlUpdateDeltaTime <= 0f) ? num : Mathf.Lerp(_averageLogicUpdateCtrlUpdateDeltaTime, num, 0.15f));
		}
		_lastLogicUpdateCtrlUpdateRealtime = unscaledTime;
	}

	private void SampleLogicUpdateCtrlRoundStartIfNeeded()
	{
		if (_pendingLogicUpdateCtrlRoundSample)
		{
			SampleLogicUpdateCtrlUpdateDeltaTime();
			_pendingLogicUpdateCtrlRoundSample = false;
		}
	}

	private void MarkNextLogicUpdateCtrlRoundSample()
	{
		_pendingLogicUpdateCtrlRoundSample = true;
	}

	private void CompleteLogicUpdateCtrlRound()
	{
		MarkNextLogicUpdateCtrlRoundSample();
		if (IsLogicFramerateGateEnabled())
		{
			CompleteDynamicLogicRound(_logicFramerateCurrentRoundCostTicks);
		}
	}

	private void RunSingleLogicFrameNoRepeat()
	{
		if (_logicUpdates.Count == 0 || _monitor.ExecutableTicks <= 0)
		{
			return;
		}
		SampleLogicUpdateCtrlRoundStartIfNeeded();
		if (!IsLogicFramerateGateEnabled() && _config.perLogicUpdateTicks <= 0)
		{
			for (byte b = _updateIndex; b < _logicUpdates.Count; b++)
			{
				LogicUpdate logicUpdate = _logicUpdates.get_Item((int)b);
				_monitor.StartUpdateMonitor();
				_monitor.complete = true;
				PrepareLogicFramerateMonitorContext();
				try
				{
					logicUpdate(_monitor);
				}
				catch (Exception arg)
				{
					MJLog.LogError("业务逻辑帧出错: {0}", arg);
					_monitor.complete = true;
				}
				_monitor.StopUpdateMonitor();
				FinalizeLogicFramerateMonitorContext();
				if (!_monitor.complete)
				{
					_updateIndex = b;
					return;
				}
			}
			_updateIndex = 0;
			CompleteLogicUpdateCtrlRound();
			return;
		}
		for (byte b2 = _updateIndex; b2 < _logicUpdates.Count; b2++)
		{
			LogicUpdate logicUpdate2 = _logicUpdates.get_Item((int)b2);
			_monitor.StartUpdateMonitor();
			_monitor.complete = true;
			PrepareLogicFramerateMonitorContext();
			try
			{
				logicUpdate2(_monitor);
			}
			catch (Exception arg2)
			{
				MJLog.LogError("业务逻辑帧出错: {0}", arg2);
				_monitor.complete = true;
			}
			_monitor.StopUpdateMonitor();
			FinalizeLogicFramerateMonitorContext();
			long num = _monitor.ExecutableTicks - _monitor.RunningTicks;
			if (num <= 0)
			{
				_updateIndex = (_monitor.complete ? ((byte)((b2 + 1) % _logicUpdates.Count)) : b2);
				if (_monitor.complete && _updateIndex == 0)
				{
					CompleteLogicUpdateCtrlRound();
				}
				return;
			}
			_monitor.ExecutableTicks = num;
			if (!_monitor.complete)
			{
				_updateIndex = b2;
				return;
			}
		}
		_updateIndex = 0;
		CompleteLogicUpdateCtrlRound();
	}

	private void LateUpdate()
	{
		for (byte b = 0; b < _engineLateUpdates.Count; b++)
		{
			try
			{
				_engineLateUpdates.get_Item((int)b)();
			}
			catch (Exception ex)
			{
				MJLog.LogException(ex);
			}
		}
		for (byte b2 = 0; b2 < _finalLateUpdates.Count; b2++)
		{
			try
			{
				_finalLateUpdates.get_Item((int)b2)();
			}
			catch (Exception ex2)
			{
				MJLog.LogException(ex2);
			}
		}
	}

	public void AddLogicUpdate(LogicUpdate logicUpdate, bool canRepeatInFrame = false)
	{
		_logicUpdates.Add(logicUpdate);
		if (canRepeatInFrame)
		{
			_canRepeatLogicUpdates.Add(logicUpdate);
		}
	}

	public void RemoveLogicUpdate(LogicUpdate logicUpdate)
	{
		_logicUpdates.Remove(logicUpdate);
		_canRepeatLogicUpdates.Remove(logicUpdate);
	}

	public void AddRenderUpdate(Action renderUpdate, string name = null)
	{
		_renderUpdates.Add(new RenderUpdateEntry
		{
			action = renderUpdate,
			name = (name ?? (((renderUpdate.Target != null) ? renderUpdate.Target.GetType().Name : renderUpdate.Method.DeclaringType?.Name) + ".RenderUpdate"))
		});
	}

	public void RemoveRenderUpdate(Action renderUpdate)
	{
		for (int num = _renderUpdates.Count - 1; num >= 0; num--)
		{
			if (_renderUpdates.get_Item(num).action == renderUpdate)
			{
				_renderUpdates.RemoveAt(num);
				break;
			}
		}
	}

	public void AddEngineLateUpdate(Action renderUpdate)
	{
		_engineLateUpdates.Add(renderUpdate);
	}

	public void RemoveEngineLateUpdate(Action renderUpdate)
	{
		_engineLateUpdates.Remove(renderUpdate);
	}

	public void AddFinalLateUpdate(Action finalUpdate)
	{
		_finalLateUpdates.Add(finalUpdate);
	}

	public void RemoveFinalLateUpdate(Action finalUpdate)
	{
		_finalLateUpdates.Remove(finalUpdate);
	}

	public void AddLogicUpdateAction(Action action, string remark)
	{
		LogicUpdate logicUpdate = (UpdateMonitor monitor) =>
		{
			action();
		};
		_actionLogicUpdates.Add(new ActionLogicUpdateEntry
		{
			action = action,
			wrapper = logicUpdate
		});
		_logicUpdates.Add(logicUpdate);
	}

	public void RemoveLogicUpdateAction(Action action)
	{
		for (int num = _actionLogicUpdates.Count - 1; num >= 0; num--)
		{
			if (_actionLogicUpdates.get_Item(num).action == action)
			{
				_logicUpdates.Remove(_actionLogicUpdates.get_Item(num).wrapper);
				_actionLogicUpdates.RemoveAt(num);
				break;
			}
		}
	}

	public void AddAfterLogicUpdate(Action action, string remark)
	{
		_afterLogicUpdates.Add(new RenderUpdateEntry
		{
			action = action,
			name = (remark ?? (((action.Target != null) ? action.Target.GetType().Name : action.Method.DeclaringType?.Name) + ".AfterLogicUpdate"))
		});
	}

	public void RemoveAfterLogicUpdate(Action action)
	{
		for (int num = _afterLogicUpdates.Count - 1; num >= 0; num--)
		{
			if (_afterLogicUpdates.get_Item(num).action == action)
			{
				_afterLogicUpdates.RemoveAt(num);
				break;
			}
		}
	}

	public void SetLogicUpdateLimit(float ms)
	{
		long perLogicUpdateTicks = (long)(ms * 10000f);
		_config.perLogicUpdateTicks = perLogicUpdateTicks;
	}

	public float GetLogicUpdateLimit()
	{
		return (float)_config.perLogicUpdateTicks * 1f / 10000f;
	}
}
