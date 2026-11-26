using System;
using Gameplay.Modules.BigWorld.Core.Effect;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameplayModulesBigWorldCoreEffectEffectGlobalConfigDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(EffectGlobalConfigData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 0, 0);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -3, "SetEffectNumMaxPercent", _m_SetEffectNumMaxPercent);
		Utils.RegisterFunc(L, -3, "SetHeroEffectOpacity", _m_SetHeroEffectOpacity);
		Utils.RegisterFunc(L, -3, "SetPetEffectOpacity", _m_SetPetEffectOpacity);
		Utils.RegisterFunc(L, -3, "SetAllyEffectOpacity", _m_SetAllyEffectOpacity);
		Utils.RegisterFunc(L, -3, "SetEnemyEffectOpacity", _m_SetEnemyEffectOpacity);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 5, 0);
		Utils.RegisterFunc(L, -4, "AddForbid", _m_AddForbid_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveForbid", _m_RemoveForbid_xlua_st_);
		Utils.RegisterFunc(L, -2, "EffectMaxPercent", _g_get_EffectMaxPercent);
		Utils.RegisterFunc(L, -2, "HeroEffectOpacity", _g_get_HeroEffectOpacity);
		Utils.RegisterFunc(L, -2, "PetEffectOpacity", _g_get_PetEffectOpacity);
		Utils.RegisterFunc(L, -2, "AllyEffectOpacity", _g_get_AllyEffectOpacity);
		Utils.RegisterFunc(L, -2, "EnemyEffectOpacity", _g_get_EnemyEffectOpacity);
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
				EffectGlobalConfigData o = new EffectGlobalConfigData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Gameplay.Modules.BigWorld.Core.Effect.EffectGlobalConfigData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddForbid_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EEffectGlobalForbidReason v);
			EffectGlobalConfigData.AddForbid(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveForbid_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EEffectGlobalForbidReason v);
			EffectGlobalConfigData.RemoveForbid(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset(IntPtr L)
	{
		try
		{
			((EffectGlobalConfigData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEffectNumMaxPercent(IntPtr L)
	{
		try
		{
			EffectGlobalConfigData effectGlobalConfigData = (EffectGlobalConfigData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float effectNumMaxPercent = (float)LuaRef.lua_tonumber(L, 2);
			effectGlobalConfigData.SetEffectNumMaxPercent(effectNumMaxPercent);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHeroEffectOpacity(IntPtr L)
	{
		try
		{
			EffectGlobalConfigData effectGlobalConfigData = (EffectGlobalConfigData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float heroEffectOpacity = (float)LuaRef.lua_tonumber(L, 2);
			effectGlobalConfigData.SetHeroEffectOpacity(heroEffectOpacity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPetEffectOpacity(IntPtr L)
	{
		try
		{
			EffectGlobalConfigData effectGlobalConfigData = (EffectGlobalConfigData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float petEffectOpacity = (float)LuaRef.lua_tonumber(L, 2);
			effectGlobalConfigData.SetPetEffectOpacity(petEffectOpacity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAllyEffectOpacity(IntPtr L)
	{
		try
		{
			EffectGlobalConfigData effectGlobalConfigData = (EffectGlobalConfigData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float allyEffectOpacity = (float)LuaRef.lua_tonumber(L, 2);
			effectGlobalConfigData.SetAllyEffectOpacity(allyEffectOpacity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEnemyEffectOpacity(IntPtr L)
	{
		try
		{
			EffectGlobalConfigData effectGlobalConfigData = (EffectGlobalConfigData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float enemyEffectOpacity = (float)LuaRef.lua_tonumber(L, 2);
			effectGlobalConfigData.SetEnemyEffectOpacity(enemyEffectOpacity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EffectMaxPercent(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, EffectGlobalConfigData.EffectMaxPercent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HeroEffectOpacity(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, EffectGlobalConfigData.HeroEffectOpacity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PetEffectOpacity(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, EffectGlobalConfigData.PetEffectOpacity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AllyEffectOpacity(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, EffectGlobalConfigData.AllyEffectOpacity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EnemyEffectOpacity(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, EffectGlobalConfigData.EnemyEffectOpacity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
