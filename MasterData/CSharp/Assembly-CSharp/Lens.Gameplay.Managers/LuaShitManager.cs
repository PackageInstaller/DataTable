using System;
using System.Collections.Generic;
using Lens.Framework.Managers;
using XLua;

namespace Lens.Gameplay.Managers;

public class LuaShitManager
{
	private static Dictionary<string, LuaTable> m_glabalCls = new Dictionary<string, LuaTable>();

	public static LuaTable TimeUtil => GetTable("L_TimeUtil");

	public static LuaTable FlyMsgManager => GetTable("L_FlyMsgManager");

	public static LuaTable LoadingManager => GetTable("L_LoadingManager");

	public static LuaTable ShortCutManager => GetTable("L_ShortCutManager");

	public static LuaTable BattleDataManager => GetTable("L_BattleDataManager");

	public static LuaTable LuaConst => GetTable("L_Const");

	public static LuaTable PlayerManager => GetTable("L_PlayerManager");

	public static LuaTable MountManager => GetTable("L_MountManager");

	public static LuaTable FormationManager => GetTable("L_FormationManager");

	public static LuaTable PetManager => GetTable("L_PetManager");

	public static LuaTable SystemBreakManager => GetTable("L_SystemBreakManager");

	public static LuaTable SystemConst => GetTable("L_SystemConst");

	public static LuaTable GuideManager => GetTable("L_GuideManager");

	public static LuaTable ReddotManager => GetTable("L_ReddotManager");

	public static LuaTable GameStore => GetTable("L_GameStore");

	public static LuaTable SettingStore => GetTable("L_SettingStore");

	public static LuaTable ConditionManager => GetTable("L_ConditionManager");

	public static LuaTable TaskStore => GetTable("L_TaskStore");

	public static LuaTable PhotoManager => GetTable("L_PhotoManager");

	public static LuaTable L_GameUtil => GetTable("L_GameUtil");

	public static LuaTable L_HomeUtil => GetTable("L_HomeUtil");

	public static LuaTable L_PetStore => GetTable("L_PetStore");

	public static LuaTable L_BattleStore => GetTable("L_BattleStore");

	public static LuaTable L_HomeRanchStore => GetTable("L_HomeRanchStore");

	public static LuaTable L_StarHealingManager => GetTable("L_StarHealingManager");

	public static LuaTable L_ItemTplManager => GetTable("L_ItemTplManager");

	public static LuaTable L_MultiDungeonStore => GetTable("L_MultiDungeonStore");

	public static LuaTable L_PlayerStore => GetTable("L_PlayerStore");

	public static LuaTable L_GameTimer => GetTable("L_GameTimer");

	[Obsolete("请改用AzurWorld.JumpMgr")]
	public static LuaTable L_JumpMgr => GetTable("L_JumpMgr");

	public static LuaTable L_JumpBevTreeRunner => GetTable("L_JumpBevTreeRunner");

	public static LuaTable L_CatalogStore => GetTable("L_CatalogStore");

	public static LuaTable L_ChatStore => GetTable("L_ChatStore");

	public static LuaTable L_ReddotManager => GetTable("L_ReddotManager");

	public static LuaTable L_HomeManager => GetTable("L_HomeManager");

	public static LuaTable L_FriendStore => GetTable("L_FriendStore");

	public static LuaTable L_FriendManager => GetTable("L_FriendManager");

	public static LuaTable L_BattleManager => GetTable("L_BattleManager");

	[Obsolete("请改用HomeStore的ProductModule")]
	public static LuaTable L_ProductManager => GetTable("L_ProductManager");

	public static LuaTable L_ProductStore => GetTable("L_ProductStore");

	public static LuaTable L_SatietyStore => GetTable("L_SatietyStore");

	public static LuaTable L_PetDuelStore => GetTable("L_PetDuelStore");

	public static LuaTable L_HeroStore => GetTable("L_HeroStore");

	public static LuaTable L_AnnouncementStore => GetTable("L_AnnouncementStore");

	public static LuaTable L_MountStore => GetTable("L_MountStore");

	public static LuaTable L_WorldManager => GetTable("L_WorldManager");

	public static LuaTable L_PlayerDisplayStore => GetTable("L_PlayerDisplayStore");

	public static LuaTable L_ShopStore => GetTable("L_ShopStore");

	public static LuaTable L_HomeStore => GetTable("L_HomeStore");

	public static LuaTable L_WorldMapLvStore => GetTable("L_WorldMapLvStore");

	public static LuaTable L_GameEventStore => GetTable("L_GameEventStore");

	public static LuaTable L_HomeBuffManager => GetTable("L_HomeBuffManager");

	public static LuaTable L_TechnologyStore => GetTable("L_TechnologyStore");

	public static LuaTable L_FormationStore => GetTable("L_FormationStore");

	public static LuaTable L_HomeConst => GetTable("L_HomeConst");

	public static LuaTable L_HeroVoiceManager => GetTable("L_HeroVoiceManager");

	public static LuaTable L_RuneStore => GetTable("L_RuneStore");

	public static LuaTable L_Lang => GetTable("L_Lang");

	public static LuaTable GetTable(string key, bool isCreate = true)
	{
		if (!m_glabalCls.TryGetValue(key, out var value) & isCreate)
		{
			value = LuaManager.GetLuaEnv().Global.Get<LuaTable>(key);
			m_glabalCls.Add(key, value);
		}
		return value;
	}

	[Obsolete]
	public static LuaTable GetTpl(string tplName)
	{
		LuaTable luaTable = GetTable(tplName, isCreate: false);
		if (luaTable == null)
		{
			luaTable = GetTable("L_GameTpl").DoFunc<LuaTable>(tplName);
			m_glabalCls.Add(tplName, luaTable);
		}
		return luaTable;
	}
}
