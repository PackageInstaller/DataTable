using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModulePlayerUnitWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PlayerUnit);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 0, 0);
		Utils.RegisterFunc(L, -3, "WorldDispose", _m_WorldDispose);
		Utils.RegisterFunc(L, -3, "IsReadyForPlayLogic", _m_IsReadyForPlayLogic);
		Utils.RegisterFunc(L, -3, "AttachEvent", _m_AttachEvent);
		Utils.RegisterFunc(L, -3, "RemoveEvent", _m_RemoveEvent);
		Utils.RegisterFunc(L, -3, "TriggerEvent", _m_TriggerEvent);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Azur.Gameplay.PlayerModule.PlayerUnit does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WorldDispose(IntPtr L)
	{
		try
		{
			((PlayerUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).WorldDispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsReadyForPlayLogic(IntPtr L)
	{
		try
		{
			bool value = ((PlayerUnit)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsReadyForPlayLogic();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AttachEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnit playerUnit = (PlayerUnit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerInternalEvent v);
			PlayerInternalEvent hook = objectTranslator.GetDelegate<PlayerInternalEvent>(L, 3);
			bool value = playerUnit.AttachEvent(v, hook);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnit playerUnit = (PlayerUnit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerInternalEvent v);
			PlayerInternalEvent hook = objectTranslator.GetDelegate<PlayerInternalEvent>(L, 3);
			bool value = playerUnit.RemoveEvent(v, hook);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TriggerEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayerUnit playerUnit = (PlayerUnit)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EPlayerInternalEvent>(L, 2) && objectTranslator.Assignable<VarList>(L, 3))
			{
				objectTranslator.Get(L, 2, out EPlayerInternalEvent v);
				VarList valueList = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
				playerUnit.TriggerEvent(v, valueList);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EPlayerInternalEvent>(L, 2))
			{
				objectTranslator.Get(L, 2, out EPlayerInternalEvent v2);
				playerUnit.TriggerEvent(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.PlayerUnit.TriggerEvent!");
	}
}
