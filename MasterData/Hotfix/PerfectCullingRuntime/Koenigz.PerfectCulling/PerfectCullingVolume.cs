using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Koenigz.PerfectCulling;

public class PerfectCullingVolume : PerfectCullingBakingBehaviour, CustomHandle.IResizableByHandle
{
	[FormerlySerializedAs("VolumeSize")]
	[SerializeField]
	public Vector3 volumeSize = Vector3.one;

	public static readonly List<PerfectCullingVolume> AllVolumes = new List<PerfectCullingVolume>();

	[FormerlySerializedAs("VolumeBakeData")]
	public PerfectCullingVolumeBakeData volumeBakeData;

	[FormerlySerializedAs("BakeCellSize")]
	[Tooltip("The size of a single cell. This needs to be a divisor of the scale of the volume.")]
	[SerializeField]
	public Vector3 bakeCellSize = new Vector3(10f, 5f, 10f);

	[FormerlySerializedAs("MergeDownsampleIterations")]
	[Tooltip("After the bake completed for each cell all neighbor cells are merged into a single cell. This will reduce the number of cells without introducing culling issues. This is useful to reduce memory usage.")]
	[Range(0f, 8f)]
	public int mergeDownsampleIterations;

	public Vector3Int[] mergeDownsampleAxes = Array.Empty<Vector3Int>();

	public PerfectCullingVisibilityLayer visibilityLayer = PerfectCullingVisibilityLayer.All;

	private List<PerfectCullingPortalCell> portalCells = new List<PerfectCullingPortalCell>();

	[SerializeField]
	public Bounds volumeBakeBounds
	{
		get
		{
			return new Bounds(transform.position, volumeSize);
		}
		set
		{
			transform.position = value.center;
			volumeSize = new Vector3(Mathf.Max(1f, value.size.x), Mathf.Max(1f, value.size.y), Mathf.Max(1f, value.size.z));
		}
	}

	public int CellCount => PerfectCullingMath.CalculateNumberOfCells(volumeSize, bakeCellSize);

	public bool VisualizeProbes { get; set; }

	public bool VisualizeGridCells { get; set; }

	public bool VisualizeHitLines { get; set; }

	public int RenderersCount => bakeGroups.Length;

	public override PerfectCullingBakeData BakeData => volumeBakeData;

	public Vector3 HandleSized
	{
		get
		{
			return volumeBakeBounds.size;
		}
		set
		{
			volumeBakeBounds = new Bounds(transform.position, value);
		}
	}

	private void OnEnable()
	{
		if (!(volumeBakeData == null) && volumeBakeData.data.Length != 0)
		{
			AllVolumes.Add(this);
			SortVolumes();
		}
	}

	private void OnDisable()
	{
		AllVolumes.Remove(this);
		SortVolumes();
		QueueToggleAllRenderers(state: true);
		ExecuteQueue(forceNullCheck: true);
	}

	private void SortVolumes()
	{
	}

	private void OnDestroy()
	{
		volumeBakeData = null;
	}

	public override void GetIndicesForWorldPos(Vector3 worldPos, List<ushort> indices)
	{
		int indexForWorldPos = GetIndexForWorldPos(worldPos, volumeBakeData.cellSize, out var _);
		GetIndicesForIndex(indexForWorldPos, indices);
	}

	public override List<Vector3> GetSamplingPositions(Space space = Space.Self)
	{
		List<Vector3> list = new List<Vector3>(CellCount);
		for (int i = 0; i < CellCount; i++)
		{
			Vector3 samplingPositionAt = GetSamplingPositionAt(i, bakeCellSize, space);
			list.Add(samplingPositionAt);
		}
		return list;
	}

	public override bool PreBake()
	{
		volumeBakeData.SetVolumeBakeData(this);
		if ((int)volumeBakeData.cellCount.x == 0 || (int)volumeBakeData.cellCount.y == 0 || (int)volumeBakeData.cellCount.z == 0)
		{
			return false;
		}
		return true;
	}

	public override void CullAdditionalOccluders(ref HashSet<Renderer> additionalOccluders)
	{
		if (additionalOccluders == null)
		{
			return;
		}
		Bounds bounds = new Bounds(transform.position, volumeSize);
		HashSet<Renderer> hashSet = new HashSet<Renderer>();
		foreach (Renderer additionalOccluder in additionalOccluders)
		{
			if (bounds.Intersects(additionalOccluder.bounds))
			{
				hashSet.Add(additionalOccluder);
			}
		}
		additionalOccluders = hashSet;
	}

	public override void PostBake()
	{
		if (mergeDownsampleAxes.Length != mergeDownsampleIterations)
		{
			Array.Resize(ref mergeDownsampleAxes, mergeDownsampleIterations);
			for (int i = 0; i < mergeDownsampleIterations; i++)
			{
				if (mergeDownsampleAxes[i] == Vector3Int.zero)
				{
					mergeDownsampleAxes[i] = Vector3Int.one;
				}
			}
		}
		for (int j = 0; j < mergeDownsampleIterations; j++)
		{
			volumeBakeData.MergeDownsample(mergeDownsampleAxes[j]);
		}
	}

	public Vector3 AlignToGrid(Vector3 pos)
	{
		int indexForWorldPos = GetIndexForWorldPos(pos, bakeCellSize, out var _);
		return GetSamplingPositionAt(indexForWorldPos, bakeCellSize, Space.World);
	}

	public override int GetIndexForWorldPos(Vector3 pos, out bool isOutOfBounds)
	{
		return GetIndexForWorldPos(pos, volumeBakeData.cellSize, out isOutOfBounds);
	}

	private int GetIndexForWorldPos(Vector3 pos, Vector3 cellSize, out bool isOutOfBounds, bool emptyCellScanAllowed = true)
	{
		Vector3 cellCount = PerfectCullingMath.CalculateCellCount(volumeSize, cellSize);
		return GetIndexForWorldPos(pos, cellCount, cellSize, out isOutOfBounds, emptyCellScanAllowed);
	}

	public void AddPortalCell(PerfectCullingPortalCell portalCell)
	{
		portalCells.Add(portalCell);
	}

	public void RemovePortalCell(PerfectCullingPortalCell portalCell)
	{
		portalCells.Remove(portalCell);
	}

	private int GetIndexForWorldPos(Vector3 pos, Vector3 cellCount, Vector3 cellSize, out bool isOutOfBounds, bool emptyCellScanAllowed = true)
	{
		Quaternion gridBakeOrientation = ((volumeBakeData == null) ? transform.rotation : volumeBakeData.orientation);
		int num = PerfectCullingMath.GetIndexForWorldPos(pos, transform.position, transform.rotation, volumeSize, gridBakeOrientation, cellCount, cellSize, out isOutOfBounds);
		if (isOutOfBounds)
		{
			PerfectCullingPortalCell perfectCullingPortalCell = null;
			float num2 = float.MaxValue;
			foreach (PerfectCullingPortalCell portalCell in portalCells)
			{
				float sqrMagnitude = (pos - portalCell.transform.position).sqrMagnitude;
				if (num2 > sqrMagnitude)
				{
					perfectCullingPortalCell = portalCell;
					num2 = sqrMagnitude;
				}
			}
			if (perfectCullingPortalCell != null)
			{
				return PerfectCullingMath.GetIndexForWorldPos(perfectCullingPortalCell.transform.position, transform.position, transform.rotation, volumeSize, gridBakeOrientation, cellCount, cellSize, out isOutOfBounds);
			}
		}
		if (searchForNonEmptyCells & emptyCellScanAllowed)
		{
			int num3 = volumeBakeData.SearchIndexForClosestNonEmptyCell(num);
			if (num3 != -1)
			{
				num = num3;
			}
		}
		return num;
	}

	public override void SetBakeData(PerfectCullingBakeData bakeData)
	{
		volumeBakeData = bakeData as PerfectCullingVolumeBakeData;
	}

	private Vector3 GetSamplingPositionAt(int index, Vector3 cellSize, Space space = Space.Self)
	{
		Vector3 gridSize = new Vector3(volumeSize.x / cellSize.x, volumeSize.y / cellSize.y, volumeSize.z / cellSize.z);
		return GetSamplingPositionAt(index, gridSize, cellSize, space);
	}

	private Vector3 GetSamplingPositionAt(int index, Vector3 gridSize, Vector3 cellSize, Space space = Space.Self)
	{
		Vector3 vector = gridSize * 0.5f;
		PerfectCullingMath.UnflattenToXYZ(index, out var x, out var y, out var z, gridSize);
		Vector3 vector2 = cellSize / 2f + new Vector3((float)x * cellSize.x, (float)y * cellSize.y, (float)z * cellSize.z) - new Vector3(vector.x * cellSize.x, vector.y * cellSize.y, vector.z * cellSize.z);
		if (space == Space.World)
		{
			return transform.position + transform.rotation * vector2;
		}
		return vector2;
	}

	public override int GetBakeHash()
	{
		int num = 13;
		num = num * 17 + bakeGroups.Length;
		for (int i = 0; i < bakeGroups.Length; i++)
		{
			num = (int)(num * 53 + bakeGroups[i].groupType);
			num = num * 23 + bakeGroups[i].renderers.Length;
		}
		return num * 41 + additionalOccluders.Count;
	}
}
