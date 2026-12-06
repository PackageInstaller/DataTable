using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class SLGSceneRenderInfo : MonoBehaviour
{
	[Serializable]
	private struct RendererInfoKVOfRender
	{
		public Renderer Renderer;

		public long ID;
	}

	[Serializable]
	private struct RendererInfoKVOfTerrain
	{
		public Terrain Terrain;

		public long ID;
	}

	[SerializeField]
	[HideInInspector]
	public int m_NextRenderInfoID = 1;

	public Dictionary<Renderer, long> Renderer2IDs = new Dictionary<Renderer, long>();

	public Dictionary<long, Renderer> ID2Render = new Dictionary<long, Renderer>();

	public Dictionary<Terrain, long> Terrain2IDs = new Dictionary<Terrain, long>();

	public Dictionary<long, Terrain> ID2Terrain = new Dictionary<long, Terrain>();

	[SerializeField]
	private List<RendererInfoKVOfRender> m_RendererInfoOfRenders = new List<RendererInfoKVOfRender>();

	[SerializeField]
	private List<RendererInfoKVOfTerrain> m_RendererInfoOfTerrains = new List<RendererInfoKVOfTerrain>();

	public Renderer MNEDMFGCKFP(long DEMJCEOBKGH)
	{
		foreach (RendererInfoKVOfRender rendererInfoOfRender in m_RendererInfoOfRenders)
		{
			if (rendererInfoOfRender.ID == DEMJCEOBKGH)
			{
				return rendererInfoOfRender.Renderer;
			}
		}
		return null;
	}

	private void Awake()
	{
		Renderer2IDs.Clear();
		ID2Render.Clear();
		foreach (RendererInfoKVOfRender rendererInfoOfRender in m_RendererInfoOfRenders)
		{
			if (!(rendererInfoOfRender.Renderer == null) && !Renderer2IDs.ContainsKey(rendererInfoOfRender.Renderer))
			{
				Renderer2IDs.Add(rendererInfoOfRender.Renderer, rendererInfoOfRender.ID);
				if (!ID2Render.ContainsKey(rendererInfoOfRender.ID))
				{
					ID2Render.Add(rendererInfoOfRender.ID, rendererInfoOfRender.Renderer);
				}
			}
		}
		Terrain2IDs.Clear();
		ID2Terrain.Clear();
		foreach (RendererInfoKVOfTerrain rendererInfoOfTerrain in m_RendererInfoOfTerrains)
		{
			if (!(rendererInfoOfTerrain.Terrain == null) && !Terrain2IDs.ContainsKey(rendererInfoOfTerrain.Terrain))
			{
				Terrain2IDs.Add(rendererInfoOfTerrain.Terrain, rendererInfoOfTerrain.ID);
				if (!ID2Terrain.ContainsKey(rendererInfoOfTerrain.ID))
				{
					ID2Terrain.Add(rendererInfoOfTerrain.ID, rendererInfoOfTerrain.Terrain);
				}
			}
		}
	}

	public void EGIEIEMBILA(bool DEGIKJNDPNE = false)
	{
		Renderer2IDs.Clear();
		Renderer[] componentsInChildren = transform.GetComponentsInChildren<Renderer>(DEGIKJNDPNE);
		foreach (Renderer key in componentsInChildren)
		{
			if (!Renderer2IDs.TryGetValue(key, out var value))
			{
				value = m_NextRenderInfoID++;
				Renderer2IDs.Add(key, value);
			}
		}
		m_RendererInfoOfRenders.Clear();
		RendererInfoKVOfRender item = default;
		foreach (KeyValuePair<Renderer, long> renderer2ID in Renderer2IDs)
		{
			item.Renderer = renderer2ID.Key;
			item.ID = renderer2ID.Value;
			m_RendererInfoOfRenders.Add(item);
		}
		Terrain2IDs.Clear();
		Terrain[] componentsInChildren2 = transform.GetComponentsInChildren<Terrain>();
		foreach (Terrain key2 in componentsInChildren2)
		{
			if (!Terrain2IDs.TryGetValue(key2, out var value2))
			{
				value2 = m_NextRenderInfoID++;
				Terrain2IDs.Add(key2, value2);
			}
		}
		m_RendererInfoOfTerrains.Clear();
		RendererInfoKVOfTerrain item2 = default;
		foreach (KeyValuePair<Terrain, long> terrain2ID in Terrain2IDs)
		{
			item2.Terrain = terrain2ID.Key;
			item2.ID = terrain2ID.Value;
			m_RendererInfoOfTerrains.Add(item2);
		}
	}

	public long? IKGLCCPIDLH(Renderer HPKMHLGGDKE)
	{
		foreach (RendererInfoKVOfRender rendererInfoOfRender in m_RendererInfoOfRenders)
		{
			if (rendererInfoOfRender.Renderer == HPKMHLGGDKE)
			{
				return rendererInfoOfRender.ID;
			}
		}
		return null;
	}
}
