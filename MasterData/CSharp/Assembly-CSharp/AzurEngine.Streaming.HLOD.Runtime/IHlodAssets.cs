using System;
using Unity.Mathematics;
using UnityEngine;

namespace AzurEngine.Streaming.HLOD.Runtime;

internal interface IHlodAssets : IDisposable
{
	bool TryResolve(HlodTileCoord tile, out int assetId);

	void RequestHidden(int4 assetIds, byte requestedMask);

	HlodAssetStatus GetStatus(int assetId);

	void SetVisible(int assetId, bool visible);

	void Release(int assetId);

	bool TryGetInstance(int assetId, out GameObject instance);
}
