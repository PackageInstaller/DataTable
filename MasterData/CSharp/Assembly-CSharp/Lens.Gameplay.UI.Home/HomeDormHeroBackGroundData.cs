using System.Collections.Generic;
using System.Linq.Extensions;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeDormHeroBackGroundData : BaseStoreData
{
	private HashSet<uint> m_oldSceneItemIdSet = new HashSet<uint>();

	private HashSet<uint> m_sceneItemIdSet = new HashSet<uint>();

	private Dictionary<ulong, uint> m_heroGuid2DormSceneItemIdDic = new Dictionary<ulong, uint>();

	private Dictionary<uint, TDHomeDormScene.DormSceneIdInfo> m_sceneItemId2DormSceneIdInfoDic = new Dictionary<uint, TDHomeDormScene.DormSceneIdInfo>();

	public bool isHasInit { get; private set; }

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		m_oldSceneItemIdSet.Clear();
		m_sceneItemIdSet.Clear();
		m_heroGuid2DormSceneItemIdDic.Clear();
		m_sceneItemId2DormSceneIdInfoDic.Clear();
		isHasInit = false;
	}

	public void OnHomeSync(SCHomeSync scHomeSync)
	{
		HomeDormData dorm = scHomeSync.dorm;
		if (dorm == null)
		{
			return;
		}
		m_oldSceneItemIdSet.Clear();
		m_oldSceneItemIdSet.AddRange(m_sceneItemIdSet);
		List<Protocal.Cs.CommonItem> list = dorm?.backGroundScene?.rewards ?? new List<Protocal.Cs.CommonItem>();
		m_sceneItemIdSet.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			uint itemid = list.get_Item(i).itemid;
			m_sceneItemIdSet.TryAdd(itemid);
			if (isHasInit && !m_oldSceneItemIdSet.Contains(itemid))
			{
				EventAdapter<EHomeDormStoreEvent>.instance.Dispatch(EHomeDormStoreEvent.HomeDormSceneItemActivate, VarList.Get() < itemid);
				EventAdapter<EGuideEvents>.instance.Dispatch(EGuideEvents.ObtainHomeDormScene, VarList.Get() < itemid);
			}
		}
		List<DormHeroBackGround> list2 = dorm?.heroBackGrounds ?? new List<DormHeroBackGround>();
		m_heroGuid2DormSceneItemIdDic.Clear();
		m_sceneItemId2DormSceneIdInfoDic.Clear();
		for (int j = 0; j < list2.Count; j++)
		{
			DormHeroBackGround dormHeroBackGround = list2.get_Item(j);
			ulong heroId = dormHeroBackGround.heroId;
			uint itemid2 = dormHeroBackGround.itemid;
			TDHomeDormScene.DormSceneIdInfo value = new TDHomeDormScene.DormSceneIdInfo
			{
				daySceneId = (int)dormHeroBackGround.sceneid,
				nightSceneId = (int)dormHeroBackGround.nightSceneid
			};
			m_heroGuid2DormSceneItemIdDic.set_Item(heroId, itemid2);
			m_sceneItemId2DormSceneIdInfoDic.set_Item(itemid2, value);
		}
		isHasInit = true;
		EventAdapter<EHomeDormStoreEvent>.instance.Dispatch(EHomeDormStoreEvent.HomeDormHeroBackGroundChange);
	}

	public bool GetIsHasSceneItem(uint itemId)
	{
		if (itemId == 0)
		{
			return true;
		}
		return m_sceneItemIdSet.Contains(itemId);
	}

	public uint GetHeroDormSceneItemId(ulong heroGuid)
	{
		if (m_heroGuid2DormSceneItemIdDic.TryGetValue(heroGuid, out var value))
		{
			return value;
		}
		return 0u;
	}

	public bool GetIsHeroHasExclusiveDormScene(ulong heroGuid)
	{
		HeroData hero = AzurWorld.heroMgr.GetHero(heroGuid);
		if (hero == null)
		{
			MJLog.LogError("[家园宿舍] [宿舍内景切换] heroGuid:{0} 找不到英雄数据", heroGuid, ELogModule.Home);
			return false;
		}
		int configId = hero.configId;
		return GetIsHeroHasExclusiveDormScene(configId);
	}

	public bool GetIsHeroHasExclusiveDormScene(int heroId)
	{
		TDHomeDormScene data = TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetData(heroId);
		if (data == null)
		{
			MJLog.LogError("[家园宿舍] [宿舍内景切换] home_dorm_scene heroId:{0} 找不到配置", heroId, ELogModule.Home);
			return false;
		}
		if (data.exclusivedormScene.Count > 0)
		{
			return true;
		}
		return false;
	}
}
