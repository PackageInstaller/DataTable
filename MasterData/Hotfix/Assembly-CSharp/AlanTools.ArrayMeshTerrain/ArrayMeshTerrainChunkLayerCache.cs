using System;
using System.Collections.Generic;
using UnityEngine;

namespace AlanTools.ArrayMeshTerrain;

[DisallowMultipleComponent]
public sealed class ArrayMeshTerrainChunkLayerCache : MonoBehaviour
{
	[Serializable]
	public struct Record
	{
		public int Tx;

		public int Tz;

		public byte LayerCount;

		public byte Layer0;

		public byte Layer1;

		public byte Layer2;

		public byte Layer3;

		public byte Layer4;

		public byte Layer5;

		public byte Layer6;

		public byte Layer7;

		public byte Layer8;

		public byte Layer9;

		public byte Layer10;

		public byte Layer11;

		public byte Layer12;

		public byte Layer13;

		public byte Layer14;

		public byte Layer15;
	}

	[SerializeField]
	public int TilesX;

	[SerializeField]
	public int TilesZ;

	[SerializeField]
	public int TerrainId;

	[SerializeField]
	public int TotalLayerCount;

	[SerializeField]
	public Vector2 TerrainSizeXZ;

	[SerializeField]
	public float TileSizeMetersX;

	[SerializeField]
	public float TileSizeMetersZ;

	[SerializeField]
	public int Version;

	[SerializeField]
	public List<Record> Records = new List<Record>();
}
