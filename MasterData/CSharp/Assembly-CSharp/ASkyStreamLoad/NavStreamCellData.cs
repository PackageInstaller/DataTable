using System;
using System.IO;
using UnityEngine;

namespace ASkyStreamLoad;

[Serializable]
public class NavStreamCellData
{
	public Vector3 BoundsCenter;

	public Vector3 BoundsSize;

	public float CellSize;

	public int EditorTileSize;

	public float WalkableHeight;

	public float WalkableClimb;

	public float MaxSlope;

	public float CharacterRadius;

	public int TileCountX;

	public int TileCountZ;

	public float TileSizeX;

	public float TileSizeZ;

	public byte[] Serialize()
	{
		using MemoryStream memoryStream = new MemoryStream();
		using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(BoundsCenter.x);
		binaryWriter.Write(BoundsCenter.y);
		binaryWriter.Write(BoundsCenter.z);
		binaryWriter.Write(BoundsSize.x);
		binaryWriter.Write(BoundsSize.y);
		binaryWriter.Write(BoundsSize.z);
		binaryWriter.Write(CellSize);
		binaryWriter.Write(EditorTileSize);
		binaryWriter.Write(WalkableHeight);
		binaryWriter.Write(WalkableClimb);
		binaryWriter.Write(MaxSlope);
		binaryWriter.Write(CharacterRadius);
		binaryWriter.Write(TileCountX);
		binaryWriter.Write(TileCountZ);
		binaryWriter.Write(TileSizeX);
		binaryWriter.Write(TileSizeZ);
		return memoryStream.ToArray();
	}

	public static NavStreamCellData Deserialize(byte[] bytes)
	{
		if (bytes == null || bytes.Length == 0)
		{
			return null;
		}
		using MemoryStream input = new MemoryStream(bytes);
		using BinaryReader binaryReader = new BinaryReader(input);
		return new NavStreamCellData
		{
			BoundsCenter = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle()),
			BoundsSize = new Vector3(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle()),
			CellSize = binaryReader.ReadSingle(),
			EditorTileSize = binaryReader.ReadInt32(),
			WalkableHeight = binaryReader.ReadSingle(),
			WalkableClimb = binaryReader.ReadSingle(),
			MaxSlope = binaryReader.ReadSingle(),
			CharacterRadius = binaryReader.ReadSingle(),
			TileCountX = binaryReader.ReadInt32(),
			TileCountZ = binaryReader.ReadInt32(),
			TileSizeX = binaryReader.ReadSingle(),
			TileSizeZ = binaryReader.ReadSingle()
		};
	}

	public BlockMeta ToBlockMeta()
	{
		return new BlockMeta
		{
			TileCountX = TileCountX,
			TileCountZ = TileCountZ,
			TileSizeX = TileSizeX,
			TileSizeZ = TileSizeZ,
			Version = 2
		};
	}
}
