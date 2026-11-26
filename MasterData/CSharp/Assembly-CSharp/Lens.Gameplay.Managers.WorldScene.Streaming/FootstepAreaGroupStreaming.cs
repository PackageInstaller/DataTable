using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Azur.Gameplay.Log;
using Lens.Framework;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class FootstepAreaGroupStreaming
{
	public int currentBlockID = -1;

	public string sceneName;

	public string platformName;

	public bool binaryConfigValid;

	private string configPath;

	private FootstepAreaBlockLayout blockLayout;

	private uint[] footPalette;

	private uint[] grassPalette;

	private Vector2Int currentCoord;

	private Dictionary<int, FootstepAreaBlock> inRangeGroupDict;

	private Dictionary<int, FootstepAreaBlock> m_tempGroupDict;

	private List<BlockLoadMeta> pendingLoadBlock = new List<BlockLoadMeta>();

	private List<BlockLoadMeta> loadingList = new List<BlockLoadMeta>();

	private Dictionary<int, FootstepAreaInfo> blockLoadTaskResults = new Dictionary<int, FootstepAreaInfo>(16);

	private Task blockLoadTask;

	private int blockLoadTaskId;

	private int currentLoadId;

	private const int MaxLoadRetry = 3;

	private readonly Dictionary<int, int> loadRetryCount = new Dictionary<int, int>();

	private readonly HashSet<int> failedBlocks = new HashSet<int>();

	private Vector2Int rtSize = new Vector2Int(64, 64);

	private int loadRange = 1;

	public static bool ShowRuntimeFootstep;

	private FootstepAreaMono m_footstepAreaMono;

	public void Initialize(string _sceneName, string _platformName, string layerName = "base")
	{
		platformName = _platformName;
		sceneName = _sceneName;
		m_tempGroupDict = new Dictionary<int, FootstepAreaBlock>();
		string layerBakeFootstepAreaConfigPath = FootstepAreaConstants.GetLayerBakeFootstepAreaConfigPath(sceneName, platformName, layerName);
		configPath = GetRawConfigPath(layerBakeFootstepAreaConfigPath);
		binaryConfigValid = configPath != null && InitBinaryConfig(configPath, ref blockLayout, out footPalette, out grassPalette);
		if (binaryConfigValid)
		{
			inRangeGroupDict = new Dictionary<int, FootstepAreaBlock>(GetBaseBlockLoadedCount());
			ref Vector2Int reference = ref currentCoord;
			int x = (currentCoord.y = int.MinValue);
			reference.x = x;
		}
	}

	public static bool InitBinaryConfig(string rawConfigPath, ref FootstepAreaBlockLayout _blockLayout, out uint[] footPalette, out uint[] grassPalette)
	{
		footPalette = null;
		grassPalette = null;
		try
		{
			using FileStream fileStream = new FileStream(rawConfigPath, FileMode.Open, FileAccess.Read, FileShare.Read);
			using BinaryReader binaryReader = new BinaryReader(fileStream);
			switch (binaryReader.ReadInt32())
			{
			case 1095980102:
			{
				int num = binaryReader.ReadInt32();
				if (num != 2)
				{
					MJLog.LogError("[SoundStreaming] binary config version mismatch, please rebake : {0} version={1} current={2}", rawConfigPath, num, 2);
					return false;
				}
				_blockLayout.xIndexMin = binaryReader.ReadInt32();
				_blockLayout.zIndexMin = binaryReader.ReadInt32();
				_blockLayout.xCount = binaryReader.ReadInt32();
				_blockLayout.zCount = binaryReader.ReadInt32();
				_blockLayout.baseSizeX = binaryReader.ReadInt32();
				_blockLayout.baseSizeZ = binaryReader.ReadInt32();
				int num2 = binaryReader.ReadInt32();
				footPalette = new uint[num2];
				for (int i = 0; i < num2; i++)
				{
					footPalette[i] = binaryReader.ReadUInt32();
				}
				int num3 = binaryReader.ReadInt32();
				grassPalette = new uint[num3];
				for (int j = 0; j < num3; j++)
				{
					grassPalette[j] = binaryReader.ReadUInt32();
				}
				_blockLayout.binaryConfigHeadCount = (int)fileStream.Position;
				return true;
			}
			case -1:
				MJLog.LogError("[SoundStreaming] legacy v1 footstep binary is not supported, please rebake : {0}", rawConfigPath);
				return false;
			default:
				return false;
			}
		}
		catch (Exception)
		{
			return false;
		}
	}

	public void OnDrawGizmos()
	{
	}

	public void Clear()
	{
		m_tempGroupDict.Clear();
		m_tempGroupDict = null;
		if (binaryConfigValid)
		{
			foreach (FootstepAreaBlock value in inRangeGroupDict.Values)
			{
				value.Clear();
				BaseCacheData<FootstepAreaBlock>.Return(value);
			}
			inRangeGroupDict.Clear();
			ref Vector2Int reference = ref currentCoord;
			int x = (currentCoord.y = int.MinValue);
			reference.x = x;
			ClearLoading();
		}
		if (m_footstepAreaMono != null)
		{
			UnityEngine.Object.Destroy(m_footstepAreaMono);
		}
	}

	public void GetFootstepInfoIndex(Vector3 position, out uint footstepIndex, out uint footGrassIndex)
	{
		footstepIndex = 0u;
		footGrassIndex = 0u;
		int blockID = FootstepAreaConstants.GetBlockID(position, FootstepAreaConstants.baseBlockSize);
		FootstepAreaBlock areaBlock = GetAreaBlock(blockID);
		if (areaBlock != null)
		{
			footstepIndex = areaBlock.GetFootstepIndex(position);
			footGrassIndex = areaBlock.GetGrassIndex(position);
		}
	}

	public bool Update(Vector3 position)
	{
		if (!binaryConfigValid)
		{
			return false;
		}
		UpdateLoadingBlocks();
		Vector2Int coord = FootstepAreaConstants.GetCoord(position, rtSize);
		if (coord != currentCoord)
		{
			currentCoord = coord;
			RefreshBlocks(currentCoord);
			return true;
		}
		ShowRuntimeFootstepView(ShowRuntimeFootstep);
		return false;
	}

	private int GetBaseBlockLoadedCount()
	{
		int num = rtSize.x / FootstepAreaConstants.baseBlockSize.x;
		int num2 = rtSize.y / FootstepAreaConstants.baseBlockSize.y;
		return (int)Math.Pow(2 * loadRange + 1, 2.0) * num * num2;
	}

	private FootstepAreaBlock GetAreaBlock(int blockId)
	{
		if (binaryConfigValid)
		{
			inRangeGroupDict.TryGetValue(blockId, out var value);
			return value;
		}
		return null;
	}

	private string GetRawConfigPath(string path)
	{
		if (!AzurAssets.CheckRawLocationValid(path))
		{
			return null;
		}
		RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(path);
		string result = null;
		if (rawFileHandle.Status == EOperationStatus.Succeed)
		{
			result = rawFileHandle.GetRawFilePath();
		}
		rawFileHandle.Release();
		return result;
	}

	private void RefreshBlocks(Vector2Int coord)
	{
		currentLoadId++;
		pendingLoadBlock.Clear();
		Vector2Int[] coordOffset = FootstepAreaConstants.GetCoordOffset(loadRange);
		foreach (Vector2Int vector2Int in coordOffset)
		{
			foreach (Vector2Int item in FootstepRetileMapper.GetBaseBlockCoord(coord + vector2Int, rtSize, FootstepAreaConstants.baseBlockSize))
			{
				if (!isValidBlock(item, ref blockLayout))
				{
					continue;
				}
				int blockID = FootstepAreaConstants.GetBlockID(item);
				if (inRangeGroupDict.TryGetValue(blockID, out var value))
				{
					m_tempGroupDict.Add(blockID, value);
					inRangeGroupDict.Remove(blockID);
					if (value.footstepAreaInfo == null && !failedBlocks.Contains(blockID))
					{
						pendingLoadBlock.Add(new BlockLoadMeta
						{
							Id = blockID,
							xIndex = item.x,
							zIndex = item.y
						});
					}
					continue;
				}
				FootstepAreaBlock footstepAreaBlock = BaseCacheData<FootstepAreaBlock>.Get();
				footstepAreaBlock.blockID = blockID;
				if (failedBlocks.Contains(blockID))
				{
					footstepAreaBlock.footstepAreaInfo = new FootstepAreaInfo
					{
						blockID = blockID
					};
				}
				else
				{
					pendingLoadBlock.Add(new BlockLoadMeta
					{
						Id = blockID,
						xIndex = item.x,
						zIndex = item.y
					});
				}
				m_tempGroupDict.Add(blockID, footstepAreaBlock);
			}
		}
		foreach (FootstepAreaBlock value2 in inRangeGroupDict.Values)
		{
			value2.Clear();
			BaseCacheData<FootstepAreaBlock>.Return(value2);
		}
		inRangeGroupDict.Clear();
		Dictionary<int, FootstepAreaBlock> tempGroupDict = m_tempGroupDict;
		Dictionary<int, FootstepAreaBlock> tempGroupDict2 = inRangeGroupDict;
		inRangeGroupDict = tempGroupDict;
		m_tempGroupDict = tempGroupDict2;
		StartLoadTask();
	}

	private bool isValidBlock(Vector2Int baseCoord, ref FootstepAreaBlockLayout blockLayout)
	{
		if (baseCoord.x < blockLayout.xIndexMin || baseCoord.x >= blockLayout.xIndexMin + blockLayout.xCount)
		{
			return false;
		}
		if (baseCoord.y < blockLayout.zIndexMin || baseCoord.y >= blockLayout.zIndexMin + blockLayout.zCount)
		{
			return false;
		}
		return true;
	}

	private void UpdateLoadingBlocks()
	{
		Task task = blockLoadTask;
		if (task == null || !task.IsCompleted)
		{
			return;
		}
		blockLoadTask = null;
		if (blockLoadTaskId == currentLoadId)
		{
			foreach (FootstepAreaInfo value4 in blockLoadTaskResults.Values)
			{
				if (inRangeGroupDict.TryGetValue(value4.blockID, out var value))
				{
					value.footstepAreaInfo = value4;
				}
			}
			for (int i = 0; i < loadingList.Count; i++)
			{
				int id = loadingList.get_Item(i).Id;
				if (blockLoadTaskResults.ContainsKey(id))
				{
					loadRetryCount.Remove(id);
					continue;
				}
				loadRetryCount.TryGetValue(id, out var value2);
				value2++;
				loadRetryCount.set_Item(id, value2);
				if (value2 >= 3)
				{
					failedBlocks.Add(id);
					if (inRangeGroupDict.TryGetValue(id, out var value3))
					{
						value3.footstepAreaInfo = new FootstepAreaInfo
						{
							blockID = id
						};
					}
					Debug.LogError($"[SoundStreaming] block {id} load failed {value2} times, give up");
				}
			}
			foreach (KeyValuePair<int, FootstepAreaBlock> item in inRangeGroupDict)
			{
				if (item.Value.footstepAreaInfo == null && !failedBlocks.Contains(item.Key))
				{
					Vector2Int vector2Int = FootstepAreaConstants.BlockID2Coord(item.Key);
					pendingLoadBlock.Add(new BlockLoadMeta
					{
						Id = item.Key,
						xIndex = vector2Int.x,
						zIndex = vector2Int.y
					});
				}
			}
		}
		blockLoadTaskResults.Clear();
		if (m_footstepAreaMono != null)
		{
			m_footstepAreaMono.ClearData();
			foreach (FootstepAreaBlock value5 in inRangeGroupDict.Values)
			{
				m_footstepAreaMono.AddData(value5.footstepAreaInfo);
			}
			m_footstepAreaMono.ProcessDrawData();
		}
		StartLoadTask();
	}

	private void ClearLoading()
	{
		blockLoadTask = null;
		pendingLoadBlock.Clear();
		loadingList = new List<BlockLoadMeta>();
		blockLoadTaskResults = new Dictionary<int, FootstepAreaInfo>(16);
		loadRetryCount.Clear();
		failedBlocks.Clear();
		currentLoadId = 0;
		blockLoadTaskId = 0;
	}

	private void StartLoadTask()
	{
		if (pendingLoadBlock.Count == 0 || (blockLoadTask != null && !blockLoadTask.IsCompleted))
		{
			return;
		}
		List<BlockLoadMeta> list = pendingLoadBlock;
		List<BlockLoadMeta> list2 = loadingList;
		loadingList = list;
		pendingLoadBlock = list2;
		pendingLoadBlock.Clear();
		blockLoadTaskId = currentLoadId;
		List<BlockLoadMeta> metas = loadingList;
		Dictionary<int, FootstepAreaInfo> results = blockLoadTaskResults;
		string path = configPath;
		uint[] footPal = footPalette;
		uint[] grassPal = grassPalette;
		FootstepAreaBlockLayout layout = blockLayout;
		blockLoadTask = Task.Run(() =>
		{
			try
			{
				using FileStream input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
				using BinaryReader reader = new BinaryReader(input);
				for (int i = 0; i < metas.Count; i++)
				{
					BlockLoadMeta loadMeta = metas.get_Item(i);
					try
					{
						LoadBlockCellRange(ref loadMeta, reader, ref layout);
						FootstepAreaInfo value = LoadCellInfos(ref loadMeta, reader, footPal, grassPal);
						results.set_Item(loadMeta.Id, value);
					}
					catch (Exception arg)
					{
						Debug.LogError($"[SoundStreaming] Load block failed: {loadMeta.Id} {arg}");
					}
				}
			}
			catch (Exception arg2)
			{
				Debug.LogError($"[SoundStreaming] Load task failed: {arg2}");
			}
		});
	}

	public static void LoadBlockCellRange(ref BlockLoadMeta loadMeta, BinaryReader reader, ref FootstepAreaBlockLayout _blockLayout)
	{
		int blockBinaryOffset = FootstepAreaConstants.GetBlockBinaryOffset(loadMeta.xIndex, loadMeta.zIndex, ref _blockLayout);
		reader.BaseStream.Seek(blockBinaryOffset * 2 * 4 + _blockLayout.binaryConfigHeadCount, SeekOrigin.Begin);
		loadMeta.offset = reader.ReadUInt32();
		loadMeta.length = reader.ReadUInt32();
	}

	public static FootstepAreaInfo LoadCellInfos(ref BlockLoadMeta loadMeta, BinaryReader reader, uint[] footPalette, uint[] grassPalette)
	{
		if (loadMeta.length == 0)
		{
			return new FootstepAreaInfo
			{
				blockID = loadMeta.Id
			};
		}
		reader.BaseStream.Seek(loadMeta.offset, SeekOrigin.Begin);
		return ParseBlockV2(reader.ReadBytes((int)loadMeta.length), loadMeta.Id, footPalette, grassPalette);
	}

	private static FootstepAreaInfo ParseBlockV2(byte[] buffer, int blockId, uint[] footPalette, uint[] grassPalette)
	{
		FootstepAreaInfo footstepAreaInfo = new FootstepAreaInfo
		{
			blockID = blockId,
			xCount = FootstepAreaConstants.xDefaultCount,
			zCount = FootstepAreaConstants.zDefaultCount,
			footPalette = footPalette,
			grassPalette = grassPalette
		};
		ReadOnlySpan<byte> readOnlySpan = new ReadOnlySpan<byte>(buffer);
		int num = 0;
		footstepAreaInfo.baseY = BitConverter.Int32BitsToSingle(BinaryPrimitives.ReadInt32LittleEndian(readOnlySpan.Slice(num, 4)));
		num += 4;
		int num2 = FootstepAreaConstants.xDefaultCount * FootstepAreaConstants.zDefaultCount;
		int num3 = (num2 + 7) / 8;
		if (readOnlySpan.Length < num + num3)
		{
			Debug.LogError($"[SoundStreaming] Invalid v2 block: too short for bitmap, block={blockId} len={readOnlySpan.Length}");
			return footstepAreaInfo;
		}
		ReadOnlySpan<byte> readOnlySpan2 = readOnlySpan.Slice(num, num3);
		num += num3;
		footstepAreaInfo.runtimeCellInfos = new RuntimeCellInfo[num2];
		List<byte> list = new List<byte>(1024);
		List<ushort> list2 = new List<ushort>(1024);
		int num4 = 0;
		for (int i = 0; i < num2; i++)
		{
			RuntimeCellInfo runtimeCellInfo = new RuntimeCellInfo
			{
				si = num4
			};
			if ((readOnlySpan2.get_Item(i >> 3) & (1 << (i & 7))) != 0)
			{
				byte b = readOnlySpan.get_Item(num++);
				int num5 = b & 3;
				if (num5 == 3)
				{
					num5 = readOnlySpan.get_Item(num++);
				}
				int num6 = (b >> 2) & 3;
				if (num6 == 3)
				{
					num6 = readOnlySpan.get_Item(num++);
				}
				runtimeCellInfo.fL = (byte)num5;
				runtimeCellInfo.gL = (byte)num6;
				for (int j = 0; j < num5 + num6; j++)
				{
					list.Add(readOnlySpan.get_Item(num++));
					list2.Add(BinaryPrimitives.ReadUInt16LittleEndian(readOnlySpan.Slice(num, 2)));
					num += 2;
				}
				num4 += num5 + num6;
			}
			footstepAreaInfo.runtimeCellInfos[i] = runtimeCellInfo;
		}
		footstepAreaInfo.idIndices = list.ToArray();
		footstepAreaInfo.heightDm = list2.ToArray();
		return footstepAreaInfo;
	}

	private void ShowRuntimeFootstepView(bool status)
	{
		if (status)
		{
			if (m_footstepAreaMono == null)
			{
				GameObject gameObject = new GameObject("[FootstepAreaMono]");
				m_footstepAreaMono = gameObject.AddComponent<FootstepAreaMono>();
			}
		}
		else if (m_footstepAreaMono != null)
		{
			UnityEngine.Object.Destroy(m_footstepAreaMono);
		}
	}
}
