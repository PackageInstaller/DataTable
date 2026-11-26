using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.World.Proxy;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayWorldProxyProxyManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ProxyManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 9, 7, 4);
		Utils.RegisterFunc(L, -3, "Create", _m_Create);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "DisposeCurProxy", _m_DisposeCurProxy);
		Utils.RegisterFunc(L, -3, "RequestTransfer", _m_RequestTransfer);
		Utils.RegisterFunc(L, -3, "CutWorld", _m_CutWorld);
		Utils.RegisterFunc(L, -3, "UpdateOnlineMode", _m_UpdateOnlineMode);
		Utils.RegisterFunc(L, -3, "ToSimulate", _m_ToSimulate);
		Utils.RegisterFunc(L, -3, "ClientTransferPlayer", _m_ClientTransferPlayer);
		Utils.RegisterFunc(L, -3, "TransferPlayer", _m_TransferPlayer);
		Utils.RegisterFunc(L, -2, "curWorldId", _g_get_curWorldId);
		Utils.RegisterFunc(L, -2, "curWorldType", _g_get_curWorldType);
		Utils.RegisterFunc(L, -2, "worldStarted", _g_get_worldStarted);
		Utils.RegisterFunc(L, -2, "curProxy", _g_get_curProxy);
		Utils.RegisterFunc(L, -2, "preWorldId", _g_get_preWorldId);
		Utils.RegisterFunc(L, -2, "cutWorldStartTime", _g_get_cutWorldStartTime);
		Utils.RegisterFunc(L, -2, "defaultSceneId", _g_get_defaultSceneId);
		Utils.RegisterFunc(L, -1, "curProxy", _s_set_curProxy);
		Utils.RegisterFunc(L, -1, "preWorldId", _s_set_preWorldId);
		Utils.RegisterFunc(L, -1, "cutWorldStartTime", _s_set_cutWorldStartTime);
		Utils.RegisterFunc(L, -1, "defaultSceneId", _s_set_defaultSceneId);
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
				ProxyManager o = new ProxyManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.Proxy.ProxyManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Create(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ProxyManager proxyManager = (ProxyManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<VarList>(L, 2))
			{
				VarList varList = (VarList)objectTranslator.GetObject(L, 2, typeof(VarList));
				proxyManager.Create(varList);
				return 0;
			}
			if (num == 1)
			{
				proxyManager.Create();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.Proxy.ProxyManager.Create!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ProxyManager proxyManager = (ProxyManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<VarList>(L, 2))
			{
				VarList varList = (VarList)objectTranslator.GetObject(L, 2, typeof(VarList));
				proxyManager.Dispose(varList);
				return 0;
			}
			if (num == 1)
			{
				proxyManager.Dispose();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.Proxy.ProxyManager.Dispose!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisposeCurProxy(IntPtr L)
	{
		try
		{
			ProxyManager proxyManager = (ProxyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int nextCityId = LuaRef.xlua_tointeger(L, 2);
				proxyManager.DisposeCurProxy(nextCityId);
				return 0;
			}
			if (num == 1)
			{
				proxyManager.DisposeCurProxy();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.Proxy.ProxyManager.DisposeCurProxy!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestTransfer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ProxyManager proxyManager = (ProxyManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<ETranslateLoadingType>(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				int nextWorldId = LuaRef.xlua_tointeger(L, 2);
				int pointId = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out ETranslateLoadingType val);
				bool isStuck = LuaRef.lua_toboolean(L, 5);
				proxyManager.RequestTransfer(nextWorldId, pointId, val, isStuck);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<ETranslateLoadingType>(L, 4))
			{
				int nextWorldId2 = LuaRef.xlua_tointeger(L, 2);
				int pointId2 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out ETranslateLoadingType val2);
				proxyManager.RequestTransfer(nextWorldId2, pointId2, val2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int nextWorldId3 = LuaRef.xlua_tointeger(L, 2);
				int pointId3 = LuaRef.xlua_tointeger(L, 3);
				proxyManager.RequestTransfer(nextWorldId3, pointId3);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int nextWorldId4 = LuaRef.xlua_tointeger(L, 2);
				proxyManager.RequestTransfer(nextWorldId4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.Proxy.ProxyManager.RequestTransfer!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CutWorld(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ProxyManager proxyManager = (ProxyManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<ETranslateLoadingType>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				int nextWorldId = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out ETranslateLoadingType val);
				bool isReloadScene = LuaRef.lua_toboolean(L, 4);
				proxyManager.CutWorld(nextWorldId, val, isReloadScene);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<ETranslateLoadingType>(L, 3))
			{
				int nextWorldId2 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out ETranslateLoadingType val2);
				proxyManager.CutWorld(nextWorldId2, val2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int nextWorldId3 = LuaRef.xlua_tointeger(L, 2);
				proxyManager.CutWorld(nextWorldId3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.World.Proxy.ProxyManager.CutWorld!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateOnlineMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ProxyManager proxyManager = (ProxyManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out SceneMode v);
			proxyManager.UpdateOnlineMode(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToSimulate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ProxyManager proxyManager = (ProxyManager)objectTranslator.FastGetCSObj(L, 1);
			int nextWorldId = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out ESimulateType v);
			proxyManager.ToSimulate(nextWorldId, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClientTransferPlayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ProxyManager proxyManager = (ProxyManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Vector3 val2);
			objectTranslator.Get(L, 4, out ETranslateLoadingType val3);
			proxyManager.ClientTransferPlayer(val, val2, val3);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TransferPlayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ProxyManager proxyManager = (ProxyManager)objectTranslator.FastGetCSObj(L, 1);
			WorldMapNotify data = (WorldMapNotify)objectTranslator.GetObject(L, 2, typeof(WorldMapNotify));
			proxyManager.TransferPlayer(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_curWorldId(IntPtr L)
	{
		try
		{
			ProxyManager proxyManager = (ProxyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, proxyManager.curWorldId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_curWorldType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ProxyManager proxyManager = (ProxyManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAzurGameplayWorldProxyEWorldType(L, proxyManager.curWorldType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_worldStarted(IntPtr L)
	{
		try
		{
			ProxyManager proxyManager = (ProxyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, proxyManager.worldStarted);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_curProxy(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ProxyManager proxyManager = (ProxyManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, proxyManager.curProxy);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_preWorldId(IntPtr L)
	{
		try
		{
			ProxyManager proxyManager = (ProxyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, proxyManager.preWorldId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cutWorldStartTime(IntPtr L)
	{
		try
		{
			ProxyManager proxyManager = (ProxyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, proxyManager.cutWorldStartTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultSceneId(IntPtr L)
	{
		try
		{
			ProxyManager proxyManager = (ProxyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, proxyManager.defaultSceneId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_curProxy(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((ProxyManager)objectTranslator.FastGetCSObj(L, 1)).curProxy = (SceneProxy)objectTranslator.GetObject(L, 2, typeof(SceneProxy));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_preWorldId(IntPtr L)
	{
		try
		{
			((ProxyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).preWorldId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cutWorldStartTime(IntPtr L)
	{
		try
		{
			((ProxyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).cutWorldStartTime = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_defaultSceneId(IntPtr L)
	{
		try
		{
			((ProxyManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).defaultSceneId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
