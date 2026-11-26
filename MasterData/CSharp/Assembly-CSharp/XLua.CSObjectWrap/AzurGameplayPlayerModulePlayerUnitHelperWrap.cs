using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModulePlayerUnitHelperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlayerUnitHelper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 6, 0, 0);
		Utils.RegisterFunc(L, -4, "SetHeroEntityVisibleRender", _m_SetHeroEntityVisibleRender_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetHeroEntityVisible", _m_SetHeroEntityVisible_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetPetEntityVisible", _m_SetPetEntityVisible_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayerTeamIndex", _m_GetPlayerTeamIndex_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayerTeamHero", _m_GetPlayerTeamHero_xlua_st_);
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
				PlayerUnitHelper o = new PlayerUnitHelper();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitHelper constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHeroEntityVisibleRender_xlua_st_(IntPtr L)
	{
		try
		{
			PlayerUnitHelper.SetHeroEntityVisibleRender(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHeroEntityVisible_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<EEntityHideSource>(L, 2))
			{
				bool isShow = LuaRef.lua_toboolean(L, 1);
				objectTranslator.Get(L, 2, out EEntityHideSource v);
				PlayerUnitHelper.SetHeroEntityVisible(isShow, v);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				PlayerUnitHelper.SetHeroEntityVisible(LuaRef.lua_toboolean(L, 1));
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EEntityHideSource>(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 1);
				bool isShow2 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EEntityHideSource v2);
				PlayerUnitHelper.SetHeroEntityVisible(index, isShow2, v2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				int index2 = LuaRef.xlua_tointeger(L, 1);
				bool isShow3 = LuaRef.lua_toboolean(L, 2);
				PlayerUnitHelper.SetHeroEntityVisible(index2, isShow3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitHelper.SetHeroEntityVisible!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPetEntityVisible_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<EEntityHideSource>(L, 2))
			{
				bool isShow = LuaRef.lua_toboolean(L, 1);
				objectTranslator.Get(L, 2, out EEntityHideSource v);
				PlayerUnitHelper.SetPetEntityVisible(isShow, v);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				PlayerUnitHelper.SetPetEntityVisible(LuaRef.lua_toboolean(L, 1));
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EEntityHideSource>(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 1);
				bool isShow2 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EEntityHideSource v2);
				PlayerUnitHelper.SetPetEntityVisible(index, isShow2, v2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				int index2 = LuaRef.xlua_tointeger(L, 1);
				bool isShow3 = LuaRef.lua_toboolean(L, 2);
				PlayerUnitHelper.SetPetEntityVisible(index2, isShow3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnitHelper.SetPetEntityVisible!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerTeamIndex_xlua_st_(IntPtr L)
	{
		try
		{
			int playerTeamIndex = PlayerUnitHelper.GetPlayerTeamIndex();
			LuaRef.xlua_pushinteger(L, playerTeamIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerTeamHero_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<long> playerIdList = (List<long>)objectTranslator.GetObject(L, 1, typeof(List<long>));
			bool playerTeamHero = PlayerUnitHelper.GetPlayerTeamHero(ref playerIdList);
			LuaRef.lua_pushboolean(L, playerTeamHero);
			objectTranslator.Push(L, playerIdList);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
