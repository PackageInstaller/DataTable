using System;
using Lens.Gameplay.Manager.GamepadLight;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagerGamepadLightGamepadLightControllerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(GamepadLightController);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 1, 0);
		Utils.RegisterFunc(L, -3, "SetBasePattern", _m_SetBasePattern);
		Utils.RegisterFunc(L, -2, "Platform", _g_get_Platform);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 0, 0);
		Utils.RegisterFunc(L, -4, "TryGetDebugState", _m_TryGetDebugState_xlua_st_);
		Utils.RegisterFunc(L, -4, "Play", _m_Play_xlua_st_);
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
				GamepadLightController o = new GamepadLightController();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Manager.GamepadLight.GamepadLightController constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetDebugState_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool value = GamepadLightController.TryGetDebugState(out var state);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, state);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBasePattern(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GamepadLightController gamepadLightController = (GamepadLightController)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int basePattern = LuaRef.xlua_tointeger(L, 2);
				gamepadLightController.SetBasePattern(basePattern);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<GamepadLightPattern>(L, 2))
			{
				GamepadLightPattern basePattern2 = (GamepadLightPattern)objectTranslator.GetObject(L, 2, typeof(GamepadLightPattern));
				gamepadLightController.SetBasePattern(basePattern2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Manager.GamepadLight.GamepadLightController.SetBasePattern!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Play_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				ulong heroUid = LuaRef.lua_touint64(L, 1);
				int heroId = LuaRef.xlua_tointeger(L, 2);
				bool isInBattle = LuaRef.lua_toboolean(L, 3);
				GamepadLightController.Play(heroUid, heroId, isInBattle);
				return 0;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				ulong heroUid2 = LuaRef.lua_touint64(L, 1);
				int heroId2 = LuaRef.xlua_tointeger(L, 2);
				GamepadLightController.Play(heroUid2, heroId2);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				GamepadLightController.Play(LuaRef.xlua_tointeger(L, 1));
				return 0;
			}
			return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Manager.GamepadLight.GamepadLightController.Play!");
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Platform(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GamepadLightController gamepadLightController = (GamepadLightController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, gamepadLightController.Platform);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
