using System.Collections.Generic;
using System.Collections.ObjectModel;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDHomeDormScene
{
	public struct HomeDormRoleDailyTopicConfigInfo
	{
		public int StoryId;

		public int FavorabilityReward;
	}

	public struct DormSceneIdInfo
	{
		public int daySceneId;

		public int nightSceneId;
	}

	public int rowOffset;

	public Dictionary<int, HomeDormRoleDailyTopicConfigInfo> StoryId2HomeDormRoleDailyTopicConfigInfo
	{
		get
		{
			Dictionary<int, HomeDormRoleDailyTopicConfigInfo> tdHomeDormSceneStoryId2HomeDormRoleDailyTopicConfigInfo = AzurWorld.HomeMgr.ConfigModule.GetTdHomeDormSceneStoryId2HomeDormRoleDailyTopicConfigInfo(heroId);
			if (tdHomeDormSceneStoryId2HomeDormRoleDailyTopicConfigInfo != null)
			{
				return tdHomeDormSceneStoryId2HomeDormRoleDailyTopicConfigInfo;
			}
			ResetHomeDormSceneDailyTopicInfo();
			return AzurWorld.HomeMgr.ConfigModule.GetTdHomeDormSceneStoryId2HomeDormRoleDailyTopicConfigInfo(heroId);
		}
	}

	public List<int> interactIdList => interactOptions;

	public List<string> InteractParamsStringList
	{
		get
		{
			List<string> tdHomeDormSceneInteractParamsStringList = AzurWorld.HomeMgr.ConfigModule.GetTdHomeDormSceneInteractParamsStringList(heroId);
			if (tdHomeDormSceneInteractParamsStringList != null)
			{
				return tdHomeDormSceneInteractParamsStringList;
			}
			ResetInteractConfigInfo();
			return AzurWorld.HomeMgr.ConfigModule.GetTdHomeDormSceneInteractParamsStringList(heroId);
		}
	}

	public ReadOnlyDictionary<int, int> PajamasItemId2SpawnerIdDic
	{
		get
		{
			Dictionary<int, int> tdHomeDormScenePajamasItemId2SpawnerIdDic = AzurWorld.HomeMgr.ConfigModule.GetTdHomeDormScenePajamasItemId2SpawnerIdDic(heroId);
			if (tdHomeDormScenePajamasItemId2SpawnerIdDic != null)
			{
				return new ReadOnlyDictionary<int, int>(tdHomeDormScenePajamasItemId2SpawnerIdDic);
			}
			ResetHeroPajamasInfo();
			return new ReadOnlyDictionary<int, int>(AzurWorld.HomeMgr.ConfigModule.GetTdHomeDormScenePajamasItemId2SpawnerIdDic(heroId));
		}
	}

	public IReadOnlyList<int> PajamasItemIdList
	{
		get
		{
			List<int> tdHomeDormScenePajamasItemIdList = AzurWorld.HomeMgr.ConfigModule.GetTdHomeDormScenePajamasItemIdList(heroId);
			if (tdHomeDormScenePajamasItemIdList != null)
			{
				return tdHomeDormScenePajamasItemIdList.AsReadOnly();
			}
			ResetHeroPajamasInfo();
			return AzurWorld.HomeMgr.ConfigModule.GetTdHomeDormScenePajamasItemIdList(heroId).AsReadOnly();
		}
	}

	public int heroId => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetInt(rowOffset, 0);

	public bool canEnterDorm => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetBool(rowOffset, 1);

	public int heroSpawnerId => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetInt(rowOffset, 2);

	public int heroOutdoorAiTree => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetInt(rowOffset, 3);

	public int heroDefaultPajamaSpawnerId => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> heroPajamaSpawnerId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 5));

	public int heroIndoorAiTree => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetInt(rowOffset, 6);

	public List<int> unlockItem => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 7));

	public List<int> exclusivedormScene => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 8));

	public List<LangString> exclusivename => Singleton<TableMgr>.Instance.GetListLangStr("home_dorm_scene", TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 9));

	public string[] dormIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> exclusivedormSceneNight => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 11));

	public List<int> jumpid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 12));

	public int sceneId => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetInt(rowOffset, 13);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("home_dorm_scene", TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 14));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 15));

	public int sceneIdNight => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetInt(rowOffset, 16);

	public int inDormWeight => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetInt(rowOffset, 17);

	public int inSquareWeight => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetInt(rowOffset, 18);

	public List<int> interactOptions => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 19));

	public string interactOverrideParams => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 20).value;

	public VString interactOverrideParamsVStr => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 20);

	public int regularTalkId => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetInt(rowOffset, 21);

	public int sleepTalkId => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetInt(rowOffset, 22);

	public int bathTalkId => TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetInt(rowOffset, 23);

	public List<List<int>> dailyStory => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 24));

	public List<List<int>> outdoorBehavior => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 25));

	public List<int> outdoorBehaviorTag => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeDormSceneTable, TDHomeDormScene, int>.GetInstance().GetVString(rowOffset, 26));

	public IReadOnlyList<int> OnGetCommonSTPTagList()
	{
		return outdoorBehaviorTag;
	}

	private void ResetHomeDormSceneDailyTopicInfo()
	{
		Dictionary<int, HomeDormRoleDailyTopicConfigInfo> dictionary = new Dictionary<int, HomeDormRoleDailyTopicConfigInfo>();
		foreach (List<int> item in dailyStory)
		{
			if (item.Count != 2)
			{
				MJLog.LogError("[每日话题] home_dorm_scene 每日话题故事id和奖励配置错误", ELogModule.Home);
				return;
			}
			HomeDormRoleDailyTopicConfigInfo value = new HomeDormRoleDailyTopicConfigInfo
			{
				StoryId = item.SafeGetData(0),
				FavorabilityReward = item.SafeGetData(1)
			};
			dictionary.set_Item(value.StoryId, value);
		}
		AzurWorld.HomeMgr.ConfigModule.CacheHomeDormSceneStoryId2HomeDormRoleDailyTopicConfigInfo(heroId, dictionary);
	}

	private void ResetInteractConfigInfo()
	{
		List<string> list = new List<string>();
		interactOverrideParams.ToListString(list, '|');
		AzurWorld.HomeMgr.ConfigModule.CacheTdHomeDormSceneInteractParamsStringList(heroId, list);
	}

	private void ResetHeroPajamasInfo()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<int> list = new List<int>();
		list.Add(0);
		for (int i = 0; i < heroPajamaSpawnerId.Count; i++)
		{
			int num = unlockItem.SafeGetData(i);
			int value = heroPajamaSpawnerId.SafeGetData(i);
			dictionary.set_Item(num, value);
			list.Add(num);
		}
		AzurWorld.HomeMgr.ConfigModule.CacheTdHomeDormScenePajamasItemId2SpawnerIdDic(heroId, dictionary);
		AzurWorld.HomeMgr.ConfigModule.CacheTdHomeDormScenePajamasItemIdList(heroId, list);
	}

	public DormSceneIdInfo GetDormSceneIdInfoByItemId(uint itemId)
	{
		if (itemId == 0)
		{
			return new DormSceneIdInfo
			{
				daySceneId = sceneId,
				nightSceneId = sceneIdNight
			};
		}
		int num = unlockItem.FindIndex((int x) => x == itemId);
		if (num < 0)
		{
			MJLog.LogError("[家园宿舍] 宿舍内景切换 itemId:{0} 无法在 heroId:{1} 的home_dorm_scene配置中找到", itemId, heroId, ELogModule.Home);
			return new DormSceneIdInfo
			{
				daySceneId = 711,
				nightSceneId = 7110
			};
		}
		int daySceneId = exclusivedormScene.SafeGetData(num);
		int nightSceneId = exclusivedormSceneNight.SafeGetData(num);
		return new DormSceneIdInfo
		{
			daySceneId = daySceneId,
			nightSceneId = nightSceneId
		};
	}

	public string GetDormSceneNameByItemId(uint itemId)
	{
		if (itemId == 0)
		{
			return name.value;
		}
		int num = unlockItem.FindIndex((int x) => x == itemId);
		if (num < 0)
		{
			MJLog.LogError("[家园宿舍] 宿舍内景切换 itemId:{0} 无法在 heroId:{1} 的home_dorm_scene配置中找到", itemId, heroId, ELogModule.Home);
			return "";
		}
		return exclusivename.SafeGetData(num).value;
	}

	public int GetJumpIdByItemId(uint itemId)
	{
		if (itemId == 0)
		{
			return 0;
		}
		int num = unlockItem.FindIndex((int x) => x == itemId);
		if (num < 0)
		{
			MJLog.LogError("[家园宿舍] 宿舍内景切换 itemId:{0} 无法在 heroId:{1} 的home_dorm_scene配置中找到", itemId, heroId, ELogModule.Home);
			return 0;
		}
		if (jumpid == null || jumpid.Count <= num)
		{
			return 0;
		}
		return jumpid.SafeGetData(num);
	}

	public int GetHeroSpawnerIdByItemId(uint itemId)
	{
		if (itemId == 0)
		{
			return heroDefaultPajamaSpawnerId;
		}
		int num = unlockItem.FindIndex((int x) => x == itemId);
		if (num < 0)
		{
			MJLog.LogError("[家园宿舍] 宿舍内景切换 itemId:{0} 无法在 heroId:{1} 的home_dorm_scene配置中找到", itemId, heroId, ELogModule.Home);
			return 0;
		}
		if (heroPajamaSpawnerId == null || heroPajamaSpawnerId.Count <= num)
		{
			MJLog.LogError("[家园宿舍] 宿舍内景切换 heroId:{1} 的home_dorm_scene配置, 付费睡衣数据和宿舍场景数据不对应", itemId, heroId, ELogModule.Home);
			return 0;
		}
		return heroPajamaSpawnerId.SafeGetData(num);
	}

	public static bool operator ==(TDHomeDormScene left, TDHomeDormScene right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeDormScene left, TDHomeDormScene right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeDormScene? left, TDHomeDormScene? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDHomeDormScene? left, TDHomeDormScene? right)
	{
		return !(left == right);
	}
}
