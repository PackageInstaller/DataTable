using System;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleMyPlayerUnitWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MyPlayerUnit);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 1, 0);
		Utils.RegisterFunc(L, -3, "Unregister3CEntityEvent", _m_Unregister3CEntityEvent);
		Utils.RegisterFunc(L, -3, "Register3CEntityEvent", _m_Register3CEntityEvent);
		Utils.RegisterFunc(L, -3, "DispatchEventL2C", _m_DispatchEventL2C);
		Utils.RegisterFunc(L, -2, "Probe", _g_get_Probe);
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
				MyPlayerUnit o = new MyPlayerUnit();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.MyPlayerUnit constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Unregister3CEntityEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerUnit myPlayerUnit = (MyPlayerUnit)objectTranslator.FastGetCSObj(L, 1);
			Action<EUIEventType, BaseEventArgs> func = objectTranslator.GetDelegate<Action<EUIEventType, BaseEventArgs>>(L, 2);
			bool value = myPlayerUnit.Unregister3CEntityEvent(func);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Register3CEntityEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerUnit myPlayerUnit = (MyPlayerUnit)objectTranslator.FastGetCSObj(L, 1);
			Action<EUIEventType, BaseEventArgs> func = objectTranslator.GetDelegate<Action<EUIEventType, BaseEventArgs>>(L, 2);
			bool value = myPlayerUnit.Register3CEntityEvent(func);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchEventL2C(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerUnit myPlayerUnit = (MyPlayerUnit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EL2CType val);
			BaseEventArgs args = (BaseEventArgs)objectTranslator.GetObject(L, 3, typeof(BaseEventArgs));
			bool value = myPlayerUnit.DispatchEventL2C(val, args);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Probe(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MyPlayerUnit myPlayerUnit = (MyPlayerUnit)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, myPlayerUnit.Probe);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
