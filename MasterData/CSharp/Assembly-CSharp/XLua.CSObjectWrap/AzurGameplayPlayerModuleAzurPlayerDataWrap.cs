using System;
using Azur.Gameplay.PlayerModule;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleAzurPlayerDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AzurPlayerData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 7, 0);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "ResetUnitData", _m_ResetUnitData);
		Utils.RegisterFunc(L, -2, "playerId", _g_get_playerId);
		Utils.RegisterFunc(L, -2, "modeType", _g_get_modeType);
		Utils.RegisterFunc(L, -2, "isMainPlayer", _g_get_isMainPlayer);
		Utils.RegisterFunc(L, -2, "playerEntityId", _g_get_playerEntityId);
		Utils.RegisterFunc(L, -2, "playerEntity", _g_get_playerEntity);
		Utils.RegisterFunc(L, -2, "FightSetInfo", _g_get_FightSetInfo);
		Utils.RegisterFunc(L, -2, "mapData", _g_get_mapData);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Azur.Gameplay.PlayerModule.AzurPlayerData does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((AzurPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetUnitData(IntPtr L)
	{
		try
		{
			((AzurPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetUnitData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerId(IntPtr L)
	{
		try
		{
			AzurPlayerData azurPlayerData = (AzurPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, azurPlayerData.playerId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_modeType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurPlayerData azurPlayerData = (AzurPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, azurPlayerData.modeType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isMainPlayer(IntPtr L)
	{
		try
		{
			AzurPlayerData azurPlayerData = (AzurPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, azurPlayerData.isMainPlayer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerEntityId(IntPtr L)
	{
		try
		{
			AzurPlayerData azurPlayerData = (AzurPlayerData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, azurPlayerData.playerEntityId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurPlayerData azurPlayerData = (AzurPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, azurPlayerData.playerEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FightSetInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurPlayerData azurPlayerData = (AzurPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, azurPlayerData.FightSetInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mapData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AzurPlayerData azurPlayerData = (AzurPlayerData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, azurPlayerData.mapData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
