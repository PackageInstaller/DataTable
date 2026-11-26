using System;
using System.Collections;
using System.Collections.Generic;
using AzurEngine.Streamix.Archetype;
using AzurEngine.Streamix.Core;
using Sirenix.OdinInspector;
using UnityEngine;

namespace AzurEngine.Streamix.Debug;

public class StreamixDebugMono : MonoBehaviour
{
	private StreamixManager m_StreamixManager;

	public bool DrawStreamixGizmos;

	public bool EnableCulling = true;

	public bool LodDebugDraw;

	public bool HizDebugDraw;

	public StreamixLogLevel LogLevel = StreamixLogger.Level;

	public bool DrawInstanceGizmos;

	public bool OnlyShouldDrawGizmos;

	public bool AutoFrame = true;

	public bool AutoRefresh = true;

	public int SelectedArchetypeId = -1;

	public ArchetypeDebugInfo SelectedArchetypeInfo;

	public int SelectedInstanceIndex = -1;

	public InstanceDebugInfo SelectedInstance;

	private List<ArchetypeDebugInfo> m_ArchetypeCache = new List<ArchetypeDebugInfo>();

	private List<InstanceDebugInfo> m_InstanceCache = new List<InstanceDebugInfo>();

	private List<InstanceHandle> m_InstanceHandles = new List<InstanceHandle>();

	private InstanceHandle m_SelectedInstanceHandle = InstanceHandle.Invalid;

	private bool m_IsTrackingArchetype;

	private bool m_IsTrackingInstance;

	private readonly Dictionary<InstanceHandle, StreamixInstanceProxy> m_CreatedProxies = new Dictionary<InstanceHandle, StreamixInstanceProxy>();

	private Transform m_ProxyRoot;

	private readonly Dictionary<string, bool> m_KeywordCopyScratch = new Dictionary<string, bool>();

	private static readonly Color[] kLodColors = new Color[6]
	{
		Color.green,
		Color.blue,
		Color.yellow,
		Color.red,
		Color.magenta,
		Color.black
	};

	private const float kLabelMaxDistance = 100f;

	private bool CanCreateProxy
	{
		get
		{
			if (m_IsTrackingInstance && m_StreamixManager != null)
			{
				return m_StreamixManager.IsValidInstance(in m_SelectedInstanceHandle);
			}
			return false;
		}
	}

	private void DiagnoseSelectedInstance()
	{
		if (m_StreamixManager != null && m_IsTrackingInstance)
		{
			m_StreamixManager.OpenDiagnosticPanel(in m_SelectedInstanceHandle);
		}
	}

	public void Init(StreamixManager streamixManager)
	{
		m_StreamixManager = streamixManager;
		SyncDebugDrawToggles();
	}

	private void SyncDebugDrawToggles()
	{
		if (m_StreamixManager != null)
		{
			LodDebugDraw = m_StreamixManager.GetLodDebugEnabled();
			HizDebugDraw = m_StreamixManager.GetHizDebugEnabled();
			EnableCulling = m_StreamixManager.GetEnableCulling();
		}
	}

	private void OnLodDebugDrawChanged()
	{
		m_StreamixManager?.SetLodDebugEnabled(LodDebugDraw);
	}

	private void OnHizDebugDrawChanged()
	{
		m_StreamixManager?.SetHizDebugEnabled(HizDebugDraw);
	}

	private void OnEnableCullingChanged()
	{
		m_StreamixManager?.SetEnableCulling(EnableCulling);
	}

	private void OnLogLevelChanged()
	{
		StreamixLogger.Level = LogLevel;
	}

	private IEnumerable GetArchetypeDropdown()
	{
		m_ArchetypeCache.Clear();
		if (m_StreamixManager != null)
		{
			m_StreamixManager.CollectArchetypeDebugInfo(m_ArchetypeCache);
		}
		yield return new ValueDropdownItem<int>("-- None --", -1);
		for (int i = 0; i < m_ArchetypeCache.Count; i++)
		{
			ArchetypeDebugInfo archetypeDebugInfo = m_ArchetypeCache.get_Item(i);
			yield return new ValueDropdownItem<int>($"{archetypeDebugInfo.ArchetypeId} - {archetypeDebugInfo.PrefabName} (Inst: {archetypeDebugInfo.InstCount})", archetypeDebugInfo.ArchetypeId);
		}
	}

	private void OnArchetypeSelected()
	{
		StopTrackingSelectedInstance();
		m_InstanceCache.Clear();
		m_InstanceHandles.Clear();
		m_IsTrackingArchetype = false;
		if (m_StreamixManager != null && SelectedArchetypeId >= 0)
		{
			m_IsTrackingArchetype = true;
			SelectedArchetypeInfo = new ArchetypeDebugInfo
			{
				ArchetypeId = SelectedArchetypeId
			};
			m_StreamixManager.RefreshArchetypeDebugInfo(SelectedArchetypeId, ref SelectedArchetypeInfo);
			m_StreamixManager.CollectInstanceDebugInfo(SelectedArchetypeId, m_InstanceCache, m_InstanceHandles);
		}
	}

	private IEnumerable GetInstanceDropdown()
	{
		m_InstanceCache.Clear();
		m_InstanceHandles.Clear();
		if (m_StreamixManager != null && SelectedArchetypeId >= 0)
		{
			m_StreamixManager.CollectInstanceDebugInfo(SelectedArchetypeId, m_InstanceCache, m_InstanceHandles);
		}
		yield return new ValueDropdownItem<int>("-- None --", -1);
		for (int i = 0; i < m_InstanceCache.Count; i++)
		{
			InstanceDebugInfo instanceDebugInfo = m_InstanceCache.get_Item(i);
			string text = (string.IsNullOrEmpty(instanceDebugInfo.Name) ? $"Idx={instanceDebugInfo.InstanceId}, Lod={instanceDebugInfo.LodIndex}, Vis={instanceDebugInfo.IsVisibleInViewport}" : $"{instanceDebugInfo.Name} (Idx={instanceDebugInfo.InstanceId}, Lod={instanceDebugInfo.LodIndex}, Vis={instanceDebugInfo.IsVisibleInViewport})");
			yield return new ValueDropdownItem<int>(text, i);
		}
	}

	private void OnInstanceSelected()
	{
		int selectedInstanceIndex = SelectedInstanceIndex;
		StopTrackingSelectedInstance();
		if (selectedInstanceIndex >= 0 && selectedInstanceIndex < m_InstanceHandles.Count)
		{
			SelectedInstanceIndex = selectedInstanceIndex;
			m_SelectedInstanceHandle = m_InstanceHandles.get_Item(selectedInstanceIndex);
			SelectedInstance = m_InstanceCache.get_Item(selectedInstanceIndex);
			m_IsTrackingInstance = true;
			m_StreamixManager?.TrackDiagnosticInstance(in m_SelectedInstanceHandle);
			m_StreamixManager?.RefreshInstanceDebugInfo(in m_SelectedInstanceHandle, ref SelectedInstance);
		}
	}

	private void Update()
	{
		if (m_StreamixManager == null || !AutoRefresh)
		{
			return;
		}
		if (m_IsTrackingArchetype)
		{
			if (!m_StreamixManager.IsValidArchetype(SelectedArchetypeId))
			{
				m_IsTrackingArchetype = false;
				SelectedArchetypeId = -1;
				SelectedArchetypeInfo = default;
				StopTrackingSelectedInstance();
				m_InstanceCache.Clear();
				m_InstanceHandles.Clear();
			}
			else
			{
				m_StreamixManager.RefreshArchetypeDebugInfo(SelectedArchetypeId, ref SelectedArchetypeInfo);
			}
		}
		if (m_IsTrackingInstance && !m_StreamixManager.RefreshInstanceDebugInfo(in m_SelectedInstanceHandle, ref SelectedInstance))
		{
			StopTrackingSelectedInstance();
		}
	}

	private void StopTrackingSelectedInstance()
	{
		if (m_SelectedInstanceHandle.IsValid)
		{
			m_StreamixManager?.UntrackDiagnosticInstance(in m_SelectedInstanceHandle);
		}
		m_IsTrackingInstance = false;
		SelectedInstanceIndex = -1;
		SelectedInstance = default;
		m_SelectedInstanceHandle = InstanceHandle.Invalid;
	}

	public void OnDrawGizmos()
	{
	}

	private void DrawInstanceGizmosImpl()
	{
	}

	private void FocusOnSelectedInstance()
	{
	}

	private void CreateProxyForSelected()
	{
		if (CanCreateProxy)
		{
			TryCreateProxyForHandle(in m_SelectedInstanceHandle);
		}
	}

	public bool TryCreateProxyForHandle(in InstanceHandle handle)
	{
		if (m_StreamixManager == null || !m_StreamixManager.IsValidInstance(in handle))
		{
			return false;
		}
		if (m_CreatedProxies.TryGetValue(handle, out var value) && value != null)
		{
			SelectProxy(value);
			return true;
		}
		if (value == null)
		{
			m_CreatedProxies.Remove(handle);
		}
		InstanceDebugInfo info = default;
		if (!m_StreamixManager.RefreshInstanceDebugInfo(in handle, ref info))
		{
			return false;
		}
		if (handle.Equals(m_SelectedInstanceHandle))
		{
			SelectedInstance = info;
		}
		EnsureProxyRoot();
		GameObject gameObject = new GameObject(string.IsNullOrEmpty(info.Name) ? $"Proxy_Idx{info.InstanceId}" : ("Proxy_" + info.Name));
		gameObject.transform.SetParent(m_ProxyRoot);
		gameObject.transform.SetPositionAndRotation(info.Position, info.Rotation);
		gameObject.transform.localScale = ((info.Scale.sqrMagnitude > 0f) ? info.Scale : Vector3.one);
		ArchetypeHandle archetypeHandle = new ArchetypeHandle(info.ArchetypeId, 0);
		StreamixInstanceProxy streamixInstanceProxy = gameObject.AddComponent<StreamixInstanceProxy>();
		m_KeywordCopyScratch.Clear();
		m_StreamixManager.TryCopyInstanceKeywords(in handle, m_KeywordCopyScratch);
		streamixInstanceProxy.KeywordList = Array.Empty<string>();
		streamixInstanceProxy.Initialize(m_StreamixManager, in archetypeHandle, in handle, Color.white, m_KeywordCopyScratch);
		m_CreatedProxies.set_Item(handle, streamixInstanceProxy);
		SelectProxy(streamixInstanceProxy);
		return true;
	}

	private void EnsureProxyRoot()
	{
		if (!(m_ProxyRoot != null))
		{
			GameObject gameObject = new GameObject("DebugProxies");
			gameObject.transform.SetParent(transform, worldPositionStays: false);
			m_ProxyRoot = gameObject.transform;
		}
	}

	private void SelectProxy(StreamixInstanceProxy proxy)
	{
		_ = proxy == null;
	}

	public void OnClosed()
	{
		StopTrackingSelectedInstance();
		m_StreamixManager = null;
		UnityEngine.Object.Destroy(this);
	}

	public void Destroy()
	{
		StopTrackingSelectedInstance();
		m_StreamixManager = null;
	}
}
