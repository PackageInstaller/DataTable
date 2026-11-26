using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class OpaqueModelCollector : IInteractModel, IClass
{
	public ItemModelControl m_ItemModelControl;

	private List<Renderer> m_Renderers = new List<Renderer>();

	public Transform transform { get; set; }

	public float3 center => transform.position;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public List<Renderer> GetInteractRenderers()
	{
		return m_Renderers;
	}

	public static OpaqueModelCollector Spawn()
	{
		return ClassManager.Get<OpaqueModelCollector>();
	}

	internal OpaqueModelCollector Fill(WorldEntity entity)
	{
		transform = entity?.GetTransform();
		m_ItemModelControl = entity.model as ItemModelControl;
		IReadOnlyList<Renderer> readOnlyList = m_ItemModelControl?.GetScanLightRenderers();
		if (readOnlyList != null)
		{
			m_Renderers.AddRange(readOnlyList);
		}
		return this;
	}

	public void OnReset()
	{
		m_Renderers.Clear();
		transform = null;
		m_ItemModelControl = null;
	}

	internal void AddMesh(List<Renderer> scanLightRendererList)
	{
		if (scanLightRendererList == null || scanLightRendererList.Count == 0)
		{
			return;
		}
		for (int i = 0; i < scanLightRendererList.Count; i++)
		{
			Renderer renderer = scanLightRendererList.get_Item(i);
			if (renderer != null && !m_Renderers.Contains(renderer))
			{
				m_Renderers.Add(renderer);
			}
		}
	}
}
