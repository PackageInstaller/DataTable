using System;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineInputSystemInputActionWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(InputAction);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 29, 16, 3);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
		Utils.RegisterFunc(L, -3, "Enable", _m_Enable);
		Utils.RegisterFunc(L, -3, "Disable", _m_Disable);
		Utils.RegisterFunc(L, -3, "Clone", _m_Clone);
		Utils.RegisterFunc(L, -3, "ReadValueAsObject", _m_ReadValueAsObject);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -3, "IsPressed", _m_IsPressed);
		Utils.RegisterFunc(L, -3, "IsInProgress", _m_IsInProgress);
		Utils.RegisterFunc(L, -3, "WasPressedThisFrame", _m_WasPressedThisFrame);
		Utils.RegisterFunc(L, -3, "WasReleasedThisFrame", _m_WasReleasedThisFrame);
		Utils.RegisterFunc(L, -3, "WasPerformedThisFrame", _m_WasPerformedThisFrame);
		Utils.RegisterFunc(L, -3, "GetTimeoutCompletionPercentage", _m_GetTimeoutCompletionPercentage);
		Utils.RegisterFunc(L, -3, "GetParameterValue", _m_GetParameterValue);
		Utils.RegisterFunc(L, -3, "ApplyParameterOverride", _m_ApplyParameterOverride);
		Utils.RegisterFunc(L, -3, "GetBindingIndex", _m_GetBindingIndex);
		Utils.RegisterFunc(L, -3, "GetBindingForControl", _m_GetBindingForControl);
		Utils.RegisterFunc(L, -3, "GetBindingIndexForControl", _m_GetBindingIndexForControl);
		Utils.RegisterFunc(L, -3, "GetBindingDisplayString", _m_GetBindingDisplayString);
		Utils.RegisterFunc(L, -3, "ApplyBindingOverride", _m_ApplyBindingOverride);
		Utils.RegisterFunc(L, -3, "RemoveBindingOverride", _m_RemoveBindingOverride);
		Utils.RegisterFunc(L, -3, "RemoveAllBindingOverrides", _m_RemoveAllBindingOverrides);
		Utils.RegisterFunc(L, -3, "ApplyBindingOverridesOnMatchingControls", _m_ApplyBindingOverridesOnMatchingControls);
		Utils.RegisterFunc(L, -3, "SaveBindingOverridesAsJson", _m_SaveBindingOverridesAsJson);
		Utils.RegisterFunc(L, -3, "LoadBindingOverridesFromJson", _m_LoadBindingOverridesFromJson);
		Utils.RegisterFunc(L, -3, "PerformInteractiveRebinding", _m_PerformInteractiveRebinding);
		Utils.RegisterFunc(L, -3, "started", _e_started);
		Utils.RegisterFunc(L, -3, "canceled", _e_canceled);
		Utils.RegisterFunc(L, -3, "performed", _e_performed);
		Utils.RegisterFunc(L, -2, "name", _g_get_name);
		Utils.RegisterFunc(L, -2, "type", _g_get_type);
		Utils.RegisterFunc(L, -2, "id", _g_get_id);
		Utils.RegisterFunc(L, -2, "expectedControlType", _g_get_expectedControlType);
		Utils.RegisterFunc(L, -2, "processors", _g_get_processors);
		Utils.RegisterFunc(L, -2, "interactions", _g_get_interactions);
		Utils.RegisterFunc(L, -2, "actionMap", _g_get_actionMap);
		Utils.RegisterFunc(L, -2, "bindingMask", _g_get_bindingMask);
		Utils.RegisterFunc(L, -2, "bindings", _g_get_bindings);
		Utils.RegisterFunc(L, -2, "controls", _g_get_controls);
		Utils.RegisterFunc(L, -2, "phase", _g_get_phase);
		Utils.RegisterFunc(L, -2, "inProgress", _g_get_inProgress);
		Utils.RegisterFunc(L, -2, "enabled", _g_get_enabled);
		Utils.RegisterFunc(L, -2, "triggered", _g_get_triggered);
		Utils.RegisterFunc(L, -2, "activeControl", _g_get_activeControl);
		Utils.RegisterFunc(L, -2, "wantsInitialStateCheck", _g_get_wantsInitialStateCheck);
		Utils.RegisterFunc(L, -1, "expectedControlType", _s_set_expectedControlType);
		Utils.RegisterFunc(L, -1, "bindingMask", _s_set_bindingMask);
		Utils.RegisterFunc(L, -1, "wantsInitialStateCheck", _s_set_wantsInitialStateCheck);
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
				InputAction o = new InputAction();
				objectTranslator.Push(L, o);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<InputActionType>(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 7) || LuaRef.lua_type(L, 7) == LuaTypes.LUA_TSTRING))
			{
				string name = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out InputActionType v);
				InputAction o2 = new InputAction(binding: Lua.lua_tostring(L, 4), interactions: Lua.lua_tostring(L, 5), processors: Lua.lua_tostring(L, 6), expectedControlType: Lua.lua_tostring(L, 7), name: name, type: v);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<InputActionType>(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 6) || LuaRef.lua_type(L, 6) == LuaTypes.LUA_TSTRING))
			{
				string name2 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out InputActionType v2);
				InputAction o3 = new InputAction(binding: Lua.lua_tostring(L, 4), interactions: Lua.lua_tostring(L, 5), processors: Lua.lua_tostring(L, 6), name: name2, type: v2);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<InputActionType>(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 5) || LuaRef.lua_type(L, 5) == LuaTypes.LUA_TSTRING))
			{
				string name3 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out InputActionType v3);
				InputAction o4 = new InputAction(binding: Lua.lua_tostring(L, 4), interactions: Lua.lua_tostring(L, 5), name: name3, type: v3);
				objectTranslator.Push(L, o4);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<InputActionType>(L, 3) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				string name4 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out InputActionType v4);
				InputAction o5 = new InputAction(binding: Lua.lua_tostring(L, 4), name: name4, type: v4);
				objectTranslator.Push(L, o5);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<InputActionType>(L, 3))
			{
				string name5 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out InputActionType v5);
				InputAction o6 = new InputAction(name5, v5);
				objectTranslator.Push(L, o6);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				InputAction o7 = new InputAction(Lua.lua_tostring(L, 2));
				objectTranslator.Push(L, o7);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 1)
			{
				InputAction o8 = new InputAction();
				objectTranslator.Push(L, o8);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputAction constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToString(IntPtr L)
	{
		try
		{
			string str = ((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Enable(IntPtr L)
	{
		try
		{
			((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Enable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Disable(IntPtr L)
	{
		try
		{
			((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Disable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clone(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction o = ((InputAction)objectTranslator.FastGetCSObj(L, 1)).Clone();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReadValueAsObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			object o = ((InputAction)objectTranslator.FastGetCSObj(L, 1)).ReadValueAsObject();
			objectTranslator.PushAny(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset(IntPtr L)
	{
		try
		{
			((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Reset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPressed(IntPtr L)
	{
		try
		{
			bool value = ((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsPressed();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInProgress(IntPtr L)
	{
		try
		{
			bool value = ((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInProgress();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WasPressedThisFrame(IntPtr L)
	{
		try
		{
			bool value = ((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).WasPressedThisFrame();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WasReleasedThisFrame(IntPtr L)
	{
		try
		{
			bool value = ((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).WasReleasedThisFrame();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WasPerformedThisFrame(IntPtr L)
	{
		try
		{
			bool value = ((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).WasPerformedThisFrame();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTimeoutCompletionPercentage(IntPtr L)
	{
		try
		{
			float timeoutCompletionPercentage = ((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetTimeoutCompletionPercentage();
			LuaRef.lua_pushnumber(L, timeoutCompletionPercentage);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetParameterValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string name = Lua.lua_tostring(L, 2);
				int bindingIndex = LuaRef.xlua_tointeger(L, 3);
				PrimitiveValue? parameterValue = action.GetParameterValue(name, bindingIndex);
				objectTranslator.PushAny(L, parameterValue);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<InputBinding>(L, 3))
			{
				string name2 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out InputBinding v);
				PrimitiveValue? parameterValue2 = action.GetParameterValue(name2, v);
				objectTranslator.PushAny(L, parameterValue2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name3 = Lua.lua_tostring(L, 2);
				PrimitiveValue? parameterValue3 = action.GetParameterValue(name3);
				objectTranslator.PushAny(L, parameterValue3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputAction.GetParameterValue!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ApplyParameterOverride(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<PrimitiveValue>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string name = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out PrimitiveValue v);
				int bindingIndex = LuaRef.xlua_tointeger(L, 4);
				action.ApplyParameterOverride(name, v, bindingIndex);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<PrimitiveValue>(L, 3) && objectTranslator.Assignable<InputBinding>(L, 4))
			{
				string name2 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out PrimitiveValue v2);
				objectTranslator.Get(L, 4, out InputBinding v3);
				action.ApplyParameterOverride(name2, v2, v3);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<PrimitiveValue>(L, 3))
			{
				string name3 = Lua.lua_tostring(L, 2);
				objectTranslator.Get(L, 3, out PrimitiveValue v4);
				action.ApplyParameterOverride(name3, v4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputAction.ApplyParameterOverride!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBindingIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<InputBinding>(L, 2))
			{
				objectTranslator.Get(L, 2, out InputBinding v);
				int bindingIndex = action.GetBindingIndex(v);
				LuaRef.xlua_pushinteger(L, bindingIndex);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string text = Lua.lua_tostring(L, 2);
				string path = Lua.lua_tostring(L, 3);
				int bindingIndex2 = action.GetBindingIndex(text, path);
				LuaRef.xlua_pushinteger(L, bindingIndex2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string text2 = Lua.lua_tostring(L, 2);
				int bindingIndex3 = action.GetBindingIndex(text2);
				LuaRef.xlua_pushinteger(L, bindingIndex3);
				return 1;
			}
			if (num == 1)
			{
				int bindingIndex4 = action.GetBindingIndex();
				LuaRef.xlua_pushinteger(L, bindingIndex4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputAction.GetBindingIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBindingForControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			InputControl control = (InputControl)objectTranslator.GetObject(L, 2, typeof(InputControl));
			InputBinding? bindingForControl = action.GetBindingForControl(control);
			objectTranslator.PushAny(L, bindingForControl);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBindingIndexForControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			InputControl control = (InputControl)objectTranslator.GetObject(L, 2, typeof(InputControl));
			int bindingIndexForControl = action.GetBindingIndexForControl(control);
			LuaRef.xlua_pushinteger(L, bindingIndexForControl);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBindingDisplayString(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<InputBinding.DisplayStringOptions>(L, 3))
			{
				int bindingIndex = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out InputBinding.DisplayStringOptions v);
				string bindingDisplayString = action.GetBindingDisplayString(bindingIndex, v);
				Lua.lua_pushstring(L, bindingDisplayString);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int bindingIndex2 = LuaRef.xlua_tointeger(L, 2);
				string bindingDisplayString2 = action.GetBindingDisplayString(bindingIndex2);
				Lua.lua_pushstring(L, bindingDisplayString2);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<InputBinding.DisplayStringOptions>(L, 3))
			{
				int bindingIndex3 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out InputBinding.DisplayStringOptions v2);
				string bindingDisplayString3 = action.GetBindingDisplayString(bindingIndex3, out var deviceLayoutName, out var controlPath, v2);
				Lua.lua_pushstring(L, bindingDisplayString3);
				Lua.lua_pushstring(L, deviceLayoutName);
				Lua.lua_pushstring(L, controlPath);
				return 3;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int bindingIndex4 = LuaRef.xlua_tointeger(L, 2);
				string bindingDisplayString4 = action.GetBindingDisplayString(bindingIndex4, out var deviceLayoutName2, out var controlPath2);
				Lua.lua_pushstring(L, bindingDisplayString4);
				Lua.lua_pushstring(L, deviceLayoutName2);
				Lua.lua_pushstring(L, controlPath2);
				return 3;
			}
			if (num == 3 && objectTranslator.Assignable<InputBinding.DisplayStringOptions>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				objectTranslator.Get(L, 2, out InputBinding.DisplayStringOptions v3);
				string text = Lua.lua_tostring(L, 3);
				string bindingDisplayString5 = action.GetBindingDisplayString(v3, text);
				Lua.lua_pushstring(L, bindingDisplayString5);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<InputBinding.DisplayStringOptions>(L, 2))
			{
				objectTranslator.Get(L, 2, out InputBinding.DisplayStringOptions v4);
				string bindingDisplayString6 = action.GetBindingDisplayString(v4);
				Lua.lua_pushstring(L, bindingDisplayString6);
				return 1;
			}
			switch (num)
			{
			case 1:
			{
				string bindingDisplayString8 = action.GetBindingDisplayString();
				Lua.lua_pushstring(L, bindingDisplayString8);
				return 1;
			}
			case 3:
				if (objectTranslator.Assignable<InputBinding>(L, 2) && objectTranslator.Assignable<InputBinding.DisplayStringOptions>(L, 3))
				{
					objectTranslator.Get(L, 2, out InputBinding v5);
					objectTranslator.Get(L, 3, out InputBinding.DisplayStringOptions v6);
					string bindingDisplayString7 = action.GetBindingDisplayString(v5, v6);
					Lua.lua_pushstring(L, bindingDisplayString7);
					return 1;
				}
				break;
			}
			if (num == 2 && objectTranslator.Assignable<InputBinding>(L, 2))
			{
				objectTranslator.Get(L, 2, out InputBinding v7);
				string bindingDisplayString9 = action.GetBindingDisplayString(v7);
				Lua.lua_pushstring(L, bindingDisplayString9);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputAction.GetBindingDisplayString!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ApplyBindingOverride(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<InputBinding>(L, 2))
			{
				objectTranslator.Get(L, 2, out InputBinding v);
				action.ApplyBindingOverride(v);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<InputBinding>(L, 3))
			{
				int bindingIndex = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out InputBinding v2);
				action.ApplyBindingOverride(bindingIndex, v2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				int bindingIndex2 = LuaRef.xlua_tointeger(L, 2);
				string path = Lua.lua_tostring(L, 3);
				action.ApplyBindingOverride(bindingIndex2, path);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				string newPath = Lua.lua_tostring(L, 2);
				string text = Lua.lua_tostring(L, 3);
				string path2 = Lua.lua_tostring(L, 4);
				action.ApplyBindingOverride(newPath, text, path2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string newPath2 = Lua.lua_tostring(L, 2);
				string text2 = Lua.lua_tostring(L, 3);
				action.ApplyBindingOverride(newPath2, text2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string newPath3 = Lua.lua_tostring(L, 2);
				action.ApplyBindingOverride(newPath3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputAction.ApplyBindingOverride!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveBindingOverride(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int bindingIndex = LuaRef.xlua_tointeger(L, 2);
				action.RemoveBindingOverride(bindingIndex);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<InputBinding>(L, 2))
			{
				objectTranslator.Get(L, 2, out InputBinding v);
				action.RemoveBindingOverride(v);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputAction.RemoveBindingOverride!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAllBindingOverrides(IntPtr L)
	{
		try
		{
			((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveAllBindingOverrides();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ApplyBindingOverridesOnMatchingControls(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			InputControl control = (InputControl)objectTranslator.GetObject(L, 2, typeof(InputControl));
			int value = action.ApplyBindingOverridesOnMatchingControls(control);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveBindingOverridesAsJson(IntPtr L)
	{
		try
		{
			string str = ((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SaveBindingOverridesAsJson();
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadBindingOverridesFromJson(IntPtr L)
	{
		try
		{
			InputAction action = (InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string json = Lua.lua_tostring(L, 2);
				bool removeExisting = LuaRef.lua_toboolean(L, 3);
				action.LoadBindingOverridesFromJson(json, removeExisting);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string json2 = Lua.lua_tostring(L, 2);
				action.LoadBindingOverridesFromJson(json2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputAction.LoadBindingOverridesFromJson!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PerformInteractiveRebinding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction action = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int bindingIndex = LuaRef.xlua_tointeger(L, 2);
				InputActionRebindingExtensions.RebindingOperation o = action.PerformInteractiveRebinding(bindingIndex);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 1)
			{
				InputActionRebindingExtensions.RebindingOperation o2 = action.PerformInteractiveRebinding();
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputAction.PerformInteractiveRebinding!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_name(IntPtr L)
	{
		try
		{
			InputAction inputAction = (InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, inputAction.name);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_type(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction inputAction = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, inputAction.type);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_id(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction inputAction = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, inputAction.id);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_expectedControlType(IntPtr L)
	{
		try
		{
			InputAction inputAction = (InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, inputAction.expectedControlType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_processors(IntPtr L)
	{
		try
		{
			InputAction inputAction = (InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, inputAction.processors);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_interactions(IntPtr L)
	{
		try
		{
			InputAction inputAction = (InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, inputAction.interactions);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_actionMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction inputAction = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, inputAction.actionMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bindingMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction inputAction = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, inputAction.bindingMask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bindings(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction inputAction = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, inputAction.bindings);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_controls(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction inputAction = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, inputAction.controls);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_phase(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction inputAction = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, inputAction.phase);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inProgress(IntPtr L)
	{
		try
		{
			InputAction inputAction = (InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, inputAction.inProgress);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enabled(IntPtr L)
	{
		try
		{
			InputAction inputAction = (InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, inputAction.enabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_triggered(IntPtr L)
	{
		try
		{
			InputAction inputAction = (InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, inputAction.triggered);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_activeControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction inputAction = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, inputAction.activeControl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_wantsInitialStateCheck(IntPtr L)
	{
		try
		{
			InputAction inputAction = (InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, inputAction.wantsInitialStateCheck);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_expectedControlType(IntPtr L)
	{
		try
		{
			((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).expectedControlType = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bindingMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputAction inputAction = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out InputBinding? v);
			inputAction.bindingMask = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_wantsInitialStateCheck(IntPtr L)
	{
		try
		{
			((InputAction)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).wantsInitialStateCheck = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_started(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			InputAction inputAction = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			Action<InputAction.CallbackContext> action = objectTranslator.GetDelegate<Action<InputAction.CallbackContext>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<UnityEngine.InputSystem.InputAction.CallbackContext>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					inputAction.started += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					inputAction.started -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputAction.started!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_canceled(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			InputAction inputAction = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			Action<InputAction.CallbackContext> action = objectTranslator.GetDelegate<Action<InputAction.CallbackContext>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<UnityEngine.InputSystem.InputAction.CallbackContext>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					inputAction.canceled += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					inputAction.canceled -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputAction.canceled!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_performed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			InputAction inputAction = (InputAction)objectTranslator.FastGetCSObj(L, 1);
			Action<InputAction.CallbackContext> action = objectTranslator.GetDelegate<Action<InputAction.CallbackContext>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<UnityEngine.InputSystem.InputAction.CallbackContext>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					inputAction.performed += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					inputAction.performed -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputAction.performed!");
		return 0;
	}
}
