using System;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineInputSystemInputActionRebindingExtensionsRebindingOperationWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(InputActionRebindingExtensions.RebindingOperation);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 28, 12, 0);
		Utils.RegisterFunc(L, -3, "WithAction", _m_WithAction);
		Utils.RegisterFunc(L, -3, "WithMatchingEventsBeingSuppressed", _m_WithMatchingEventsBeingSuppressed);
		Utils.RegisterFunc(L, -3, "WithCancelingThrough", _m_WithCancelingThrough);
		Utils.RegisterFunc(L, -3, "WithExpectedControlType", _m_WithExpectedControlType);
		Utils.RegisterFunc(L, -3, "WithTargetBinding", _m_WithTargetBinding);
		Utils.RegisterFunc(L, -3, "WithBindingMask", _m_WithBindingMask);
		Utils.RegisterFunc(L, -3, "WithBindingGroup", _m_WithBindingGroup);
		Utils.RegisterFunc(L, -3, "WithoutGeneralizingPathOfSelectedControl", _m_WithoutGeneralizingPathOfSelectedControl);
		Utils.RegisterFunc(L, -3, "WithRebindAddingNewBinding", _m_WithRebindAddingNewBinding);
		Utils.RegisterFunc(L, -3, "WithMagnitudeHavingToBeGreaterThan", _m_WithMagnitudeHavingToBeGreaterThan);
		Utils.RegisterFunc(L, -3, "WithoutIgnoringNoisyControls", _m_WithoutIgnoringNoisyControls);
		Utils.RegisterFunc(L, -3, "WithControlsHavingToMatchPath", _m_WithControlsHavingToMatchPath);
		Utils.RegisterFunc(L, -3, "WithControlsExcluding", _m_WithControlsExcluding);
		Utils.RegisterFunc(L, -3, "WithTimeout", _m_WithTimeout);
		Utils.RegisterFunc(L, -3, "OnComplete", _m_OnComplete);
		Utils.RegisterFunc(L, -3, "OnCancel", _m_OnCancel);
		Utils.RegisterFunc(L, -3, "OnPotentialMatch", _m_OnPotentialMatch);
		Utils.RegisterFunc(L, -3, "OnGeneratePath", _m_OnGeneratePath);
		Utils.RegisterFunc(L, -3, "OnComputeScore", _m_OnComputeScore);
		Utils.RegisterFunc(L, -3, "OnApplyBinding", _m_OnApplyBinding);
		Utils.RegisterFunc(L, -3, "OnMatchWaitForAnother", _m_OnMatchWaitForAnother);
		Utils.RegisterFunc(L, -3, "Start", _m_Start);
		Utils.RegisterFunc(L, -3, "Cancel", _m_Cancel);
		Utils.RegisterFunc(L, -3, "Complete", _m_Complete);
		Utils.RegisterFunc(L, -3, "AddCandidate", _m_AddCandidate);
		Utils.RegisterFunc(L, -3, "RemoveCandidate", _m_RemoveCandidate);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -2, "action", _g_get_action);
		Utils.RegisterFunc(L, -2, "bindingMask", _g_get_bindingMask);
		Utils.RegisterFunc(L, -2, "candidates", _g_get_candidates);
		Utils.RegisterFunc(L, -2, "scores", _g_get_scores);
		Utils.RegisterFunc(L, -2, "magnitudes", _g_get_magnitudes);
		Utils.RegisterFunc(L, -2, "selectedControl", _g_get_selectedControl);
		Utils.RegisterFunc(L, -2, "started", _g_get_started);
		Utils.RegisterFunc(L, -2, "completed", _g_get_completed);
		Utils.RegisterFunc(L, -2, "canceled", _g_get_canceled);
		Utils.RegisterFunc(L, -2, "startTime", _g_get_startTime);
		Utils.RegisterFunc(L, -2, "timeout", _g_get_timeout);
		Utils.RegisterFunc(L, -2, "expectedControlType", _g_get_expectedControlType);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterObject(L, translator, -4, "kDefaultMagnitudeThreshold", 0.2f);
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
				InputActionRebindingExtensions.RebindingOperation o = new InputActionRebindingExtensions.RebindingOperation();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputActionRebindingExtensions.RebindingOperation constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			InputAction action = (InputAction)objectTranslator.GetObject(L, 2, typeof(InputAction));
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.WithAction(action);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithMatchingEventsBeingSuppressed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool value = LuaRef.lua_toboolean(L, 2);
				InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.WithMatchingEventsBeingSuppressed(value);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 1)
			{
				InputActionRebindingExtensions.RebindingOperation o2 = rebindingOperation.WithMatchingEventsBeingSuppressed();
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputActionRebindingExtensions.RebindingOperation.WithMatchingEventsBeingSuppressed!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithCancelingThrough(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string binding = Lua.lua_tostring(L, 2);
				InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.WithCancelingThrough(binding);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<InputControl>(L, 2))
			{
				InputControl control = (InputControl)objectTranslator.GetObject(L, 2, typeof(InputControl));
				InputActionRebindingExtensions.RebindingOperation o2 = rebindingOperation.WithCancelingThrough(control);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputActionRebindingExtensions.RebindingOperation.WithCancelingThrough!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithExpectedControlType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string layoutName = Lua.lua_tostring(L, 2);
				InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.WithExpectedControlType(layoutName);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Type>(L, 2))
			{
				Type type = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
				InputActionRebindingExtensions.RebindingOperation o2 = rebindingOperation.WithExpectedControlType(type);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputActionRebindingExtensions.RebindingOperation.WithExpectedControlType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithTargetBinding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			int bindingIndex = LuaRef.xlua_tointeger(L, 2);
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.WithTargetBinding(bindingIndex);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithBindingMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out InputBinding? v);
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.WithBindingMask(v);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithBindingGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			string text = Lua.lua_tostring(L, 2);
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.WithBindingGroup(text);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithoutGeneralizingPathOfSelectedControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation o = ((InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1)).WithoutGeneralizingPathOfSelectedControl();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithRebindAddingNewBinding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string text = Lua.lua_tostring(L, 2);
				InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.WithRebindAddingNewBinding(text);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 1)
			{
				InputActionRebindingExtensions.RebindingOperation o2 = rebindingOperation.WithRebindAddingNewBinding();
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputActionRebindingExtensions.RebindingOperation.WithRebindAddingNewBinding!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithMagnitudeHavingToBeGreaterThan(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			float magnitude = (float)LuaRef.lua_tonumber(L, 2);
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.WithMagnitudeHavingToBeGreaterThan(magnitude);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithoutIgnoringNoisyControls(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation o = ((InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1)).WithoutIgnoringNoisyControls();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithControlsHavingToMatchPath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			string path = Lua.lua_tostring(L, 2);
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.WithControlsHavingToMatchPath(path);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithControlsExcluding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			string path = Lua.lua_tostring(L, 2);
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.WithControlsExcluding(path);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithTimeout(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			float timeInSeconds = (float)LuaRef.lua_tonumber(L, 2);
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.WithTimeout(timeInSeconds);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnComplete(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			Action<InputActionRebindingExtensions.RebindingOperation> callback = objectTranslator.GetDelegate<Action<InputActionRebindingExtensions.RebindingOperation>>(L, 2);
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.OnComplete(callback);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCancel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			Action<InputActionRebindingExtensions.RebindingOperation> callback = objectTranslator.GetDelegate<Action<InputActionRebindingExtensions.RebindingOperation>>(L, 2);
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.OnCancel(callback);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPotentialMatch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			Action<InputActionRebindingExtensions.RebindingOperation> callback = objectTranslator.GetDelegate<Action<InputActionRebindingExtensions.RebindingOperation>>(L, 2);
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.OnPotentialMatch(callback);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnGeneratePath(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			Func<InputControl, string> callback = objectTranslator.GetDelegate<Func<InputControl, string>>(L, 2);
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.OnGeneratePath(callback);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnComputeScore(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			Func<InputControl, InputEventPtr, float> callback = objectTranslator.GetDelegate<Func<InputControl, InputEventPtr, float>>(L, 2);
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.OnComputeScore(callback);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnApplyBinding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			Action<InputActionRebindingExtensions.RebindingOperation, string> callback = objectTranslator.GetDelegate<Action<InputActionRebindingExtensions.RebindingOperation, string>>(L, 2);
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.OnApplyBinding(callback);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnMatchWaitForAnother(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			float seconds = (float)LuaRef.lua_tonumber(L, 2);
			InputActionRebindingExtensions.RebindingOperation o = rebindingOperation.OnMatchWaitForAnother(seconds);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Start(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation o = ((InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1)).Start();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Cancel(IntPtr L)
	{
		try
		{
			((InputActionRebindingExtensions.RebindingOperation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Cancel();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Complete(IntPtr L)
	{
		try
		{
			((InputActionRebindingExtensions.RebindingOperation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Complete();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddCandidate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<InputControl>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				InputControl control = (InputControl)objectTranslator.GetObject(L, 2, typeof(InputControl));
				float score = (float)LuaRef.lua_tonumber(L, 3);
				float magnitude = (float)LuaRef.lua_tonumber(L, 4);
				rebindingOperation.AddCandidate(control, score, magnitude);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<InputControl>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				InputControl control2 = (InputControl)objectTranslator.GetObject(L, 2, typeof(InputControl));
				float score2 = (float)LuaRef.lua_tonumber(L, 3);
				rebindingOperation.AddCandidate(control2, score2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.InputSystem.InputActionRebindingExtensions.RebindingOperation.AddCandidate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveCandidate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			InputControl control = (InputControl)objectTranslator.GetObject(L, 2, typeof(InputControl));
			rebindingOperation.RemoveCandidate(control);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((InputActionRebindingExtensions.RebindingOperation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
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
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation o = ((InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1)).Reset();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_action(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, rebindingOperation.action);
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
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, rebindingOperation.bindingMask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_candidates(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, rebindingOperation.candidates);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_scores(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, rebindingOperation.scores);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_magnitudes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, rebindingOperation.magnitudes);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_selectedControl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, rebindingOperation.selectedControl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_started(IntPtr L)
	{
		try
		{
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, rebindingOperation.started);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_completed(IntPtr L)
	{
		try
		{
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, rebindingOperation.completed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canceled(IntPtr L)
	{
		try
		{
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, rebindingOperation.canceled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_startTime(IntPtr L)
	{
		try
		{
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, rebindingOperation.startTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timeout(IntPtr L)
	{
		try
		{
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, rebindingOperation.timeout);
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
			InputActionRebindingExtensions.RebindingOperation rebindingOperation = (InputActionRebindingExtensions.RebindingOperation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, rebindingOperation.expectedControlType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
