using System;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public static class ColliderCoordinateSystem
{
	public static Vector3Int sceneBlockSize = new Vector3Int(64, 8192, 64);

	public static Vector3Int bakeCellSize = new Vector3Int(4, 8192, 4);

	public static readonly int[] sceneOffset9 = new int[9] { 1048577, 1, -1048575, 1048576, 0, -1048576, 1048575, -1, -1048577 };

	public static readonly Vector3[] probeOffset9 = new Vector3[9]
	{
		new Vector3(4f, 0f, 4f),
		new Vector3(4f, 0f, 0f),
		new Vector3(4f, 0f, -4f),
		new Vector3(0f, 0f, 4f),
		new Vector3(0f, 0f, 0f),
		new Vector3(0f, 0f, -4f),
		new Vector3(-4f, 0f, 4f),
		new Vector3(-4f, 0f, 0f),
		new Vector3(-4f, 0f, -4f)
	};

	public static long PackToKey(long _blockID, long _cellID)
	{
		return (_blockID << 32) | _cellID;
	}

	public static void KeyToPack(long _key, out int _blockID, out int _cellID)
	{
		_blockID = (int)(_key >> 32);
		_cellID = (int)(_key & 0xFFFFFFFFu);
	}

	public static int GetCellID(Vector3 position, int blockSize)
	{
		Vector3 vector = new Vector3(Mathf.Floor(position.x / (float)blockSize), 0f, Mathf.Floor(position.z / (float)blockSize));
		double num = (double)position.x - (double)blockSize * (double)vector.x;
		double num2 = (double)position.z - (double)blockSize * (double)vector.z;
		Vector3Int vector3Int = new Vector3Int((int)Math.Floor(num / (double)bakeCellSize.x), 0, (int)Math.Floor(num2 / (double)bakeCellSize.z));
		return 0 | (vector3Int.x & 0x3FF) | ((vector3Int.z & 0x3FF) << 20);
	}

	public static int GetSceneBlockID(Vector3 position, int blockSize)
	{
		Vector3Int vector3Int = new Vector3Int(Mathf.FloorToInt(position.x / (float)blockSize) + 512, 0, Mathf.FloorToInt(position.z / (float)blockSize) + 512);
		return 0 | (vector3Int.x & 0x3FF) | ((vector3Int.z & 0x3FF) << 20);
	}

	public static Vector3 GetSceneBlockCenter(int blockID, int blockSize)
	{
		int num = (blockID & 0x3FF) - 512;
		int num2 = ((blockID >> 20) & 0x3FF) - 512;
		return new Vector3(num * blockSize, 0f, num2 * blockSize) + new Vector3((float)blockSize * 0.5f, 0f, (float)blockSize * 0.5f);
	}

	public static Vector3 GetCellCenter(int _blockID, int _cellID, int blockSize)
	{
		Vector3 vector = new Vector3(((_blockID & 0x3FF) - 512) * blockSize, 0f, (((_blockID >> 20) & 0x3FF) - 512) * blockSize);
		Vector3 vector2 = new Vector3((_cellID & 0x3FF) * bakeCellSize.x, 0f, ((_cellID >> 20) & 0x3FF) * bakeCellSize.z);
		return vector + vector2 + new Vector3(bakeCellSize.x, 0f, bakeCellSize.z) * 0.5f;
	}

	public static Vector3 GetBlockCenter(int _blockID, int blockSize)
	{
		return GetCellCenter(_blockID, 0, blockSize) - new Vector3(bakeCellSize.x, 0f, bakeCellSize.z) * 0.5f + new Vector3(blockSize, 0f, blockSize) * 0.5f;
	}

	public static long GetLayeredPosId(Vector3 _position, int _layerMask, int blockSize)
	{
		return PackToKey(GetCellID(_position, blockSize), _layerMask);
	}
}
