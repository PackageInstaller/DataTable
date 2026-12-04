using System;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Cysharp.Threading.Tasks;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace CSnap.PhysicUtil;

public class RaycastCommandService : IAsyncRaycastService, IService
{
	private class RaycastRequestInfo
	{
		public int startIndex;

		public int commandCount;

		public Action<RaycastCommand, RaycastHit> callback;

		public Action<List<(RaycastCommand, RaycastHit)>> callbackWithMultiResult;
	}

	private List<RaycastRequestInfo> _requestInfos_0;

	private List<RaycastRequestInfo> _requestInfos_1;

	private int _waitingCommandsCount;

	private int _workingCommandsCount;

	private NativeArray<RaycastCommand> _raycastCommands_0;

	private NativeArray<RaycastCommand> _raycastCommands_1;

	private NativeArray<RaycastHit> _raycastResults;

	private JobHandle _raycastHandle;

	private bool _isJobWorking;

	private int _workingIndex;

	private SimulationMode _defaultSimulationMode;

	private float accumulatedTime;

	private int _lastSimulatedFrame = -1;

	private static readonly int[] MaxStepsByQuality = new int[6] { 2, 4, 6, 8, 10, 10 };

	private int _lastScheduleFrameRequested = -1;

	public EServiceType ServiceType => World.GetServiceType("RaycastCommandService");

	private static int GetMaxSimulationStepsPerFrame()
	{
		int num = (int)GameExportDefine.CurrentQuality;
		if (num < 0 || num >= MaxStepsByQuality.Length)
		{
			num = 2;
		}
		return MaxStepsByQuality[num];
	}

	public void Initialize()
	{
		_workingIndex = 0;
		accumulatedTime = 0f;
		_requestInfos_0 = CollectionPool<List<RaycastRequestInfo>, RaycastRequestInfo>.Get();
		_requestInfos_1 = CollectionPool<List<RaycastRequestInfo>, RaycastRequestInfo>.Get();
		if (_raycastCommands_0.IsCreated)
		{
			_raycastCommands_0.Dispose();
		}
		_raycastCommands_0 = new NativeArray<RaycastCommand>(256, Allocator.Persistent);
		if (_raycastCommands_1.IsCreated)
		{
			_raycastCommands_1.Dispose();
		}
		_raycastCommands_1 = new NativeArray<RaycastCommand>(256, Allocator.Persistent);
		if (_raycastResults.IsCreated)
		{
			_raycastResults.Dispose();
		}
		_raycastResults = new NativeArray<RaycastHit>(256, Allocator.Persistent);
	}

	public void PostInitialize()
	{
		_defaultSimulationMode = Physics.simulationMode;
		Physics.simulationMode = SimulationMode.Script;
		RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
	}

	public void PreShutdown()
	{
		if (_requestInfos_0 != null)
		{
			CollectionPool<List<RaycastRequestInfo>, RaycastRequestInfo>.Release(_requestInfos_0);
			_requestInfos_0 = null;
		}
		if (_requestInfos_1 != null)
		{
			CollectionPool<List<RaycastRequestInfo>, RaycastRequestInfo>.Release(_requestInfos_1);
			_requestInfos_1 = null;
		}
		_isJobWorking = false;
		_waitingCommandsCount = 0;
		_workingCommandsCount = 0;
		DisposeAllRaycasts();
	}

	private void DisposeAllRaycasts()
	{
		if (_raycastCommands_0.IsCreated)
		{
			_raycastCommands_0.Dispose();
		}
		if (_raycastCommands_1.IsCreated)
		{
			_raycastCommands_1.Dispose();
		}
		if (_raycastResults.IsCreated)
		{
			_raycastResults.Dispose();
		}
		if (_raycastHandle.IsCompleted)
		{
			_raycastHandle.Complete();
		}
	}

	public void Shutdown()
	{
		Physics.simulationMode = _defaultSimulationMode;
		RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
		DisposeAllRaycasts();
	}

	public void Reset()
	{
	}

	public void RaycastAsync(RaycastCommand command, Action<RaycastCommand, RaycastHit> callback)
	{
		int num = _waitingCommandsCount++;
		NativeArray<RaycastCommand> array = GetWaitingCommands();
		CheckResizeNativeArrays(ref array);
		array.set_Item(num, command);
		RaycastRequestInfo raycastRequestInfo = CSnap.Core.GenericPool<RaycastRequestInfo>.Get();
		raycastRequestInfo.startIndex = num;
		raycastRequestInfo.commandCount = 1;
		raycastRequestInfo.callback = callback;
		raycastRequestInfo.callbackWithMultiResult = null;
		GetWaitingRequestInfos().Add(raycastRequestInfo);
		ScheduleJobsOnce();
	}

	public void BatchRaycastAsync(List<RaycastCommand> commands, Action<List<(RaycastCommand, RaycastHit)>> callback)
	{
		int waitingCommandsCount = _waitingCommandsCount;
		NativeArray<RaycastCommand> array = GetWaitingCommands();
		int num = _waitingCommandsCount + commands.Count;
		CheckResizeNativeArrays(ref array, num);
		for (int i = 0; i < commands.Count; i++)
		{
			array.set_Item(waitingCommandsCount + i, commands.get_Item(i));
		}
		_waitingCommandsCount = num;
		RaycastRequestInfo raycastRequestInfo = CSnap.Core.GenericPool<RaycastRequestInfo>.Get();
		raycastRequestInfo.startIndex = waitingCommandsCount;
		raycastRequestInfo.commandCount = commands.Count;
		raycastRequestInfo.callbackWithMultiResult = callback;
		raycastRequestInfo.callback = null;
		GetWaitingRequestInfos().Add(raycastRequestInfo);
		ScheduleJobsOnce();
	}

	private void ScheduleJobsOnce()
	{
		int frameCount = Time.frameCount;
		if (_lastScheduleFrameRequested != frameCount)
		{
			_lastScheduleFrameRequested = frameCount;
			ScheduleJobs().Forget();
		}
	}

	private async UniTaskVoid ScheduleJobs()
	{
		await UniTask.Yield(PlayerLoopTiming.PostLateUpdate);
		if (_isJobWorking || _waitingCommandsCount == 0)
		{
			return;
		}
		_isJobWorking = true;
		_workingIndex = (_workingIndex + 1) % 2;
		_workingCommandsCount = _waitingCommandsCount;
		_waitingCommandsCount = 0;
		NativeArray<RaycastCommand> workingCommands = GetWorkingCommands();
		CheckResizeNativeArrays(ref _raycastResults, _workingCommandsCount);
		_raycastHandle = RaycastCommand.ScheduleBatch(workingCommands.GetSubArray(0, _workingCommandsCount), _raycastResults.GetSubArray(0, _workingCommandsCount), 1);
		await UniTask.WaitUntil(WaitForRaycastJobCompleted);
		if (!_isJobWorking)
		{
			return;
		}
		_isJobWorking = false;
		_raycastHandle.Complete();
		List<RaycastRequestInfo> workingRequestInfos = GetWorkingRequestInfos();
		foreach (RaycastRequestInfo item in workingRequestInfos)
		{
			if (item.startIndex + item.commandCount > _workingCommandsCount)
			{
				continue;
			}
			if (item.callbackWithMultiResult != null)
			{
				List<(RaycastCommand, RaycastHit)> list = CSnap.Core.GenericPool<List<(RaycastCommand, RaycastHit)>>.Get();
				for (int i = item.startIndex; i < item.startIndex + item.commandCount; i++)
				{
					list.Add((workingCommands.get_Item(i), _raycastResults.get_Item(i)));
				}
				item.callbackWithMultiResult(list);
				list.Clear();
				CSnap.Core.GenericPool<List<(RaycastCommand, RaycastHit)>>.Release(list);
			}
			else
			{
				item.callback?.Invoke(workingCommands.get_Item(item.startIndex), _raycastResults.get_Item(item.startIndex));
			}
		}
		foreach (RaycastRequestInfo item2 in workingRequestInfos)
		{
			CSnap.Core.GenericPool<RaycastRequestInfo>.Release(item2);
		}
		workingRequestInfos.Clear();
		if (_waitingCommandsCount > 0 && !_isJobWorking)
		{
			ScheduleJobs().Forget();
		}
	}

	private bool WaitForRaycastJobCompleted()
	{
		return _raycastHandle.IsCompleted;
	}

	private void OnEndCameraRendering(ScriptableRenderContext context, Camera camera)
	{
		if (camera.cameraType != CameraType.Game || !camera.TryGetComponent<UniversalAdditionalCameraData>(out var component) || component.ex_RenderType != EX_CameraRenderType.UI || Physics.simulationMode != SimulationMode.Script || _lastSimulatedFrame == Time.frameCount)
		{
			return;
		}
		using (new AutoProfiler("RaycastCommandService Simulate Physics"))
		{
			float deltaTime = Time.deltaTime;
			float fixedDeltaTime = Time.fixedDeltaTime;
			accumulatedTime += deltaTime;
			int num = 0;
			int maxSimulationStepsPerFrame = GetMaxSimulationStepsPerFrame();
			while (accumulatedTime >= fixedDeltaTime && num < maxSimulationStepsPerFrame)
			{
				Physics.Simulate(fixedDeltaTime);
				accumulatedTime -= fixedDeltaTime;
				num++;
			}
			_ = accumulatedTime;
			_lastSimulatedFrame = Time.frameCount;
			if (accumulatedTime > 0.01f)
			{
				Physics.Simulate(accumulatedTime);
				accumulatedTime = 0f;
			}
		}
	}

	private void OnBeginFrameRendering(ScriptableRenderContext context, Camera[] cameras)
	{
	}

	private void CheckResizeNativeArrays<T>(ref NativeArray<T> array, int needCapacity = -1) where T : struct
	{
		bool flag = false;
		int num = array.Length;
		needCapacity = Mathf.Max(_waitingCommandsCount, needCapacity);
		while (needCapacity >= num)
		{
			num = Mathf.CeilToInt((float)num * 1.5f);
			flag = true;
		}
		if (flag)
		{
			array = ResizeNativeArrays(array, num);
		}
	}

	private NativeArray<T> ResizeNativeArrays<T>(NativeArray<T> oldArray, int newSize) where T : struct
	{
		NativeArray<T> nativeArray = new NativeArray<T>(newSize, Allocator.Persistent);
		int length = Mathf.Min(oldArray.Length, newSize);
		if (oldArray.IsCreated)
		{
			NativeArray<T>.Copy(oldArray, nativeArray, length);
			oldArray.Dispose();
		}
		return nativeArray;
	}

	private NativeArray<RaycastCommand> GetWaitingCommands()
	{
		if (_workingIndex != 0)
		{
			return _raycastCommands_0;
		}
		return _raycastCommands_1;
	}

	private NativeArray<RaycastCommand> GetWorkingCommands()
	{
		if (_workingIndex != 0)
		{
			return _raycastCommands_1;
		}
		return _raycastCommands_0;
	}

	private List<RaycastRequestInfo> GetWaitingRequestInfos()
	{
		if (_workingIndex != 0)
		{
			return _requestInfos_0;
		}
		return _requestInfos_1;
	}

	private List<RaycastRequestInfo> GetWorkingRequestInfos()
	{
		if (_workingIndex != 0)
		{
			return _requestInfos_1;
		}
		return _requestInfos_0;
	}
}
