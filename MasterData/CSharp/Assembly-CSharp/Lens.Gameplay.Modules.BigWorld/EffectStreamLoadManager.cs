using System;
using System.Collections.Generic;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class EffectStreamLoadManager : Singleton<EffectStreamLoadManager>
{
	private Dictionary<EStreamLoadPriority, EffectStreamLoader> m_effectStreamLoaders = new Dictionary<EStreamLoadPriority, EffectStreamLoader>(4);

	private int m_effect_request_id = 90000;

	private HashSet<long> m_allEffectAsset = new HashSet<long>(512);

	private bool m_isLowMemoryDevice;

	public static int GenerateRequestId()
	{
		return ++Singleton<EffectStreamLoadManager>.p_instance.m_effect_request_id;
	}

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		m_isLowMemoryDevice = DeviceGradeHelper.IsLowMemoryDevice();
		AddStreamLoader(EStreamLoadPriority.PriorityMax, 3, 2);
		AddStreamLoader(EStreamLoadPriority.PriorityMiddle, 2, 4);
		AddStreamLoader(EStreamLoadPriority.PriorityLow, 1, 6);
	}

	private void AddStreamLoader(EStreamLoadPriority _streamLoadPriority, int maxLoadingRequest, int frameCount = 1)
	{
		EffectStreamLoader effectStreamLoader = new EffectStreamLoader();
		effectStreamLoader.Initialize(_streamLoadPriority, maxLoadingRequest, frameCount);
		m_effectStreamLoaders.Add(_streamLoadPriority, effectStreamLoader);
	}

	private static EffectStreamLoader GetStreamLoader(EStreamLoadPriority _streamLoadPriority)
	{
		if (Singleton<EffectStreamLoadManager>.p_instance.m_effectStreamLoaders.TryGetValue(_streamLoadPriority, out var value))
		{
			return value;
		}
		return null;
	}

	public static EffectLoadHandler StreamLoad(EffectStoreData effectStoreData, Action<GameObject, EffectAssetRequest.ERequestState> onComplete)
	{
		EffectStreamLoader streamLoader = GetStreamLoader(effectStoreData.streamLoadPriority);
		if (streamLoader == null)
		{
			return EffectLoadHandler.s_no_handler;
		}
		int requestHandle = GenerateRequestId();
		return streamLoader.StreamLoad(effectStoreData, requestHandle, onComplete);
	}

	public static void StreamToImmediatelySyncLoad(EffectLoadHandler requestHandle)
	{
		GetStreamLoader(requestHandle.streamLoadPriority)?.StreamToImmediatelyLoad(requestHandle.requestHandle);
	}

	public static void StartStreamLoadImmediate(EffectLoadHandler requestHandler)
	{
		GetStreamLoader(requestHandler.streamLoadPriority)?.StartStreamLoadImmediate(requestHandler.requestHandle);
	}

	public static void ReleaseRequest(EffectLoadHandler requestAssetHandle)
	{
		GetStreamLoader(requestAssetHandle.streamLoadPriority)?.ReleaseRequest(requestAssetHandle.requestHandle);
	}

	public override void Update()
	{
		base.Update();
		if (m_isLowMemoryDevice)
		{
			return;
		}
		foreach (KeyValuePair<EStreamLoadPriority, EffectStreamLoader> effectStreamLoader in m_effectStreamLoaders)
		{
			effectStreamLoader.Value.Update();
		}
	}

	public override void LateUpdate()
	{
		base.LateUpdate();
		foreach (KeyValuePair<EStreamLoadPriority, EffectStreamLoader> effectStreamLoader in m_effectStreamLoaders)
		{
			effectStreamLoader.Value.LateUpdate();
		}
	}

	public override void ExitGame()
	{
		base.ExitGame();
		foreach (KeyValuePair<EStreamLoadPriority, EffectStreamLoader> effectStreamLoader in m_effectStreamLoaders)
		{
			effectStreamLoader.Value.Clear();
		}
	}
}
