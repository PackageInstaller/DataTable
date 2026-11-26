using System;
using System.Collections.Generic;
using System.IO;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using AzurEngine.Streaming.AssetsLoader;
using Lens.Framework;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;
using WorldPartition;
using YooAsset;

namespace AzurEngine.Streaming.BRG.WP;

public class BrgCellModuleRuntime : ICellModuleRuntime, IDisposable
{
	private enum SectionType
	{
		LevelList,
		TileArr,
		TileCoordDict,
		InstObjList,
		InstObjIndexer,
		LodDataList,
		LodDataIndexer,
		SubRendererDataList,
		SubRendererDataIndexer,
		RangeFilterList,
		RangeFilterIndexer,
		ShadowProxyList,
		ShadowProxyIndexer,
		TileMeshIndexer,
		TileMatIndexer
	}

	private struct SectionRange
	{
		public int LocalOffset;

		public int ByteLength;
	}

	private const string LogTag = "[BrgCellModuleRuntime]";

	private const uint BlobMagic = 1112688451u;

	private const int BlobVersion = 1;

	private const float DelayedUnloadSeconds = 5f;

	private const int SectionTypeCount = 15;

	private CellBrgDispatcher _dispatcher;

	private CellBrgRenderer _renderer;

	private FileStream _blobStream;

	private BinaryReader _blobReader;

	private long _dataSegmentOffset;

	private byte[] _cellReadBuffer;

	private readonly Dictionary<int, (long dataOffset, int dataSize)> _cellIndexTable = new Dictionary<int, (long, int)>();

	private readonly Dictionary<int, CellStatus> _cellStates = new Dictionary<int, CellStatus>();

	private readonly Dictionary<int, CellBrgRuntimeData> _cellRuntimeData = new Dictionary<int, CellBrgRuntimeData>();

	private readonly Dictionary<int, float> _pendingUnloadTimes = new Dictionary<int, float>();

	private readonly List<int> _pendingUnloadScratch = new List<int>();

	private AssetInfos _assetInfos;

	private AssetOperation _assetInfosHandle;

	private bool _hasAssetInfosHandle;

	private ICellManager _cellManager;

	public CellBrgRenderer Renderer => _renderer;

	public CellBrgDispatcher Dispatcher => _dispatcher;

	public void OnRuntimeContextInit(RuntimeContext context)
	{
	}

	public void Initialize(string sceneName, string platform, ICellManager cellManager)
	{
		_cellManager = cellManager;
		string text = WorldPartitionConstants.GetSceneFolder(sceneName, platform) + "Brg/wp_brg_assetInfos.asset";
		LoadAssetInfos(text);
		if (_assetInfos == null)
		{
			MJLog.LogError("{0} Failed to load AssetInfos from: {1}", "[BrgCellModuleRuntime]", text);
			return;
		}
		string blobAssetPath = WorldPartitionConstants.GetSceneFolder(sceneName, platform) + "Brg/wp_brg.b";
		OpenBlobFile(blobAssetPath);
		Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get().RegisterWPCellAssetPaths(_assetInfos.meshes, _assetInfos.mats);
		_renderer = new CellBrgRenderer();
		_dispatcher = new CellBrgDispatcher();
		_dispatcher.Init(_assetInfos.meshes.Count, _assetInfos.mats.Count, _renderer);
		_renderer.Init(_dispatcher);
	}

	public CellStatus GetCurrentState(int cellIndex)
	{
		if (_cellStates.TryGetValue(cellIndex, out var value))
		{
			return value;
		}
		if (!_cellIndexTable.ContainsKey(cellIndex))
		{
			return CellStatus.NoData;
		}
		return CellStatus.Unloaded;
	}

	public void SetCellState(int cellIndex, CellStatus targetState)
	{
		switch (targetState)
		{
		case CellStatus.Loaded:
		{
			if (_cellStates.TryGetValue(cellIndex, out var value) && value == CellStatus.Activated)
			{
				DeactivateCell(cellIndex);
			}
			else
			{
				LoadCell(cellIndex);
			}
			break;
		}
		case CellStatus.Activated:
			ActivateCell(cellIndex);
			break;
		case CellStatus.Unloaded:
			UnloadCell(cellIndex);
			break;
		}
	}

	public CellModuleMemoryReport GetCellMemoryReport(int cellIndex)
	{
		long bakeDataBytes = 0L;
		if (_cellIndexTable.TryGetValue(cellIndex, out (long, int) value))
		{
			bakeDataBytes = value.Item2;
		}
		return new CellModuleMemoryReport
		{
			ModuleName = "Brg",
			BakeDataBytes = bakeDataBytes,
			UnityObjectBytes = 0L,
			RuntimeOverheadBytes = (_cellRuntimeData.ContainsKey(cellIndex) ? 128 : 0)
		};
	}

	public void Update(float3 cameraPosition)
	{
		ProcessPendingUnloads();
		_dispatcher?.Update(cameraPosition);
	}

	private void LoadCell(int cellIndex)
	{
		if (_cellStates.ContainsKey(cellIndex) || TryCancelPendingUnload(cellIndex) || !_cellIndexTable.TryGetValue(cellIndex, out (long, int) value))
		{
			return;
		}
		if (_blobStream == null || _blobReader == null)
		{
			MJLog.LogError("{0} Blob reader not initialized, cannot load cell {1}.", "[BrgCellModuleRuntime]", cellIndex);
			return;
		}
		long absoluteOffset = _dataSegmentOffset + value.Item1;
		if (TryReadCellPayload(absoluteOffset, value.Item2))
		{
			CellBrgRuntimeData cellBrgRuntimeData = DeserializeCellBrgRuntimeData(cellIndex, _cellReadBuffer, value.Item2);
			if (cellBrgRuntimeData == null)
			{
				MJLog.LogError("{0} Failed to deserialize cell {1}.", "[BrgCellModuleRuntime]", cellIndex);
				return;
			}
			_cellRuntimeData.set_Item(cellIndex, cellBrgRuntimeData);
			_dispatcher.RegisterCell(cellIndex, cellBrgRuntimeData);
			_cellStates.set_Item(cellIndex, CellStatus.Loaded);
		}
	}

	private void ActivateCell(int cellIndex)
	{
		if (!_cellStates.TryGetValue(cellIndex, out var value))
		{
			LoadCell(cellIndex);
			if (!_cellStates.TryGetValue(cellIndex, out value))
			{
				return;
			}
		}
		if (value >= CellStatus.Loaded)
		{
			_dispatcher.ActivateCell(cellIndex);
			_cellStates.set_Item(cellIndex, CellStatus.Activated);
		}
	}

	private void DeactivateCell(int cellIndex)
	{
		_dispatcher.DeactivateCell(cellIndex);
		_cellStates.set_Item(cellIndex, CellStatus.Loaded);
	}

	private void UnloadCell(int cellIndex)
	{
		if (!_pendingUnloadTimes.ContainsKey(cellIndex) && _cellStates.TryGetValue(cellIndex, out var value))
		{
			if (value == CellStatus.Activated)
			{
				_dispatcher.DeactivateCell(cellIndex);
			}
			if (!_cellRuntimeData.ContainsKey(cellIndex))
			{
				_cellStates.Remove(cellIndex);
				return;
			}
			_cellStates.Remove(cellIndex);
			_pendingUnloadTimes.set_Item(cellIndex, Time.realtimeSinceStartup + 5f);
		}
	}

	private bool TryCancelPendingUnload(int cellIndex)
	{
		if (!_pendingUnloadTimes.TryGetValue(cellIndex, out var value))
		{
			return false;
		}
		if (Time.realtimeSinceStartup >= value)
		{
			CompletePendingUnload(cellIndex);
			return false;
		}
		_pendingUnloadTimes.Remove(cellIndex);
		if (!_cellRuntimeData.ContainsKey(cellIndex))
		{
			return false;
		}
		_cellStates.set_Item(cellIndex, CellStatus.Loaded);
		return true;
	}

	private void ProcessPendingUnloads()
	{
		if (_pendingUnloadTimes.Count == 0)
		{
			return;
		}
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		_pendingUnloadScratch.Clear();
		foreach (KeyValuePair<int, float> pendingUnloadTime in _pendingUnloadTimes)
		{
			if (pendingUnloadTime.Value <= realtimeSinceStartup)
			{
				_pendingUnloadScratch.Add(pendingUnloadTime.Key);
			}
		}
		foreach (int item in _pendingUnloadScratch)
		{
			CompletePendingUnload(item);
		}
		_pendingUnloadScratch.Clear();
	}

	private void CompletePendingUnload(int cellIndex)
	{
		_pendingUnloadTimes.Remove(cellIndex);
		if (!_cellStates.ContainsKey(cellIndex))
		{
			_dispatcher.UnregisterCell(cellIndex);
			if (_cellRuntimeData.TryGetValue(cellIndex, out var value))
			{
				value.Dispose();
				_cellRuntimeData.Remove(cellIndex);
			}
		}
	}

	private void LoadAssetInfos(string path)
	{
		_assetInfosHandle = AssetManager.Instance.LoadAssetSync<AssetInfos>(path, EAssetOperationModule.BRG);
		if (_assetInfosHandle.Success)
		{
			_assetInfos = _assetInfosHandle.GetAsset<AssetInfos>();
			_hasAssetInfosHandle = true;
		}
	}

	private void OpenBlobFile(string blobAssetPath)
	{
		string text = null;
		if (text == null)
		{
			RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(blobAssetPath);
			if (rawFileHandle == null)
			{
				MJLog.LogError("{0} Failed to load blob raw file: {1}", "[BrgCellModuleRuntime]", blobAssetPath);
				return;
			}
			text = rawFileHandle.GetRawFilePath();
			rawFileHandle.Release();
		}
		if (!File.Exists(text))
		{
			MJLog.LogError("{0} Blob file not found: {1}", "[BrgCellModuleRuntime]", text);
			return;
		}
		_blobStream = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.Read);
		_blobReader = new BinaryReader(_blobStream);
		uint num = _blobReader.ReadUInt32();
		int num2 = _blobReader.ReadInt32();
		int num3 = _blobReader.ReadInt32();
		if (num != 1112688451)
		{
			MJLog.LogError("{0} Invalid blob magic: 0x{1}, expected 0x{2}", "[BrgCellModuleRuntime]", num.ToString("X8"), 1112688451u.ToString("X8"));
			CloseBlobFile();
			return;
		}
		if (num2 != 1)
		{
			MJLog.LogError("{0} Unsupported blob version: {1}, expected {2}", "[BrgCellModuleRuntime]", num2, 1);
			CloseBlobFile();
			return;
		}
		for (int i = 0; i < num3; i++)
		{
			int key = _blobReader.ReadInt32();
			long item = _blobReader.ReadInt64();
			int item2 = _blobReader.ReadInt32();
			_cellIndexTable.set_Item(key, (item, item2));
		}
		_dataSegmentOffset = 12 + (long)num3 * 16L;
	}

	private void CloseBlobFile()
	{
		_blobReader?.Dispose();
		_blobReader = null;
		_blobStream?.Dispose();
		_blobStream = null;
	}

	private void EnsureCellReadBuffer(int dataSize)
	{
		if (_cellReadBuffer == null || _cellReadBuffer.Length < dataSize)
		{
			_cellReadBuffer = new byte[dataSize];
		}
	}

	private bool TryReadCellPayload(long absoluteOffset, int dataSize)
	{
		if (dataSize <= 0)
		{
			MJLog.LogError("{0} Invalid cell payload size: {1}.", "[BrgCellModuleRuntime]", dataSize);
			return false;
		}
		EnsureCellReadBuffer(dataSize);
		_blobStream.Seek(absoluteOffset, SeekOrigin.Begin);
		int i;
		int num;
		for (i = 0; i < dataSize; i += num)
		{
			num = _blobStream.Read(_cellReadBuffer, i, dataSize - i);
			if (num <= 0)
			{
				break;
			}
		}
		if (i != dataSize)
		{
			MJLog.LogError("{0} Failed to read full cell payload. Expected {1} bytes, got {2}.", "[BrgCellModuleRuntime]", dataSize, i);
			return false;
		}
		return true;
	}

	private unsafe CellBrgRuntimeData DeserializeCellBrgRuntimeData(int cellIndex, byte[] cellBytes, int payloadLength)
	{
		if (cellBytes == null || payloadLength < 4)
		{
			return null;
		}
		fixed (byte* ptr = cellBytes)
		{
			int num = 0;
			int num2 = *(int*)(ptr + num);
			num += 4;
			long num3 = 4 + (long)num2 * 12L;
			if (num2 < 0 || num3 > payloadLength)
			{
				return null;
			}
			SectionRange* ptr2 = stackalloc SectionRange[15];
			for (int i = 0; i < 15; i++)
			{
				ptr2[i].LocalOffset = -1;
			}
			for (int j = 0; j < num2; j++)
			{
				int num4 = *(int*)(ptr + num);
				num += 4;
				int num5 = *(int*)(ptr + num);
				num += 4;
				int num6 = *(int*)(ptr + num);
				num += 4;
				int num7 = num4;
				long num8 = (long)num5 + (long)num6;
				if ((uint)num7 >= 15u || num5 < num3 || num6 < 0 || num8 > payloadLength)
				{
					return null;
				}
				ptr2[num7] = new SectionRange
				{
					LocalOffset = num5,
					ByteLength = num6
				};
			}
			CellBrgRuntimeData cellBrgRuntimeData = new CellBrgRuntimeData();
			cellBrgRuntimeData.CellIndex = cellIndex;
			if (TryGetSection(ptr2, SectionType.InstObjList, out var sectionRange) && sectionRange.ByteLength > 0)
			{
				if (sectionRange.ByteLength < 4)
				{
					return null;
				}
				byte* num9 = ptr + sectionRange.LocalOffset;
				int num10 = *(int*)num9;
				byte* source = num9 + 4;
				int num11 = UnsafeUtility.SizeOf<InstObj>();
				long num12 = (long)num10 * (long)num11;
				if (num10 < 0 || num12 > (long)sectionRange.ByteLength - 4L)
				{
					return null;
				}
				cellBrgRuntimeData.InstObjCount = num10;
				NativeArray<InstObj> nativeArray = new NativeArray<InstObj>(num10, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
				UnsafeUtility.MemCpy(nativeArray.GetUnsafePtr(), source, num10 * num11);
				cellBrgRuntimeData.InstObjCulling = new NativeArray<InstObjCulling>(num10, Allocator.Persistent);
				cellBrgRuntimeData.InstObjLod = new NativeArray<InstObjLod>(num10, Allocator.Persistent);
				cellBrgRuntimeData.InstObjMeta = new NativeArray<InstObjMeta>(num10, Allocator.Persistent);
				cellBrgRuntimeData.InstObjTransform = new NativeArray<InstObjTransform>(num10, Allocator.Persistent);
				IJobParallelForExtensions.Schedule(new CellAoSToSoAJob
				{
					src = nativeArray,
					culling = cellBrgRuntimeData.InstObjCulling,
					lod = cellBrgRuntimeData.InstObjLod,
					meta = cellBrgRuntimeData.InstObjMeta,
					transform = cellBrgRuntimeData.InstObjTransform
				}, num10, 64).Complete();
				nativeArray.Dispose();
			}
			else
			{
				cellBrgRuntimeData.InstObjCount = 0;
				cellBrgRuntimeData.InstObjCulling = new NativeArray<InstObjCulling>(0, Allocator.Persistent);
				cellBrgRuntimeData.InstObjLod = new NativeArray<InstObjLod>(0, Allocator.Persistent);
				cellBrgRuntimeData.InstObjMeta = new NativeArray<InstObjMeta>(0, Allocator.Persistent);
				cellBrgRuntimeData.InstObjTransform = new NativeArray<InstObjTransform>(0, Allocator.Persistent);
			}
			cellBrgRuntimeData.LodDataList = DeserializeNativeArraySection<LodData>(ptr, ptr2, SectionType.LodDataList);
			cellBrgRuntimeData.LodDataIndexer = DeserializeNativeArraySection<int>(ptr, ptr2, SectionType.LodDataIndexer);
			cellBrgRuntimeData.SubRendererDataList = DeserializeNativeArraySection<SubRendererData>(ptr, ptr2, SectionType.SubRendererDataList);
			cellBrgRuntimeData.SubRendererDataIndexer = DeserializeNativeArraySection<int>(ptr, ptr2, SectionType.SubRendererDataIndexer);
			cellBrgRuntimeData.RangeFilterList = DeserializeNativeArraySection<RangeFilter>(ptr, ptr2, SectionType.RangeFilterList);
			cellBrgRuntimeData.RangeFilterIndexer = DeserializeNativeArraySection<int>(ptr, ptr2, SectionType.RangeFilterIndexer);
			cellBrgRuntimeData.ShadowProxyList = DeserializeNativeArraySection<SubRendererData>(ptr, ptr2, SectionType.ShadowProxyList);
			cellBrgRuntimeData.ShadowProxyIndexer = DeserializeNativeArraySection<int>(ptr, ptr2, SectionType.ShadowProxyIndexer);
			return cellBrgRuntimeData;
		}
	}

	private unsafe static bool TryGetSection(SectionRange* sectionRanges, SectionType sectionType, out SectionRange sectionRange)
	{
		if ((uint)sectionType >= 15u || sectionRanges[(int)sectionType].LocalOffset < 0)
		{
			sectionRange = default;
			return false;
		}
		sectionRange = sectionRanges[(int)sectionType];
		return true;
	}

	private unsafe static NativeArray<T> DeserializeNativeArraySection<T>(byte* basePtr, SectionRange* sectionRanges, SectionType sectionType) where T : unmanaged
	{
		if (!TryGetSection(sectionRanges, sectionType, out var sectionRange) || sectionRange.ByteLength == 0)
		{
			return new NativeArray<T>(0, Allocator.Persistent);
		}
		if (sectionRange.ByteLength < 4)
		{
			return new NativeArray<T>(0, Allocator.Persistent);
		}
		byte* ptr = basePtr + sectionRange.LocalOffset;
		int num = *(int*)ptr;
		if (num <= 0)
		{
			return new NativeArray<T>(0, Allocator.Persistent);
		}
		byte* source = ptr + 4;
		int num2 = UnsafeUtility.SizeOf<T>();
		long num3 = (long)num * (long)num2;
		if (num3 > (long)sectionRange.ByteLength - 4L)
		{
			return new NativeArray<T>(0, Allocator.Persistent);
		}
		NativeArray<T> nativeArray = new NativeArray<T>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		UnsafeUtility.MemCpy(nativeArray.GetUnsafePtr(), source, num3);
		return nativeArray;
	}

	void ICellModuleRuntime.Dispose()
	{
		Dispose();
	}

	public void Dispose()
	{
		if (_dispatcher != null)
		{
			foreach (KeyValuePair<int, CellStatus> cellState in _cellStates)
			{
				if (cellState.Value == CellStatus.Activated)
				{
					_dispatcher.DeactivateCell(cellState.Key);
				}
			}
			foreach (KeyValuePair<int, CellBrgRuntimeData> cellRuntimeDatum in _cellRuntimeData)
			{
				_dispatcher.UnregisterCell(cellRuntimeDatum.Key);
			}
		}
		foreach (KeyValuePair<int, CellBrgRuntimeData> cellRuntimeDatum2 in _cellRuntimeData)
		{
			cellRuntimeDatum2.Value.Dispose();
		}
		_cellRuntimeData.Clear();
		_cellStates.Clear();
		_pendingUnloadTimes.Clear();
		_pendingUnloadScratch.Clear();
		_cellIndexTable.Clear();
		_cellReadBuffer = null;
		_renderer?.Dispose();
		_renderer = null;
		_dispatcher?.Dispose();
		_dispatcher = null;
		CloseBlobFile();
		Singleton<AzurEngine.Streaming.AssetsLoader.AssetsLoader>.Get()?.UnregisterWPCellAssetPaths();
		if (_hasAssetInfosHandle)
		{
			_assetInfosHandle.Dispose();
			_hasAssetInfosHandle = false;
		}
		_assetInfos = null;
	}
}
