using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace Koenigz.PerfectCulling;

[Serializable]
public class PerfectCullingBakeGroup
{
	public readonly struct RuntimeGroupContent(Renderer renderer, ShadowCastingMode shadowCastingMode)
	{
		public readonly Renderer Renderer = renderer;

		public readonly ShadowCastingMode ShadowCastingMode = shadowCastingMode;
	}

	public enum GroupType
	{
		Other,
		LOD,
		User
	}

	public GroupType groupType;

	public Renderer[] renderers = Array.Empty<Renderer>();

	public Behaviour[] unityBehaviours = Array.Empty<Behaviour>();

	public int vertexCount;

	[NonSerialized]
	private int m_runtimeGroupDataSize;

	[NonSerialized]
	private RuntimeGroupContent[] m_runtimeGroupData = Array.Empty<RuntimeGroupContent>();

	[NonSerialized]
	private bool m_initialized;

	public ArraySegment<RuntimeGroupContent> GetRuntimeGroupContent()
	{
		return new ArraySegment<RuntimeGroupContent>(m_runtimeGroupData, 0, m_runtimeGroupDataSize);
	}

	public void Init()
	{
		if (m_initialized)
		{
			return;
		}
		m_initialized = true;
		m_runtimeGroupData = new RuntimeGroupContent[renderers.Length];
		Renderer[] array = renderers;
		foreach (Renderer renderer in array)
		{
			if (!(renderer == null))
			{
				PushRuntimeRenderer(renderer);
			}
		}
	}

	public bool ContainsRuntimeRenderer(Renderer r)
	{
		for (int i = 0; i < m_runtimeGroupDataSize; i++)
		{
			if (r == m_runtimeGroupData[i].Renderer)
			{
				return true;
			}
		}
		return false;
	}

	public void PushRuntimeRenderer(Renderer renderer)
	{
		PushRuntimeGroupContent(new RuntimeGroupContent(renderer, renderer.shadowCastingMode));
	}

	public bool PopRuntimeRenderer(Renderer renderer)
	{
		int num = -1;
		for (int i = 0; i < m_runtimeGroupDataSize; i++)
		{
			if (m_runtimeGroupData[i].Renderer == renderer)
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			return false;
		}
		if (m_runtimeGroupDataSize >= 2)
		{
			ref RuntimeGroupContent reference = ref m_runtimeGroupData[num];
			ref RuntimeGroupContent reference2 = ref m_runtimeGroupData[m_runtimeGroupDataSize - 1];
			RuntimeGroupContent runtimeGroupContent = m_runtimeGroupData[m_runtimeGroupDataSize - 1];
			RuntimeGroupContent runtimeGroupContent2 = m_runtimeGroupData[num];
			reference = runtimeGroupContent;
			reference2 = runtimeGroupContent2;
		}
		PopRuntimeGroupContent();
		return true;
	}

	private void PushRuntimeGroupContent(RuntimeGroupContent groupContent)
	{
		if (m_runtimeGroupDataSize >= m_runtimeGroupData.Length)
		{
			Array.Resize(ref m_runtimeGroupData, Mathf.Max(1, m_runtimeGroupDataSize * 2));
		}
		m_runtimeGroupData[m_runtimeGroupDataSize] = groupContent;
		m_runtimeGroupDataSize++;
	}

	private RuntimeGroupContent PopRuntimeGroupContent()
	{
		if (m_runtimeGroupDataSize <= 0)
		{
			return default;
		}
		m_runtimeGroupDataSize--;
		return m_runtimeGroupData[m_runtimeGroupDataSize];
	}

	public void ClearRuntimeRenderers()
	{
		m_runtimeGroupDataSize = 0;
	}

	public void Toggle(bool isVisible, bool forceNullCheck = false)
	{
		for (int i = 0; i < m_runtimeGroupDataSize; i++)
		{
			RuntimeGroupContent runtimeGroupContent = m_runtimeGroupData[i];
			PerfectCullingUtil.ToggleRenderer(runtimeGroupContent.Renderer, isVisible, forceNullCheck, runtimeGroupContent.ShadowCastingMode);
		}
		int num = unityBehaviours.Length;
		for (int j = 0; j < num; j++)
		{
			if (!forceNullCheck || !(unityBehaviours[j] == null))
			{
				unityBehaviours[j].enabled = isVisible;
			}
		}
	}

	public void ForeachRenderer(Action<Renderer> actionForRenderer)
	{
		Renderer[] array = renderers;
		foreach (Renderer obj in array)
		{
			actionForRenderer(obj);
		}
	}

	public bool CollectMeshStats()
	{
		int num = 0;
		Renderer[] array = renderers;
		foreach (Renderer renderer in array)
		{
			if (renderer == null)
			{
				PerfectCullingLogger.LogWarning("Detected missing renderer");
				return false;
			}
			MeshFilter component = renderer.GetComponent<MeshFilter>();
			if (component == null)
			{
				PerfectCullingLogger.LogWarning("Detected Renderer without MeshFilter: " + renderer.name, renderer.gameObject);
			}
			else if (component.sharedMesh == null)
			{
				PerfectCullingLogger.LogWarning("Detected Renderer that is missing Mesh: " + renderer.name, renderer.gameObject);
			}
			else
			{
				num += component.sharedMesh.vertexCount;
			}
		}
		vertexCount = num;
		return true;
	}

	public int GetRuntimeRendererCount()
	{
		return m_runtimeGroupDataSize;
	}

	public void RemoveInvalidRenderers()
	{
		renderers = renderers.Where((Renderer r) => r != null && r.GetComponent<MeshFilter>() != null && r.GetComponent<MeshFilter>().sharedMesh != null).ToArray();
	}
}
