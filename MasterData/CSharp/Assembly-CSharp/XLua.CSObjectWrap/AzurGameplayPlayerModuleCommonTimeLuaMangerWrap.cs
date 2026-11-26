using System;
using Azur.Gameplay.PlayerModule;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleCommonTimeLuaMangerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CommonTimeLuaManger);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "GetStartTime", _m_GetStartTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetEndTime", _m_GetEndTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsTimeLimitOnline", _m_IsTimeLimitOnline_xlua_st_);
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
				CommonTimeLuaManger o = new CommonTimeLuaManger();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.CommonTimeLuaManger constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStartTime_xlua_st_(IntPtr L)
	{
		try
		{
			ulong startTime = CommonTimeLuaManger.GetStartTime(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushuint64(L, startTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEndTime_xlua_st_(IntPtr L)
	{
		try
		{
			ulong endTime = CommonTimeLuaManger.GetEndTime(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushuint64(L, endTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTimeLimitOnline_xlua_st_(IntPtr L)
	{
		try
		{
			int timeId = LuaRef.xlua_tointeger(L, 1);
			double time = LuaRef.lua_tonumber(L, 2);
			bool value = CommonTimeLuaManger.IsTimeLimitOnline(timeId, time);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
