using System;
using System.Collections.Generic;
using UnityEngine;

namespace WorldPartition;

[CreateAssetMenu(fileName = "DryRunBakeData", menuName = "WorldPartition/Dry Run Bake Data")]
public class DryRunBakeData : ScriptableObject
{
	[Serializable]
	public struct GridCellData
	{
		public GridCellInfo Info;

		public GridCellInfo ParentInfo;

		public List<GridCellInfo> ChildInfos;

		public List<GridCellInfo> NeighborInfos;

		public List<CellData> Cells;

		public GridCellBoundsSer LoadingBounds;

		public GridCellBoundsSer CullingBounds;
	}

	[Serializable]
	public struct GridCellInfo
	{
		public int Id;

		public string Name;
	}

	[Serializable]
	public struct CellData
	{
		public int CellIndex;

		public string CellName;

		public List<string> DataLayerNames;

		public DataLayerCombineMode CombineMode;

		public List<string> GameObjects;
	}

	public GridCellData[] GridCells;
}
