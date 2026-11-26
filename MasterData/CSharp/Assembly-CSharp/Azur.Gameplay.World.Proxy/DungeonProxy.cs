using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Pool;

namespace Azur.Gameplay.World.Proxy;

public class DungeonProxy : SceneProxy, IProxyPrepare, IEnemyGroupBattleWaveProxy, IDungeonProxy
{
	private const string preloadStoryName = "storyId";

	private const string preloadPlayableName = "preloadPlayableId";

	private DungeonAOIRangeGetter m_DugeonAOIRangeGetter = new DungeonAOIRangeGetter();

	public void EnsureEnemyGroupBattleWaveComponent(bool waveMode)
	{
		AzurWorld.DungeonMgr.EnsureEnemyGroupBattleWaveComponent(waveMode);
	}

	protected override void OnCreate()
	{
	}

	protected override void OnDispose(VarList varList)
	{
		AzurWorld.DungeonMgr.SetIsLoadScene(isLoadScene: false);
		AzurWorld.DungeonMgr.Stop(varList.GetInt(0));
		AzurWorld.AOI.RangeGetter = null;
	}

	protected override void OnStart()
	{
		AzurWorld.DungeonMgr.SetIsLoadScene(isLoadScene: true);
		AzurWorld.DungeonMgr.Start();
		AzurWorld.DungeonMgr.EnterScene();
	}

	protected override void AddComponents()
	{
		if (Macro.DUNGEON_WAVE_PRELOAD)
		{
			AddComponent<EnemyWavePreloadSPC>();
		}
		else
		{
			AddComponent<DungeonPreloadSPC>();
		}
		AddComponent<EMPPreloadSPC>();
		AddComponent<StoryPreloadSPC>();
		AddComponent<PlayablePreloadSPC>();
		AddComponent<TrialFormationSPC>();
	}

	public void PrepareProxy()
	{
		if (ProxyHelper.ShouldUseDungeonParam(GetDungeonId()))
		{
			m_DugeonAOIRangeGetter.InitDungeonParam();
			AzurWorld.AOI.RangeGetter = m_DugeonAOIRangeGetter;
		}
		GetComponent<DungeonPreloadSPC>()?.StartPreload();
		if (Macro.DUNGEON_WAVE_PRELOAD)
		{
			EWaveDataSource dataSource = EWaveDataSource.WorldMap;
			int curSceneId = AzurWorld.DungeonMgr.GetServerDungeonInfo().curSceneId;
			if (curSceneId != 0)
			{
				dataSource = (EWaveDataSource)TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(curSceneId).enemyWaveSource;
			}
			GetComponent<EnemyWavePreloadSPC>()?.StartPreload(dataSource);
		}
		GetComponent<EMPPreloadSPC>()?.StartPreload();
		StoryPreloadSPC component = GetComponent<StoryPreloadSPC>();
		if (component != null)
		{
			List<int> storyIdList = CollectionPool<List<int>, int>.Get();
			if (GetDungeonPreloadStory(ref storyIdList))
			{
				component.StartPreload(storyIdList);
			}
			storyIdList.Clear();
			CollectionPool<List<int>, int>.Release(storyIdList);
		}
		PlayablePreloadSPC component2 = GetComponent<PlayablePreloadSPC>();
		if (component2 != null)
		{
			List<int> playableIdList = CollectionPool<List<int>, int>.Get();
			if (GetDungeonPreloadPlayable(ref playableIdList))
			{
				component2.StartPreload(playableIdList);
			}
			playableIdList.Clear();
			CollectionPool<List<int>, int>.Release(playableIdList);
		}
		GetComponent<TrialFormationSPC>()?.LoadTrialFormationData();
	}

	public bool ProxyPrepared()
	{
		bool flag = Macro.DUNGEON_WAVE_PRELOAD;
		DungeonPreloadSPC component = GetComponent<DungeonPreloadSPC>();
		if (component != null)
		{
			flag = component.IsLoadDone();
		}
		bool flag2 = false;
		EMPPreloadSPC component2 = GetComponent<EMPPreloadSPC>();
		if (component2 != null)
		{
			flag2 = component2.IsLoadDone();
		}
		bool flag3 = false;
		StoryPreloadSPC component3 = GetComponent<StoryPreloadSPC>();
		if (component3 != null)
		{
			flag3 = component3.IsLoadDone();
		}
		bool flag4 = false;
		PlayablePreloadSPC component4 = GetComponent<PlayablePreloadSPC>();
		if (component4 != null)
		{
			flag4 = component4.IsLoadDone();
		}
		bool flag5 = false;
		TrialFormationSPC component5 = GetComponent<TrialFormationSPC>();
		if (component5 != null)
		{
			flag5 = component5.IsCompleted();
		}
		if (!flag)
		{
			return false;
		}
		if (!flag2)
		{
			return false;
		}
		if (!flag3)
		{
			return false;
		}
		if (!flag4)
		{
			return false;
		}
		if (!flag5)
		{
			return false;
		}
		return true;
	}

	public float GetPrepareProgress()
	{
		float num = (Macro.DUNGEON_WAVE_PRELOAD ? 1 : 0);
		DungeonPreloadSPC component = GetComponent<DungeonPreloadSPC>();
		if (component != null)
		{
			num = component.GetProgress();
		}
		float num2 = 0f;
		EMPPreloadSPC component2 = GetComponent<EMPPreloadSPC>();
		if (component2 != null)
		{
			num2 = component2.GetProgress();
		}
		float num3 = 0f;
		StoryPreloadSPC component3 = GetComponent<StoryPreloadSPC>();
		if (component3 != null)
		{
			num3 = component3.GetProgress();
		}
		float num4 = 0f;
		PlayablePreloadSPC component4 = GetComponent<PlayablePreloadSPC>();
		if (component4 != null)
		{
			num4 = component4.GetProgress();
		}
		TrialFormationSPC component5 = GetComponent<TrialFormationSPC>();
		float num5 = ((component5 != null && component5.IsCompleted()) ? 1f : 0f);
		return (num3 + num4 + num2 + num + num5) / 5f;
	}

	public int GetDungeonId()
	{
		return AzurWorld.DungeonMgr.DungeonID;
	}

	public void UpdateBlackboardValue(VarList data)
	{
		AzurWorld.DungeonMgr.UpdateBlackboardValue(data);
	}

	private bool GetDungeonPreloadStory(ref List<int> storyIdList)
	{
		int curSceneId = AzurWorld.DungeonMgr.GetServerDungeonInfo().curSceneId;
		if (curSceneId == 0)
		{
			return false;
		}
		TDDungeonScene data = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(curSceneId);
		if (data == null)
		{
			return false;
		}
		string extralParam = data.GetExtralParam("storyId");
		if (string.IsNullOrEmpty(extralParam))
		{
			return false;
		}
		extralParam.ToListInt(ref storyIdList);
		return true;
	}

	private bool GetDungeonPreloadPlayable(ref List<int> playableIdList)
	{
		int curSceneId = AzurWorld.DungeonMgr.GetServerDungeonInfo().curSceneId;
		if (curSceneId == 0)
		{
			return false;
		}
		TDDungeonScene data = TDBaseTable<TDDungeonSceneTable, TDDungeonScene, int>.GetData(curSceneId);
		if (data == null)
		{
			return false;
		}
		string extralParam = data.GetExtralParam("preloadPlayableId");
		if (string.IsNullOrEmpty(extralParam))
		{
			return false;
		}
		extralParam.ToListInt(ref playableIdList);
		return true;
	}
}
