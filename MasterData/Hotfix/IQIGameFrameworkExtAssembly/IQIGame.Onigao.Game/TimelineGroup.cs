using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Game;

public class TimelineGroup
{
	private ObjectPoolBase _assetPool;

	private List<TimelineAssetInfo> _assets;

	private Dictionary<int, TimelineAssetInfo> _assetMap;

	public TimelineGroup(Type entityType, float instanceAutoReleaseInterval, float instanceExpireTime, int sameResCapacity, int totalCapacity)
	{
		_assetPool = FrameworkEntry.ObjectPoolMgr.CreateObjectPool(entityType, 1000, instanceExpireTime);
		_assetPool.AutoReleaseInterval = instanceAutoReleaseInterval;
		_assetPool.SameResCapacity = sameResCapacity;
		_assetPool.TotalCapacity = totalCapacity;
		_assets = new List<TimelineAssetInfo>();
		_assetMap = new Dictionary<int, TimelineAssetInfo>();
	}

	public void OnUpdate(float deltaTime, float unScaledDeltaTime)
	{
		for (int i = 0; i < _assets.Count; i++)
		{
			_assets.get_Item(i).OnUpdate(deltaTime, unScaledDeltaTime);
		}
	}

	public TimelineAssetInfo Get(int id, string assetName)
	{
		TimelineAssetInfo timelineAssetInfo = (TimelineAssetInfo)_assetPool.GetObject(assetName);
		timelineAssetInfo.SetId(id);
		_assets.Add(timelineAssetInfo);
		_assetMap.set_Item(id, timelineAssetInfo);
		return timelineAssetInfo;
	}

	public TimelineAssetInfo FindAsset(int assetId)
	{
		if (_assetMap.TryGetValue(assetId, out var value))
		{
			return value;
		}
		return null;
	}

	public TimelineAssetInfo FindAsset(string assetName)
	{
		if (string.IsNullOrEmpty(assetName))
		{
			throw new FrameworkException("Entity asset name is invalid.");
		}
		for (int i = 0; i < _assets.Count; i++)
		{
			TimelineAssetInfo timelineAssetInfo = _assets.get_Item(i);
			if (timelineAssetInfo.AssetName == assetName)
			{
				return timelineAssetInfo;
			}
		}
		return null;
	}

	private void InnerHideAsset(TimelineAssetInfo asset)
	{
		int id = asset.Id;
		if (_assetMap.Remove(id))
		{
			_assets.Remove(asset);
			_assetPool.PutBackObject(asset);
		}
		else
		{
			LogGame.LogError("隐藏实体失败，实体对象已不在实体组中，可能已经被隐藏。AssetName = " + asset.AssetName);
		}
	}

	public void HideAsset(int entityId)
	{
		HideAsset(FindAsset(entityId));
	}

	public void HideAsset(TimelineAssetInfo entity)
	{
		if (entity != null)
		{
			InnerHideAsset(entity);
		}
	}

	public void HideAll()
	{
		for (int num = _assets.Count - 1; num >= 0; num--)
		{
			HideAsset(_assets.get_Item(num));
		}
	}

	public void Dispose()
	{
		HideAll();
		FrameworkEntry.ObjectPoolMgr.DestroyObjectPool(_assetPool);
	}
}
