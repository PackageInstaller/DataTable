using System;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.WorldModule;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class WorldTriggerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WorldTrigger);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 23, 12, 11);
		Utils.RegisterFunc(L, -3, "OuterUpdate", _m_OuterUpdate);
		Utils.RegisterFunc(L, -3, "InvokeTrigger", _m_InvokeTrigger);
		Utils.RegisterFunc(L, -3, "ResetParam", _m_ResetParam);
		Utils.RegisterFunc(L, -3, "TriggerEnter", _m_TriggerEnter);
		Utils.RegisterFunc(L, -3, "TriggerExit", _m_TriggerExit);
		Utils.RegisterFunc(L, -3, "CharacterEnter", _m_CharacterEnter);
		Utils.RegisterFunc(L, -3, "CharacterExit", _m_CharacterExit);
		Utils.RegisterFunc(L, -3, "ExecuteScript", _m_ExecuteScript);
		Utils.RegisterFunc(L, -3, "PlayEffectAtCollision", _m_PlayEffectAtCollision);
		Utils.RegisterFunc(L, -3, "PlayEffectAtCollisionInScene", _m_PlayEffectAtCollisionInScene);
		Utils.RegisterFunc(L, -3, "ActivateExtraButton", _m_ActivateExtraButton);
		Utils.RegisterFunc(L, -3, "AttackBaseEnterTrigger", _m_AttackBaseEnterTrigger);
		Utils.RegisterFunc(L, -3, "DeceaseRoundAtTrigger", _m_DeceaseRoundAtTrigger);
		Utils.RegisterFunc(L, -3, "StartTimerAtTrigger", _m_StartTimerAtTrigger);
		Utils.RegisterFunc(L, -3, "SetCombatTimeScaleScene", _m_SetCombatTimeScaleScene);
		Utils.RegisterFunc(L, -3, "ResetCombatTimeScaleScene", _m_ResetCombatTimeScaleScene);
		Utils.RegisterFunc(L, -3, "IsNowInCombatTimeScaleEffect", _m_IsNowInCombatTimeScaleEffect);
		Utils.RegisterFunc(L, -3, "PlayCameraEffect", _m_PlayCameraEffect);
		Utils.RegisterFunc(L, -3, "SetEffectOfAliasShow", _m_SetEffectOfAliasShow);
		Utils.RegisterFunc(L, -3, "ChangeCameraPathLag", _m_ChangeCameraPathLag);
		Utils.RegisterFunc(L, -3, "RemoveEffectOfAlias", _m_RemoveEffectOfAlias);
		Utils.RegisterFunc(L, -3, "IsNowInAbyss", _m_IsNowInAbyss);
		Utils.RegisterFunc(L, -3, "SetAbyssOpen", _m_SetAbyssOpen);
		Utils.RegisterFunc(L, -2, "Col", _g_get_Col);
		Utils.RegisterFunc(L, -2, "Desc", _g_get_Desc);
		Utils.RegisterFunc(L, -2, "observedObjects", _g_get_observedObjects);
		Utils.RegisterFunc(L, -2, "destroyAfterEntered", _g_get_destroyAfterEntered);
		Utils.RegisterFunc(L, -2, "allowOutsideTrigger", _g_get_allowOutsideTrigger);
		Utils.RegisterFunc(L, -2, "triggerID", _g_get_triggerID);
		Utils.RegisterFunc(L, -2, "delayTrigger", _g_get_delayTrigger);
		Utils.RegisterFunc(L, -2, "triggerEvent", _g_get_triggerEvent);
		Utils.RegisterFunc(L, -2, "param", _g_get_param);
		Utils.RegisterFunc(L, -2, "triggerTag", _g_get_triggerTag);
		Utils.RegisterFunc(L, -2, "triggerTagCanBeOverride", _g_get_triggerTagCanBeOverride);
		Utils.RegisterFunc(L, -2, "alias", _g_get_alias);
		Utils.RegisterFunc(L, -1, "Desc", _s_set_Desc);
		Utils.RegisterFunc(L, -1, "observedObjects", _s_set_observedObjects);
		Utils.RegisterFunc(L, -1, "destroyAfterEntered", _s_set_destroyAfterEntered);
		Utils.RegisterFunc(L, -1, "allowOutsideTrigger", _s_set_allowOutsideTrigger);
		Utils.RegisterFunc(L, -1, "triggerID", _s_set_triggerID);
		Utils.RegisterFunc(L, -1, "delayTrigger", _s_set_delayTrigger);
		Utils.RegisterFunc(L, -1, "triggerEvent", _s_set_triggerEvent);
		Utils.RegisterFunc(L, -1, "param", _s_set_param);
		Utils.RegisterFunc(L, -1, "triggerTag", _s_set_triggerTag);
		Utils.RegisterFunc(L, -1, "triggerTagCanBeOverride", _s_set_triggerTagCanBeOverride);
		Utils.RegisterFunc(L, -1, "alias", _s_set_alias);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 3, 0, 0);
		Utils.RegisterFunc(L, -4, "EnterOuterUpdate", _m_EnterOuterUpdate_xlua_st_);
		Utils.RegisterFunc(L, -4, "ExitOuterUpdate", _m_ExitOuterUpdate_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (Lua.lua_gettop(L) == 1)
			{
				WorldTrigger o = new WorldTrigger();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to WorldTrigger constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterOuterUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Action o = WorldTrigger.EnterOuterUpdate();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitOuterUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			WorldTrigger.ExitOuterUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OuterUpdate(IntPtr L)
	{
		try
		{
			((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OuterUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeTrigger(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldTrigger worldTrigger = (WorldTrigger)objectTranslator.FastGetCSObj(L, 1);
			Character incomer = (Character)objectTranslator.GetObject(L, 2, typeof(Character));
			Collider other = (Collider)objectTranslator.GetObject(L, 3, typeof(Collider));
			worldTrigger.InvokeTrigger(incomer, other);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetParam(IntPtr L)
	{
		try
		{
			((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetParam();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TriggerEnter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldTrigger worldTrigger = (WorldTrigger)objectTranslator.FastGetCSObj(L, 1);
			Collider other = (Collider)objectTranslator.GetObject(L, 2, typeof(Collider));
			worldTrigger.TriggerEnter(other);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TriggerExit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldTrigger worldTrigger = (WorldTrigger)objectTranslator.FastGetCSObj(L, 1);
			Collider other = (Collider)objectTranslator.GetObject(L, 2, typeof(Collider));
			worldTrigger.TriggerExit(other);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CharacterEnter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldTrigger worldTrigger = (WorldTrigger)objectTranslator.FastGetCSObj(L, 1);
			Character incomer = (Character)objectTranslator.GetObject(L, 2, typeof(Character));
			Collider other = (Collider)objectTranslator.GetObject(L, 3, typeof(Collider));
			worldTrigger.CharacterEnter(incomer, other);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CharacterExit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldTrigger worldTrigger = (WorldTrigger)objectTranslator.FastGetCSObj(L, 1);
			Character incomer = (Character)objectTranslator.GetObject(L, 2, typeof(Character));
			Collider other = (Collider)objectTranslator.GetObject(L, 3, typeof(Collider));
			worldTrigger.CharacterExit(incomer, other);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExecuteScript(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldTrigger trigger = (WorldTrigger)objectTranslator.FastGetCSObj(L, 1);
			string scriptName = Lua.lua_tostring(L, 2);
			string funcName = Lua.lua_tostring(L, 3);
			Character incomer = (Character)objectTranslator.GetObject(L, 4, typeof(Character));
			trigger.ExecuteScript(scriptName, funcName, incomer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayEffectAtCollision(IntPtr L)
	{
		try
		{
			WorldTrigger trigger = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string effName = Lua.lua_tostring(L, 2);
			float x = (float)Lua.lua_tonumber(L, 3);
			float y = (float)Lua.lua_tonumber(L, 4);
			float z = (float)Lua.lua_tonumber(L, 5);
			string alias = Lua.lua_tostring(L, 6);
			trigger.PlayEffectAtCollision(effName, x, y, z, alias);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayEffectAtCollisionInScene(IntPtr L)
	{
		try
		{
			WorldTrigger trigger = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string effName = Lua.lua_tostring(L, 2);
			float x = (float)Lua.lua_tonumber(L, 3);
			float y = (float)Lua.lua_tonumber(L, 4);
			float z = (float)Lua.lua_tonumber(L, 5);
			string alias = Lua.lua_tostring(L, 6);
			trigger.PlayEffectAtCollisionInScene(effName, x, y, z, alias);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActivateExtraButton(IntPtr L)
	{
		try
		{
			((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ActivateExtraButton();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AttackBaseEnterTrigger(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldTrigger trigger = (WorldTrigger)objectTranslator.FastGetCSObj(L, 1);
			object incomer = objectTranslator.GetObject(L, 2, typeof(object));
			trigger.AttackBaseEnterTrigger(incomer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeceaseRoundAtTrigger(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldTrigger trigger = (WorldTrigger)objectTranslator.FastGetCSObj(L, 1);
			object incomer = objectTranslator.GetObject(L, 2, typeof(object));
			trigger.DeceaseRoundAtTrigger(incomer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartTimerAtTrigger(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldTrigger trigger = (WorldTrigger)objectTranslator.FastGetCSObj(L, 1);
			object incomer = objectTranslator.GetObject(L, 2, typeof(object));
			int time = Lua.xlua_tointeger(L, 3);
			trigger.StartTimerAtTrigger(incomer, time);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCombatTimeScaleScene(IntPtr L)
	{
		try
		{
			((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetCombatTimeScaleScene();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetCombatTimeScaleScene(IntPtr L)
	{
		try
		{
			((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetCombatTimeScaleScene();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNowInCombatTimeScaleEffect(IntPtr L)
	{
		try
		{
			bool value = ((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsNowInCombatTimeScaleEffect();
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayCameraEffect(IntPtr L)
	{
		try
		{
			WorldTrigger state = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string effectPath = Lua.lua_tostring(L, 2);
			string alias = Lua.lua_tostring(L, 3);
			state.PlayCameraEffect(effectPath, alias);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEffectOfAliasShow(IntPtr L)
	{
		try
		{
			WorldTrigger state = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string alias = Lua.lua_tostring(L, 2);
			bool show = Lua.lua_toboolean(L, 3);
			state.SetEffectOfAliasShow(alias, show);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeCameraPathLag(IntPtr L)
	{
		try
		{
			WorldTrigger state = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float lag = (float)Lua.lua_tonumber(L, 2);
			float smooth = (float)Lua.lua_tonumber(L, 3);
			float time = (float)Lua.lua_tonumber(L, 4);
			state.ChangeCameraPathLag(lag, smooth, time);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveEffectOfAlias(IntPtr L)
	{
		try
		{
			WorldTrigger state = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string alias = Lua.lua_tostring(L, 2);
			state.RemoveEffectOfAlias(alias);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsNowInAbyss(IntPtr L)
	{
		try
		{
			bool value = ((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsNowInAbyss();
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAbyssOpen(IntPtr L)
	{
		try
		{
			WorldTrigger state = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool show = Lua.lua_toboolean(L, 2);
			state.SetAbyssOpen(show);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Col(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldTrigger worldTrigger = (WorldTrigger)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, worldTrigger.Col);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Desc(IntPtr L)
	{
		try
		{
			WorldTrigger worldTrigger = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, worldTrigger.Desc);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_observedObjects(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldTrigger worldTrigger = (WorldTrigger)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, worldTrigger.observedObjects);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_destroyAfterEntered(IntPtr L)
	{
		try
		{
			WorldTrigger worldTrigger = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, worldTrigger.destroyAfterEntered);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_allowOutsideTrigger(IntPtr L)
	{
		try
		{
			WorldTrigger worldTrigger = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, worldTrigger.allowOutsideTrigger);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_triggerID(IntPtr L)
	{
		try
		{
			WorldTrigger worldTrigger = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, worldTrigger.triggerID);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_delayTrigger(IntPtr L)
	{
		try
		{
			WorldTrigger worldTrigger = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, worldTrigger.delayTrigger);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_triggerEvent(IntPtr L)
	{
		try
		{
			WorldTrigger worldTrigger = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, worldTrigger.triggerEvent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_param(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldTrigger worldTrigger = (WorldTrigger)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, worldTrigger.param);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_triggerTag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldTrigger worldTrigger = (WorldTrigger)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, worldTrigger.triggerTag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_triggerTagCanBeOverride(IntPtr L)
	{
		try
		{
			WorldTrigger worldTrigger = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, worldTrigger.triggerTagCanBeOverride);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_alias(IntPtr L)
	{
		try
		{
			WorldTrigger worldTrigger = (WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, worldTrigger.alias);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Desc(IntPtr L)
	{
		try
		{
			((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Desc = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_observedObjects(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((WorldTrigger)objectTranslator.FastGetCSObj(L, 1)).observedObjects = (GameObject[])objectTranslator.GetObject(L, 2, typeof(GameObject[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_destroyAfterEntered(IntPtr L)
	{
		try
		{
			((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).destroyAfterEntered = Lua.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_allowOutsideTrigger(IntPtr L)
	{
		try
		{
			((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).allowOutsideTrigger = Lua.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_triggerID(IntPtr L)
	{
		try
		{
			((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).triggerID = Lua.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_delayTrigger(IntPtr L)
	{
		try
		{
			((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).delayTrigger = (float)Lua.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_triggerEvent(IntPtr L)
	{
		try
		{
			((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).triggerEvent = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_param(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((WorldTrigger)objectTranslator.FastGetCSObj(L, 1)).param = (WorldTrigger.Param)objectTranslator.GetObject(L, 2, typeof(WorldTrigger.Param));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_triggerTag(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((WorldTrigger)objectTranslator.FastGetCSObj(L, 1)).triggerTag = (CharacterTag)objectTranslator.GetObject(L, 2, typeof(CharacterTag));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_triggerTagCanBeOverride(IntPtr L)
	{
		try
		{
			((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).triggerTagCanBeOverride = Lua.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_alias(IntPtr L)
	{
		try
		{
			((WorldTrigger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).alias = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
