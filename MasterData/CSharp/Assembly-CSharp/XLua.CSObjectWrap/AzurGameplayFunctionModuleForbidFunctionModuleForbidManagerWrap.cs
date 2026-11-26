using System;
using Azur.Gameplay.FunctionModuleForbid;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayFunctionModuleForbidFunctionModuleForbidManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(FunctionModuleForbidManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 1, 0);
		Utils.RegisterFunc(L, -3, "TryGetForbidReason", _m_TryGetForbidReason);
		Utils.RegisterFunc(L, -3, "TryRegisterForbidReason", _m_TryRegisterForbidReason);
		Utils.RegisterFunc(L, -3, "UnRegisterForbidReason", _m_UnRegisterForbidReason);
		Utils.RegisterFunc(L, -3, "Forbid", _m_Forbid);
		Utils.RegisterFunc(L, -3, "EndForbid", _m_EndForbid);
		Utils.RegisterFunc(L, -3, "CheckIsFunctionModuleForbid", _m_CheckIsFunctionModuleForbid);
		Utils.RegisterFunc(L, -2, "reasonBuilder", _g_get_reasonBuilder);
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
				FunctionModuleForbidManager o = new FunctionModuleForbidManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.FunctionModuleForbid.FunctionModuleForbidManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetForbidReason(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FunctionModuleForbidManager functionModuleForbidManager = (FunctionModuleForbidManager)objectTranslator.FastGetCSObj(L, 1);
			bool isCustomReason = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out EForbidReasonType v);
			bool value = functionModuleForbidManager.TryGetForbidReason(customReasonType: Lua.lua_tostring(L, 4), isCustomReason: isCustomReason, reasonType: v, reason: out var reason);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, reason);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryRegisterForbidReason(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FunctionModuleForbidManager functionModuleForbidManager = (FunctionModuleForbidManager)objectTranslator.FastGetCSObj(L, 1);
			ForbidReason reason = (ForbidReason)objectTranslator.GetObject(L, 2, typeof(ForbidReason));
			bool value = functionModuleForbidManager.TryRegisterForbidReason(reason);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterForbidReason(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FunctionModuleForbidManager functionModuleForbidManager = (FunctionModuleForbidManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EForbidReasonType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EForbidReasonType v);
				functionModuleForbidManager.UnRegisterForbidReason(v);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string customReason = Lua.lua_tostring(L, 2);
				functionModuleForbidManager.UnRegisterForbidReason(customReason);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.FunctionModuleForbid.FunctionModuleForbidManager.UnRegisterForbidReason!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Forbid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FunctionModuleForbidManager functionModuleForbidManager = (FunctionModuleForbidManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EForbidModuleType>(L, 2) && objectTranslator.Assignable<EForbidReasonType>(L, 3))
			{
				objectTranslator.Get(L, 2, out EForbidModuleType val);
				objectTranslator.Get(L, 3, out EForbidReasonType v);
				functionModuleForbidManager.Forbid(val, v);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EForbidModuleType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EForbidModuleType val2);
				functionModuleForbidManager.Forbid(val2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EForbidModuleType>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				objectTranslator.Get(L, 2, out EForbidModuleType val3);
				string customReason = Lua.lua_tostring(L, 3);
				functionModuleForbidManager.Forbid(val3, customReason);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.FunctionModuleForbid.FunctionModuleForbidManager.Forbid!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EndForbid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FunctionModuleForbidManager functionModuleForbidManager = (FunctionModuleForbidManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EForbidModuleType>(L, 2) && objectTranslator.Assignable<EForbidReasonType>(L, 3))
			{
				objectTranslator.Get(L, 2, out EForbidModuleType val);
				objectTranslator.Get(L, 3, out EForbidReasonType v);
				functionModuleForbidManager.EndForbid(val, v);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EForbidModuleType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EForbidModuleType val2);
				functionModuleForbidManager.EndForbid(val2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EForbidModuleType>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				objectTranslator.Get(L, 2, out EForbidModuleType val3);
				string customReason = Lua.lua_tostring(L, 3);
				functionModuleForbidManager.EndForbid(val3, customReason);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.FunctionModuleForbid.FunctionModuleForbidManager.EndForbid!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsFunctionModuleForbid(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FunctionModuleForbidManager functionModuleForbidManager = (FunctionModuleForbidManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EForbidModuleType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out EForbidModuleType val);
				bool isRefuseReq = LuaRef.lua_toboolean(L, 3);
				bool value = functionModuleForbidManager.CheckIsFunctionModuleForbid(val, isRefuseReq);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EForbidModuleType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EForbidModuleType val2);
				bool value2 = functionModuleForbidManager.CheckIsFunctionModuleForbid(val2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.FunctionModuleForbid.FunctionModuleForbidManager.CheckIsFunctionModuleForbid!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_reasonBuilder(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FunctionModuleForbidManager functionModuleForbidManager = (FunctionModuleForbidManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, functionModuleForbidManager.reasonBuilder);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
