using System.Collections.Generic;
using AzurEngine.Streamix.Archetype;
using AzurEngine.Streamix.Core;
using UnityEngine;

namespace AzurEngine.Streamix;

public readonly struct StreamixHandle
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register("StreamixHandle");

	private readonly StreamixManager m_Manager;

	private readonly bool m_IsValid;

	public StreamixHandle(StreamixManager manager)
	{
		m_Manager = manager;
		m_IsValid = manager != null;
		if (!m_IsValid)
		{
			sLog.Error("StreamixHandle Invalid, StreamixManager == null");
		}
	}

	public bool IsValid()
	{
		return m_IsValid;
	}

	public ArchetypeHandle RegisterArchetype(GameObject prefab)
	{
		if (!m_IsValid)
		{
			return ArchetypeHandle.Invalid;
		}
		return m_Manager.RegisterArchetype(prefab);
	}

	public ArchetypeHandle RegisterArchetype(string prefabHash)
	{
		if (!m_IsValid)
		{
			return ArchetypeHandle.Invalid;
		}
		return m_Manager.RegisterArchetype(prefabHash);
	}

	public ArchetypeHandle RegisterArchetype(Bounds bounds, string name = null)
	{
		if (!m_IsValid)
		{
			return ArchetypeHandle.Invalid;
		}
		return m_Manager.RegisterArchetype(bounds, name);
	}

	public bool IsValidHandle(in ArchetypeHandle handle)
	{
		if (!m_IsValid)
		{
			return false;
		}
		return m_Manager.IsValidHandle(in handle);
	}

	public void UnregisterArchetype(in ArchetypeHandle handle)
	{
		if (m_IsValid)
		{
			m_Manager.UnregisterArchetype(in handle);
		}
	}

	public InstanceHandle RegisterInstance(in ArchetypeHandle archetypeHandle, in TransformData transform, int proxyIndex = -1, string name = null)
	{
		if (!m_IsValid)
		{
			return InstanceHandle.Invalid;
		}
		return m_Manager.RegisterInstance(in archetypeHandle, in transform, proxyIndex, name);
	}

	public bool IsValidHandle(in InstanceHandle handle)
	{
		if (!m_IsValid)
		{
			return false;
		}
		return m_Manager.IsValidHandle(in handle);
	}

	public void UnregisterInstance(in InstanceHandle handle)
	{
		if (m_IsValid)
		{
			m_Manager.UnregisterInstance(in handle);
		}
	}

	public bool SetTransform(in InstanceHandle handle, in TransformData transform)
	{
		if (!m_IsValid)
		{
			return false;
		}
		return m_Manager.SetTransform(in handle, in transform);
	}

	public bool SetVector(in InstanceHandle handle, int propertyId, in Vector4 value)
	{
		if (!m_IsValid)
		{
			return false;
		}
		return m_Manager.SetVector(in handle, propertyId, in value);
	}

	public bool SetFloat(in InstanceHandle handle, int propertyId, float value)
	{
		if (!m_IsValid)
		{
			return false;
		}
		return m_Manager.SetFloat(in handle, propertyId, value);
	}

	public bool SetKeyword(in InstanceHandle handle, string keyword, bool value)
	{
		if (!m_IsValid)
		{
			return false;
		}
		return m_Manager.SetKeyword(in handle, keyword, value);
	}

	public ShaderOverrideHandle RegisterShaderOverride(IReadOnlyList<ShaderOverridePair> pairs)
	{
		if (!m_IsValid)
		{
			return ShaderOverrideHandle.Invalid;
		}
		return m_Manager.RegisterShaderOverride(pairs);
	}

	public bool IsValidHandle(ShaderOverrideHandle handle)
	{
		if (!m_IsValid)
		{
			return false;
		}
		return m_Manager.IsValidHandle(handle);
	}

	public void SetShaderOverride(in InstanceHandle handle, ShaderOverrideHandle setHandle)
	{
		if (m_IsValid)
		{
			m_Manager.SetShaderOverride(in handle, setHandle);
		}
	}

	public void ResetShaderOverride(in InstanceHandle handle)
	{
		if (m_IsValid)
		{
			m_Manager.ResetShaderOverride(in handle);
		}
	}

	public bool TryGetVisibility(in InstanceHandle handle, out bool dirty, out bool viewportVisible, out bool shadowVisible)
	{
		if (!m_IsValid)
		{
			dirty = false;
			viewportVisible = true;
			shadowVisible = true;
			return false;
		}
		return m_Manager.TryGetVisibility(in handle, out dirty, out viewportVisible, out shadowVisible);
	}

	public void TryCleanVisibilityDirty(in InstanceHandle handle)
	{
		if (m_IsValid)
		{
			m_Manager.TryCleanVisibilityDirty(in handle);
		}
	}

	public bool IsVisibleInViewport(in InstanceHandle handle)
	{
		if (!m_IsValid)
		{
			return false;
		}
		return m_Manager.IsVisibleInViewport(in handle);
	}

	public bool IsVisibleInShadow(in InstanceHandle handle)
	{
		if (!m_IsValid)
		{
			return false;
		}
		return m_Manager.IsVisibleInShadow(in handle);
	}
}
