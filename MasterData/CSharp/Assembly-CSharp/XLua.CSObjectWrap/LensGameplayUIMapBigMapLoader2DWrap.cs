using System;
using Lens.Gameplay.UI.Map;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIMapBigMapLoader2DWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BigMapLoader2D);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 2, 2);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "InitCenterPosition", _m_InitCenterPosition);
		Utils.RegisterFunc(L, -3, "SetMapScale", _m_SetMapScale);
		Utils.RegisterFunc(L, -3, "InitMapPaint", _m_InitMapPaint);
		Utils.RegisterFunc(L, -3, "GetImage", _m_GetImage);
		Utils.RegisterFunc(L, -2, "loadRange", _g_get_loadRange);
		Utils.RegisterFunc(L, -2, "currentTile", _g_get_currentTile);
		Utils.RegisterFunc(L, -1, "loadRange", _s_set_loadRange);
		Utils.RegisterFunc(L, -1, "currentTile", _s_set_currentTile);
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
				BigMapLoader2D o = new BigMapLoader2D();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Map.BigMapLoader2D constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BigMapLoader2D bigMapLoader2D = (BigMapLoader2D)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			int loadRange = LuaRef.xlua_tointeger(L, 3);
			int areaId = LuaRef.xlua_tointeger(L, 4);
			objectTranslator.Get(L, 5, out Vector2 val2);
			bigMapLoader2D.Init(val, loadRange, areaId, val2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitCenterPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BigMapLoader2D bigMapLoader2D = (BigMapLoader2D)objectTranslator.FastGetCSObj(L, 1);
			Transform targetTrans = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			bigMapLoader2D.InitCenterPosition(targetTrans);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMapScale(IntPtr L)
	{
		try
		{
			BigMapLoader2D bigMapLoader2D = (BigMapLoader2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float mapScale = (float)LuaRef.lua_tonumber(L, 2);
			bigMapLoader2D.SetMapScale(mapScale);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitMapPaint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BigMapLoader2D bigMapLoader2D = (BigMapLoader2D)objectTranslator.FastGetCSObj(L, 1);
			GameObject go = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			objectTranslator.Get(L, 3, out Vector2Int v);
			objectTranslator.Get(L, 4, out Vector2 val);
			bigMapLoader2D.InitMapPaint(go, v, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetImage(IntPtr L)
	{
		try
		{
			BigMapLoader2D bigMapLoader2D = (BigMapLoader2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int x = LuaRef.xlua_tointeger(L, 2);
			int y = LuaRef.xlua_tointeger(L, 3);
			string image = bigMapLoader2D.GetImage(x, y);
			Lua.lua_pushstring(L, image);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_loadRange(IntPtr L)
	{
		try
		{
			BigMapLoader2D bigMapLoader2D = (BigMapLoader2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, bigMapLoader2D.loadRange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentTile(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BigMapLoader2D bigMapLoader2D = (BigMapLoader2D)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, bigMapLoader2D.currentTile);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_loadRange(IntPtr L)
	{
		try
		{
			((BigMapLoader2D)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).loadRange = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_currentTile(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BigMapLoader2D bigMapLoader2D = (BigMapLoader2D)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2Int v);
			bigMapLoader2D.currentTile = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
