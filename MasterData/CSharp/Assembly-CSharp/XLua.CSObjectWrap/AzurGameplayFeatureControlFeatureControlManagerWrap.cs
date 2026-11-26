using System;
using System.Collections.Generic;
using Azur.Gameplay.FeatureControl;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayFeatureControlFeatureControlManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(FeatureControlManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 4, 0, 0);
		Utils.RegisterFunc(L, -3, "InsetDisableFeatureId", _m_InsetDisableFeatureId);
		Utils.RegisterFunc(L, -3, "RemoveDisableFeatureId", _m_RemoveDisableFeatureId);
		Utils.RegisterFunc(L, -3, "GetDisableAllCount", _m_GetDisableAllCount);
		Utils.RegisterFunc(L, -3, "CheckFunctionDisable", _m_CheckFunctionDisable);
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
				FeatureControlManager o = new FeatureControlManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.FeatureControl.FeatureControlManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InsetDisableFeatureId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FeatureControlManager featureControlManager = (FeatureControlManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out FeatureControlTarget v);
			IList<int> systemIds = (IList<int>)objectTranslator.GetObject(L, 3, typeof(IList<int>));
			featureControlManager.InsetDisableFeatureId(v, systemIds);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveDisableFeatureId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FeatureControlManager featureControlManager = (FeatureControlManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<FeatureControlTarget>(L, 2) && objectTranslator.Assignable<IList<int>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out FeatureControlTarget v);
				IList<int> systemIds = (IList<int>)objectTranslator.GetObject(L, 3, typeof(IList<int>));
				bool isAll = LuaRef.lua_toboolean(L, 4);
				featureControlManager.RemoveDisableFeatureId(v, systemIds, isAll);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<FeatureControlTarget>(L, 2) && objectTranslator.Assignable<IList<int>>(L, 3))
			{
				objectTranslator.Get(L, 2, out FeatureControlTarget v2);
				IList<int> systemIds2 = (IList<int>)objectTranslator.GetObject(L, 3, typeof(IList<int>));
				featureControlManager.RemoveDisableFeatureId(v2, systemIds2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.FeatureControl.FeatureControlManager.RemoveDisableFeatureId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDisableAllCount(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FeatureControlManager featureControlManager = (FeatureControlManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<FeatureControlTarget>(L, 3))
			{
				int systemId = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out FeatureControlTarget v);
				int disableAllCount = featureControlManager.GetDisableAllCount(systemId, v);
				LuaRef.xlua_pushinteger(L, disableAllCount);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int systemId2 = LuaRef.xlua_tointeger(L, 2);
				int disableAllCount2 = featureControlManager.GetDisableAllCount(systemId2);
				LuaRef.xlua_pushinteger(L, disableAllCount2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.FeatureControl.FeatureControlManager.GetDisableAllCount!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckFunctionDisable(IntPtr L)
	{
		try
		{
			FeatureControlManager featureControlManager = (FeatureControlManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int systemId = LuaRef.xlua_tointeger(L, 2);
			bool value = featureControlManager.CheckFunctionDisable(systemId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
