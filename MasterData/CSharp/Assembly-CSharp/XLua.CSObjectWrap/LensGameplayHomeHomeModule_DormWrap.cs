using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI.Home;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayHomeHomeModule_DormWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeModule_Dorm);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 8, 3, 1);
		Utils.RegisterFunc(L, -3, "RequestEnterHomeDorm", _m_RequestEnterHomeDorm);
		Utils.RegisterFunc(L, -3, "GetLoadCount", _m_GetLoadCount);
		Utils.RegisterFunc(L, -3, "CheckHeroIsStrollingInHome", _m_CheckHeroIsStrollingInHome);
		Utils.RegisterFunc(L, -3, "OnRefreshAllNPCEntity", _m_OnRefreshAllNPCEntity);
		Utils.RegisterFunc(L, -3, "OnExitDorm", _m_OnExitDorm);
		Utils.RegisterFunc(L, -3, "OnEventMessageBuildSync", _m_OnEventMessageBuildSync);
		Utils.RegisterFunc(L, -3, "CheckRemoveInDormCharacter", _m_CheckRemoveInDormCharacter);
		Utils.RegisterFunc(L, -3, "GetAllInDormHeroGuidSet", _m_GetAllInDormHeroGuidSet);
		Utils.RegisterFunc(L, -2, "HomeStrollRoleDic", _g_get_HomeStrollRoleDic);
		Utils.RegisterFunc(L, -2, "taskNpcSpawnerIdSet", _g_get_taskNpcSpawnerIdSet);
		Utils.RegisterFunc(L, -2, "IsEnterHomeFromDorm", _g_get_IsEnterHomeFromDorm);
		Utils.RegisterFunc(L, -1, "IsEnterHomeFromDorm", _s_set_IsEnterHomeFromDorm);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterObject(L, translator, -4, "HOME_DORM_VISIT_HERO_WORLD_INTERACT_CONFIG_ID", 117);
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
				HomeModule_Dorm o = new HomeModule_Dorm();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Dorm constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestEnterHomeDorm(IntPtr L)
	{
		try
		{
			HomeModule_Dorm homeModule_Dorm = (HomeModule_Dorm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint buildGuid = LuaRef.xlua_touint(L, 2);
			ulong heroId = LuaRef.lua_touint64(L, 3);
			bool isInHomeDorm = LuaRef.lua_toboolean(L, 4);
			homeModule_Dorm.RequestEnterHomeDorm(buildGuid, heroId, isInHomeDorm);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLoadCount(IntPtr L)
	{
		try
		{
			int loadCount = ((HomeModule_Dorm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLoadCount();
			LuaRef.xlua_pushinteger(L, loadCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckHeroIsStrollingInHome(IntPtr L)
	{
		try
		{
			HomeModule_Dorm homeModule_Dorm = (HomeModule_Dorm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong heroGuid = LuaRef.lua_touint64(L, 2);
				bool value = homeModule_Dorm.CheckHeroIsStrollingInHome(heroGuid);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int roleId = LuaRef.xlua_tointeger(L, 2);
				bool value2 = homeModule_Dorm.CheckHeroIsStrollingInHome(roleId);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Dorm.CheckHeroIsStrollingInHome!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnRefreshAllNPCEntity(IntPtr L)
	{
		try
		{
			((HomeModule_Dorm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnRefreshAllNPCEntity();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnExitDorm(IntPtr L)
	{
		try
		{
			((HomeModule_Dorm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnExitDorm();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEventMessageBuildSync(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Dorm homeModule_Dorm = (HomeModule_Dorm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EHomeStoreEvent v);
			VarList varList = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
			homeModule_Dorm.OnEventMessageBuildSync(v, varList);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckRemoveInDormCharacter(IntPtr L)
	{
		try
		{
			((HomeModule_Dorm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CheckRemoveInDormCharacter();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllInDormHeroGuidSet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HashSet<ulong> allInDormHeroGuidSet = ((HomeModule_Dorm)objectTranslator.FastGetCSObj(L, 1)).GetAllInDormHeroGuidSet();
			objectTranslator.Push(L, allInDormHeroGuidSet);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HomeStrollRoleDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Dorm homeModule_Dorm = (HomeModule_Dorm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeModule_Dorm.HomeStrollRoleDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_taskNpcSpawnerIdSet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Dorm homeModule_Dorm = (HomeModule_Dorm)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, homeModule_Dorm.taskNpcSpawnerIdSet);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsEnterHomeFromDorm(IntPtr L)
	{
		try
		{
			HomeModule_Dorm homeModule_Dorm = (HomeModule_Dorm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, homeModule_Dorm.IsEnterHomeFromDorm);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsEnterHomeFromDorm(IntPtr L)
	{
		try
		{
			((HomeModule_Dorm)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsEnterHomeFromDorm = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
