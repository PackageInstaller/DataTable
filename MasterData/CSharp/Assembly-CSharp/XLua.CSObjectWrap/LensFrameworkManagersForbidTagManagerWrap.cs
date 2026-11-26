using System;
using Lens.Framework.Managers;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersForbidTagManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ForbidTagManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 0, 0);
		Utils.RegisterFunc(L, -3, "RegisterForbidTag", _m_RegisterForbidTag);
		Utils.RegisterFunc(L, -3, "UnRegisterForbidTag", _m_UnRegisterForbidTag);
		Utils.RegisterFunc(L, -3, "CheckForbidden", _m_CheckForbidden);
		Utils.RegisterFunc(L, -3, "GetForbidden", _m_GetForbidden);
		Utils.RegisterFunc(L, -3, "TriggerForbidden", _m_TriggerForbidden);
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
				ForbidTagManager o = new ForbidTagManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.ForbidTagManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterForbidTag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ForbidTagManager forbidTagManager = (ForbidTagManager)objectTranslator.FastGetCSObj(L, 1);
			ForbidTagManager.IForbidTagUnit forbidden = (ForbidTagManager.IForbidTagUnit)objectTranslator.GetObject(L, 2, typeof(ForbidTagManager.IForbidTagUnit));
			objectTranslator.Get(L, 3, out ForbidTagManager.EForbidTagType val);
			forbidTagManager.RegisterForbidTag(forbidden, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterForbidTag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ForbidTagManager forbidTagManager = (ForbidTagManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<ForbidTagManager.IForbidTagUnit>(L, 2) && objectTranslator.Assignable<ForbidTagManager.EForbidTagType>(L, 3))
			{
				ForbidTagManager.IForbidTagUnit forbidden = (ForbidTagManager.IForbidTagUnit)objectTranslator.GetObject(L, 2, typeof(ForbidTagManager.IForbidTagUnit));
				objectTranslator.Get(L, 3, out ForbidTagManager.EForbidTagType val);
				forbidTagManager.UnRegisterForbidTag(forbidden, val);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<ForbidTagManager.IForbidTagUnit>(L, 2))
			{
				ForbidTagManager.IForbidTagUnit forbidden2 = (ForbidTagManager.IForbidTagUnit)objectTranslator.GetObject(L, 2, typeof(ForbidTagManager.IForbidTagUnit));
				forbidTagManager.UnRegisterForbidTag(forbidden2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.ForbidTagManager.UnRegisterForbidTag!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckForbidden(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ForbidTagManager forbidTagManager = (ForbidTagManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<ForbidTagManager.EForbidType>(L, 2) && objectTranslator.Assignable<ForbidTagManager.EForbidTagType>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out ForbidTagManager.EForbidType val);
				objectTranslator.Get(L, 3, out ForbidTagManager.EForbidTagType val2);
				bool triggerCall = LuaRef.lua_toboolean(L, 4);
				bool value = forbidTagManager.CheckForbidden(val, val2, triggerCall);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<ForbidTagManager.EForbidType>(L, 2) && objectTranslator.Assignable<ForbidTagManager.EForbidTagType>(L, 3))
			{
				objectTranslator.Get(L, 2, out ForbidTagManager.EForbidType val3);
				objectTranslator.Get(L, 3, out ForbidTagManager.EForbidTagType val4);
				bool value2 = forbidTagManager.CheckForbidden(val3, val4);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.ForbidTagManager.CheckForbidden!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetForbidden(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ForbidTagManager forbidTagManager = (ForbidTagManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ForbidTagManager.EForbidType val);
			ForbidTagManager.IForbidTagUnit forbidden = forbidTagManager.GetForbidden(val);
			objectTranslator.PushAny(L, forbidden);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TriggerForbidden(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ForbidTagManager forbidTagManager = (ForbidTagManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ForbidTagManager.EForbidType val);
			objectTranslator.Get(L, 3, out ForbidTagManager.EForbidTagType val2);
			forbidTagManager.TriggerForbidden(val, val2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
