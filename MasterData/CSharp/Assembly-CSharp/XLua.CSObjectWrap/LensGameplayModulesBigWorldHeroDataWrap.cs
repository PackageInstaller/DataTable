using System;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldHeroDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Lens.Gameplay.Modules.BigWorld.HeroData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 19, 22, 6);
		Utils.RegisterFunc(L, -3, "SetPetEntity", _m_SetPetEntity);
		Utils.RegisterFunc(L, -3, "SetEntity", _m_SetEntity);
		Utils.RegisterFunc(L, -3, "SetMountPetEntity", _m_SetMountPetEntity);
		Utils.RegisterFunc(L, -3, "SetChampionData", _m_SetChampionData);
		Utils.RegisterFunc(L, -3, "SetHeroConfig", _m_SetHeroConfig);
		Utils.RegisterFunc(L, -3, "SetStar", _m_SetStar);
		Utils.RegisterFunc(L, -3, "SetAvatarData", _m_SetAvatarData);
		Utils.RegisterFunc(L, -3, "SetAvatarController", _m_SetAvatarController);
		Utils.RegisterFunc(L, -3, "SetGuid", _m_SetGuid);
		Utils.RegisterFunc(L, -3, "SetPlayerIndex", _m_SetPlayerIndex);
		Utils.RegisterFunc(L, -3, "SetLeaveBehaviorPath", _m_SetLeaveBehaviorPath);
		Utils.RegisterFunc(L, -3, "SetUnderControlWarningState", _m_SetUnderControlWarningState);
		Utils.RegisterFunc(L, -3, "SetHasAppeared", _m_SetHasAppeared);
		Utils.RegisterFunc(L, -3, "SetSwitchEffectId", _m_SetSwitchEffectId);
		Utils.RegisterFunc(L, -3, "SetIsInSwitch", _m_SetIsInSwitch);
		Utils.RegisterFunc(L, -3, "SetIsAIControl", _m_SetIsAIControl);
		Utils.RegisterFunc(L, -3, "CheckMask", _m_CheckMask);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "OnReborn", _m_OnReborn);
		Utils.RegisterFunc(L, -2, "championData", _g_get_championData);
		Utils.RegisterFunc(L, -2, "avatarData", _g_get_avatarData);
		Utils.RegisterFunc(L, -2, "avatarController", _g_get_avatarController);
		Utils.RegisterFunc(L, -2, "isAvatorEntity", _g_get_isAvatorEntity);
		Utils.RegisterFunc(L, -2, "heroConfig", _g_get_heroConfig);
		Utils.RegisterFunc(L, -2, "HasAppeared", _g_get_HasAppeared);
		Utils.RegisterFunc(L, -2, "guid", _g_get_guid);
		Utils.RegisterFunc(L, -2, "playerIndex", _g_get_playerIndex);
		Utils.RegisterFunc(L, -2, "star", _g_get_star);
		Utils.RegisterFunc(L, -2, "petEntity", _g_get_petEntity);
		Utils.RegisterFunc(L, -2, "mountPetEntity", _g_get_mountPetEntity);
		Utils.RegisterFunc(L, -2, "leaveBehaviorPath", _g_get_leaveBehaviorPath);
		Utils.RegisterFunc(L, -2, "IsUnderControlWarning", _g_get_IsUnderControlWarning);
		Utils.RegisterFunc(L, -2, "catchProperty", _g_get_catchProperty);
		Utils.RegisterFunc(L, -2, "interactProperty", _g_get_interactProperty);
		Utils.RegisterFunc(L, -2, "SwitchEffectId", _g_get_SwitchEffectId);
		Utils.RegisterFunc(L, -2, "IsInSwitch", _g_get_IsInSwitch);
		Utils.RegisterFunc(L, -2, "IsAIControl", _g_get_IsAIControl);
		Utils.RegisterFunc(L, -2, "isPhotoHero", _g_get_isPhotoHero);
		Utils.RegisterFunc(L, -2, "IsInTimelineBehavior", _g_get_IsInTimelineBehavior);
		Utils.RegisterFunc(L, -2, "PlayerUUID", _g_get_PlayerUUID);
		Utils.RegisterFunc(L, -2, "hidePet", _g_get_hidePet);
		Utils.RegisterFunc(L, -1, "avatarData", _s_set_avatarData);
		Utils.RegisterFunc(L, -1, "avatarController", _s_set_avatarController);
		Utils.RegisterFunc(L, -1, "isPhotoHero", _s_set_isPhotoHero);
		Utils.RegisterFunc(L, -1, "IsInTimelineBehavior", _s_set_IsInTimelineBehavior);
		Utils.RegisterFunc(L, -1, "PlayerUUID", _s_set_PlayerUUID);
		Utils.RegisterFunc(L, -1, "hidePet", _s_set_hidePet);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 1)
			{
				Lens.Gameplay.Modules.BigWorld.HeroData o = new Lens.Gameplay.Modules.BigWorld.HeroData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.HeroData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPetEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle petEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			heroData.SetPetEntity(petEntity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			heroData.SetEntity(entity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMountPetEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle mountPetEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			heroData.SetMountPetEntity(mountPetEntity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetChampionData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			InjectData.ChampionFormationData championData = (InjectData.ChampionFormationData)objectTranslator.GetObject(L, 2, typeof(InjectData.ChampionFormationData));
			heroData.SetChampionData(championData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHeroConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TDHero v);
			heroData.SetHeroConfig(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStar(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int star = LuaRef.xlua_tointeger(L, 2);
			heroData.SetStar(star);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAvatarData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			AvatarData avatarData = (AvatarData)objectTranslator.GetObject(L, 2, typeof(AvatarData));
			heroData.SetAvatarData(avatarData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAvatarController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			AvatarController avatarController = (AvatarController)objectTranslator.GetObject(L, 2, typeof(AvatarController));
			heroData.SetAvatarController(avatarController);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGuid(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int guid = LuaRef.xlua_tointeger(L, 2);
			heroData.SetGuid(guid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerIndex(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int playerIndex = LuaRef.xlua_tointeger(L, 2);
			heroData.SetPlayerIndex(playerIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLeaveBehaviorPath(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string leaveBehaviorPath = Lua.lua_tostring(L, 2);
			heroData.SetLeaveBehaviorPath(leaveBehaviorPath);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUnderControlWarningState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUnderControlWarningType v);
			bool isAdd = LuaRef.lua_toboolean(L, 3);
			heroData.SetUnderControlWarningState(v, isAdd);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHasAppeared(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool hasAppeared = LuaRef.lua_toboolean(L, 2);
			heroData.SetHasAppeared(hasAppeared);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSwitchEffectId(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int switchEffectId = LuaRef.xlua_tointeger(L, 2);
			heroData.SetSwitchEffectId(switchEffectId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsInSwitch(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isInSwitch = LuaRef.lua_toboolean(L, 2);
			heroData.SetIsInSwitch(isInSwitch);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsAIControl(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isAIControl = LuaRef.lua_toboolean(L, 2);
			heroData.SetIsAIControl(isAIControl);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			CollisionDefinitionData collisionData = (CollisionDefinitionData)objectTranslator.GetObject(L, 2, typeof(CollisionDefinitionData));
			objectTranslator.Get(L, 3, out ECollisionDefinitionType v);
			int passiveType = LuaRef.xlua_tointeger(L, 4);
			bool value = heroData.CheckMask(collisionData, v, passiveType);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReborn(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReborn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_championData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.championData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_avatarData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.avatarData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_avatarController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.avatarController);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isAvatorEntity(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, heroData.isAvatorEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.heroConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HasAppeared(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, heroData.HasAppeared);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_guid(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.guid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerIndex(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.playerIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_star(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.star);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.petEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountPetEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.mountPetEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_leaveBehaviorPath(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, heroData.leaveBehaviorPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsUnderControlWarning(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, heroData.IsUnderControlWarning);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_catchProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.catchProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_interactProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.interactProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SwitchEffectId(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.SwitchEffectId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsInSwitch(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, heroData.IsInSwitch);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsAIControl(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, heroData.IsAIControl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPhotoHero(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, heroData.isPhotoHero);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsInTimelineBehavior(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, heroData.IsInTimelineBehavior);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PlayerUUID(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, heroData.PlayerUUID);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hidePet(IntPtr L)
	{
		try
		{
			Lens.Gameplay.Modules.BigWorld.HeroData heroData = (Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, heroData.hidePet);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_avatarData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1)).avatarData = (AvatarData)objectTranslator.GetObject(L, 2, typeof(AvatarData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_avatarController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.Modules.BigWorld.HeroData)objectTranslator.FastGetCSObj(L, 1)).avatarController = (AvatarController)objectTranslator.GetObject(L, 2, typeof(AvatarController));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isPhotoHero(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isPhotoHero = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsInTimelineBehavior(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInTimelineBehavior = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_PlayerUUID(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PlayerUUID = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hidePet(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.Modules.BigWorld.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hidePet = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
