using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Koenigz.PerfectCulling;

[RequireComponent(typeof(Camera))]
public class PerfectCullingCamera : MonoBehaviour
{
	public static List<PerfectCullingCamera> AllCameras = new List<PerfectCullingCamera>();

	[Tooltip("Allows to take into account neighbor cells to prevent popping issues. It's a great way to compensate for a too sparse bake. This comes with a minor performance impact.\n\nYou can achieve even better results without performance implications by baking this in by using the Merge-Downsample feature for your bakes.")]
	[Range(0f, 2f)]
	public int NeighborCellIncludeRadius;

	public PerfectCullingVisibilityLayer visibilityLayer = PerfectCullingVisibilityLayer.All;

	private bool m_invertCulling;

	private static readonly bool[] m_visibleRenderers = new bool[65536];

	private static int m_lastFrame = -1;

	private int m_lastFrameHash = -1;

	private Camera m_camera;

	private static readonly Vector3[] m_offsets = new Vector3[7]
	{
		new Vector3(0f, 0f, 0f),
		new Vector3(1f, 0f, 0f),
		new Vector3(-1f, 0f, 0f),
		new Vector3(0f, 0f, 1f),
		new Vector3(0f, 0f, -1f),
		new Vector3(0f, 1f, 0f),
		new Vector3(0f, -1f, 0f)
	};

	private bool m_cullingPreview;

	private readonly string m_CamPreCull_SampleName = "PerfectCullingCamera.PerformCameraCulling";

	public bool ShowInGameStats { get; set; }

	public bool VisualizeFrustumCulling { get; set; } = true;

	public int LastTotalVertices { get; private set; }

	public int LastVisibleVertices { get; private set; }

	public int LastCulledVertices => LastTotalVertices - LastVisibleVertices;

	public int LastVisible { get; private set; }

	public int LastTotal { get; private set; }

	public int LastCulled => LastTotal - LastVisible;

	public int LastFrameHash => m_lastFrameHash;

	public bool InvertCulling
	{
		get
		{
			return m_invertCulling;
		}
		set
		{
			m_invertCulling = value;
			SetDirty();
		}
	}

	public static void LinkOC()
	{
	}

	private void Awake()
	{
		m_camera = GetComponent<Camera>();
	}

	private void OnEnable()
	{
		SetDirty();
		AllCameras.Add(this);
		RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
	}

	private void OnDisable()
	{
		RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
		SetDirty();
		AllCameras.Remove(this);
		foreach (PerfectCullingVolume allVolume in PerfectCullingVolume.AllVolumes)
		{
			allVolume.QueueToggleAllRenderers(state: true);
			allVolume.ExecuteQueue(forceNullCheck: true);
		}
		LastTotal = 0;
		LastVisible = 0;
		Array.Clear(m_visibleRenderers, 0, m_visibleRenderers.Length);
	}

	private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
	{
		CamPreCull(camera);
	}

	private void OnPreCull()
	{
		CamPreCull(m_camera);
	}

	private void CamPreCull(Camera camera)
	{
		PerformCameraCulling(camera);
	}

	private void PerformCameraCulling(Camera camera)
	{
		if (camera != m_camera)
		{
			return;
		}
		Vector3 position = transform.position;
		int num = 13;
		num = num * 17 + AllCameras.IndexOf(this);
		int num2 = ((NeighborCellIncludeRadius == 0) ? 1 : m_offsets.Length);
		foreach (PerfectCullingVolume allVolume in PerfectCullingVolume.AllVolumes)
		{
			if ((allVolume.visibilityLayer & visibilityLayer) == 0)
			{
				continue;
			}
			foreach (PerfectCullingCamera allCamera in AllCameras)
			{
				for (int i = 0; i < num2; i++)
				{
					for (int j = 1; j <= NeighborCellIncludeRadius + 1; j++)
					{
						int indexForWorldPos = allVolume.GetIndexForWorldPos(allCamera.transform.position + Vector3.Scale(m_offsets[i] * j, allVolume.volumeBakeData.cellSize), out var isOutOfBounds);
						if (!((allVolume.outOfBoundsBehaviour == PerfectCullingBakingBehaviour.EOutOfBoundsBehaviour.Cull || allVolume.outOfBoundsBehaviour == PerfectCullingBakingBehaviour.EOutOfBoundsBehaviour.IgnoreDoNothing) & isOutOfBounds))
						{
							num = num * 17 + indexForWorldPos;
						}
					}
				}
			}
		}
		if (m_lastFrameHash == num)
		{
			return;
		}
		if (Time.frameCount != m_lastFrame)
		{
			foreach (PerfectCullingVolume allVolume2 in PerfectCullingVolume.AllVolumes)
			{
				allVolume2.QueueToggleAllRenderers(InvertCulling);
			}
			m_lastFrame = Time.frameCount;
		}
		LastTotal = 0;
		LastVisible = 0;
		int num3 = 0;
		m_lastFrameHash = num;
		LastTotalVertices = 0;
		LastVisibleVertices = 0;
		foreach (PerfectCullingVolume allVolume3 in PerfectCullingVolume.AllVolumes)
		{
			if ((allVolume3.visibilityLayer & visibilityLayer) == 0)
			{
				continue;
			}
			allVolume3.GetIndexForWorldPos(position, out var isOutOfBounds2);
			if ((allVolume3.outOfBoundsBehaviour == PerfectCullingBakingBehaviour.EOutOfBoundsBehaviour.IgnoreDoNothing) & isOutOfBounds2)
			{
				continue;
			}
			Array.Clear(m_visibleRenderers, 0, m_visibleRenderers.Length);
			LastTotalVertices += allVolume3.TotalVertexCount;
			bool flag = true;
			for (int k = 0; (k < num2) & flag; k++)
			{
				for (int l = 1; l <= NeighborCellIncludeRadius + 1; l++)
				{
					allVolume3.GetIndexForWorldPos(position + Vector3.Scale(m_offsets[k] * l, allVolume3.volumeBakeData.cellSize), out var isOutOfBounds3);
					if ((allVolume3.outOfBoundsBehaviour == PerfectCullingBakingBehaviour.EOutOfBoundsBehaviour.Cull) & isOutOfBounds3)
					{
						continue;
					}
					PerfectCullingTemp.ListUshort.Clear();
					allVolume3.GetIndicesForWorldPos(position + Vector3.Scale(m_offsets[k] * l, allVolume3.volumeBakeData.cellSize), PerfectCullingTemp.ListUshort);
					if (allVolume3.emptyCellCullBehaviour == EEmptyCellCullBehaviour.CullNothing && k == 0 && PerfectCullingTemp.ListUshort.Count == 0)
					{
						int num4 = allVolume3.bakeGroups.Length;
						for (int m = 0; m < num4; m++)
						{
							allVolume3.QueueToggleRenderer(m, !InvertCulling, out var modifiedBakeGroup);
							m_visibleRenderers[m] = true;
							LastVisibleVertices += modifiedBakeGroup.vertexCount;
							num3++;
						}
						flag = false;
						break;
					}
					for (int n = 0; n < PerfectCullingTemp.ListUshort.Count; n++)
					{
						int num5 = PerfectCullingTemp.ListUshort.get_Item(n);
						if (!m_visibleRenderers[num5])
						{
							allVolume3.QueueToggleRenderer(num5, !InvertCulling, out var modifiedBakeGroup2);
							m_visibleRenderers[num5] = true;
							LastVisibleVertices += modifiedBakeGroup2.vertexCount;
							num3++;
						}
					}
				}
			}
			LastTotal += allVolume3.RenderersCount;
			allVolume3.ExecuteQueue();
		}
		LastVisible += num3;
	}

	private void SetDirty()
	{
		m_lastFrameHash = -1;
	}
}
