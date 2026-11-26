using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using YooAsset;

namespace Azur.Gameplay.Core.Asset;

public class AssetLoadPriority
{
	public const string UI_Page_NonConfig = "UI_Page_NonConfig";

	public const string UI_Page = "UI_Page";

	public const string UI_FlyMsg = "UI_FlyMsg";

	public const string UI_Dialogue = "UI_Dialogue";

	public const string Scene_Collision = "Scene_Collision";

	public const string Scene_Stable = "Scene_Stable";

	public const string Scene_Light = "Scene_Light";

	public const string Scene_Fog = "Scene_Fog";

	public const string Scene_Building = "Scene_Building";

	public const string Scene_Rock = "Scene_Rock";

	public const string Scene_Tree = "Scene_Tree";

	public const string Scene_Size = "Scene_Size";

	public const string Scene_Hlod = "Scene_Hlod";

	public const string World_Significant_Item = "World_Significant_Item";

	public const string World_Visual_Focus_Item = "World_Visual_Focus_Item";

	public const string World_Significant_Npc = "World_Significant_Npc";

	public const string World_Significant_Monster = "World_Significant_Monster";

	public const string World_PlayableObject_Entrance = "World_PlayableObject_Entrance";

	public const string World_PlayableObject_Running = "World_PlayableObject_Running";

	public const string World_RandomEvt_Monster = "World_RandomEvt_Monster";

	public const string World_Flying_Monster = "World_Flying_Monster";

	public const string World_Common_Monster = "World_Common_Monster";

	public const string World_Explore_Guide_Item = "World_Explore_Guide_Item";

	public const string World_Explore_Item = "World_Explore_Item";

	public const string World_Optional_Npc = "World_Optional_Npc";

	public const string World_Common_Item = "World_Common_Item";

	public const string World_RandomEvt = "World_RandomEvt";

	public const string World_Breakable_Item = "World_Breakable_Item";

	public const string World_Monster_Hud = "World_Monster_Hud";

	public const string World_Npc_Hud = "World_Npc_Hud";

	public const string World_Effect = "World_Effect";

	public const string World_Kibo_Follow = "World_Kibo_Follow";

	public const string Battle_AniLod0 = "Battle_AniLod0";

	public const string Battle_AniLod1 = "Battle_AniLod1";

	public const string Battle_AniLod2 = "Battle_AniLod2";

	public const string Battle_AniLod3 = "Battle_AniLod3";

	public const string Battle_AniLod4 = "Battle_AniLod4";

	public const string Battle_Hero_Skill_Effect = "Battle_Hero_Skill_Effect";

	public const string Battle_Hero_Skill_Config = "Battle_Hero_Skill_Config";

	public const string Battle_Hero_Bt = "Battle_Hero_Bt";

	public const string Battle_Hero_Model = "Battle_Hero_Model";

	public const string Battle_Pet_Skill_Config = "Battle_Pet_Skill_Config";

	public const string Battle_Pet_Skill_Effect = "Battle_Pet_Skill_Effect";

	public const string Battle_Pet_Bt = "Battle_Pet_Bt";

	public const string Battle_Pet_Model = "Battle_Pet_Model";

	public const string Battle_Field_Fsm = "Battle_Field_Fsm";

	public const string Battle_Mount_Skill_Effect = "Battle_Mount_Skill_Effect";

	public const string Battle_Mount_Skill_Config = "Battle_Mount_Skill_Config";

	public const string Battle_Mount_Model = "Battle_Mount_Model";

	public const string Battle_Monster_Skill_Effect = "Battle_Monster_Skill_Effect";

	public const string Battle_Monster_Skill_Config = "Battle_Monster_Skill_Config";

	public const string Battle_Monster_Bt = "Battle_Monster_Bt";

	public const string Battle_Monster_Model = "Battle_Monster_Model";

	public const string Battle_UltraSkill_Timeline = "Battle_UltraSkill_Timeline";

	public const string Battle_OtherHero_Skill_Config = "Battle_OtherHero_Skill_Config";

	public const string Battle_OtherHero_Bt = "Battle_OtherHero_Bt";

	public const string Battle_OtherHero_Model = "Battle_OtherHero_Model";

	public const string Battle_OtherHero_Skill_Effect = "Battle_OtherHero_Skill_Effect";

	public const string Battle_OtherPet_Skill_Effect = "Battle_OtherPet_Skill_Effect";

	public const string Battle_OtherPet_Skill_Config = "Battle_OtherPet_Skill_Config";

	public const string Battle_OtherPet_Bt = "Battle_OtherPet_Bt";

	public const string Battle_OtherPet_Model = "Battle_OtherPet_Model";

	public const string Battle_OtherMount_Skill_Effect = "Battle_OtherMount_Skill_Effect";

	public const string Battle_OtherMount_Skill_Config = "Battle_OtherMount_Skill_Config";

	public const string Battle_OtherMount_Model = "Battle_OtherMount_Model";

	public const string Battle_WorldItem_Skill_Config = "Battle_WorldItem_Skill_Config";

	public const string Battle_WorldItem_Skill_Effect = "Battle_WorldItem_Skill_Effect";

	public const string Home_Upgrade = "Home_Upgrade";

	public const string Home_Facilities = "Home_Facilities";

	public const string Home_Facilities_NPC = "Home_Facilities_NPC";

	public const string Home_Kibo = "Home_Kibo";

	public const string Home_Crops = "Home_Crops";

	public const string Home_Create_Destruct = "Home_Create_Destruct";

	public const string Home_kibo_Caress = "Home_kibo_Caress";

	public const string Home_Dynamic_NPC = "Home_Dynamic_NPC";

	public const string Home_Facilities_Crops = "Home_Facilities_Crops";

	public const string Home_Crops_Harvest_Far = "Home_Crops_Harvest_Far";

	public const string Home_Crops_Harvest_Close = "Home_Crops_Harvest_Close";

	public const string Home_Stroke_Resources = "Home_Stroke_Resources";

	public const string Home_Ranch_Falls = "Home_Ranch_Falls";

	public const string Terrain = "Terrain";

	private Dictionary<string, int> m_Key2Priority = new Dictionary<string, int>();

	private bool m_HaveInitialize;

	public static LoadPriority GetPriority(string key)
	{
		if (key == "UI_Page_NonConfig")
		{
			return LoadPriority.Critical;
		}
		AssetLoadPriority assetLoadPriority = AssetManager.Instance.AssetLoadPriority;
		if (!assetLoadPriority.m_HaveInitialize)
		{
			MJLog.LogError("AssetLoadPriority尚未初始化。{0}获取不到优先级", key, ELogModule.Asset);
			return LoadPriority.Mid;
		}
		if (assetLoadPriority.m_Key2Priority.TryGetValue(key, out var value))
		{
			return (LoadPriority)value;
		}
		return LoadPriority.Mid;
	}

	public static LoadPriority GetDynamicObjectLoadPriority(string key, float distance)
	{
		return GetDynamicObjectLoadPriority(GetPriority(key), distance);
	}

	public static LoadPriority GetDynamicObjectLoadPriority(LoadPriority loadPriority, float distance)
	{
		if (distance < (float)TDGameTable.QueryInt(ConstType.WORLD_AOI_OBJECT_HIGH_LOAD_PRIORITY_DISTANCE))
		{
			loadPriority += 2;
		}
		if (loadPriority > LoadPriority.Super)
		{
			loadPriority = LoadPriority.Super;
		}
		return loadPriority;
	}

	public static LoadPriority GetDynamicObjectLoadPrioritySqr(string key, float sqrDistance)
	{
		return GetDynamicObjectLoadPrioritySqr(GetPriority(key), sqrDistance);
	}

	public static LoadPriority GetDynamicObjectLoadPrioritySqr(LoadPriority loadPriority, float sqrDistance)
	{
		if (sqrDistance >= 0f)
		{
			int num = TDGameTable.QueryInt(ConstType.WORLD_AOI_OBJECT_HIGH_LOAD_PRIORITY_DISTANCE);
			if (sqrDistance < (float)(num * num))
			{
				loadPriority += 2;
			}
		}
		if (loadPriority > LoadPriority.Super)
		{
			loadPriority = LoadPriority.Super;
		}
		return loadPriority;
	}

	public void Initialize()
	{
		foreach (KeyValuePair<int, TDAssetLoadPriority> item in TDBaseTable<TDAssetLoadPriorityTable, TDAssetLoadPriority, int>.GetInstance())
		{
			TDAssetLoadPriority value = item.Value;
			if (m_Key2Priority.ContainsKey(value.key))
			{
				MJLog.LogError("AssetLoadPriority表中存在重复的key：{0}", value.key, ELogModule.Asset);
			}
			else
			{
				m_Key2Priority.Add(value.key, value.priority);
			}
		}
		m_HaveInitialize = true;
	}

	public void ClearData()
	{
		m_Key2Priority.Clear();
		m_HaveInitialize = false;
	}
}
