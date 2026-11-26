using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.World.BRG;
using Lens.Framework;

namespace AzurEngine.Streaming.AssetsLoader;

internal sealed class AssetLocationIndex
{
	private List<string> _wpCellMeshPaths;

	private List<string> _wpCellMatPaths;

	private bool[] _staticMatLocationExists;

	private bool[] _aoiMatLocationExists;

	private bool[] _wpCellMatLocationExists;

	private bool[] _staticMeshLocationExists;

	private bool[] _aoiMeshLocationExists;

	private bool[] _wpCellMeshLocationExists;

	private bool[] _hlodLocationExists;

	public int WPCellMeshCount => _wpCellMeshPaths?.Count ?? 0;

	public int WPCellMatCount => _wpCellMatPaths?.Count ?? 0;

	public void BuildRuntime(AssetInfosSOData assetInfos, BRGProvider brgProvider)
	{
		ClearPrecomputedLocations();
		_staticMatLocationExists = BuildVStringLocationExists(assetInfos?.mats);
		_aoiMatLocationExists = BuildAoiLocationExists(brgProvider?.GetMatCount() ?? 0, (int assetId) => brgProvider != null && CheckBrgLocationValid(brgProvider.GetMaterialPath(assetId)));
		_staticMeshLocationExists = BuildVStringLocationExists(assetInfos?.meshes);
		_aoiMeshLocationExists = BuildAoiLocationExists(brgProvider?.GetMeshCount() ?? 0, (int assetId) => brgProvider != null && CheckBrgLocationValid(brgProvider.GetMeshPath(assetId)));
		_hlodLocationExists = BuildVStringLocationExists(assetInfos?.hlods);
	}

	public void ClearPrecomputedLocations()
	{
		_staticMatLocationExists = null;
		_aoiMatLocationExists = null;
		_wpCellMatLocationExists = null;
		_staticMeshLocationExists = null;
		_aoiMeshLocationExists = null;
		_wpCellMeshLocationExists = null;
		_hlodLocationExists = null;
	}

	public void RegisterWPCellAssetPaths(List<string> meshPaths, List<string> matPaths)
	{
		_wpCellMeshPaths = meshPaths;
		_wpCellMatPaths = matPaths;
		_wpCellMeshLocationExists = BuildStringLocationExists(meshPaths);
		_wpCellMatLocationExists = BuildStringLocationExists(matPaths);
	}

	public void UnregisterWPCellAssetPaths()
	{
		_wpCellMeshPaths = null;
		_wpCellMatPaths = null;
		_wpCellMeshLocationExists = null;
		_wpCellMatLocationExists = null;
	}

	public bool TryGetWPCellMeshPath(int assetId, out string path)
	{
		return TryGetWPCellPath(_wpCellMeshPaths, assetId, out path);
	}

	public bool TryGetWPCellMatPath(int assetId, out string path)
	{
		return TryGetWPCellPath(_wpCellMatPaths, assetId, out path);
	}

	public bool IsMatLocationValid(NativeAssetHandleKey key)
	{
		return key.streamingType switch
		{
			StreamingType.Static => IsLocationValid(_staticMatLocationExists, key.assetId), 
			StreamingType.Aoi => IsLocationValid(_aoiMatLocationExists, key.assetId), 
			StreamingType.WPCell => IsLocationValid(_wpCellMatLocationExists, key.assetId), 
			_ => false, 
		};
	}

	public bool IsMeshLocationValid(NativeAssetHandleKey key)
	{
		return key.streamingType switch
		{
			StreamingType.Static => IsLocationValid(_staticMeshLocationExists, key.assetId), 
			StreamingType.Aoi => IsLocationValid(_aoiMeshLocationExists, key.assetId), 
			StreamingType.WPCell => IsLocationValid(_wpCellMeshLocationExists, key.assetId), 
			_ => false, 
		};
	}

	public bool IsHlodLocationValid(int hlodId)
	{
		return IsLocationValid(_hlodLocationExists, hlodId);
	}

	private static bool TryGetWPCellPath(List<string> paths, int assetId, out string path)
	{
		path = null;
		if (paths == null || (uint)assetId >= (uint)paths.Count)
		{
			return false;
		}
		path = paths.get_Item(assetId);
		return true;
	}

	private static bool[] BuildAoiLocationExists(int count, Func<int, bool> checkLocation)
	{
		return BuildLocationExists(count, checkLocation);
	}

	private static bool CheckBrgLocationValid(VString location)
	{
		if (!location.IsNullOrEmpty())
		{
			return AzurAssets.CheckLocationValidVString(location);
		}
		return false;
	}

	private static bool[] BuildLocationExists(int count, Func<int, bool> checkLocation)
	{
		bool[] array = new bool[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = checkLocation(i);
		}
		return array;
	}

	private static bool[] BuildStringLocationExists(List<string> locations)
	{
		if (locations == null)
		{
			return Array.Empty<bool>();
		}
		return BuildLocationExists(locations.Count, (int assetId) =>
		{
			string text = locations.get_Item(assetId);
			return !string.IsNullOrEmpty(text) && AzurAssets.CheckLocationValid(text);
		});
	}

	private static bool[] BuildVStringLocationExists(VString[] locations)
	{
		if (locations == null)
		{
			return Array.Empty<bool>();
		}
		return BuildLocationExists(locations.Length, (int assetId) => AzurAssets.CheckLocationValidVString(locations[assetId]));
	}

	private static bool IsLocationValid(bool[] locationExists, int assetId)
	{
		if (locationExists != null && (uint)assetId < (uint)locationExists.Length)
		{
			return locationExists[assetId];
		}
		return false;
	}
}
