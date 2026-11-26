using System;
using Lens.Gameplay.Home;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayHomeHomeModule_CaressWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeModule_Caress);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 0, 0);
		Utils.RegisterFunc(L, -3, "IsInCaressing", _m_IsInCaressing);
		Utils.RegisterFunc(L, -3, "StartCaress", _m_StartCaress);
		Utils.RegisterFunc(L, -3, "EndCaress", _m_EndCaress);
		Utils.RegisterFunc(L, -3, "ForceEndCaress", _m_ForceEndCaress);
		Utils.RegisterFunc(L, -3, "GetCurrentCaressPetGuid", _m_GetCurrentCaressPetGuid);
		Utils.RegisterFunc(L, -3, "GetCurrentKiboEntity", _m_GetCurrentKiboEntity);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterObject(L, translator, -4, "KIBO_CARESS_FAVOR_UP_SOURCE_TYPE", 164);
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
				HomeModule_Caress o = new HomeModule_Caress();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Caress constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInCaressing(IntPtr L)
	{
		try
		{
			bool value = ((HomeModule_Caress)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInCaressing();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartCaress(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Caress homeModule_Caress = (HomeModule_Caress)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle heroEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			EntityHandle kiboAliveEntity = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
			homeModule_Caress.StartCaress(heroEntity, kiboAliveEntity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EndCaress(IntPtr L)
	{
		try
		{
			((HomeModule_Caress)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EndCaress();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceEndCaress(IntPtr L)
	{
		try
		{
			((HomeModule_Caress)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ForceEndCaress();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentCaressPetGuid(IntPtr L)
	{
		try
		{
			ulong currentCaressPetGuid = ((HomeModule_Caress)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCurrentCaressPetGuid();
			LuaRef.lua_pushuint64(L, currentCaressPetGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentKiboEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle currentKiboEntity = ((HomeModule_Caress)objectTranslator.FastGetCSObj(L, 1)).GetCurrentKiboEntity();
			objectTranslator.Push(L, currentKiboEntity);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
