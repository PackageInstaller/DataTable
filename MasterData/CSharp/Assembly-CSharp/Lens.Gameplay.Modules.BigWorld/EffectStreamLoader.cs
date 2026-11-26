using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class EffectStreamLoader
{
	private int m_maxLoadingRequest;

	private Dictionary<int, EffectAssetRequest> m_allLoadEffectRequest = new Dictionary<int, EffectAssetRequest>(256);

	private SortedSet<EffectAssetRequest> m_waitLoadEffectRequest = new SortedSet<EffectAssetRequest>();

	private List<int> m_loadEffectRequesting = new List<int>(8);

	private int m_frameCount;

	private int m_curFrameCount;

	public EStreamLoadPriority streamLoadPriority { get; private set; }

	public void Initialize(EStreamLoadPriority _streamLoadPriority, int max_loading_request, int frameCount = 1)
	{
		m_maxLoadingRequest = max_loading_request;
		streamLoadPriority = _streamLoadPriority;
		m_frameCount = frameCount;
	}

	public void Clear()
	{
		foreach (EffectAssetRequest item in m_waitLoadEffectRequest)
		{
			if (m_allLoadEffectRequest.TryGetValue(item.requestHandle, out var value))
			{
				ClassManager.Free(value);
				m_allLoadEffectRequest.Remove(item.requestHandle);
			}
		}
		m_waitLoadEffectRequest.Clear();
		for (int i = 0; i < m_loadEffectRequesting.Count; i++)
		{
			int key = m_loadEffectRequesting.get_Item(i);
			if (m_allLoadEffectRequest.TryGetValue(key, out var value2))
			{
				ClassManager.Free(value2);
				m_allLoadEffectRequest.Remove(key);
			}
		}
		if (m_allLoadEffectRequest.Count > 0)
		{
			foreach (EffectAssetRequest value3 in m_allLoadEffectRequest.Values)
			{
				MJLog.LogError("特效资源句柄有残留：{0}", value3.assetPath);
				ClassManager.Free(value3);
			}
			m_allLoadEffectRequest.Clear();
		}
		m_curFrameCount = 0;
	}

	public EffectLoadHandler StreamLoad(EffectStoreData effectStoreData, int requestHandle, Action<GameObject, EffectAssetRequest.ERequestState> onComplete)
	{
		if (m_allLoadEffectRequest.ContainsKey(requestHandle))
		{
			return EffectLoadHandler.s_no_handler;
		}
		EffectAssetRequest effectAssetRequest = ClassManager.Get<EffectAssetRequest>();
		effectAssetRequest.RegisterComplete(onComplete);
		effectAssetRequest.SetAssetCount(effectStoreData.count);
		effectAssetRequest.SetAssetPath(effectStoreData.path);
		effectAssetRequest.SetRequestHandle(requestHandle);
		effectAssetRequest.SetStreamLoadPriority(streamLoadPriority);
		effectAssetRequest.SetLoadPriority(effectStoreData.loadPriority);
		m_waitLoadEffectRequest.Add(effectAssetRequest);
		m_allLoadEffectRequest.Add(requestHandle, effectAssetRequest);
		return new EffectLoadHandler
		{
			requestHandle = effectAssetRequest.requestHandle,
			streamLoadPriority = streamLoadPriority
		};
	}

	public void StreamToImmediatelyLoad(int requestHandle)
	{
		if (m_allLoadEffectRequest.TryGetValue(requestHandle, out var value) && value.requestState != EffectAssetRequest.ERequestState.Complete && value.requestState != EffectAssetRequest.ERequestState.Failed)
		{
			if (!m_loadEffectRequesting.Contains(requestHandle))
			{
				m_loadEffectRequesting.Add(requestHandle);
			}
			value.StartStreamLoadSync();
			if (m_waitLoadEffectRequest.Contains(value))
			{
				m_waitLoadEffectRequest.Remove(value);
			}
		}
	}

	public void StartStreamLoadImmediate(int requestHandle)
	{
		if (m_allLoadEffectRequest.TryGetValue(requestHandle, out var value) && value.requestState == EffectAssetRequest.ERequestState.None)
		{
			value.StartStreamLoadAsync();
			if (m_waitLoadEffectRequest.Contains(value))
			{
				m_waitLoadEffectRequest.Remove(value);
			}
		}
	}

	public void ReleaseRequest(int requestAssetHandle)
	{
		if (!m_allLoadEffectRequest.TryGetValue(requestAssetHandle, out var value))
		{
			return;
		}
		m_allLoadEffectRequest.Remove(requestAssetHandle);
		if (m_waitLoadEffectRequest.Contains(value))
		{
			m_waitLoadEffectRequest.Remove(value);
		}
		else
		{
			value.ReleaseHandle();
			if (m_loadEffectRequesting.Contains(value.requestHandle))
			{
				m_loadEffectRequesting.Remove(value.requestHandle);
			}
		}
		ClassManager.Free(value);
	}

	public void Update()
	{
		if (m_waitLoadEffectRequest.Count <= 0)
		{
			return;
		}
		m_curFrameCount++;
		if (m_curFrameCount < m_frameCount)
		{
			return;
		}
		if (m_curFrameCount > m_frameCount)
		{
			m_curFrameCount = 0;
		}
		if (m_loadEffectRequesting.Count < m_maxLoadingRequest)
		{
			int num = Mathf.Min(m_maxLoadingRequest - m_loadEffectRequesting.Count, m_waitLoadEffectRequest.Count);
			for (int i = 0; i < num; i++)
			{
				EffectAssetRequest min = m_waitLoadEffectRequest.Min;
				min.StartStreamLoadAsync();
				m_waitLoadEffectRequest.Remove(min);
				m_loadEffectRequesting.Add(min.requestHandle);
			}
		}
	}

	public void LateUpdate()
	{
		for (int num = m_loadEffectRequesting.Count - 1; num >= 0; num--)
		{
			int key = m_loadEffectRequesting.get_Item(num);
			if (m_allLoadEffectRequest.TryGetValue(key, out var value) && (value.requestState == EffectAssetRequest.ERequestState.Complete || value.requestState == EffectAssetRequest.ERequestState.Failed))
			{
				m_loadEffectRequesting.RemoveAt(num);
			}
		}
	}
}
