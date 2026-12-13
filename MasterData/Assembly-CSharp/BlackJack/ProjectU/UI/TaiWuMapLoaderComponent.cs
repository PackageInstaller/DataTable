using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TaiWuMapLoaderComponent : TaiWuMapComponentBase
{
	private readonly Dictionary<int, RectTransform> m_mountRootDict = new Dictionary<int, RectTransform>();

	private readonly Dictionary<int, TaiWuMapLoadedRuntime> m_loadedMapDict = new Dictionary<int, TaiWuMapLoadedRuntime>();

	public void RegisterMap(int _1, RectTransform _1)
	{
		if (_1 <= 0)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuMap] RegisterMap skipped invalid mapId:" + _1);
		}
		else if (_1 == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuMap] RegisterMap missing mountRoot, mapId:" + _1);
		}
		else
		{
			m_mountRootDict.set_Item(_1, _1);
		}
	}

	public bool SwitchMap(int _1)
	{
		if (!EnsureMapLoaded(_1))
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuMap] SwitchMap load failed, mapId:" + _1);
			return false;
		}
		foreach (KeyValuePair<int, TaiWuMapLoadedRuntime> item in m_loadedMapDict)
		{
			if (item.Value != null && !(item.Value.LoadedRoot == null))
			{
				item.Value.LoadedRoot.SetActiveSafely(item.Key == _1);
			}
		}
		return true;
	}

	public bool EnsureMapLoaded(int _1)
	{
		if (m_loadedMapDict.TryGetValue(_1, out var value) && value != null && value.LoadedRoot != null)
		{
			return true;
		}
		if (!m_mountRootDict.TryGetValue(_1, out var value2) || value2 == null)
		{
			value2 = ((Owner != null) ? Owner.MapMountRoot : null);
			if (value2 != null)
			{
				m_mountRootDict.set_Item(_1, value2);
			}
		}
		if (value2 == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuMap] EnsureMapLoaded missing mountRoot, mapId:" + _1);
			return false;
		}
		ConfigDataTaiWuLinkageMapClientInfo configDataTaiWuLinkageMapClientInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuLinkageMapClientInfo(_1);
		if (configDataTaiWuLinkageMapClientInfo == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuMap] EnsureMapLoaded missing map config, mapId:" + _1);
			return false;
		}
		string mapPrefabPath = configDataTaiWuLinkageMapClientInfo.MapPrefabPath;
		GameObject asset = AssetUtility.GetAsset<GameObject>(mapPrefabPath);
		if (asset == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuMap] EnsureMapLoaded load prefab failed, path:" + mapPrefabPath);
			return false;
		}
		GameObject gameObject = GameObjectUtility.CreateObject(asset, value2);
		if (gameObject == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuMap] EnsureMapLoaded create prefab failed, path:" + mapPrefabPath);
			return false;
		}
		gameObject.name = asset.name;
		TaiWuMapLoadedRuntime taiWuMapLoadedRuntime = new TaiWuMapLoadedRuntime
		{
			MapId = _1,
			MapConfig = configDataTaiWuLinkageMapClientInfo,
			MountRoot = value2,
			LoadedRoot = gameObject,
			LoadedRect = gameObject.GetComponent<RectTransform>(),
			MapEditor = gameObject.GetComponent<TaiWuMapRuntimeEditor>()
		};
		if (taiWuMapLoadedRuntime.MapEditor != null)
		{
			taiWuMapLoadedRuntime.MapEditor.TryGetGeneratedRoot(out taiWuMapLoadedRuntime.GeneratedRoot);
		}
		ResetLoadedMapRootPosition(taiWuMapLoadedRuntime);
		ApplyLoadedMapRectSize(taiWuMapLoadedRuntime);
		gameObject.SetActiveSafely(_1: false);
		m_loadedMapDict.set_Item(_1, taiWuMapLoadedRuntime);
		return true;
	}

	public TaiWuMapLoadedRuntime GetLoadedRuntime(int _1)
	{
		if (!m_loadedMapDict.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	public override void Clear()
	{
		foreach (KeyValuePair<int, TaiWuMapLoadedRuntime> item in m_loadedMapDict)
		{
			if (item.Value != null && item.Value.LoadedRoot != null)
			{
				Object.Destroy(item.Value.LoadedRoot);
			}
		}
		m_mountRootDict.Clear();
		m_loadedMapDict.Clear();
	}

	private static void ResetLoadedMapRootPosition(TaiWuMapLoadedRuntime _1)
	{
		if (_1 != null && !(_1.LoadedRect == null))
		{
			_1.LoadedRect.anchoredPosition = Vector2.zero;
			_1.LoadedRect.localRotation = Quaternion.identity;
			_1.LoadedRect.localScale = Vector3.one;
		}
	}

	private static void ApplyLoadedMapRectSize(TaiWuMapLoadedRuntime _1)
	{
		if (_1 != null && !(_1.LoadedRect == null) && !(_1.MapEditor == null) && _1.MapEditor.TryGetGeneratedMapRectSize(out var _2))
		{
			_1.LoadedRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, _2.x);
			_1.LoadedRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, _2.y);
		}
	}
}
