using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldNpcDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(NpcData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 4, 0);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "SetSpawnerId", _m_SetSpawnerId);
		Utils.RegisterFunc(L, -3, "GetModePath", _m_GetModePath);
		Utils.RegisterFunc(L, -3, "SetSpecialIdleAnim", _m_SetSpecialIdleAnim);
		Utils.RegisterFunc(L, -3, "SetReachedSTPPos", _m_SetReachedSTPPos);
		Utils.RegisterFunc(L, -2, "worldProperty", _g_get_worldProperty);
		Utils.RegisterFunc(L, -2, "spwanerData", _g_get_spwanerData);
		Utils.RegisterFunc(L, -2, "specialIdleAnim", _g_get_specialIdleAnim);
		Utils.RegisterFunc(L, -2, "hasReachedSTPPos", _g_get_hasReachedSTPPos);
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
				NpcData o = new NpcData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.NpcData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((NpcData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSpawnerId(IntPtr L)
	{
		try
		{
			NpcData npcData = (NpcData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int spawnerId = LuaRef.xlua_tointeger(L, 2);
			npcData.SetSpawnerId(spawnerId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetModePath(IntPtr L)
	{
		try
		{
			string modePath = ((NpcData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetModePath();
			Lua.lua_pushstring(L, modePath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSpecialIdleAnim(IntPtr L)
	{
		try
		{
			NpcData npcData = (NpcData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string specialIdleAnim = Lua.lua_tostring(L, 2);
			npcData.SetSpecialIdleAnim(specialIdleAnim);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetReachedSTPPos(IntPtr L)
	{
		try
		{
			NpcData npcData = (NpcData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool reachedSTPPos = LuaRef.lua_toboolean(L, 2);
			npcData.SetReachedSTPPos(reachedSTPPos);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_worldProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NpcData npcData = (NpcData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, npcData.worldProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_spwanerData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NpcData npcData = (NpcData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, npcData.spwanerData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_specialIdleAnim(IntPtr L)
	{
		try
		{
			NpcData npcData = (NpcData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, npcData.specialIdleAnim);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasReachedSTPPos(IntPtr L)
	{
		try
		{
			NpcData npcData = (NpcData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, npcData.hasReachedSTPPos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
