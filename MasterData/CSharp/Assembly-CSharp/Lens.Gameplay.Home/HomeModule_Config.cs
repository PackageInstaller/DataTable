using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;

namespace Lens.Gameplay.Home;

public class HomeModule_Config : BaseHomeModule
{
	private Dictionary<int, Dictionary<int, TDHomeDormScene.HomeDormRoleDailyTopicConfigInfo>> m_tdHomeDormSceneHeroId2StoryId2HomeDormRoleDailyTopicConfigInfo = new Dictionary<int, Dictionary<int, TDHomeDormScene.HomeDormRoleDailyTopicConfigInfo>>();

	private Dictionary<int, List<string>> m_tdHomeDormSceneHeroId2InteractParamsStringList = new Dictionary<int, List<string>>();

	private Dictionary<int, Dictionary<int, int>> m_tdHomeDormSceneHeroId2PajamasItemId2SpawnerIdDic = new Dictionary<int, Dictionary<int, int>>();

	private Dictionary<int, List<int>> m_tdHomeDormSceneHeroId2PajamasItemIdList = new Dictionary<int, List<int>>();

	protected override string MODULE_NAME => "HomeModule_Config";

	protected override void OnInitialize()
	{
	}

	protected new virtual void OnDispose()
	{
	}

	public Dictionary<int, TDHomeDormScene.HomeDormRoleDailyTopicConfigInfo> GetTdHomeDormSceneStoryId2HomeDormRoleDailyTopicConfigInfo(int heroId)
	{
		if (m_tdHomeDormSceneHeroId2StoryId2HomeDormRoleDailyTopicConfigInfo.TryGetValue(heroId, out var value))
		{
			return value;
		}
		return null;
	}

	public void CacheHomeDormSceneStoryId2HomeDormRoleDailyTopicConfigInfo(int heroId, Dictionary<int, TDHomeDormScene.HomeDormRoleDailyTopicConfigInfo> storyId2HomeDormRoleDailyTopicConfigInfo)
	{
		m_tdHomeDormSceneHeroId2StoryId2HomeDormRoleDailyTopicConfigInfo.set_Item(heroId, storyId2HomeDormRoleDailyTopicConfigInfo);
	}

	public List<string> GetTdHomeDormSceneInteractParamsStringList(int heroId)
	{
		if (m_tdHomeDormSceneHeroId2InteractParamsStringList.TryGetValue(heroId, out var value))
		{
			return value;
		}
		return null;
	}

	public void CacheTdHomeDormSceneInteractParamsStringList(int heroId, List<string> list)
	{
		m_tdHomeDormSceneHeroId2InteractParamsStringList.set_Item(heroId, list);
	}

	public Dictionary<int, int> GetTdHomeDormScenePajamasItemId2SpawnerIdDic(int heroId)
	{
		if (m_tdHomeDormSceneHeroId2PajamasItemId2SpawnerIdDic.TryGetValue(heroId, out var value))
		{
			return value;
		}
		return null;
	}

	public void CacheTdHomeDormScenePajamasItemId2SpawnerIdDic(int heroId, Dictionary<int, int> pajamasItemId2SpawnerIdDic)
	{
		m_tdHomeDormSceneHeroId2PajamasItemId2SpawnerIdDic.set_Item(heroId, pajamasItemId2SpawnerIdDic);
	}

	public List<int> GetTdHomeDormScenePajamasItemIdList(int heroId)
	{
		if (m_tdHomeDormSceneHeroId2PajamasItemIdList.TryGetValue(heroId, out var value))
		{
			return value;
		}
		return null;
	}

	public void CacheTdHomeDormScenePajamasItemIdList(int heroId, List<int> pajamasItemIdList)
	{
		m_tdHomeDormSceneHeroId2PajamasItemIdList.set_Item(heroId, pajamasItemIdList);
	}

	public int OnGetPlatConfigIntValue(string keyValue, int defaultValue)
	{
		keyValue = ((!AppConfigManager.IsPcPlatformForUI) ? (keyValue + "_MOBILE") : (keyValue + "_PC"));
		return TDGameTable.GetDataByDefaultInt(keyValue, defaultValue);
	}
}
