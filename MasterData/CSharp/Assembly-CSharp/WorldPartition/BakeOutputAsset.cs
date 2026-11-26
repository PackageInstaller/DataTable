using System;
using UnityEngine;

namespace WorldPartition;

public class BakeOutputAsset : ScriptableObject
{
	[Serializable]
	public struct CellDataLayerNames
	{
		public int CellIndex;

		public string[] DataLayerNames;

		public DataLayerCombineMode CombineMode;
	}

	[Serializable]
	public struct GridDebugInfo
	{
		public int AssetId;

		public string GridName;

		public Color DebugColor;

		public Vector3 Position;

		public int[] NeighborIds;

		public int ParentId;
	}

	public string[] CellNames;

	public int[] CellGridIds;

	public string[] DataLayerNames;

	public CellDataLayerNames[] CellDataLayerNameLists;

	public GridDebugInfo[] GridDebugData;

	public CellMemorySnapshot[] CellBakeMemorySnapshots;

	public AssetCatalogEntry[] AssetCatalog;

	public CellAssetReferenceEntry[] CellAssetReferences;
}
