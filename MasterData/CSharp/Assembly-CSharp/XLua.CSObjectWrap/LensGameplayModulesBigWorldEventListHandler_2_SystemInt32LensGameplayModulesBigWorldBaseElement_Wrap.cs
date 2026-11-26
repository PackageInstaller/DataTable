using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldEventListHandler_2_SystemInt32LensGameplayModulesBigWorldBaseElement_Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(EventListHandler<int, BaseElement>);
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
				EventListHandler<int, BaseElement> o = new EventListHandler<int, BaseElement>();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EventListHandler<int, Lens.Gameplay.Modules.BigWorld.BaseElement> constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Add(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventListHandler<int, BaseElement> eventListHandler = (EventListHandler<int, BaseElement>)objectTranslator.FastGetCSObj(L, 1);
			Action<int, BaseElement> item = objectTranslator.GetDelegate<Action<int, BaseElement>>(L, 2);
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
			EventListHandler<int, BaseElement> eventListHandler = (EventListHandler<int, BaseElement>)objectTranslator.FastGetCSObj(L, 1);
			Action<int, BaseElement> item = objectTranslator.GetDelegate<Action<int, BaseElement>>(L, 2);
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
			((EventListHandler<int, BaseElement>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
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
			EventListHandler<int, BaseElement> eventListHandler = (EventListHandler<int, BaseElement>)objectTranslator.FastGetCSObj(L, 1);
			int value = LuaRef.xlua_tointeger(L, 2);
			BaseElement parameter = (BaseElement)objectTranslator.GetObject(L, 3, typeof(BaseElement));
			eventListHandler.Invoke(value, parameter);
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
			EventListHandler<int, BaseElement> eventListHandler = (EventListHandler<int, BaseElement>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, eventListHandler.count);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
