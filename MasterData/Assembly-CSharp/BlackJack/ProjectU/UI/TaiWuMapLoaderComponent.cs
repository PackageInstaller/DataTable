using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TaiWuMapLoaderComponent : TaiWuMapComponentBase
{
	private readonly Dictionary<int, RectTransform> m_mountRootDict = new Dictionary<int, RectTransform>();

	private readonly Dictionary<int, TaiWuMapLoadedRuntime> m_loadedMapDict = new Dictionary<int, TaiWuMapLoadedRuntime>();

	public void RegisterMap(int p1, RectTransform p2)
	{
		if (p1 <= 0)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuMap] RegisterMap skipped invalid mapId:" + p1);
		}
		else if (p2 == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuMap] RegisterMap missing mountRoot, mapId:" + p1);
		}
		else
		{
			m_mountRootDict.set_Item(p1, p2);
		}
	}

	public bool SwitchMap(int p1)
	{
		if (!EnsureMapLoaded(p1))
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuMap] SwitchMap load failed, mapId:" + p1);
			return false;
		}
		foreach (KeyValuePair<int, TaiWuMapLoadedRuntime> item in m_loadedMapDict)
		{
			if (item.Value != null && !(item.Value.LoadedRoot == null))
			{
				item.Value.LoadedRoot.SetActiveSafely(item.Key == p1);
			}
		}
		return true;
	}

	public bool EnsureMapLoaded(int p1)
	{
		if (m_loadedMapDict.TryGetValue(p1, out var value) && value != null && value.LoadedRoot != null)
		{
			return true;
		}
		if (!m_mountRootDict.TryGetValue(p1, out var value2) || value2 == null)
		{
			value2 = ((Owner != null) ? Owner.MapMountRoot : null);
			if (value2 != null)
			{
				m_mountRootDict.set_Item(p1, value2);
			}
		}
		if (value2 == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuMap] EnsureMapLoaded missing mountRoot, mapId:" + p1);
			return false;
		}
		ConfigDataTaiWuLinkageMapClientInfo configDataTaiWuLinkageMapClientInfo = ConfigDataLoader.Instance.GetConfigDataTaiWuLinkageMapClientInfo(p1);
		if (configDataTaiWuLinkageMapClientInfo == null)
		{
			TaiWuUnrealSeaUIUtility.DebugLogError("[TaiWuMap] EnsureMapLoaded missing map config, mapId:" + p1);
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
			MapId = p1,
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
		gameObject.SetActiveSafely(p2: false);
		m_loadedMapDict.set_Item(p1, taiWuMapLoadedRuntime);
		return true;
	}

	public TaiWuMapLoadedRuntime GetLoadedRuntime(int p1)
	{
		if (!m_loadedMapDict.TryGetValue(p1, out var value))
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

	private static void ResetLoadedMapRootPosition(TaiWuMapLoadedRuntime p1)
	{
		if (p1 != null && !(p1.LoadedRect == null))
		{
			p1.LoadedRect.anchoredPosition = Vector2.zero;
			p1.LoadedRect.localRotation = Quaternion.identity;
			p1.LoadedRect.localScale = Vector3.one;
		}
	}

	private static void ApplyLoadedMapRectSize(TaiWuMapLoadedRuntime p1)
	{
		if (p1 != null && !(p1.LoadedRect == null) && !(p1.MapEditor == null) && p1.MapEditor.TryGetGeneratedMapRectSize(out var p2))
		{
			p1.LoadedRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, p2.x);
			p1.LoadedRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, p2.y);
		}
	}
}
