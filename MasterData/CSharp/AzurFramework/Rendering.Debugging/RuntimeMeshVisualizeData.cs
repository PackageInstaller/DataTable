using System;
using System.Collections.Generic;
using Runtime;
using Runtime.Geometry;
using Runtime.Geometry.Extension;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Rendering.Debugging;

[Serializable]
public class RuntimeMeshVisualizeData
{
	public enum EQueryMode
	{
		Renderer,
		Collider
	}

	public enum EQueryRange
	{
		All,
		Box,
		Sphere
	}

	public enum ETransparency
	{
		All,
		Opaque,
		Transparent
	}

	[Header("Visualize")]
	public RuntimeAssetRef<Material> m_Material;

	public RenderPassEvent m_RenderPassEvent;

	[Header("Query")]
	public EQueryMode m_Mode;

	public EQueryRange m_Range;

	[Foldout("m_Mode", new object[] { EQueryMode.Renderer })]
	public ETransparency m_Transparency;

	public CullingMask m_LayerMask;

	[Foldout("m_Range", new object[] { EQueryRange.Box })]
	public GBox m_Box;

	[Foldout("m_Range", new object[] { EQueryRange.Sphere })]
	public GSphere m_Sphere;

	[NonSerialized]
	private RuntimeMeshVisualizeTarget m_Result;

	public static readonly RuntimeMeshVisualizeData kDefault = new RuntimeMeshVisualizeData
	{
		m_RenderPassEvent = RenderPassEvent.AfterRenderingTransparents,
		m_Mode = EQueryMode.Renderer,
		m_Range = EQueryRange.Sphere,
		m_Box = GBox.kDefault,
		m_Sphere = GSphere.kDefault,
		m_LayerMask = CullingMask.kAll
	};

	public RuntimeMeshVisualizeTarget result => m_Result;

	public void OnValidate()
	{
		m_Result?.Dispose();
		m_Result = new RuntimeMeshVisualizeTarget
		{
			renderers = new List<Renderer>(),
			colliderEntries = new List<ColliderEntry>()
		};
		switch (m_Mode)
		{
		case EQueryMode.Renderer:
			QueryFromRenderers(m_Result.renderers);
			break;
		case EQueryMode.Collider:
			QueryFromColliders(m_Result);
			break;
		}
	}

	public void Refresh()
	{
		if (m_Result != null)
		{
			OnValidate();
		}
	}

	public void Clear()
	{
		m_Result?.Dispose();
		m_Result = null;
	}

	private void QueryFromRenderers(List<Renderer> _out)
	{
		Renderer[] array = UnityEngine.Object.FindObjectsOfType<Renderer>(includeInactive: true);
		foreach (Renderer renderer in array)
		{
			if (!(renderer == null) && MatchLayer(renderer.gameObject) && MatchTransparency(renderer) && InRange(renderer.bounds))
			{
				_out.Add(renderer);
			}
		}
	}

	private void QueryFromColliders(RuntimeMeshVisualizeTarget _result)
	{
		Collider[] array = UnityEngine.Object.FindObjectsOfType<Collider>(includeInactive: true);
		foreach (Collider collider in array)
		{
			if (MatchLayer(collider.gameObject) && !collider.isTrigger)
			{
				_result.AddColliderEntry(collider, this);
			}
		}
	}

	private bool MatchLayer(GameObject _go)
	{
		return ((int)m_LayerMask & (1 << _go.layer)) != 0;
	}

	private bool MatchTransparency(Renderer _renderer)
	{
		if (m_Transparency == ETransparency.All)
		{
			return true;
		}
		Material sharedMaterial = _renderer.sharedMaterial;
		if (sharedMaterial == null)
		{
			return true;
		}
		bool flag = sharedMaterial.renderQueue >= 2500;
		if (m_Transparency != ETransparency.Transparent)
		{
			return !flag;
		}
		return flag;
	}

	internal bool InRange(GBox _bounds)
	{
		return m_Range switch
		{
			EQueryRange.All => true, 
			EQueryRange.Box => m_Box.Intersect(_bounds), 
			EQueryRange.Sphere => m_Sphere.Intersect(_bounds), 
			_ => false, 
		};
	}
}
