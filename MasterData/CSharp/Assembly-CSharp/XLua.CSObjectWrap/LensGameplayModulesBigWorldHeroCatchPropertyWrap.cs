using System;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.TimelineExtensions.PetCatch;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldHeroCatchPropertyWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HeroCatchProperty);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 6, 3);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "SetCatchResultType", _m_SetCatchResultType);
		Utils.RegisterFunc(L, -3, "SetStartCatchFlag", _m_SetStartCatchFlag);
		Utils.RegisterFunc(L, -3, "SetCurCatchState", _m_SetCurCatchState);
		Utils.RegisterFunc(L, -3, "SetCurCatchTarget", _m_SetCurCatchTarget);
		Utils.RegisterFunc(L, -2, "objIndex", _g_get_objIndex);
		Utils.RegisterFunc(L, -2, "version", _g_get_version);
		Utils.RegisterFunc(L, -2, "heroCatchState", _g_get_heroCatchState);
		Utils.RegisterFunc(L, -2, "petCatchResultType", _g_get_petCatchResultType);
		Utils.RegisterFunc(L, -2, "curCatchMonster", _g_get_curCatchMonster);
		Utils.RegisterFunc(L, -2, "hasStartCatch", _g_get_hasStartCatch);
		Utils.RegisterFunc(L, -1, "objIndex", _s_set_objIndex);
		Utils.RegisterFunc(L, -1, "version", _s_set_version);
		Utils.RegisterFunc(L, -1, "hasStartCatch", _s_set_hasStartCatch);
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
				HeroCatchProperty o = new HeroCatchProperty();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.HeroCatchProperty constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((HeroCatchProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCatchResultType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroCatchProperty heroCatchProperty = (HeroCatchProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPetCatchResultType v);
			heroCatchProperty.SetCatchResultType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStartCatchFlag(IntPtr L)
	{
		try
		{
			HeroCatchProperty heroCatchProperty = (HeroCatchProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool startCatchFlag = LuaRef.lua_toboolean(L, 2);
			heroCatchProperty.SetStartCatchFlag(startCatchFlag);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCurCatchState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroCatchProperty heroCatchProperty = (HeroCatchProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HeroCatchState v);
			heroCatchProperty.SetCurCatchState(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCurCatchTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroCatchProperty heroCatchProperty = (HeroCatchProperty)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle curCatchTarget = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			heroCatchProperty.SetCurCatchTarget(curCatchTarget);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_objIndex(IntPtr L)
	{
		try
		{
			HeroCatchProperty heroCatchProperty = (HeroCatchProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, heroCatchProperty.objIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_version(IntPtr L)
	{
		try
		{
			HeroCatchProperty heroCatchProperty = (HeroCatchProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroCatchProperty.version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroCatchState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroCatchProperty heroCatchProperty = (HeroCatchProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroCatchProperty.heroCatchState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petCatchResultType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroCatchProperty heroCatchProperty = (HeroCatchProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroCatchProperty.petCatchResultType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_curCatchMonster(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroCatchProperty heroCatchProperty = (HeroCatchProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroCatchProperty.curCatchMonster);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasStartCatch(IntPtr L)
	{
		try
		{
			HeroCatchProperty heroCatchProperty = (HeroCatchProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, heroCatchProperty.hasStartCatch);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_objIndex(IntPtr L)
	{
		try
		{
			((HeroCatchProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).objIndex = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_version(IntPtr L)
	{
		try
		{
			((HeroCatchProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).version = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hasStartCatch(IntPtr L)
	{
		try
		{
			((HeroCatchProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasStartCatch = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
