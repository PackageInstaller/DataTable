using System;
using GameLogic.GameModules.CombatModule;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameLogicGameModulesCombatModuleDCombaterStateAttackWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DCombaterStateAttack);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 11, 3);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "CreateAction", _m_CreateAction);
		Utils.RegisterFunc(L, -2, "ActionData", _g_get_ActionData);
		Utils.RegisterFunc(L, -2, "MoveCanInterrupt", _g_get_MoveCanInterrupt);
		Utils.RegisterFunc(L, -2, "InComboAttack", _g_get_InComboAttack);
		Utils.RegisterFunc(L, -2, "NextSkillAction", _g_get_NextSkillAction);
		Utils.RegisterFunc(L, -2, "SkillActionId", _g_get_SkillActionId);
		Utils.RegisterFunc(L, -2, "AttackType", _g_get_AttackType);
		Utils.RegisterFunc(L, -2, "Priority", _g_get_Priority);
		Utils.RegisterFunc(L, -2, "Type", _g_get_Type);
		Utils.RegisterFunc(L, -2, "Action", _g_get_Action);
		Utils.RegisterFunc(L, -2, "ActionName", _g_get_ActionName);
		Utils.RegisterFunc(L, -2, "_turnScheme", _g_get__turnScheme);
		Utils.RegisterFunc(L, -1, "Action", _s_set_Action);
		Utils.RegisterFunc(L, -1, "ActionName", _s_set_ActionName);
		Utils.RegisterFunc(L, -1, "_turnScheme", _s_set__turnScheme);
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
			if (Lua.lua_gettop(L) == 1)
			{
				DCombaterStateAttack o = new DCombaterStateAttack();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombaterStateAttack constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombaterStateAttack dCombaterStateAttack = (DCombaterStateAttack)objectTranslator.FastGetCSObj(L, 1);
			float deltaTime_ori = (float)Lua.lua_tonumber(L, 2);
			float deltaTime_scaled = (float)Lua.lua_tonumber(L, 3);
			DCombatDefine.State state = dCombaterStateAttack.Update(deltaTime_ori, deltaTime_scaled);
			objectTranslator.Push(L, state);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateAction(IntPtr L)
	{
		try
		{
			DCombaterStateAttack dCombaterStateAttack = (DCombaterStateAttack)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string action = Lua.lua_tostring(L, 2);
			int actionId = Lua.xlua_tointeger(L, 3);
			dCombaterStateAttack.CreateAction(action, actionId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ActionData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombaterStateAttack dCombaterStateAttack = (DCombaterStateAttack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombaterStateAttack.ActionData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MoveCanInterrupt(IntPtr L)
	{
		try
		{
			DCombaterStateAttack dCombaterStateAttack = (DCombaterStateAttack)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombaterStateAttack.MoveCanInterrupt);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InComboAttack(IntPtr L)
	{
		try
		{
			DCombaterStateAttack dCombaterStateAttack = (DCombaterStateAttack)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombaterStateAttack.InComboAttack);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NextSkillAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombaterStateAttack dCombaterStateAttack = (DCombaterStateAttack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombaterStateAttack.NextSkillAction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SkillActionId(IntPtr L)
	{
		try
		{
			DCombaterStateAttack dCombaterStateAttack = (DCombaterStateAttack)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombaterStateAttack.SkillActionId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AttackType(IntPtr L)
	{
		try
		{
			DCombaterStateAttack dCombaterStateAttack = (DCombaterStateAttack)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombaterStateAttack.AttackType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Priority(IntPtr L)
	{
		try
		{
			DCombaterStateAttack dCombaterStateAttack = (DCombaterStateAttack)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombaterStateAttack.Priority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Type(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombaterStateAttack dCombaterStateAttack = (DCombaterStateAttack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombaterStateAttack.Type);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Action(IntPtr L)
	{
		try
		{
			DCombaterStateAttack dCombaterStateAttack = (DCombaterStateAttack)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, dCombaterStateAttack.Action);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ActionName(IntPtr L)
	{
		try
		{
			DCombaterStateAttack dCombaterStateAttack = (DCombaterStateAttack)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, dCombaterStateAttack.ActionName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get__turnScheme(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombaterStateAttack dCombaterStateAttack = (DCombaterStateAttack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombaterStateAttack._turnScheme);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Action(IntPtr L)
	{
		try
		{
			((DCombaterStateAttack)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Action = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ActionName(IntPtr L)
	{
		try
		{
			((DCombaterStateAttack)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ActionName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set__turnScheme(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombaterStateAttack dCombaterStateAttack = (DCombaterStateAttack)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EnumTurnScheme v);
			dCombaterStateAttack._turnScheme = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
