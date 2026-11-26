using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldAttackAlertArgsWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AttackAlertArgs);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 3, 3);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "attackAlertType", _g_get_attackAlertType);
		Utils.RegisterFunc(L, -2, "entityId", _g_get_entityId);
		Utils.RegisterFunc(L, -2, "entity", _g_get_entity);
		Utils.RegisterFunc(L, -1, "attackAlertType", _s_set_attackAlertType);
		Utils.RegisterFunc(L, -1, "entityId", _s_set_entityId);
		Utils.RegisterFunc(L, -1, "entity", _s_set_entity);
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
				AttackAlertArgs o = new AttackAlertArgs();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AttackAlertArgs constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((AttackAlertArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attackAlertType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttackAlertArgs attackAlertArgs = (AttackAlertArgs)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, attackAlertArgs.attackAlertType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_entityId(IntPtr L)
	{
		try
		{
			AttackAlertArgs attackAlertArgs = (AttackAlertArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, attackAlertArgs.entityId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_entity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttackAlertArgs attackAlertArgs = (AttackAlertArgs)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, attackAlertArgs.entity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_attackAlertType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AttackAlertArgs attackAlertArgs = (AttackAlertArgs)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EAttackAlertType v);
			attackAlertArgs.attackAlertType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_entityId(IntPtr L)
	{
		try
		{
			((AttackAlertArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).entityId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_entity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AttackAlertArgs)objectTranslator.FastGetCSObj(L, 1)).entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
