using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Map;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapChallengeNode : MapNode
{
	private float _aoiScale = -100f;

	public MapChallengeNode()
	{
	}

	public MapChallengeNode(int type)
		: base(type)
	{
		base.type = type;
	}

	public override bool CheckShow(MapBuilderData mapData)
	{
		return base.CheckShow(mapData);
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
		base.RefreshState(mapData);
		TDWorldmap data = TDWorldmapTable.GetData(id, sceneId);
		bool flag = false;
		TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
		if (data2.objectType == 101)
		{
			if (data.expandId != 0)
			{
				flag = AzurWorld.MapMgr.CheckMapPlayableIdFinish((uint)data.expandId);
			}
		}
		else
		{
			flag = AzurWorld.MapMgr.CheckMapObjectComplete(id);
		}
		TDWorldFilterMark data3 = TDBaseTable<TDWorldFilterMarkTable, TDWorldFilterMark, int>.GetData(filterMarkId);
		bool flag2 = CheckShow(mapData);
		if (data3.playableFinishPerform == 1)
		{
			SetShow(flag2);
			bool flag3 = flag;
			if (data2.objectType == 101 && data.expandId != 0)
			{
				flag3 = StoreManager.GetStore<PlayableStore>().CheckAllRewardClaimed((uint)data.expandId);
			}
			isDoneGo.transform.ActiveTrans(flag2 & flag3);
		}
		else
		{
			isDoneGo.transform.ActiveTrans(isActive: false);
			if (data3.playableFinishPerform == 2)
			{
				SetShow(flag2 && !flag);
			}
		}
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
