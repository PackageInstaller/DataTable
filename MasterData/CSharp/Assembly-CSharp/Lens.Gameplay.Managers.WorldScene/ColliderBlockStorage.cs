using System;
using System.IO;
using System.Text;
using Azur.Core.Collection;

namespace Lens.Gameplay.Managers.WorldScene;

public class ColliderBlockStorage : IDisposable
{
	private struct BlockInfo
	{
		public int SceneBlockID;

		public int BaseStartOffset;

		public int BaseCount;

		public int LayerCount;

		public int FirstLayerIndex;
	}

	private struct LayerInfo
	{
		public string Name;

		public int StartOffset;

		public int Count;
	}

	private BlockInfo[] _blocks;

	private LayerInfo[] _layers;

	private int[] _colliderIds;

	private StaticDictionary<int, int> _blockID2Index;

	public ColliderBlockStorage(string path)
	{
		using FileStream input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		using BinaryReader binaryReader = new BinaryReader(input);
		int num = binaryReader.ReadInt32();
		int num2 = binaryReader.ReadInt32();
		int num3 = binaryReader.ReadInt32();
		_blocks = new BlockInfo[num];
		StaticDictionary<int, int>.Builder builder = new StaticDictionary<int, int>.Builder(num);
		for (int i = 0; i < num; i++)
		{
			_blocks[i].SceneBlockID = binaryReader.ReadInt32();
			_blocks[i].BaseStartOffset = binaryReader.ReadInt32();
			_blocks[i].BaseCount = binaryReader.ReadInt32();
			_blocks[i].LayerCount = binaryReader.ReadInt32();
			_blocks[i].FirstLayerIndex = binaryReader.ReadInt32();
			builder.Add(_blocks[i].SceneBlockID, i);
		}
		_blockID2Index = builder.Build();
		_layers = new LayerInfo[num3];
		for (int j = 0; j < num3; j++)
		{
			int count = binaryReader.ReadInt32();
			string name = Encoding.UTF8.GetString(binaryReader.ReadBytes(count));
			int startOffset = binaryReader.ReadInt32();
			int count2 = binaryReader.ReadInt32();
			_layers[j] = new LayerInfo
			{
				Name = name,
				StartOffset = startOffset,
				Count = count2
			};
		}
		_colliderIds = new int[num2];
		for (int k = 0; k < num2; k++)
		{
			_colliderIds[k] = binaryReader.ReadInt32();
		}
	}

	public bool HasBlock(int sceneBlockID)
	{
		return _blockID2Index.ContainsKey(sceneBlockID);
	}

	public ReadOnlySpan<int> GetBlockBaseColliders(int sceneBlockID)
	{
		if (!_blockID2Index.TryGetValue(sceneBlockID, out var value))
		{
			return ReadOnlySpan<int>.Empty;
		}
		BlockInfo blockInfo = _blocks[value];
		if (blockInfo.BaseCount == 0)
		{
			return ReadOnlySpan<int>.Empty;
		}
		return new ReadOnlySpan<int>(_colliderIds, blockInfo.BaseStartOffset, blockInfo.BaseCount);
	}

	public ReadOnlySpan<int> GetBlockLayerColliders(int sceneBlockID, string layerName)
	{
		if (!_blockID2Index.TryGetValue(sceneBlockID, out var value))
		{
			return ReadOnlySpan<int>.Empty;
		}
		BlockInfo blockInfo = _blocks[value];
		for (int i = 0; i < blockInfo.LayerCount; i++)
		{
			int num = blockInfo.FirstLayerIndex + i;
			LayerInfo layerInfo = _layers[num];
			if (layerInfo.Name == layerName)
			{
				return new ReadOnlySpan<int>(_colliderIds, layerInfo.StartOffset, layerInfo.Count);
			}
		}
		return ReadOnlySpan<int>.Empty;
	}

	public void Dispose()
	{
		_colliderIds = null;
		_blocks = null;
		_layers = null;
		_blockID2Index = null;
	}
}
