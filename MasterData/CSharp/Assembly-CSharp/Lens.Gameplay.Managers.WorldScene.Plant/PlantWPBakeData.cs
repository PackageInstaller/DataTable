using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class PlantWPBakeData : ScriptableObject
{
	[Serializable]
	public struct GroupEntry
	{
		public int GroupIndex;

		public string GroupDataPath;
	}

	[Serializable]
	public struct CellPlantEntry
	{
		public int CellIndex;

		public long DataOffset;

		public int DataSize;

		public int UnitCount;

		public int[] GroupIndices;
	}

	public string BinaryDataPath;

	public int Version;

	public int GroupCount;

	public bool HasCutGrass;

	public GroupEntry[] GroupEntries;

	public CellPlantEntry[] CellEntries;
}
