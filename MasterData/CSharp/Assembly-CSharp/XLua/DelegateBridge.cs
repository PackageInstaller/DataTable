using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Journey;
using Azur.Gameplay.Modules.AzurSystem;
using Azur.Gameplay.NestCoop;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using CriWare.CriMana;
using DG.Tweening.Core;
using Gameplay.Tools.TimelineSplitTool;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Home;
using Lens.Gameplay.KiboArenaSystem;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Scenario;
using Lens.Gameplay.Story;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using XLua.LuaDLL;

namespace XLua;

public class DelegateBridge : DelegateBridgeBase
{
	public static DelegateBridge[] DelegateBridgeList;

	public static bool Gen_Flag;

	public DelegateBridge(int reference, LuaEnv luaenv)
		: base(reference, luaenv)
	{
	}

	public void PCall(IntPtr L, int nArgs, int nResults, int errFunc)
	{
		if (LuaRef.lua_pcall(L, nArgs, nResults, errFunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(errFunc - 1);
		}
	}

	public void Action()
	{
		IntPtr l = luaEnv.L;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		if (LuaRef.lua_pcall(l, 0, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		LuaRef.lua_settop(l, num);
	}

	public void Action<T1>(T1 p1)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		if (LuaRef.lua_pcall(l, 1, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		LuaRef.lua_settop(l, num);
	}

	public void Action<T1, T2>(T1 p1, T2 p2)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		translator.PushByType(l, p2);
		if (LuaRef.lua_pcall(l, 2, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		LuaRef.lua_settop(l, num);
	}

	public void Action<T1, T2, T3>(T1 p1, T2 p2, T3 p3)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		translator.PushByType(l, p2);
		translator.PushByType(l, p3);
		if (LuaRef.lua_pcall(l, 3, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		LuaRef.lua_settop(l, num);
	}

	public void Action<T1, T2, T3, T4>(T1 p1, T2 p2, T3 p3, T4 p4)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		translator.PushByType(l, p2);
		translator.PushByType(l, p3);
		translator.PushByType(l, p4);
		if (LuaRef.lua_pcall(l, 4, 0, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		LuaRef.lua_settop(l, num);
	}

	public TResult Func<TResult>()
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		if (LuaRef.lua_pcall(l, 0, 1, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		try
		{
			translator.Get(l, -1, out TResult v);
			return v;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			LuaRef.lua_settop(l, num);
		}
	}

	public TResult Func<T1, TResult>(T1 p1)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		if (LuaRef.lua_pcall(l, 1, 1, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		try
		{
			translator.Get(l, -1, out TResult v);
			return v;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			LuaRef.lua_settop(l, num);
		}
	}

	public TResult Func<T1, T2, TResult>(T1 p1, T2 p2)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		translator.PushByType(l, p2);
		if (LuaRef.lua_pcall(l, 2, 1, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		try
		{
			translator.Get(l, -1, out TResult v);
			return v;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			LuaRef.lua_settop(l, num);
		}
	}

	public TResult Func<T1, T2, T3, TResult>(T1 p1, T2 p2, T3 p3)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		translator.PushByType(l, p2);
		translator.PushByType(l, p3);
		if (LuaRef.lua_pcall(l, 3, 1, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		try
		{
			translator.Get(l, -1, out TResult v);
			return v;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			LuaRef.lua_settop(l, num);
		}
	}

	public TResult Func<T1, T2, T3, T4, TResult>(T1 p1, T2 p2, T3 p3, T4 p4)
	{
		IntPtr l = luaEnv.L;
		ObjectTranslator translator = luaEnv.translator;
		int num = LuaRef.lua_gettop(l);
		int errfunc = LuaRef.load_error_func(l, luaEnv.errorFuncRef);
		Lua.lua_getref(l, luaReference);
		translator.PushByType(l, p1);
		translator.PushByType(l, p2);
		translator.PushByType(l, p3);
		translator.PushByType(l, p4);
		if (LuaRef.lua_pcall(l, 4, 1, errfunc) != 0)
		{
			luaEnv.ThrowExceptionFromError(num);
		}
		try
		{
			translator.Get(l, -1, out TResult v);
			return v;
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			LuaRef.lua_settop(l, num);
		}
	}

	public Color __Gen_Delegate_Imp0()
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		PCall(rawL, 0, 1, num);
		translator.Get(rawL, num + 1, out Color val);
		LuaRef.lua_settop(rawL, num - 1);
		return val;
	}

	public void __Gen_Delegate_Imp1(Color p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.PushUnityEngineColor(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public int __Gen_Delegate_Imp2()
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		PCall(rawL, 0, 1, num);
		int result = LuaRef.xlua_tointeger(rawL, num + 1);
		LuaRef.lua_settop(rawL, num - 1);
		return result;
	}

	public void __Gen_Delegate_Imp3(int p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		LuaRef.xlua_pushinteger(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public float __Gen_Delegate_Imp4()
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		PCall(rawL, 0, 1, num);
		float result = (float)LuaRef.lua_tonumber(rawL, num + 1);
		LuaRef.lua_settop(rawL, num - 1);
		return result;
	}

	public void __Gen_Delegate_Imp5(float p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		LuaRef.lua_pushnumber(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public Vector2 __Gen_Delegate_Imp6()
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		PCall(rawL, 0, 1, num);
		translator.Get(rawL, num + 1, out Vector2 val);
		LuaRef.lua_settop(rawL, num - 1);
		return val;
	}

	public void __Gen_Delegate_Imp7(Vector2 p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.PushUnityEngineVector2(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public Vector3 __Gen_Delegate_Imp8()
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		PCall(rawL, 0, 1, num);
		translator.Get(rawL, num + 1, out Vector3 val);
		LuaRef.lua_settop(rawL, num - 1);
		return val;
	}

	public void __Gen_Delegate_Imp9(Vector3 p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.PushUnityEngineVector3(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public Vector4 __Gen_Delegate_Imp10()
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		PCall(rawL, 0, 1, num);
		translator.Get(rawL, num + 1, out Vector4 val);
		LuaRef.lua_settop(rawL, num - 1);
		return val;
	}

	public void __Gen_Delegate_Imp11(Vector4 p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.PushUnityEngineVector4(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp12(Player.Status p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp13()
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		PCall(rawL, 0, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp14(int p0, StateNotifyType p1, string p2)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		LuaRef.xlua_pushinteger(rawL, p0);
		translator.PushLensGameplayModulesBigWorldPlayableAnimatorStateNotifyType(rawL, p1);
		Lua.lua_pushstring(rawL, p2);
		PCall(rawL, 3, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public bool __Gen_Delegate_Imp15(int p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		LuaRef.xlua_pushinteger(rawL, p0);
		PCall(rawL, 1, 1, num);
		bool result = LuaRef.lua_toboolean(rawL, num + 1);
		LuaRef.lua_settop(rawL, num - 1);
		return result;
	}

	public int __Gen_Delegate_Imp16(int p0, int p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		LuaRef.xlua_pushinteger(rawL, p0);
		LuaRef.xlua_pushinteger(rawL, p1);
		PCall(rawL, 2, 1, num);
		int result = LuaRef.xlua_tointeger(rawL, num + 1);
		LuaRef.lua_settop(rawL, num - 1);
		return result;
	}

	public int __Gen_Delegate_Imp17(int p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		LuaRef.xlua_pushinteger(rawL, p0);
		PCall(rawL, 1, 1, num);
		int result = LuaRef.xlua_tointeger(rawL, num + 1);
		LuaRef.lua_settop(rawL, num - 1);
		return result;
	}

	public string __Gen_Delegate_Imp18(string p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		Lua.lua_pushstring(rawL, p0);
		PCall(rawL, 1, 1, num);
		string result = Lua.lua_tostring(rawL, num + 1);
		LuaRef.lua_settop(rawL, num - 1);
		return result;
	}

	public void __Gen_Delegate_Imp19(object p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.PushAny(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp20(bool p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		LuaRef.lua_pushboolean(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp21(Collider p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp22(int p0, int p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		LuaRef.xlua_pushinteger(rawL, p0);
		LuaRef.xlua_pushinteger(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp23(uint p0, GameObject p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		LuaRef.xlua_pushuint(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp24(float p0, float p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		LuaRef.lua_pushnumber(rawL, p0);
		LuaRef.lua_pushnumber(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp25(int p0, object p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		LuaRef.xlua_pushinteger(rawL, p0);
		translator.PushAny(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp26(object p0, int p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.PushAny(rawL, p0);
		LuaRef.xlua_pushinteger(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp27(EFsmStateType p0, EFsmStateType p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.PushLensGameplayModulesBigWorldEFsmStateType(rawL, p0);
		translator.PushLensGameplayModulesBigWorldEFsmStateType(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp28(EBoardCastEventType p0, int p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.PushLensGameplayModulesBigWorldEBoardCastEventType(rawL, p0);
		LuaRef.xlua_pushinteger(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp29(Sprite[] p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp30(bool p0, string p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		LuaRef.lua_pushboolean(rawL, p0);
		Lua.lua_pushstring(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp31(bool p0, Action p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		LuaRef.lua_pushboolean(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public bool __Gen_Delegate_Imp32()
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		PCall(rawL, 0, 1, num);
		bool result = LuaRef.lua_toboolean(rawL, num + 1);
		LuaRef.lua_settop(rawL, num - 1);
		return result;
	}

	public ERedDotState __Gen_Delegate_Imp33()
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		PCall(rawL, 0, 1, num);
		translator.Get(rawL, num + 1, out ERedDotState v);
		LuaRef.lua_settop(rawL, num - 1);
		return v;
	}

	public bool __Gen_Delegate_Imp34(RedDotNode p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 1, num);
		bool result = LuaRef.lua_toboolean(rawL, num + 1);
		LuaRef.lua_settop(rawL, num - 1);
		return result;
	}

	public bool __Gen_Delegate_Imp35(PresetTeam p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 1, num);
		bool result = LuaRef.lua_toboolean(rawL, num + 1);
		LuaRef.lua_settop(rawL, num - 1);
		return result;
	}

	public int __Gen_Delegate_Imp36(PresetTeam p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 1, num);
		int result = LuaRef.xlua_tointeger(rawL, num + 1);
		LuaRef.lua_settop(rawL, num - 1);
		return result;
	}

	public GameObject __Gen_Delegate_Imp37(string p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		Lua.lua_pushstring(rawL, p0);
		PCall(rawL, 1, 1, num);
		GameObject result = (GameObject)translator.GetObject(rawL, num + 1, typeof(GameObject));
		LuaRef.lua_settop(rawL, num - 1);
		return result;
	}

	public void __Gen_Delegate_Imp38(ulong p0, int p1, int p2, string p3)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		LuaRef.lua_pushuint64(rawL, p0);
		LuaRef.xlua_pushinteger(rawL, p1);
		LuaRef.xlua_pushinteger(rawL, p2);
		Lua.lua_pushstring(rawL, p3);
		PCall(rawL, 4, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp39(Texture p0, Vector4 p1, Vector4 p2)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.PushUnityEngineVector4(rawL, p1);
		translator.PushUnityEngineVector4(rawL, p2);
		PCall(rawL, 3, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp40(StackElement p0, int p1, int p2)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		LuaRef.xlua_pushinteger(rawL, p1);
		LuaRef.xlua_pushinteger(rawL, p2);
		PCall(rawL, 3, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp41(EUIEventType p0, BaseEventArgs p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.PushLensGameplayModulesBigWorldEUIEventType(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp42(int p0, BaseElement p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		LuaRef.xlua_pushinteger(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp43(bool p0, StoryRealEndCallbackParam p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		LuaRef.lua_pushboolean(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp44(StoryReturnParam p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp45(ItemEntity p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp46(WorldEntity p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp47(NpcEntity p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp48(PetEntity p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp49(PetEntity p0, bool p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		LuaRef.lua_pushboolean(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp50(HomePetEntity p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp51(HeroEntity p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp52(MonsterEntity p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp53(GmEntity p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp54(TimelineEventData p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp55(PlaythroughEntity p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp56(LuaUtility.AsyncOperationHandlePlayableController p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp57(int p0, InputActionRebindingExtensions.RebindingOperation p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		LuaRef.xlua_pushinteger(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp58(EStoryState p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp59(EventFlymsg p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.PushLensGameplayManagersEventFlymsg(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp60(EPlayerEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp61(EMountEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp62(ETaskEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp63(EJourneyEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp64(EChallengeEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp65(EHomeStoreEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp66(EPetEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp67(EHomeEvents p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp68(EFormationEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp69(EHeroEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp70(EWorldEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp71(EWorldObjectEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp72(EGameConnectStatus p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp73(EStoryEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp74(EGameFlowEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp75(EI18NEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp76(EMultiTeamEvents p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp77(EMainCityEvents p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp78(EPetStoreEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp79(EPetCatchEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.PushLensGameplayModulesBigWorldEPetCatchEvent(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp80(EAppPushMessageEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp81(EKiboDuelEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp82(ENestCoopEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp83(WorldAreaEventDefine p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.PushLensGameplayModulesAzurWorldAreaEventDefine(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp84(ENestStoreEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp85(ESystemUnlockEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp86(EBagEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp87(EAchievementEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.PushLensGameplayUIEAchievementEvent(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp88(EAnnouncementStoreEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp89(EKiboArenaSystemEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp90(EBattlePassStoreEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.PushLensGameplayUIBattlePassEBattlePassStoreEvent(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp91(EGuideEvents p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp92(EDungeonEntrustEvents p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp93(ECollectionToolStoreEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.PushLensGameplayUIECollectionToolStoreEvent(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp94(EScenarioEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp95(AnnouncementRespond p0, int p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		LuaRef.xlua_pushinteger(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp96(INetMsg p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.PushAny(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp97(EUIStatus p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.Push(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp98(InputAction.CallbackContext p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		luaEnv.translator.Push(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp99(EMainCityLeftHudFocusEvent p0, VarList p1)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		ObjectTranslator translator = luaEnv.translator;
		translator.PushAzurGameplayGameEventEMainCityLeftHudFocusEvent(rawL, p0);
		translator.Push(rawL, p1);
		PCall(rawL, 2, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp100(ulong p0, bool p1, uint p2, ulong p3)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		LuaRef.lua_pushuint64(rawL, p0);
		LuaRef.lua_pushboolean(rawL, p1);
		LuaRef.xlua_pushuint(rawL, p2);
		LuaRef.lua_pushuint64(rawL, p3);
		PCall(rawL, 4, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	public void __Gen_Delegate_Imp101(string p0)
	{
		IntPtr rawL = luaEnv.rawL;
		int num = LuaRef.pcall_prepare(rawL, errorFuncRef, luaReference);
		Lua.lua_pushstring(rawL, p0);
		PCall(rawL, 1, 0, num);
		LuaRef.lua_settop(rawL, num - 1);
	}

	static DelegateBridge()
	{
		DelegateBridgeList = new DelegateBridge[0];
		Gen_Flag = false;
		Gen_Flag = true;
	}

	public override Delegate GetDelegateByType(Type type)
	{
		if (type == typeof(DOGetter<Color>))
		{
			return new DOGetter<Color>(__Gen_Delegate_Imp0);
		}
		if (type == typeof(DOSetter<Color>))
		{
			return new DOSetter<Color>(__Gen_Delegate_Imp1);
		}
		if (type == typeof(DOGetter<int>))
		{
			return new DOGetter<int>(__Gen_Delegate_Imp2);
		}
		if (type == typeof(DOSetter<int>))
		{
			return new DOSetter<int>(__Gen_Delegate_Imp3);
		}
		if (type == typeof(Action<int>))
		{
			return new Action<int>(__Gen_Delegate_Imp3);
		}
		if (type == typeof(AliveVoiceManager.VoiceCallback))
		{
			return new AliveVoiceManager.VoiceCallback(__Gen_Delegate_Imp3);
		}
		if (type == typeof(DOGetter<float>))
		{
			return new DOGetter<float>(__Gen_Delegate_Imp4);
		}
		if (type == typeof(DOSetter<float>))
		{
			return new DOSetter<float>(__Gen_Delegate_Imp5);
		}
		if (type == typeof(Action<float>))
		{
			return new Action<float>(__Gen_Delegate_Imp5);
		}
		if (type == typeof(DOGetter<Vector2>))
		{
			return new DOGetter<Vector2>(__Gen_Delegate_Imp6);
		}
		if (type == typeof(DOSetter<Vector2>))
		{
			return new DOSetter<Vector2>(__Gen_Delegate_Imp7);
		}
		if (type == typeof(UnityAction<Vector2>))
		{
			return new UnityAction<Vector2>(__Gen_Delegate_Imp7);
		}
		if (type == typeof(InputManager.AxisCallback))
		{
			return new InputManager.AxisCallback(__Gen_Delegate_Imp7);
		}
		if (type == typeof(DOGetter<Vector3>))
		{
			return new DOGetter<Vector3>(__Gen_Delegate_Imp8);
		}
		if (type == typeof(DOSetter<Vector3>))
		{
			return new DOSetter<Vector3>(__Gen_Delegate_Imp9);
		}
		if (type == typeof(DOGetter<Vector4>))
		{
			return new DOGetter<Vector4>(__Gen_Delegate_Imp10);
		}
		if (type == typeof(DOSetter<Vector4>))
		{
			return new DOSetter<Vector4>(__Gen_Delegate_Imp11);
		}
		if (type == typeof(Player.StatusChangeCallback))
		{
			return new Player.StatusChangeCallback(__Gen_Delegate_Imp12);
		}
		if (type == typeof(Action))
		{
			return new Action(__Gen_Delegate_Imp13);
		}
		if (type == typeof(UnityAction))
		{
			return new UnityAction(__Gen_Delegate_Imp13);
		}
		if (type == typeof(Action<int, StateNotifyType, string>))
		{
			return new Action<int, StateNotifyType, string>(__Gen_Delegate_Imp14);
		}
		if (type == typeof(Predicate<int>))
		{
			return new Predicate<int>(__Gen_Delegate_Imp15);
		}
		if (type == typeof(Comparison<int>))
		{
			return new Comparison<int>(__Gen_Delegate_Imp16);
		}
		if (type == typeof(Func<int, int>))
		{
			return new Func<int, int>(__Gen_Delegate_Imp17);
		}
		if (type == typeof(Func<string, string>))
		{
			return new Func<string, string>(__Gen_Delegate_Imp18);
		}
		if (type == typeof(Action<object>))
		{
			return new Action<object>(__Gen_Delegate_Imp19);
		}
		if (type == typeof(Action<bool>))
		{
			return new Action<bool>(__Gen_Delegate_Imp20);
		}
		if (type == typeof(Action<Collider>))
		{
			return new Action<Collider>(__Gen_Delegate_Imp21);
		}
		if (type == typeof(Action<int, int>))
		{
			return new Action<int, int>(__Gen_Delegate_Imp22);
		}
		if (type == typeof(Action<uint, GameObject>))
		{
			return new Action<uint, GameObject>(__Gen_Delegate_Imp23);
		}
		if (type == typeof(Action<float, float>))
		{
			return new Action<float, float>(__Gen_Delegate_Imp24);
		}
		if (type == typeof(Action<int, object>))
		{
			return new Action<int, object>(__Gen_Delegate_Imp25);
		}
		if (type == typeof(OnNetMsgCallback))
		{
			return new OnNetMsgCallback(__Gen_Delegate_Imp25);
		}
		if (type == typeof(Action<object, int>))
		{
			return new Action<object, int>(__Gen_Delegate_Imp26);
		}
		if (type == typeof(Action<EFsmStateType, EFsmStateType>))
		{
			return new Action<EFsmStateType, EFsmStateType>(__Gen_Delegate_Imp27);
		}
		if (type == typeof(Action<EBoardCastEventType, int>))
		{
			return new Action<EBoardCastEventType, int>(__Gen_Delegate_Imp28);
		}
		if (type == typeof(Action<Sprite[]>))
		{
			return new Action<Sprite[]>(__Gen_Delegate_Imp29);
		}
		if (type == typeof(Action<bool, string>))
		{
			return new Action<bool, string>(__Gen_Delegate_Imp30);
		}
		if (type == typeof(Action<bool, Action>))
		{
			return new Action<bool, Action>(__Gen_Delegate_Imp31);
		}
		if (type == typeof(Func<bool>))
		{
			return new Func<bool>(__Gen_Delegate_Imp32);
		}
		if (type == typeof(LGuideMask.CheckHandler))
		{
			return new LGuideMask.CheckHandler(__Gen_Delegate_Imp32);
		}
		if (type == typeof(Func<ERedDotState>))
		{
			return new Func<ERedDotState>(__Gen_Delegate_Imp33);
		}
		if (type == typeof(Func<RedDotNode, bool>))
		{
			return new Func<RedDotNode, bool>(__Gen_Delegate_Imp34);
		}
		if (type == typeof(Func<PresetTeam, bool>))
		{
			return new Func<PresetTeam, bool>(__Gen_Delegate_Imp35);
		}
		if (type == typeof(Func<PresetTeam, int>))
		{
			return new Func<PresetTeam, int>(__Gen_Delegate_Imp36);
		}
		if (type == typeof(LRichText.GetPrefab))
		{
			return new LRichText.GetPrefab(__Gen_Delegate_Imp37);
		}
		if (type == typeof(AliveVoiceManager.VoiceUnitRuleCallback))
		{
			return new AliveVoiceManager.VoiceUnitRuleCallback(__Gen_Delegate_Imp38);
		}
		if (type == typeof(Action<Texture, Vector4, Vector4>))
		{
			return new Action<Texture, Vector4, Vector4>(__Gen_Delegate_Imp39);
		}
		if (type == typeof(Action<StackElement, int, int>))
		{
			return new Action<StackElement, int, int>(__Gen_Delegate_Imp40);
		}
		if (type == typeof(Action<EUIEventType, BaseEventArgs>))
		{
			return new Action<EUIEventType, BaseEventArgs>(__Gen_Delegate_Imp41);
		}
		if (type == typeof(Action<int, BaseElement>))
		{
			return new Action<int, BaseElement>(__Gen_Delegate_Imp42);
		}
		if (type == typeof(Action<bool, StoryRealEndCallbackParam>))
		{
			return new Action<bool, StoryRealEndCallbackParam>(__Gen_Delegate_Imp43);
		}
		if (type == typeof(Action<StoryReturnParam>))
		{
			return new Action<StoryReturnParam>(__Gen_Delegate_Imp44);
		}
		if (type == typeof(Action<ItemEntity>))
		{
			return new Action<ItemEntity>(__Gen_Delegate_Imp45);
		}
		if (type == typeof(Action<WorldEntity>))
		{
			return new Action<WorldEntity>(__Gen_Delegate_Imp46);
		}
		if (type == typeof(Action<NpcEntity>))
		{
			return new Action<NpcEntity>(__Gen_Delegate_Imp47);
		}
		if (type == typeof(Action<PetEntity>))
		{
			return new Action<PetEntity>(__Gen_Delegate_Imp48);
		}
		if (type == typeof(Action<PetEntity, bool>))
		{
			return new Action<PetEntity, bool>(__Gen_Delegate_Imp49);
		}
		if (type == typeof(Action<HomePetEntity>))
		{
			return new Action<HomePetEntity>(__Gen_Delegate_Imp50);
		}
		if (type == typeof(Action<HeroEntity>))
		{
			return new Action<HeroEntity>(__Gen_Delegate_Imp51);
		}
		if (type == typeof(Action<MonsterEntity>))
		{
			return new Action<MonsterEntity>(__Gen_Delegate_Imp52);
		}
		if (type == typeof(Action<GmEntity>))
		{
			return new Action<GmEntity>(__Gen_Delegate_Imp53);
		}
		if (type == typeof(Action<TimelineEventData>))
		{
			return new Action<TimelineEventData>(__Gen_Delegate_Imp54);
		}
		if (type == typeof(Action<PlaythroughEntity>))
		{
			return new Action<PlaythroughEntity>(__Gen_Delegate_Imp55);
		}
		if (type == typeof(Action<LuaUtility.AsyncOperationHandlePlayableController>))
		{
			return new Action<LuaUtility.AsyncOperationHandlePlayableController>(__Gen_Delegate_Imp56);
		}
		if (type == typeof(Action<int, InputActionRebindingExtensions.RebindingOperation>))
		{
			return new Action<int, InputActionRebindingExtensions.RebindingOperation>(__Gen_Delegate_Imp57);
		}
		if (type == typeof(Action<EStoryState>))
		{
			return new Action<EStoryState>(__Gen_Delegate_Imp58);
		}
		if (type == typeof(IEventDispatcher<EventFlymsg>.Listener))
		{
			return new IEventDispatcher<EventFlymsg>.Listener(__Gen_Delegate_Imp59);
		}
		if (type == typeof(IEventDispatcher<EPlayerEvent>.Listener))
		{
			return new IEventDispatcher<EPlayerEvent>.Listener(__Gen_Delegate_Imp60);
		}
		if (type == typeof(IEventDispatcher<EMountEvent>.Listener))
		{
			return new IEventDispatcher<EMountEvent>.Listener(__Gen_Delegate_Imp61);
		}
		if (type == typeof(IEventDispatcher<ETaskEvent>.Listener))
		{
			return new IEventDispatcher<ETaskEvent>.Listener(__Gen_Delegate_Imp62);
		}
		if (type == typeof(IEventDispatcher<EJourneyEvent>.Listener))
		{
			return new IEventDispatcher<EJourneyEvent>.Listener(__Gen_Delegate_Imp63);
		}
		if (type == typeof(IEventDispatcher<EChallengeEvent>.Listener))
		{
			return new IEventDispatcher<EChallengeEvent>.Listener(__Gen_Delegate_Imp64);
		}
		if (type == typeof(IEventDispatcher<EHomeStoreEvent>.Listener))
		{
			return new IEventDispatcher<EHomeStoreEvent>.Listener(__Gen_Delegate_Imp65);
		}
		if (type == typeof(IEventDispatcher<EPetEvent>.Listener))
		{
			return new IEventDispatcher<EPetEvent>.Listener(__Gen_Delegate_Imp66);
		}
		if (type == typeof(IEventDispatcher<EHomeEvents>.Listener))
		{
			return new IEventDispatcher<EHomeEvents>.Listener(__Gen_Delegate_Imp67);
		}
		if (type == typeof(IEventDispatcher<EFormationEvent>.Listener))
		{
			return new IEventDispatcher<EFormationEvent>.Listener(__Gen_Delegate_Imp68);
		}
		if (type == typeof(IEventDispatcher<EHeroEvent>.Listener))
		{
			return new IEventDispatcher<EHeroEvent>.Listener(__Gen_Delegate_Imp69);
		}
		if (type == typeof(IEventDispatcher<EWorldEvent>.Listener))
		{
			return new IEventDispatcher<EWorldEvent>.Listener(__Gen_Delegate_Imp70);
		}
		if (type == typeof(IEventDispatcher<EWorldObjectEvent>.Listener))
		{
			return new IEventDispatcher<EWorldObjectEvent>.Listener(__Gen_Delegate_Imp71);
		}
		if (type == typeof(IEventDispatcher<EGameConnectStatus>.Listener))
		{
			return new IEventDispatcher<EGameConnectStatus>.Listener(__Gen_Delegate_Imp72);
		}
		if (type == typeof(IEventDispatcher<EStoryEvent>.Listener))
		{
			return new IEventDispatcher<EStoryEvent>.Listener(__Gen_Delegate_Imp73);
		}
		if (type == typeof(IEventDispatcher<EGameFlowEvent>.Listener))
		{
			return new IEventDispatcher<EGameFlowEvent>.Listener(__Gen_Delegate_Imp74);
		}
		if (type == typeof(IEventDispatcher<EI18NEvent>.Listener))
		{
			return new IEventDispatcher<EI18NEvent>.Listener(__Gen_Delegate_Imp75);
		}
		if (type == typeof(IEventDispatcher<EMultiTeamEvents>.Listener))
		{
			return new IEventDispatcher<EMultiTeamEvents>.Listener(__Gen_Delegate_Imp76);
		}
		if (type == typeof(IEventDispatcher<EMainCityEvents>.Listener))
		{
			return new IEventDispatcher<EMainCityEvents>.Listener(__Gen_Delegate_Imp77);
		}
		if (type == typeof(IEventDispatcher<EPetStoreEvent>.Listener))
		{
			return new IEventDispatcher<EPetStoreEvent>.Listener(__Gen_Delegate_Imp78);
		}
		if (type == typeof(IEventDispatcher<EPetCatchEvent>.Listener))
		{
			return new IEventDispatcher<EPetCatchEvent>.Listener(__Gen_Delegate_Imp79);
		}
		if (type == typeof(IEventDispatcher<EAppPushMessageEvent>.Listener))
		{
			return new IEventDispatcher<EAppPushMessageEvent>.Listener(__Gen_Delegate_Imp80);
		}
		if (type == typeof(IEventDispatcher<EKiboDuelEvent>.Listener))
		{
			return new IEventDispatcher<EKiboDuelEvent>.Listener(__Gen_Delegate_Imp81);
		}
		if (type == typeof(IEventDispatcher<ENestCoopEvent>.Listener))
		{
			return new IEventDispatcher<ENestCoopEvent>.Listener(__Gen_Delegate_Imp82);
		}
		if (type == typeof(IEventDispatcher<WorldAreaEventDefine>.Listener))
		{
			return new IEventDispatcher<WorldAreaEventDefine>.Listener(__Gen_Delegate_Imp83);
		}
		if (type == typeof(IEventDispatcher<ENestStoreEvent>.Listener))
		{
			return new IEventDispatcher<ENestStoreEvent>.Listener(__Gen_Delegate_Imp84);
		}
		if (type == typeof(IEventDispatcher<ESystemUnlockEvent>.Listener))
		{
			return new IEventDispatcher<ESystemUnlockEvent>.Listener(__Gen_Delegate_Imp85);
		}
		if (type == typeof(IEventDispatcher<EBagEvent>.Listener))
		{
			return new IEventDispatcher<EBagEvent>.Listener(__Gen_Delegate_Imp86);
		}
		if (type == typeof(IEventDispatcher<EAchievementEvent>.Listener))
		{
			return new IEventDispatcher<EAchievementEvent>.Listener(__Gen_Delegate_Imp87);
		}
		if (type == typeof(IEventDispatcher<EAnnouncementStoreEvent>.Listener))
		{
			return new IEventDispatcher<EAnnouncementStoreEvent>.Listener(__Gen_Delegate_Imp88);
		}
		if (type == typeof(IEventDispatcher<EKiboArenaSystemEvent>.Listener))
		{
			return new IEventDispatcher<EKiboArenaSystemEvent>.Listener(__Gen_Delegate_Imp89);
		}
		if (type == typeof(IEventDispatcher<EBattlePassStoreEvent>.Listener))
		{
			return new IEventDispatcher<EBattlePassStoreEvent>.Listener(__Gen_Delegate_Imp90);
		}
		if (type == typeof(IEventDispatcher<EGuideEvents>.Listener))
		{
			return new IEventDispatcher<EGuideEvents>.Listener(__Gen_Delegate_Imp91);
		}
		if (type == typeof(IEventDispatcher<EDungeonEntrustEvents>.Listener))
		{
			return new IEventDispatcher<EDungeonEntrustEvents>.Listener(__Gen_Delegate_Imp92);
		}
		if (type == typeof(IEventDispatcher<ECollectionToolStoreEvent>.Listener))
		{
			return new IEventDispatcher<ECollectionToolStoreEvent>.Listener(__Gen_Delegate_Imp93);
		}
		if (type == typeof(IEventDispatcher<EScenarioEvent>.Listener))
		{
			return new IEventDispatcher<EScenarioEvent>.Listener(__Gen_Delegate_Imp94);
		}
		if (type == typeof(AnnouncementManager.ReqAnnouncementCallback))
		{
			return new AnnouncementManager.ReqAnnouncementCallback(__Gen_Delegate_Imp95);
		}
		if (type == typeof(OnNetMsgReceiveDelegate))
		{
			return new OnNetMsgReceiveDelegate(__Gen_Delegate_Imp96);
		}
		if (type == typeof(IEventDispatcher<EUIStatus>.Listener))
		{
			return new IEventDispatcher<EUIStatus>.Listener(__Gen_Delegate_Imp97);
		}
		if (type == typeof(Action<InputAction.CallbackContext>))
		{
			return new Action<InputAction.CallbackContext>(__Gen_Delegate_Imp98);
		}
		if (type == typeof(IEventDispatcher<EMainCityLeftHudFocusEvent>.Listener))
		{
			return new IEventDispatcher<EMainCityLeftHudFocusEvent>.Listener(__Gen_Delegate_Imp99);
		}
		if (type == typeof(Action<ulong, bool, uint, ulong>))
		{
			return new Action<ulong, bool, uint, ulong>(__Gen_Delegate_Imp100);
		}
		if (type == typeof(Action<string>))
		{
			return new Action<string>(__Gen_Delegate_Imp101);
		}
		return null;
	}
}
