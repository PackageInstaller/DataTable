using System;
using AzurEngine.Streaming.AssetsLoader;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace AzurEngine.Streaming.HLOD.Runtime;

internal sealed class AssetsLoaderHlodAssets : IHlodAssets, IDisposable
{
	private readonly AzurEngine.Streaming.AssetsLoader.AssetsLoader _loader;

	private NativeList<int> _requestIds;

	private bool _requestInProgress;

	private Func<bool> _isPresentationHidden;

	public AssetsLoaderHlodAssets(AzurEngine.Streaming.AssetsLoader.AssetsLoader loader)
	{
		_loader = loader ?? throw new ArgumentNullException("loader");
		_requestIds = new NativeList<int>(4, Allocator.Persistent);
	}

	public void SetPresentationHiddenProvider(Func<bool> provider)
	{
		_isPresentationHidden = provider;
	}

	public bool TryResolve(HlodTileCoord tile, out int assetId)
	{
		return _loader.TryGetHlodPathId(tile.ToIndex(), out assetId);
	}

	public void RequestHidden(int4 assetIds, byte requestedMask)
	{
		if (requestedMask == 0)
		{
			return;
		}
		if (_requestInProgress)
		{
			throw new InvalidOperationException("HLOD asset requests cannot be re-entered.");
		}
		_requestInProgress = true;
		try
		{
			_requestIds.Clear();
			int num = math.countbits((uint)(requestedMask & 0xF));
			if (_requestIds.Capacity < num)
			{
				_requestIds.SetCapacity(num);
			}
			for (int i = 0; i < 4; i++)
			{
				byte b = (byte)(1 << i);
				if ((requestedMask & b) != 0)
				{
					int value = assetIds.get_Item(i);
					if (value >= 0)
					{
						_requestIds.Add(in value);
					}
				}
			}
			if (_requestIds.Length != 0)
			{
				_loader.PushPrefabRequests(StreamingType.Hlod, _requestIds);
				for (int j = 0; j < _requestIds.Length; j++)
				{
					_loader.SetPrefabVisible(StreamingType.Hlod, _requestIds.get_Item(j), visible: false);
				}
			}
		}
		finally
		{
			_requestInProgress = false;
		}
	}

	public HlodAssetStatus GetStatus(int assetId)
	{
		if (_loader.IsPrefabLoaded(assetId))
		{
			return HlodAssetStatus.Ready;
		}
		if (!_loader.IsHlodInAssetPipeline(assetId))
		{
			return HlodAssetStatus.Failed;
		}
		return HlodAssetStatus.Pending;
	}

	public void SetVisible(int assetId, bool visible)
	{
		if (visible && _isPresentationHidden != null && _isPresentationHidden())
		{
			_loader.SetPrefabVisible(StreamingType.Hlod, assetId, visible: false);
		}
		else
		{
			_loader.SetPrefabVisible(StreamingType.Hlod, assetId, visible);
		}
	}

	public void Release(int assetId)
	{
		_loader.ReleasePrefab(StreamingType.Hlod, assetId);
	}

	public bool TryGetInstance(int assetId, out GameObject instance)
	{
		return _loader.GetPrefab(StreamingType.Hlod, assetId, out instance);
	}

	public void Dispose()
	{
		if (_requestIds.IsCreated)
		{
			_requestIds.Dispose();
		}
		_requestInProgress = false;
	}
}
