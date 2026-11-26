using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldPlaythroughDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlaythroughData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 4, 0, 0);
		Utils.RegisterFunc(L, -3, "SetFsmPath", _m_SetFsmPath);
		Utils.RegisterFunc(L, -3, "GetFsmPathCount", _m_GetFsmPathCount);
		Utils.RegisterFunc(L, -3, "GetFsmPaths", _m_GetFsmPaths);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.EndObjectRegister(typeFromHandle, L, translator, __CSIndexer, null, null, null, null);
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
				PlaythroughData o = new PlaythroughData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlaythroughData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int __CSIndexer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<PlaythroughData>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				PlaythroughData playthroughData = (PlaythroughData)objectTranslator.FastGetCSObj(L, 1);
				int index = LuaRef.xlua_tointeger(L, 2);
				LuaRef.lua_pushboolean(L, value: true);
				Lua.lua_pushstring(L, playthroughData[index]);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		LuaRef.lua_pushboolean(L, value: false);
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFsmPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlaythroughData playthroughData = (PlaythroughData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string fsmPath = Lua.lua_tostring(L, 2);
				playthroughData.SetFsmPath(fsmPath);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<string>>(L, 2))
			{
				List<string> fsmPath2 = (List<string>)objectTranslator.GetObject(L, 2, typeof(List<string>));
				playthroughData.SetFsmPath(fsmPath2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlaythroughData.SetFsmPath!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFsmPathCount(IntPtr L)
	{
		try
		{
			int fsmPathCount = ((PlaythroughData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetFsmPathCount();
			LuaRef.xlua_pushinteger(L, fsmPathCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFsmPaths(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlaythroughData playthroughData = (PlaythroughData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<List<string>>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				List<string> result = (List<string>)objectTranslator.GetObject(L, 2, typeof(List<string>));
				bool isClear = LuaRef.lua_toboolean(L, 3);
				List<string> fsmPaths = playthroughData.GetFsmPaths(result, isClear);
				objectTranslator.Push(L, fsmPaths);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<List<string>>(L, 2))
			{
				List<string> result2 = (List<string>)objectTranslator.GetObject(L, 2, typeof(List<string>));
				List<string> fsmPaths2 = playthroughData.GetFsmPaths(result2);
				objectTranslator.Push(L, fsmPaths2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.PlaythroughData.GetFsmPaths!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((PlaythroughData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
