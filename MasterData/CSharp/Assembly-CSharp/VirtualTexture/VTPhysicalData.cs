using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace VirtualTexture;

public class VTPhysicalData : IDisposable
{
	private NativeArray<TileData> _tileDataArray;

	private VTMinHeap _lruHeap;

	public Texture2DArray[] Textures { get; private set; }

	public NativeArray<TileData> TileDataArray => _tileDataArray;

	public int TotalTileCount { get; private set; }

	public VTMinHeap LruHeap => _lruHeap;

	public int PageSize { get; private set; }

	public int RealSize { get; private set; }

	public int TileCount { get; private set; }

	public int Depth { get; private set; }

	public bool IsInitialized => _tileDataArray.IsCreated;

	public bool IsLruHeapCreated => _lruHeap.IsCreated;

	public void Init(VTConfigs configs)
	{
		Dispose();
		PageSize = configs.TileSizeWithBoarder;
		TileCount = VTUtils.GetTileNum(configs.PhysicalSize, PageSize);
		RealSize = TileCount * PageSize;
		Depth = configs.PhysicalDepth;
		TotalTileCount = TileCount * TileCount * Depth;
		_tileDataArray = new NativeArray<TileData>(TotalTileCount, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		int num = 0;
		for (int i = 0; i < Depth; i++)
		{
			for (int j = 0; j < TileCount; j++)
			{
				for (int k = 0; k < TileCount; k++)
				{
					float num2 = k * PageSize;
					float num3 = j * PageSize;
					float cachedX = (float)(int)(num2 / (float)PageSize + 0.5f) / 255f;
					float cachedY = (float)(int)(num3 / (float)PageSize + 0.5f) / 255f;
					float cachedDepth = (float)(int)(byte)i / 255f;
					_tileDataArray.set_Item(num, new TileData
					{
						debugIndex = num,
						rectX = num2,
						rectY = num3,
						rectZ = PageSize,
						rectW = PageSize,
						depth = (byte)i,
						cachedX = cachedX,
						cachedY = cachedY,
						cachedDepth = cachedDepth,
						lastFrame = -10086,
						cachePageIndex = -1
					});
					num++;
				}
			}
		}
		_lruHeap = new VTMinHeap(TotalTileCount, Allocator.Persistent);
		for (int l = 0; l < TotalTileCount; l++)
		{
			int lruKey = VTMinHeap.EncodeLruKey(-10086, 0);
			_lruHeap.Push(l, lruKey);
		}
		CreateTexture(configs.Formats);
		configs.PhysicalSize = RealSize;
	}

	private void CreateTexture(GraphicsFormat[] formats)
	{
		Textures = new Texture2DArray[formats.Length];
		for (int i = 0; i < formats.Length; i++)
		{
			Texture2DArray texture2DArray = new Texture2DArray(RealSize, RealSize, Depth, formats[i], TextureCreationFlags.None);
			texture2DArray.filterMode = FilterMode.Bilinear;
			texture2DArray.name = "VT" + i;
			Textures[i] = texture2DArray;
		}
	}

	public TileData GetTileData(int index)
	{
		return _tileDataArray.get_Item(index);
	}

	public void SetTileData(int index, TileData data)
	{
		_tileDataArray.set_Item(index, data);
	}

	public void Dispose()
	{
		if (_tileDataArray.IsCreated)
		{
			_tileDataArray.Dispose();
		}
		if (_lruHeap.IsCreated)
		{
			_lruHeap.Dispose();
		}
		if (Textures != null)
		{
			for (int i = 0; i < Textures.Length; i++)
			{
				if (Textures[i] != null)
				{
					UnityEngine.Object.DestroyImmediate(Textures[i]);
				}
			}
			Textures = null;
		}
		TotalTileCount = 0;
		PageSize = 0;
		RealSize = 0;
		TileCount = 0;
		Depth = 0;
	}
}
