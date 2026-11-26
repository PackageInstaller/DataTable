using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayCoreEventIEventDispatcher_1_AzurGameplayGameEventEMainCityLeftHudFocusEvent_Bridge : LuaBase, IEventDispatcher<EMainCityLeftHudFocusEvent>
{
	public static LuaBase __Create(int reference, LuaEnv luaenv)
	{
		return new AzurGameplayCoreEventIEventDispatcher_1_AzurGameplayGameEventEMainCityLeftHudFocusEvent_Bridge(reference, luaenv);
	}

	public AzurGameplayCoreEventIEventDispatcher_1_AzurGameplayGameEventEMainCityLeftHudFocusEvent_Bridge(int reference, LuaEnv luaenv)
		: base(reference, luaenv)
	{
	}

	void IEventDispatcher<EMainCityLeftHudFocusEvent>.RegisterEvent(EMainCityLeftHudFocusEvent eventEnum, IEventDispatcher<EMainCityLeftHudFocusEvent>.Listener listener)
	{
		IntPtr l = luaEnv.L;
		int num = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		ObjectTranslator translator = luaEnv.translator;
		Lua.lua_getref(l, luaReference);
		Lua.xlua_pushasciistring(l, "RegisterEvent");
		if (LuaRef.xlua_pgettable(l, -2) != 0)
		{
			luaEnv.ThrowExceptionFromError(num - 1);
		}
		if (!Lua.lua_isfunction(l, -1))
		{
			Lua.xlua_pushasciistring(l, "no such function RegisterEvent");
			luaEnv.ThrowExceptionFromError(num - 1);
		}
		LuaRef.lua_pushvalue(l, -2);
		LuaRef.lua_remove(l, -3);
		translator.PushAzurGameplayGameEventEMainCityLeftHudFocusEvent(l, eventEnum);
		translator.Push(l, listener);
		if (LuaRef.lua_pcall(l, 3, 0, num) != 0)
		{
			luaEnv.ThrowExceptionFromError(num - 1);
		}
		LuaRef.lua_settop(l, num - 1);
	}

	void IEventDispatcher<EMainCityLeftHudFocusEvent>.UnregisterEvent(EMainCityLeftHudFocusEvent eventEnum, IEventDispatcher<EMainCityLeftHudFocusEvent>.Listener listener)
	{
		IntPtr l = luaEnv.L;
		int num = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		ObjectTranslator translator = luaEnv.translator;
		Lua.lua_getref(l, luaReference);
		Lua.xlua_pushasciistring(l, "UnregisterEvent");
		if (LuaRef.xlua_pgettable(l, -2) != 0)
		{
			luaEnv.ThrowExceptionFromError(num - 1);
		}
		if (!Lua.lua_isfunction(l, -1))
		{
			Lua.xlua_pushasciistring(l, "no such function UnregisterEvent");
			luaEnv.ThrowExceptionFromError(num - 1);
		}
		LuaRef.lua_pushvalue(l, -2);
		LuaRef.lua_remove(l, -3);
		translator.PushAzurGameplayGameEventEMainCityLeftHudFocusEvent(l, eventEnum);
		translator.Push(l, listener);
		if (LuaRef.lua_pcall(l, 3, 0, num) != 0)
		{
			luaEnv.ThrowExceptionFromError(num - 1);
		}
		LuaRef.lua_settop(l, num - 1);
	}

	void IEventDispatcher<EMainCityLeftHudFocusEvent>.ClearEvents()
	{
		IntPtr l = luaEnv.L;
		int num = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		Lua.xlua_pushasciistring(l, "ClearEvents");
		if (LuaRef.xlua_pgettable(l, -2) != 0)
		{
			luaEnv.ThrowExceptionFromError(num - 1);
		}
		if (!Lua.lua_isfunction(l, -1))
		{
			Lua.xlua_pushasciistring(l, "no such function ClearEvents");
			luaEnv.ThrowExceptionFromError(num - 1);
		}
		LuaRef.lua_pushvalue(l, -2);
		LuaRef.lua_remove(l, -3);
		if (LuaRef.lua_pcall(l, 1, 0, num) != 0)
		{
			luaEnv.ThrowExceptionFromError(num - 1);
		}
		LuaRef.lua_settop(l, num - 1);
	}

	void IEventDispatcher<EMainCityLeftHudFocusEvent>.DispatchEvent(EMainCityLeftHudFocusEvent eventEnum, VarList varList)
	{
		IntPtr l = luaEnv.L;
		int num = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		ObjectTranslator translator = luaEnv.translator;
		Lua.lua_getref(l, luaReference);
		Lua.xlua_pushasciistring(l, "DispatchEvent");
		if (LuaRef.xlua_pgettable(l, -2) != 0)
		{
			luaEnv.ThrowExceptionFromError(num - 1);
		}
		if (!Lua.lua_isfunction(l, -1))
		{
			Lua.xlua_pushasciistring(l, "no such function DispatchEvent");
			luaEnv.ThrowExceptionFromError(num - 1);
		}
		LuaRef.lua_pushvalue(l, -2);
		LuaRef.lua_remove(l, -3);
		translator.PushAzurGameplayGameEventEMainCityLeftHudFocusEvent(l, eventEnum);
		translator.Push(l, varList);
		if (LuaRef.lua_pcall(l, 3, 0, num) != 0)
		{
			luaEnv.ThrowExceptionFromError(num - 1);
		}
		LuaRef.lua_settop(l, num - 1);
	}
}
