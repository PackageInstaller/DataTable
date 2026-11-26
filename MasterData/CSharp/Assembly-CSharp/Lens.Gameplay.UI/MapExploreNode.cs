using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapExploreNode : MapNode
{
	private float _aoiScale = -100f;

	public MapExploreNode()
	{
	}

	public MapExploreNode(int type)
		: base(type)
	{
		base.type = type;
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		if (!base.CheckShow(mapData))
		{
			return false;
		}
		if (TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMarkId).playableFinishPerform == 1)
		{
			return true;
		}
		TDWorldmap data = TDWorldmapTable.GetData(id, sceneId);
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		return !IsFinished(data, data2);
	}

	public override float GetAoiScale()
	{
		if (_aoiScale <= -100f)
		{
			_aoiScale = TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetData(type).radarDisplayDistance;
		}
		return _aoiScale;
	}

	public override void RefreshState(MapBuilderData mapData)
	{
		TDWorldmap data = TDWorldmapTable.GetData(id, sceneId);
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		bool flag = IsFinished(data, data2);
		TDWorldFilterMark data3 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMarkId);
		bool flag2 = isShow;
		bool flag3 = base.CheckShow(mapData) && (data3.playableFinishPerform == 1 || !flag);
		SetShow(flag3);
		if (flag3 && !flag2)
		{
			RefreshPosByMapData(mapData);
		}
		if (data3.playableFinishPerform == 1)
		{
			bool flag4 = flag;
			if (data.expandId != 0 && data2.objectType != 161 && data2.objectType != 162 && data2.objectType != 163 && data2.objectType != 18)
			{
				flag4 = StoreManager.GetStore<PlayableStore>().CheckAllRewardClaimed((uint)data.expandId);
			}
			isDoneGo.transform.ActiveTrans(flag3 & flag4);
		}
		else
		{
			isDoneGo.transform.ActiveTrans(isActive: false);
		}
	}

	private bool IsFinished(TDWorldmap tdMapInfo, TDWorldSpawner spawner)
	{
		if (spawner.objectType == 161 || spawner.objectType == 162 || spawner.objectType == 163 || spawner.objectType == 18)
		{
			return AzurWorld.MapMgr.CheckMapObjectComplete(id);
		}
		if (tdMapInfo.expandId != 0)
		{
			return AzurWorld.MapMgr.CheckMapPlayableIdFinish((uint)tdMapInfo.expandId);
		}
		return false;
	}

	public override void LoadIconsSync()
	{
		ApplyBigMapTraceNodeStyle();
		base.LoadIconsSync();
	}

	public override void LoadIconsAsync()
	{
		ApplyBigMapTraceNodeStyle();
		base.LoadIconsAsync();
	}

	public override void LoadIconBg()
	{
		if (imgNodeGo != null)
		{
			imgNodeGo.transform.ActiveTrans(isActive: false);
		}
	}

	private void ApplyBigMapTraceNodeStyle()
	{
		if (isBigMap)
		{
			SetNodeIconSize(new Vector2(20f, 20f));
		}
	}
}
