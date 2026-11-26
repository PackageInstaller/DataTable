using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldHeroHandlerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HeroHandler);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 3, 3);
		Utils.RegisterFunc(L, -3, "BoardHeroExitHandler", _m_BoardHeroExitHandler);
		Utils.RegisterFunc(L, -3, "AddOnHeroExitHandler", _m_AddOnHeroExitHandler);
		Utils.RegisterFunc(L, -3, "RemoveOnHeroExitHandler", _m_RemoveOnHeroExitHandler);
		Utils.RegisterFunc(L, -3, "AddOnHeroSwitchHandler", _m_AddOnHeroSwitchHandler);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "onHeroSwitchHandler", _g_get_onHeroSwitchHandler);
		Utils.RegisterFunc(L, -2, "onHeroRebornWithModleHandle", _g_get_onHeroRebornWithModleHandle);
		Utils.RegisterFunc(L, -2, "onStartPlayCaressAnimation", _g_get_onStartPlayCaressAnimation);
		Utils.RegisterFunc(L, -1, "onHeroSwitchHandler", _s_set_onHeroSwitchHandler);
		Utils.RegisterFunc(L, -1, "onHeroRebornWithModleHandle", _s_set_onHeroRebornWithModleHandle);
		Utils.RegisterFunc(L, -1, "onStartPlayCaressAnimation", _s_set_onStartPlayCaressAnimation);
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
				HeroHandler o = new HeroHandler();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.HeroHandler constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BoardHeroExitHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroHandler heroHandler = (HeroHandler)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle heroEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			heroHandler.BoardHeroExitHandler(heroEntity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOnHeroExitHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroHandler heroHandler = (HeroHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<EntityHandle> exitHandler = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
			heroHandler.AddOnHeroExitHandler(exitHandler);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveOnHeroExitHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroHandler heroHandler = (HeroHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<EntityHandle> exitHandle = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
			heroHandler.RemoveOnHeroExitHandler(exitHandle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOnHeroSwitchHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroHandler heroHandler = (HeroHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<bool, bool> isSwitchEnter = objectTranslator.GetDelegate<Action<bool, bool>>(L, 2);
			heroHandler.AddOnHeroSwitchHandler(isSwitchEnter);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((HeroHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onHeroSwitchHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroHandler heroHandler = (HeroHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroHandler.onHeroSwitchHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onHeroRebornWithModleHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroHandler heroHandler = (HeroHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroHandler.onHeroRebornWithModleHandle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onStartPlayCaressAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroHandler heroHandler = (HeroHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroHandler.onStartPlayCaressAnimation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onHeroSwitchHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HeroHandler)objectTranslator.FastGetCSObj(L, 1)).onHeroSwitchHandler = (EventListHandler<bool, bool>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<bool, bool>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onHeroRebornWithModleHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HeroHandler)objectTranslator.FastGetCSObj(L, 1)).onHeroRebornWithModleHandle = (EventListHandler)objectTranslator.GetObject(L, 2, typeof(EventListHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onStartPlayCaressAnimation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((HeroHandler)objectTranslator.FastGetCSObj(L, 1)).onStartPlayCaressAnimation = (EventListHandler)objectTranslator.GetObject(L, 2, typeof(EventListHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
