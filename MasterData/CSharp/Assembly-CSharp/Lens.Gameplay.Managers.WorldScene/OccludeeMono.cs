using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class OccludeeMono : MonoBehaviour
{
	public enum DeactiveType
	{
		MeshRendererDisable,
		ShadowsCastOnly,
		GameObjectDeactive
	}

	public enum VolumeType
	{
		Static,
		StaticSpatialPartitioning,
		NonStatic,
		UpdateBoundsAlways
	}

	[Serializable]
	public class RenderMesh
	{
		public Mesh mesh;

		public Material[] materials;

		public int offset;

		public int length;
	}

	[Serializable]
	public class Lod
	{
		public bool preserveBorderEdges = true;

		public bool preserveUVSeamEdges;

		public bool preserveUVFoldoverEdges;

		public bool enableSmartLink = true;

		public double vertexLinkDistanceSqr = double.Epsilon;

		public int maxIterationCount = 100;

		public double agressiveness = 7.0;

		public float quality = 0.5f;

		public byte[] nodebyes;

		public int[] nodelength;

		public UnityEngine.Object lodasset;

		public RenderMesh[] lodmesh;
	}

	public DeactiveType m_DeactiveType;

	public Renderer[] m_MeshRenderer = new Renderer[0];

	public GameObject[] m_GameObjects;

	public Bounds m_CustomBounds;

	public VolumeType m_VolumeType = VolumeType.NonStatic;

	public int m_SpatialDivisionDepth;

	public bool m_StaticBatching;

	public Lod[] m_BakeLod;

	public float m_LodSwitchDistance;

	private Occludee m_Occludee;

	private void Awake()
	{
		m_Occludee = new Occludee();
		if (m_DeactiveType == DeactiveType.GameObjectDeactive)
		{
			m_Occludee.SetGameObject(m_CustomBounds, transform, m_GameObjects, m_VolumeType == VolumeType.Static);
		}
		else if (m_MeshRenderer == null || m_MeshRenderer.Length == 0)
		{
			MeshRenderer component = GetComponent<MeshRenderer>();
			if (component != null)
			{
				Occludee occludee = m_Occludee;
				Renderer[] renderer = new MeshRenderer[1] { component };
				occludee.SetMeshRenderer(renderer, transform, m_DeactiveType == DeactiveType.MeshRendererDisable, m_SpatialDivisionDepth, m_StaticBatching, (m_VolumeType == VolumeType.Static || m_VolumeType == VolumeType.StaticSpatialPartitioning) ? true : false, m_VolumeType == VolumeType.UpdateBoundsAlways);
			}
		}
		else if (m_BakeLod == null || m_BakeLod.Length == 0 || !(m_BakeLod[0].lodasset != null) || m_BakeLod[0].lodmesh.Length == 0 || !IsValid(m_BakeLod[0].lodmesh) || !m_Occludee.SetMeshRendererWithLOD(m_MeshRenderer, transform, m_DeactiveType == DeactiveType.MeshRendererDisable, m_BakeLod[0], m_StaticBatching, m_LodSwitchDistance, (m_VolumeType == VolumeType.Static || m_VolumeType == VolumeType.StaticSpatialPartitioning) ? true : false))
		{
			m_Occludee.SetMeshRenderer(m_MeshRenderer, transform, m_DeactiveType == DeactiveType.MeshRendererDisable, m_SpatialDivisionDepth, m_StaticBatching, (m_VolumeType == VolumeType.Static || m_VolumeType == VolumeType.StaticSpatialPartitioning) ? true : false, m_VolumeType == VolumeType.UpdateBoundsAlways);
		}
	}

	private bool IsValid(RenderMesh[] list)
	{
		for (int i = 0; i < list.Length; i++)
		{
			if (list[i].mesh == null)
			{
				return false;
			}
		}
		return true;
	}

	private void OnEnable()
	{
		if (!m_Occludee.Enable())
		{
			enabled = false;
		}
	}

	private void OnDisable()
	{
		m_Occludee.Disable();
	}
}
