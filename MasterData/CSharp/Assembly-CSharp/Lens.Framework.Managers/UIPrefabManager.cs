using System;
using System.Collections.Generic;
using System.Diagnostics;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework.Core;
using UnityEngine;
using YooAsset;

namespace Lens.Framework.Managers;

public class UIPrefabManager : Singleton<UIPrefabManager>
{
	private class InstantiateRequest : IClass
	{
		public GameObject prefab;

		public Transform parent;

		public bool worldPositionStays;

		public Action<GameObject> onComplete;

		public uint instanceID;

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnReset()
		{
			prefab = null;
			parent = null;
			worldPositionStays = false;
			onComplete = null;
			instanceID = 0u;
		}
	}

	private Dictionary<DeviceGradingManager.EDeviceGrade, float> m_maxFrameTimeConfig = new Dictionary<DeviceGradingManager.EDeviceGrade, float>
	{
		{
			DeviceGradingManager.EDeviceGrade.Low,
			5f
		},
		{
			DeviceGradingManager.EDeviceGrade.Medium,
			8f
		},
		{
			DeviceGradingManager.EDeviceGrade.High,
			12f
		},
		{
			DeviceGradingManager.EDeviceGrade.Ultra,
			16f
		}
	};

	private float m_maxFrameTimeMS;

	private List<InstantiateRequest> m_requestQueue = new List<InstantiateRequest>();

	private float m_currentFrameTimeMS;

	private Stopwatch m_stopwatch = new Stopwatch();

	private bool m_enableFrameControl = true;

	private uint m_InstanceID;

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
		UpdateMaxFrameTime();
	}

	public override void Dispose()
	{
		foreach (InstantiateRequest item in m_requestQueue)
		{
			ClassManager.Free(item);
		}
		m_requestQueue.Clear();
		base.Dispose();
	}

	public override void Update()
	{
		base.Update();
		if (!m_enableFrameControl || m_requestQueue.Count == 0)
		{
			return;
		}
		m_currentFrameTimeMS = 0f;
		int num = 0;
		while (m_requestQueue.Count > 0 && !(m_currentFrameTimeMS >= m_maxFrameTimeMS))
		{
			InstantiateRequest instantiateRequest = m_requestQueue.get_Item(0);
			m_requestQueue.RemoveAt(0);
			m_stopwatch.Restart();
			GameObject obj = InstantiateInternal(instantiateRequest.prefab, instantiateRequest.parent, instantiateRequest.worldPositionStays);
			num++;
			m_stopwatch.Stop();
			float num2 = (float)m_stopwatch.Elapsed.TotalMilliseconds;
			m_currentFrameTimeMS += num2;
			_ = 3f;
			try
			{
				instantiateRequest.onComplete?.Invoke(obj);
			}
			catch (Exception arg)
			{
				MJLog.LogError("UIPrefabManager实例化回调异常：{0}", arg, ELogModule.UIMgr);
			}
			ClassManager.Free(instantiateRequest);
		}
	}

	private uint GetInstanceID()
	{
		return m_InstanceID++;
	}

	public GameObject Instantiate(GameObject prefab, Transform parent = null, bool worldPositionStays = false)
	{
		if (prefab == null)
		{
			MJLog.LogError("UIPrefabManager.Instantiate: prefab为空", ELogModule.UIMgr);
			return null;
		}
		return InstantiateInternal(prefab, parent, worldPositionStays);
	}

	public uint InstantiateAsync(GameObject prefab, Action<GameObject> onComplete, Transform parent = null, bool worldPositionStays = false)
	{
		if (prefab == null)
		{
			MJLog.LogError("UIPrefabManager.InstantiateAsync: prefab为空", ELogModule.UIMgr);
			onComplete?.Invoke(null);
			return 0u;
		}
		uint instanceID = GetInstanceID();
		InstantiateRequest instantiateRequest = ClassManager.Get<InstantiateRequest>();
		instantiateRequest.prefab = prefab;
		instantiateRequest.parent = parent;
		instantiateRequest.worldPositionStays = worldPositionStays;
		instantiateRequest.onComplete = onComplete;
		instantiateRequest.instanceID = instanceID;
		m_requestQueue.Add(instantiateRequest);
		return instanceID;
	}

	public void ClearAsyncInstance(uint instanceID)
	{
		m_requestQueue.RemoveAll((InstantiateRequest request) =>
		{
			if (request.instanceID == instanceID)
			{
				ClassManager.Free(request);
				return true;
			}
			return false;
		});
		_ = 0;
	}

	public void SetMaxFrameTime(float maxTimeMS)
	{
		if (maxTimeMS <= 0f)
		{
			MJLog.LogError("UIPrefabManager.SetMaxFrameTime: 无效的时间值{0}", maxTimeMS, ELogModule.UIMgr);
		}
		else
		{
			m_maxFrameTimeMS = maxTimeMS;
		}
	}

	public void UpdateMaxFrameTime()
	{
		m_maxFrameTimeMS = 5f;
	}

	public void SetEnableFrameControl(bool enable)
	{
		m_enableFrameControl = enable;
	}

	public int GetQueueCount()
	{
		return m_requestQueue.Count;
	}

	public void ClearQueue()
	{
		_ = m_requestQueue.Count;
		foreach (InstantiateRequest item in m_requestQueue)
		{
			try
			{
				item.onComplete?.Invoke(null);
			}
			catch (Exception arg)
			{
				MJLog.LogError("UIPrefabManager清空队列回调异常：{0}", arg, ELogModule.UIMgr);
			}
			ClassManager.Free(item);
		}
		m_requestQueue.Clear();
	}

	private GameObject InstantiateInternal(GameObject prefab, Transform parent, bool worldPositionStays)
	{
		return UnityEngine.Object.Instantiate(prefab, parent, worldPositionStays);
	}

	public void DestroyInstance(uint instanceId)
	{
	}

	public uint LoadAndInstantiateAsync(string path, Action<uint, GameObject> onComplete, Transform parent = null)
	{
		return UIManager.uiLoader.SpawnAsync(path, onComplete, parent, defaultActive: true, EAssetOperationModule.UI, LoadPriority.High, instantiateAsync: false, setOriginAnchoredPosition: true);
	}
}
