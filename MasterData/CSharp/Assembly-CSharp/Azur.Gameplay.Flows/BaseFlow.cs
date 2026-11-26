using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public class BaseFlow
{
	protected enum EFlowStatus
	{
		Idle,
		Running,
		Complete
	}

	private struct CutWorldTaskCostRecord
	{
		public int step;

		public string taskName;

		public EFlowTaskType taskType;

		public int startFrame;

		public int endFrame;

		public long costMs;
	}

	private FlowSetting _setting;

	private Action _onStart;

	private Action _onEnd;

	private Action<float> _onProcessing;

	private bool _assetTimeLimitDisabled;

	private CancellationTokenSource _startCancellationSource;

	protected EFlowStatus _status;

	private List<FlowTaskArgs> _taskArgs;

	private int _taskStep;

	private int _totalTaskCount;

	private float _totalWeight;

	private readonly List<float> _taskWeightRatios = new List<float>();

	private float _progress;

	private float _diagnosticLastProgress;

	private float _diagnosticLastProgressTime;

	private float _fakeElapsed;

	private int _fakeStep = -1;

	private int _finishRemainFrames;

	private FlowTask _curTask;

	private float m_FirstStepStartTime;

	private float m_TempTime;

	private readonly Stopwatch m_TaskCostWatch = new Stopwatch();

	private readonly List<CutWorldTaskCostRecord> m_CutWorldTaskCostRecords = new List<CutWorldTaskCostRecord>();

	private int m_TaskCostStartFrame;

	public EFlowType FlowType => _setting.flowType;

	internal bool completed => _status == EFlowStatus.Complete;

	public float Progress => _progress;

	internal bool FinishHolding
	{
		get
		{
			if (_status == EFlowStatus.Complete)
			{
				return _finishRemainFrames > 0;
			}
			return false;
		}
	}

	public FlowTask CurTask => _curTask;

	internal int TaskStep => _taskStep;

	internal int TotalTaskCount => _totalTaskCount;

	internal string StatusName => _status.ToString();

	internal float DiagnosticStalledSeconds => Mathf.Max(0f, Time.realtimeSinceStartup - _diagnosticLastProgressTime);

	protected CancellationToken StartCancellationToken => _startCancellationSource?.Token ?? CancellationToken.None;

	public void InitSetting(FlowSetting setting)
	{
		_taskArgs = new List<FlowTaskArgs>();
		_setting = setting;
		_totalTaskCount = _setting.loadingTask.Count;
		InitTaskWeightRatios();
		Reset();
	}

	private void InitTaskWeightRatios()
	{
		_taskWeightRatios.Clear();
		_totalWeight = 0f;
		for (int i = 0; i < _totalTaskCount; i++)
		{
			int num = ((!FlowDefine.taskProgressWeightDict.TryGetValue(_setting.loadingTask.get_Item(i), out var value)) ? 1 : value);
			_totalWeight += num;
			_taskWeightRatios.Add(num);
		}
		for (int j = 0; j < _taskWeightRatios.Count; j++)
		{
			_taskWeightRatios.set_Item(j, (_totalWeight > 0f) ? (_taskWeightRatios.get_Item(j) / _totalWeight) : (1f / (float)_totalTaskCount));
		}
	}

	public void Reset()
	{
		_startCancellationSource?.Cancel();
		RestoreAssetTimeLimit();
		_onStart = null;
		_onEnd = null;
		_onProcessing = null;
		_curTask = null;
		_taskStep = -1;
		_status = EFlowStatus.Idle;
		_progress = 0f;
		_diagnosticLastProgress = 0f;
		_diagnosticLastProgressTime = Time.realtimeSinceStartup;
		_fakeStep = -1;
		_fakeElapsed = 0f;
		_finishRemainFrames = 0;
		if (Macro.isCutWorldTaskCostSummary)
		{
			m_TaskCostWatch.Reset();
			m_TaskCostStartFrame = 0;
			m_CutWorldTaskCostRecords.Clear();
		}
		for (int i = 0; i < _taskArgs.Count; i++)
		{
			GameFlow.pool.ReleaseTaskArgs(_taskArgs.get_Item(i));
		}
		_taskArgs.Clear();
		OnReset();
	}

	public async void Start(BaseFlowArgs args)
	{
		CancellationTokenSource cancellationSource = (_startCancellationSource = new CancellationTokenSource());
		CancellationToken cancellationToken = cancellationSource.Token;
		try
		{
			if (args != null)
			{
				_onStart = args.onFlowStart;
				_onProcessing = args.onProcessing;
				_onEnd = args.onFlowEnd;
				args.taskArgsList.ForEach((FlowTaskArgs t) =>
				{
					_taskArgs.Add(t);
				});
			}
			if (Macro.isCutWorldTaskCostSummary && FlowType == EFlowType.CutWorld)
			{
				m_TaskCostWatch.Restart();
				m_TaskCostStartFrame = Time.frameCount;
			}
			await OnStart();
			cancellationToken.ThrowIfCancellationRequested();
			DisableAssetTimeLimit();
			if (Macro.isCutWorldTaskCostSummary && FlowType == EFlowType.CutWorld)
			{
				m_CutWorldTaskCostRecords.Add(new CutWorldTaskCostRecord
				{
					step = -1,
					taskName = "OnStart",
					taskType = (EFlowTaskType)0,
					startFrame = m_TaskCostStartFrame,
					endFrame = Time.frameCount,
					costMs = m_TaskCostWatch.ElapsedMilliseconds
				});
			}
			_onStart?.Invoke();
			m_TempTime = 0f;
			StartNextTask();
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
		}
		catch (Exception exception)
		{
			RestoreAssetTimeLimit();
			UnityEngine.Debug.LogException(exception);
		}
		finally
		{
			if (_startCancellationSource == cancellationSource)
			{
				_startCancellationSource = null;
			}
			cancellationSource.Dispose();
		}
	}

	public T GetTaskRunningArgs<T>() where T : FlowTaskArgs
	{
		for (int i = 0; i < _taskArgs.Count; i++)
		{
			if (_taskArgs.get_Item(i) is T result)
			{
				return result;
			}
		}
		return null;
	}

	public void Update()
	{
		switch (_status)
		{
		case EFlowStatus.Running:
			_curTask.Update();
			OnUpdate();
			_progress = UpdateProgress();
			if (Mathf.Abs(_progress - _diagnosticLastProgress) > 0.0001f)
			{
				_diagnosticLastProgress = _progress;
				_diagnosticLastProgressTime = Time.realtimeSinceStartup;
			}
			_onProcessing?.Invoke(_progress);
			if (_curTask.IsComplete())
			{
				RecordCutWorldTaskCost();
				_curTask.End();
				TryStartNextTask();
			}
			break;
		case EFlowStatus.Complete:
			if (_finishRemainFrames > 0)
			{
				_finishRemainFrames--;
				if (_progress < 1f)
				{
					_progress = Mathf.Min(1f, _progress + 1f / (float)FlowDefine.FINISH_FRAME_COUNT);
				}
				OnUpdate();
				_onProcessing?.Invoke(_progress);
			}
			break;
		}
	}

	private void TryStartNextTask()
	{
		StartNextTask();
	}

	private void StartNextTask()
	{
		switch (_status)
		{
		case EFlowStatus.Idle:
			_taskStep++;
			break;
		case EFlowStatus.Running:
			_curTask.Reset();
			_curTask = null;
			_taskStep++;
			break;
		}
		if (_taskStep < _totalTaskCount)
		{
			_curTask = GameFlow.pool.FetchTask(_setting.loadingTask.get_Item(_taskStep));
			if (_taskStep == 0)
			{
				m_FirstStepStartTime = Time.time;
			}
			m_TempTime = Time.time;
			if (Macro.isCutWorldTaskCostSummary && FlowType == EFlowType.CutWorld)
			{
				m_TaskCostWatch.Restart();
				m_TaskCostStartFrame = Time.frameCount;
			}
			_curTask.Start(this);
			_diagnosticLastProgress = _progress;
			_diagnosticLastProgressTime = Time.realtimeSinceStartup;
			_status = EFlowStatus.Running;
		}
		else
		{
			LogCutWorldTaskCostSummary();
			_status = EFlowStatus.Complete;
			_finishRemainFrames = FlowDefine.FINISH_FRAME_COUNT;
		}
	}

	private void RecordCutWorldTaskCost()
	{
		if (Macro.isCutWorldTaskCostSummary && FlowType == EFlowType.CutWorld && _curTask != null)
		{
			m_CutWorldTaskCostRecords.Add(new CutWorldTaskCostRecord
			{
				step = _taskStep,
				taskName = _curTask.GetType().Name,
				taskType = _setting.loadingTask.get_Item(_taskStep),
				startFrame = m_TaskCostStartFrame,
				endFrame = Time.frameCount,
				costMs = m_TaskCostWatch.ElapsedMilliseconds
			});
		}
	}

	private void LogCutWorldTaskCostSummary()
	{
		if (!Macro.isCutWorldTaskCostSummary || FlowType != EFlowType.CutWorld || m_CutWorldTaskCostRecords.Count <= 0)
		{
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		long num = 0L;
		m_CutWorldTaskCostRecords.get_Item(0);
		m_CutWorldTaskCostRecords.get_Item(m_CutWorldTaskCostRecords.Count - 1);
		for (int i = 0; i < m_CutWorldTaskCostRecords.Count; i++)
		{
			CutWorldTaskCostRecord cutWorldTaskCostRecord = m_CutWorldTaskCostRecords.get_Item(i);
			num += cutWorldTaskCostRecord.costMs;
			stringBuilder.AppendFormat("[{0}] {1}/{2} frame:{3}->{4} delta:{5} costMs:{6}", cutWorldTaskCostRecord.step, cutWorldTaskCostRecord.taskType, cutWorldTaskCostRecord.taskName, cutWorldTaskCostRecord.startFrame, cutWorldTaskCostRecord.endFrame, cutWorldTaskCostRecord.endFrame - cutWorldTaskCostRecord.startFrame, cutWorldTaskCostRecord.costMs);
			if (i < m_CutWorldTaskCostRecords.Count - 1)
			{
				stringBuilder.Append('\n');
			}
		}
	}

	[Conditional("DEBUG")]
	[Conditional("RELEASE_ENABLE_GM")]
	public void StartNextTaskManually()
	{
		if (_status != EFlowStatus.Running)
		{
			_status = EFlowStatus.Running;
			StartNextTask();
		}
	}

	internal void Complete()
	{
		try
		{
			OnComplete();
		}
		finally
		{
			RestoreAssetTimeLimit();
		}
	}

	private void DisableAssetTimeLimit()
	{
		_assetTimeLimitDisabled = true;
		AzurAssets.SetOperationSystemMaxTimeSliceByDefault();
	}

	private void RestoreAssetTimeLimit()
	{
		if (_assetTimeLimitDisabled)
		{
			_assetTimeLimitDisabled = false;
			AzurAssets.SetOperationSystemMaxTimeSliceByCustom();
		}
	}

	internal void End()
	{
		_onEnd?.Invoke();
		OnEnd();
	}

	protected virtual void OnReset()
	{
	}

	protected virtual float UpdateProgress()
	{
		float num = 0f;
		for (int i = 0; i < _taskStep; i++)
		{
			num += _taskWeightRatios.get_Item(i);
		}
		if (_fakeStep != _taskStep)
		{
			_fakeStep = _taskStep;
			_fakeElapsed = 0f;
		}
		_fakeElapsed += Time.deltaTime;
		float num2 = 1f - 1f / (1f + _fakeElapsed * FlowDefine.FAKE_PROGRESS_SPEED);
		float taskProgress = _curTask.GetTaskProgress();
		float num3 = ((taskProgress <= 0f) ? num2 : Mathf.Max(taskProgress, num2));
		num += _taskWeightRatios.get_Item(_taskStep) * num3;
		float num4 = num - _progress;
		if (num4 > 0f)
		{
			_progress += num4 * (1f - Mathf.Exp((0f - Time.deltaTime) * FlowDefine.PROGRESS_SMOOTH_SPEED));
		}
		return _progress;
	}

	internal virtual void OnInterrupt()
	{
	}

	protected virtual UniTask OnStart()
	{
		return UniTask.CompletedTask;
	}

	protected virtual void OnUpdate()
	{
	}

	protected virtual void OnComplete()
	{
	}

	protected virtual void OnEnd()
	{
	}
}
