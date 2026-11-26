using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using UnityEngine;

namespace AzurEngine.Streaming.HLOD.Runtime;

internal sealed class HlodPresentationOverride : IDisposable
{
	private static int s_hiddenLayer = -2;

	private readonly IHlodAssets _assets;

	private readonly Dictionary<int, int> _originalLayers = new Dictionary<int, int>(64);

	private bool _hidden;

	public HlodPresentationOverride(IHlodAssets assets)
	{
		_assets = assets;
	}

	public void SetVisible(bool visible, List<int> visibleAssetIds)
	{
		if (visible)
		{
			Restore();
		}
		else
		{
			if (_hidden)
			{
				return;
			}
			if (s_hiddenLayer == -2)
			{
				s_hiddenLayer = LayerMask.NameToLayer("Hidden");
			}
			if (s_hiddenLayer < 0)
			{
				MJLog.LogError("[HlodRuntime] SetPresentationVisible failed: layer 'Hidden' not defined.");
				return;
			}
			_originalLayers.Clear();
			for (int i = 0; i < visibleAssetIds.Count; i++)
			{
				int num = visibleAssetIds.get_Item(i);
				if (!_originalLayers.ContainsKey(num) && _assets.TryGetInstance(num, out var instance) && !(instance == null))
				{
					_originalLayers.set_Item(num, instance.layer);
					SetLayerRecursive(instance, s_hiddenLayer);
				}
			}
			_hidden = true;
		}
	}

	private void Restore()
	{
		if (!_hidden)
		{
			return;
		}
		foreach (KeyValuePair<int, int> originalLayer in _originalLayers)
		{
			if (_assets.TryGetInstance(originalLayer.Key, out var instance) && instance != null)
			{
				SetLayerRecursive(instance, originalLayer.Value);
			}
		}
		_originalLayers.Clear();
		_hidden = false;
	}

	public void Reset()
	{
		Restore();
	}

	private static void SetLayerRecursive(GameObject instance, int layer)
	{
		instance.layer = layer;
		Transform transform = instance.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			SetLayerRecursive(transform.GetChild(i).gameObject, layer);
		}
	}

	public void Dispose()
	{
		Restore();
	}
}
