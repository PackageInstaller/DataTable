using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldEventListHandler_2_LensGameplayModulesBigWorldEFsmStateTypeLensGameplayModulesBigWorldEFsmStateType_Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(EventListHandler<EFsmStateType, EFsmStateType>);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 4, 1, 0);
		Utils.RegisterFunc(L, -3, "Add", _m_Add);
		Utils.RegisterFunc(L, -3, "Remove", _m_Remove);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "Invoke", _m_Invoke);
		Utils.RegisterFunc(L, -2, "count", _g_get_count);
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
				EventListHandler<EFsmStateType, EFsmStateType> o = new EventListHandler<EFsmStateType, EFsmStateType>();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EventListHandler<Lens.Gameplay.Modules.BigWorld.EFsmStateType, Lens.Gameplay.Modules.BigWorld.EFsmStateType> constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Add(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventListHandler<EFsmStateType, EFsmStateType> eventListHandler = (EventListHandler<EFsmStateType, EFsmStateType>)objectTranslator.FastGetCSObj(L, 1);
			Action<EFsmStateType, EFsmStateType> item = objectTranslator.GetDelegate<Action<EFsmStateType, EFsmStateType>>(L, 2);
			eventListHandler.Add(item);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Remove(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventListHandler<EFsmStateType, EFsmStateType> eventListHandler = (EventListHandler<EFsmStateType, EFsmStateType>)objectTranslator.FastGetCSObj(L, 1);
			Action<EFsmStateType, EFsmStateType> item = objectTranslator.GetDelegate<Action<EFsmStateType, EFsmStateType>>(L, 2);
			eventListHandler.Remove(item);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((EventListHandler<EFsmStateType, EFsmStateType>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Invoke(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventListHandler<EFsmStateType, EFsmStateType> eventListHandler = (EventListHandler<EFsmStateType, EFsmStateType>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFsmStateType val);
			objectTranslator.Get(L, 3, out EFsmStateType val2);
			eventListHandler.Invoke(val, val2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_count(IntPtr L)
	{
		try
		{
			EventListHandler<EFsmStateType, EFsmStateType> eventListHandler = (EventListHandler<EFsmStateType, EFsmStateType>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, eventListHandler.count);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
