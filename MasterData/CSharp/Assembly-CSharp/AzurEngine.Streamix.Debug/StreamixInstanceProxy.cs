using System.Collections.Generic;
using AzurEngine.Streamix.Archetype;
using AzurEngine.Streamix.Core;
using UnityEngine;

namespace AzurEngine.Streamix.Debug;

public class StreamixInstanceProxy : MonoBehaviour
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("StreamixInstanceProxy");

	public bool EnabledCullingSync;

	public bool IsVisibleInViewport;

	public bool IsVisibleInShadow;

	public bool EnabledTransformSync;

	public List<InstancePropertyDebugEntry> Properties = new List<InstancePropertyDebugEntry>();

	public string[] KeywordList = new string[2] { "_VERTEX_ANIMATION", "_FADE_ON" };

	private Dictionary<string, bool> m_KeywordStates = new Dictionary<string, bool>();

	public List<ShaderOverridePairEditable> ShaderOverrides = new List<ShaderOverridePairEditable>();

	private StreamixManager m_Manager;

	private ArchetypeHandle m_ArchetypeHandle = ArchetypeHandle.Invalid;

	private InstanceHandle m_InstanceHandle = InstanceHandle.Invalid;

	private bool m_IsInitialized;

	private ShaderOverrideHandle m_RegisteredHandle = ShaderOverrideHandle.Invalid;

	private ShaderOverrideHandle m_CurrentHandle = ShaderOverrideHandle.Invalid;

	private string m_CurrentShaderOverrideSummary = "(default)";

	private int m_ShaderOverrideDebugFrame = -1;

	public Vector3 Position
	{
		get
		{
			return transform.position;
		}
		set
		{
			transform.position = value;
		}
	}

	public Quaternion Rotation
	{
		get
		{
			return transform.rotation;
		}
		set
		{
			transform.rotation = value;
		}
	}

	public Vector3 Scale
	{
		get
		{
			return transform.localScale;
		}
		set
		{
			transform.localScale = value;
		}
	}

	private int ArchetypeId
	{
		get
		{
			if (!m_ArchetypeHandle.IsValid)
			{
				return -1;
			}
			return m_ArchetypeHandle.ArchetypeId;
		}
	}

	private int ArchetypeHandleId
	{
		get
		{
			if (!m_ArchetypeHandle.IsValid)
			{
				return -1;
			}
			return m_ArchetypeHandle.HandleId;
		}
	}

	private int InstanceIndex
	{
		get
		{
			if (!m_InstanceHandle.IsValid)
			{
				return -1;
			}
			return m_InstanceHandle.Index;
		}
	}

	private int ProxyIndex
	{
		get
		{
			if (!m_InstanceHandle.IsValid)
			{
				return -1;
			}
			return m_InstanceHandle.ProxyIndex;
		}
	}

	private int InstanceGeneration
	{
		get
		{
			if (!m_InstanceHandle.IsValid)
			{
				return 0;
			}
			return m_InstanceHandle.Generation;
		}
	}

	private bool IsInitialized => m_IsInitialized;

	private string CurrentShaderOverrideHandle
	{
		get
		{
			EnsureShaderOverrideStateFresh();
			return m_CurrentHandle.ToString();
		}
	}

	private string CurrentShaderOverrideSummary
	{
		get
		{
			EnsureShaderOverrideStateFresh();
			return m_CurrentShaderOverrideSummary;
		}
	}

	public void RefreshProperties()
	{
		if (m_Manager != null && !m_Manager.TryCopyInstanceProperties(in m_InstanceHandle, Properties))
		{
			sLog.Warn("RefreshProperties: instance invalid on {0}", name);
		}
	}

	public void ApplyAllProperties()
	{
		if (m_Manager == null || Properties == null || Properties.Count == 0)
		{
			return;
		}
		for (int i = 0; i < Properties.Count; i++)
		{
			InstancePropertyDebugEntry instancePropertyDebugEntry = Properties.get_Item(i);
			if (instancePropertyDebugEntry != null)
			{
				if (instancePropertyDebugEntry.Type == "Float")
				{
					m_Manager.SetFloat(in m_InstanceHandle, instancePropertyDebugEntry.PropertyId, instancePropertyDebugEntry.FloatValue);
				}
				else if (instancePropertyDebugEntry.Type == "Vector")
				{
					m_Manager.SetVector(in m_InstanceHandle, instancePropertyDebugEntry.PropertyId, in instancePropertyDebugEntry.VectorValue);
				}
			}
		}
	}

	public void RefreshKeywordStates()
	{
		if (m_Manager != null)
		{
			m_KeywordStates.Clear();
			if (!m_Manager.TryCopyInstanceKeywords(in m_InstanceHandle, m_KeywordStates))
			{
				sLog.Warn("RefreshKeywordStates: instance invalid on {0}", name);
			}
		}
	}

	public void ApplyAllKeywords()
	{
		if (m_KeywordStates.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, bool> keywordState in m_KeywordStates)
		{
			m_Manager.SetKeyword(in m_InstanceHandle, keywordState.Key, keywordState.Value);
		}
	}

	public void RefreshShaderOverrides()
	{
		if (m_Manager != null)
		{
			if (!m_Manager.TryCopyInstanceShaderOverrides(in m_InstanceHandle, ShaderOverrides))
			{
				sLog.Warn("RefreshShaderOverrides: instance invalid on {0}", name);
			}
			RefreshShaderOverrideState();
		}
	}

	public void ApplyShaderOverrides()
	{
		if (m_Manager == null)
		{
			return;
		}
		List<ShaderOverridePair> list = new List<ShaderOverridePair>(ShaderOverrides.Count);
		for (int i = 0; i < ShaderOverrides.Count; i++)
		{
			ShaderOverridePairEditable shaderOverridePairEditable = ShaderOverrides.get_Item(i);
			if (shaderOverridePairEditable != null && shaderOverridePairEditable.IsValid)
			{
				list.Add(shaderOverridePairEditable.ToPair());
			}
		}
		if (list.Count == 0)
		{
			sLog.Warn("ApplyShaderOverrides: no valid pairs on {0}", name);
			return;
		}
		m_RegisteredHandle = m_Manager.RegisterShaderOverride(list);
		if (!m_RegisteredHandle.IsValid)
		{
			sLog.Warn("ApplyShaderOverrides: register failed on {0}", name);
			return;
		}
		m_Manager.SetShaderOverride(in m_InstanceHandle, m_RegisteredHandle);
		RefreshShaderOverrideState();
	}

	public void ResetShaderOverrides()
	{
		if (m_Manager != null)
		{
			m_Manager.ResetShaderOverride(in m_InstanceHandle);
			ShaderOverrides.Clear();
			RefreshShaderOverrideState();
		}
	}

	public void Initialize(StreamixManager manager, in ArchetypeHandle archetypeHandle, in InstanceHandle instanceHandle, in Color initialColor, Dictionary<string, bool> initialKeywords)
	{
		m_Manager = manager;
		m_ArchetypeHandle = archetypeHandle;
		m_InstanceHandle = instanceHandle;
		m_KeywordStates.Clear();
		if (initialKeywords != null)
		{
			foreach (KeyValuePair<string, bool> initialKeyword in initialKeywords)
			{
				m_KeywordStates.set_Item(initialKeyword.Key, initialKeyword.Value);
			}
		}
		for (int i = 0; i < KeywordList.Length; i++)
		{
			if (!string.IsNullOrEmpty(KeywordList[i]) && !m_KeywordStates.ContainsKey(KeywordList[i]))
			{
				m_KeywordStates.set_Item(KeywordList[i], false);
			}
		}
		m_IsInitialized = true;
		m_Manager.TryCopyInstanceProperties(in m_InstanceHandle, Properties);
		m_Manager.TryCopyInstanceShaderOverrides(in m_InstanceHandle, ShaderOverrides);
		RefreshShaderOverrideState();
	}

	private void Update()
	{
		if (EnabledTransformSync)
		{
			m_Manager?.SetTransform(in m_InstanceHandle, new TransformData(transform.position, transform.rotation, transform.localScale));
		}
		if (EnabledCullingSync)
		{
			IsVisibleInViewport = m_Manager?.IsVisibleInViewport(in m_InstanceHandle) ?? false;
			IsVisibleInShadow = m_Manager?.IsVisibleInShadow(in m_InstanceHandle) ?? false;
		}
	}

	private void OnDestroy()
	{
		m_IsInitialized = false;
	}

	private void OnPositionChanged()
	{
		if (m_IsInitialized)
		{
			TransformData transformData = new TransformData(transform.position, transform.rotation, transform.lossyScale);
			m_Manager.SetTransform(in m_InstanceHandle, in transformData);
		}
	}

	private void OnRotationChanged()
	{
		if (m_IsInitialized)
		{
			TransformData transformData = new TransformData(transform.position, transform.rotation, transform.lossyScale);
			m_Manager.SetTransform(in m_InstanceHandle, in transformData);
		}
	}

	private void OnScaleChanged()
	{
		if (m_IsInitialized)
		{
			TransformData transformData = new TransformData(transform.position, transform.rotation, transform.lossyScale);
			m_Manager.SetTransform(in m_InstanceHandle, in transformData);
		}
	}

	private Color GetInitColor()
	{
		if (!m_IsInitialized)
		{
			return Color.gray;
		}
		return Color.green;
	}

	private void EnsureShaderOverrideStateFresh()
	{
		if (m_ShaderOverrideDebugFrame != Time.frameCount)
		{
			RefreshShaderOverrideState();
		}
	}

	private void RefreshShaderOverrideState()
	{
		m_ShaderOverrideDebugFrame = Time.frameCount;
		if (m_Manager == null || !m_IsInitialized)
		{
			m_CurrentHandle = ShaderOverrideHandle.Invalid;
			m_CurrentShaderOverrideSummary = "(default)";
		}
		else if (!m_Manager.TryGetShaderOverrideDebugInfo(in m_InstanceHandle, out m_CurrentHandle, out m_CurrentShaderOverrideSummary))
		{
			m_CurrentHandle = ShaderOverrideHandle.Invalid;
			m_CurrentShaderOverrideSummary = "(default)";
		}
	}
}
