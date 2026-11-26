using System;
using AzurEngine.Streaming.Utils;
using TaggedAlloc;
using Unity.Collections;
using Unity.Jobs;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Azur;

namespace AzurEngine.Streaming.BRG.FillAll;

public class BrgDispatcher_FillHiZ
{
	private enum HizState
	{
		invalid,
		prepareNewDispatch,
		waitingCallBack
	}

	private int _maxAABBCount;

	private HizCulling2 _hizCulling;

	private Action<CommandBuffer> _hizDispatch;

	private Action<NativeArray<bool>, JobHandle> _hizCullingCallBack;

	private HizState _hizState;

	private JobHandle _fillIdsJobHandle;

	private NativeArray<Bounds> _hizCullingAABBs;

	private NativeArray<bool> _hizVisibleResults;

	private NativeArray<InstObjCulling> _instObjCulling;

	private NativeArray<InstObjMeta> _instObjMeta;

	private static readonly ProfilerMarker GetHiZVisibleInstObjsMarker = new ProfilerMarker("[BRG] [HiZ] HizCullingCallBack");

	private static readonly ProfilerMarker GetHiZVisibleInstObjsMarker3 = new ProfilerMarker("[BRG] [HiZ] FireNewHizDispatch");

	public void Initialize(NativeArray<bool> visibleResults, int maxAABBCount, NativeArray<InstObjCulling> instObjCulling, NativeArray<InstObjMeta> instObjMeta)
	{
		_hizVisibleResults = visibleResults;
		_instObjCulling = instObjCulling;
		_instObjMeta = instObjMeta;
		InitHiz(maxAABBCount);
	}

	public void DispatchHizCulling()
	{
		switch (_hizState)
		{
		case HizState.prepareNewDispatch:
			FireNewHizDispatch();
			break;
		case HizState.invalid:
		case HizState.waitingCallBack:
			break;
		}
	}

	public void Dispose()
	{
		_fillIdsJobHandle.Complete();
		_hizCulling.Dipose();
		_hizState = HizState.invalid;
		if (_hizCullingAABBs.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _hizCullingAABBs);
		}
		if (_hizVisibleResults.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _hizVisibleResults);
		}
	}

	public void DrawHizDebugAABBs()
	{
		if (!LoaderConfigs.HizDebugDraw || !_hizVisibleResults.IsCreated || !_hizCullingAABBs.IsCreated)
		{
			return;
		}
		Gizmos.color = Color.red;
		for (int i = 0; i < _hizCullingAABBs.Length; i++)
		{
			if (!_hizVisibleResults.get_Item(i))
			{
				Bounds bounds = _hizCullingAABBs.get_Item(i);
				Vector3 min = bounds.min;
				Vector3 max = bounds.max;
				Gizmos.DrawWireCube((min + max) * 0.5f, max - min);
			}
		}
	}

	private void InitHiz(int maxAABBCnt)
	{
		_maxAABBCount = maxAABBCnt;
		_hizCulling = new HizCulling2(_maxAABBCount, Resources.Load("HizCullingCompute") as ComputeShader);
		_hizDispatch = (CommandBuffer cmd) =>
		{
			_hizCulling.Execute(cmd);
		};
		_hizCullingCallBack = HizCullingCallBack;
		_hizState = HizState.prepareNewDispatch;
		_hizCullingAABBs = NativeTagFactory.CreateArray<Bounds>(_maxAABBCount, Allocator.Persistent, NativeTagId.BrgDispatcher_FillHiZ);
		IJobParallelForExtensions.Schedule(new FillAABBsJob
		{
			instObjCulling = _instObjCulling,
			instObjMeta = _instObjMeta,
			hizCullingAABBs = _hizCullingAABBs
		}, _instObjCulling.IsCreated ? _instObjCulling.Length : 0, 64).Complete();
		_hizCulling.SetCullingEntityAABBs(_hizCullingAABBs);
		_hizCulling.SetCullingCallback(_hizCullingCallBack);
	}

	private void FireNewHizDispatch()
	{
		using (GetHiZVisibleInstObjsMarker3.Auto())
		{
			_fillIdsJobHandle.Complete();
			HizComputePass.RegisterDispatch(_hizDispatch);
			_hizState = HizState.waitingCallBack;
		}
	}

	private void HizCullingCallBack(NativeArray<bool> results, JobHandle handle)
	{
		using (GetHiZVisibleInstObjsMarker.Auto())
		{
			UpdateHizVisibleResultsJob jobData = new UpdateHizVisibleResultsJob
			{
				callbackResults = results,
				visibleResults = _hizVisibleResults
			};
			_fillIdsJobHandle = IJobParallelForExtensions.Schedule(jobData, _hizVisibleResults.Length, 64, handle);
		}
		_hizState = HizState.prepareNewDispatch;
	}
}
