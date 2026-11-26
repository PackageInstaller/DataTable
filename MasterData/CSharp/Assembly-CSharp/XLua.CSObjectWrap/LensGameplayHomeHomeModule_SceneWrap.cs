using System;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Home;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayHomeHomeModule_SceneWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HomeModule_Scene);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 0, 0);
		Utils.RegisterFunc(L, -3, "OnGetMaxHomeLevel", _m_OnGetMaxHomeLevel);
		Utils.RegisterFunc(L, -3, "OnGetMaxHomeLandTreeLevel", _m_OnGetMaxHomeLandTreeLevel);
		Utils.RegisterFunc(L, -3, "OnGetHomeLevel", _m_OnGetHomeLevel);
		Utils.RegisterFunc(L, -3, "OnSetHomeLevel", _m_OnSetHomeLevel);
		Utils.RegisterFunc(L, -3, "OnGetLandTreeStage", _m_OnGetLandTreeStage);
		Utils.RegisterFunc(L, -3, "ShouldShowHomeSceneBreakable", _m_ShouldShowHomeSceneBreakable);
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
				HomeModule_Scene o = new HomeModule_Scene();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Home.HomeModule_Scene constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetMaxHomeLevel(IntPtr L)
	{
		try
		{
			int value = ((HomeModule_Scene)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGetMaxHomeLevel();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetMaxHomeLandTreeLevel(IntPtr L)
	{
		try
		{
			int value = ((HomeModule_Scene)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGetMaxHomeLandTreeLevel();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetHomeLevel(IntPtr L)
	{
		try
		{
			int value = ((HomeModule_Scene)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGetHomeLevel();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSetHomeLevel(IntPtr L)
	{
		try
		{
			HomeModule_Scene homeModule_Scene = (HomeModule_Scene)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int homeLv = LuaRef.xlua_tointeger(L, 2);
			homeModule_Scene.OnSetHomeLevel(homeLv);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGetLandTreeStage(IntPtr L)
	{
		try
		{
			int value = ((HomeModule_Scene)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnGetLandTreeStage();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldShowHomeSceneBreakable(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeModule_Scene homeModule_Scene = (HomeModule_Scene)objectTranslator.FastGetCSObj(L, 1);
			WorldUnit unit = (WorldUnit)objectTranslator.GetObject(L, 2, typeof(WorldUnit));
			bool value = homeModule_Scene.ShouldShowHomeSceneBreakable(unit);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
