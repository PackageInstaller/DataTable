using System;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModulePlayerHelperWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlayerHelper);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 6, 0, 0);
		Utils.RegisterFunc(L, -4, "GetPetCreateDataByGuid", _m_GetPetCreateDataByGuid_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPetCreateDataByConfigId", _m_GetPetCreateDataByConfigId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetInternalData", _m_GetInternalData_xlua_st_);
		Utils.RegisterFunc(L, -4, "EncodePlayerId", _m_EncodePlayerId_xlua_st_);
		Utils.RegisterFunc(L, -4, "DecodeDisplayPlayerId", _m_DecodeDisplayPlayerId_xlua_st_);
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
				PlayerHelper o = new PlayerHelper();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerHelper constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetCreateDataByGuid_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ulong petGuid = LuaRef.lua_touint64(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Quaternion val2);
			EntityManager.CreatePetData petCreateDataByGuid = PlayerHelper.GetPetCreateDataByGuid(petGuid, val, val2);
			objectTranslator.Push(L, petCreateDataByGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetCreateDataByConfigId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int configId = LuaRef.xlua_tointeger(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Quaternion val2);
			EntityManager.CreatePetData petCreateDataByConfigId = PlayerHelper.GetPetCreateDataByConfigId(configId, val, val2);
			objectTranslator.Push(L, petCreateDataByConfigId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInternalData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerInternalData internalData = PlayerHelper.GetInternalData(LuaRef.lua_toint64(L, 1));
			objectTranslator.Push(L, internalData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EncodePlayerId_xlua_st_(IntPtr L)
	{
		try
		{
			uint globalZoneId = LuaRef.xlua_touint(L, 1);
			uint playerId = LuaRef.xlua_touint(L, 2);
			ulong n = PlayerHelper.EncodePlayerId(globalZoneId, playerId);
			LuaRef.lua_pushuint64(L, n);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DecodeDisplayPlayerId_xlua_st_(IntPtr L)
	{
		try
		{
			uint globalZoneId = LuaRef.xlua_touint(L, 1);
			ulong displayPlayerId = LuaRef.lua_touint64(L, 2);
			uint value = PlayerHelper.DecodeDisplayPlayerId(globalZoneId, displayPlayerId);
			LuaRef.xlua_pushuint(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
