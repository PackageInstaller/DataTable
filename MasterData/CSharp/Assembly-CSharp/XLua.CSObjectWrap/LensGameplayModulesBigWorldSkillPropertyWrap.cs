using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldSkillPropertyWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(SkillProperty);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 27, 18, 8);
		Utils.RegisterFunc(L, -3, "SetLastSkillDestination", _m_SetLastSkillDestination);
		Utils.RegisterFunc(L, -3, "SetCastNormalAttackId", _m_SetCastNormalAttackId);
		Utils.RegisterFunc(L, -3, "GetSlotBySkillID", _m_GetSlotBySkillID);
		Utils.RegisterFunc(L, -3, "SetSkills", _m_SetSkills);
		Utils.RegisterFunc(L, -3, "ResetSkillsCoolDown", _m_ResetSkillsCoolDown);
		Utils.RegisterFunc(L, -3, "ResetSkillCoolDown", _m_ResetSkillCoolDown);
		Utils.RegisterFunc(L, -3, "GetSkillPriority", _m_GetSkillPriority);
		Utils.RegisterFunc(L, -3, "GetSkill", _m_GetSkill);
		Utils.RegisterFunc(L, -3, "GetSkillBaseSlotMap", _m_GetSkillBaseSlotMap);
		Utils.RegisterFunc(L, -3, "GetSkillSlotMap", _m_GetSkillSlotMap);
		Utils.RegisterFunc(L, -3, "GetSkillBySlot", _m_GetSkillBySlot);
		Utils.RegisterFunc(L, -3, "GetInTimerBySlot", _m_GetInTimerBySlot);
		Utils.RegisterFunc(L, -3, "SetSkillBySlot", _m_SetSkillBySlot);
		Utils.RegisterFunc(L, -3, "SetNoSlotSkill", _m_SetNoSlotSkill);
		Utils.RegisterFunc(L, -3, "GetNoSlotSkill", _m_GetNoSlotSkill);
		Utils.RegisterFunc(L, -3, "BindSkillSlot", _m_BindSkillSlot);
		Utils.RegisterFunc(L, -3, "UnbindSkillSlot", _m_UnbindSkillSlot);
		Utils.RegisterFunc(L, -3, "ChangeSkillBySlot", _m_ChangeSkillBySlot);
		Utils.RegisterFunc(L, -3, "SetInTimerBySlot", _m_SetInTimerBySlot);
		Utils.RegisterFunc(L, -3, "SetNextCastSkill", _m_SetNextCastSkill);
		Utils.RegisterFunc(L, -3, "DecNextSkillDelayTime", _m_DecNextSkillDelayTime);
		Utils.RegisterFunc(L, -3, "RemoveSkillMapBySlot", _m_RemoveSkillMapBySlot);
		Utils.RegisterFunc(L, -3, "RemoveSkillMapBySkillId", _m_RemoveSkillMapBySkillId);
		Utils.RegisterFunc(L, -3, "RemoveSkill", _m_RemoveSkill);
		Utils.RegisterFunc(L, -3, "CopyKnockBackConfig", _m_CopyKnockBackConfig);
		Utils.RegisterFunc(L, -3, "GetBaseSkillBySlot", _m_GetBaseSkillBySlot);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "translateSpeed", _g_get_translateSpeed);
		Utils.RegisterFunc(L, -2, "logicFrameStartPosition", _g_get_logicFrameStartPosition);
		Utils.RegisterFunc(L, -2, "hasTranslate", _g_get_hasTranslate);
		Utils.RegisterFunc(L, -2, "accumulatedVelocity", _g_get_accumulatedVelocity);
		Utils.RegisterFunc(L, -2, "lastCastNormalAttackId", _g_get_lastCastNormalAttackId);
		Utils.RegisterFunc(L, -2, "lastSkillDestination", _g_get_lastSkillDestination);
		Utils.RegisterFunc(L, -2, "IndependentGroup", _g_get_IndependentGroup);
		Utils.RegisterFunc(L, -2, "targetFrame", _g_get_targetFrame);
		Utils.RegisterFunc(L, -2, "ultraSkillId", _g_get_ultraSkillId);
		Utils.RegisterFunc(L, -2, "attackSkillId", _g_get_attackSkillId);
		Utils.RegisterFunc(L, -2, "evadeSkillId", _g_get_evadeSkillId);
		Utils.RegisterFunc(L, -2, "skills", _g_get_skills);
		Utils.RegisterFunc(L, -2, "nextSkillSlot", _g_get_nextSkillSlot);
		Utils.RegisterFunc(L, -2, "nextSkillDelayedTime", _g_get_nextSkillDelayedTime);
		Utils.RegisterFunc(L, -2, "nextSkillDir", _g_get_nextSkillDir);
		Utils.RegisterFunc(L, -2, "skillInitData", _g_get_skillInitData);
		Utils.RegisterFunc(L, -2, "knockBackConfig", _g_get_knockBackConfig);
		Utils.RegisterFunc(L, -2, "addSkillDynamicHandler", _g_get_addSkillDynamicHandler);
		Utils.RegisterFunc(L, -1, "translateSpeed", _s_set_translateSpeed);
		Utils.RegisterFunc(L, -1, "logicFrameStartPosition", _s_set_logicFrameStartPosition);
		Utils.RegisterFunc(L, -1, "hasTranslate", _s_set_hasTranslate);
		Utils.RegisterFunc(L, -1, "accumulatedVelocity", _s_set_accumulatedVelocity);
		Utils.RegisterFunc(L, -1, "IndependentGroup", _s_set_IndependentGroup);
		Utils.RegisterFunc(L, -1, "targetFrame", _s_set_targetFrame);
		Utils.RegisterFunc(L, -1, "skills", _s_set_skills);
		Utils.RegisterFunc(L, -1, "addSkillDynamicHandler", _s_set_addSkillDynamicHandler);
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
				SkillProperty o = new SkillProperty();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.SkillProperty constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLastSkillDestination(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyVector3 v);
			skillProperty.SetLastSkillDestination(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCastNormalAttackId(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int castNormalAttackId = LuaRef.xlua_tointeger(L, 2);
			skillProperty.SetCastNormalAttackId(castNormalAttackId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSlotBySkillID(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int skillId = LuaRef.xlua_tointeger(L, 2);
			int slotBySkillID = skillProperty.GetSlotBySkillID(skillId);
			LuaRef.xlua_pushinteger(L, slotBySkillID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSkills(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			List<SkillProperty.Skill> skills = (List<SkillProperty.Skill>)objectTranslator.GetObject(L, 2, typeof(List<SkillProperty.Skill>));
			skillProperty.SetSkills(skills);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetSkillsCoolDown(IntPtr L)
	{
		try
		{
			((SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetSkillsCoolDown();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetSkillCoolDown(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			skillProperty.ResetSkillCoolDown(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSkillPriority(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			int skillPriority = skillProperty.GetSkillPriority(id);
			LuaRef.xlua_pushinteger(L, skillPriority);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			SkillProperty.Skill skill = skillProperty.GetSkill(id);
			objectTranslator.Push(L, skill);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSkillBaseSlotMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, SkillProperty.Skill> skillBaseSlotMap = ((SkillProperty)objectTranslator.FastGetCSObj(L, 1)).GetSkillBaseSlotMap();
			objectTranslator.Push(L, skillBaseSlotMap);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSkillSlotMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, SkillProperty.Skill> skillSlotMap = ((SkillProperty)objectTranslator.FastGetCSObj(L, 1)).GetSkillSlotMap();
			objectTranslator.Push(L, skillSlotMap);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSkillBySlot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			int slotType = LuaRef.xlua_tointeger(L, 2);
			SkillProperty.Skill skillBySlot = skillProperty.GetSkillBySlot(slotType);
			objectTranslator.Push(L, skillBySlot);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInTimerBySlot(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int slotType = LuaRef.xlua_tointeger(L, 2);
			bool inTimerBySlot = skillProperty.GetInTimerBySlot(slotType);
			LuaRef.lua_pushboolean(L, inTimerBySlot);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSkillBySlot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.GetObject(L, 2, typeof(SkillProperty.Skill));
			int slotType = LuaRef.xlua_tointeger(L, 3);
			skillProperty.SetSkillBySlot(skill, slotType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetNoSlotSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			SkillProperty.Skill noSlotSkill = (SkillProperty.Skill)objectTranslator.GetObject(L, 2, typeof(SkillProperty.Skill));
			skillProperty.SetNoSlotSkill(noSlotSkill);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNoSlotSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			int skillId = LuaRef.xlua_tointeger(L, 2);
			SkillProperty.Skill noSlotSkill = skillProperty.GetNoSlotSkill(skillId);
			objectTranslator.Push(L, noSlotSkill);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BindSkillSlot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			int slot = LuaRef.xlua_tointeger(L, 2);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.GetObject(L, 3, typeof(SkillProperty.Skill));
			skillProperty.BindSkillSlot(slot, skill);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnbindSkillSlot(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int slot = LuaRef.xlua_tointeger(L, 2);
			skillProperty.UnbindSkillSlot(slot);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeSkillBySlot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			int slot = LuaRef.xlua_tointeger(L, 2);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.GetObject(L, 3, typeof(SkillProperty.Skill));
			bool value = skillProperty.ChangeSkillBySlot(slot, skill);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetInTimerBySlot(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int slotType = LuaRef.xlua_tointeger(L, 2);
			bool value = LuaRef.lua_toboolean(L, 3);
			skillProperty.SetInTimerBySlot(slotType, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetNextCastSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<MyFloat>(L, 3) && objectTranslator.Assignable<MyVector2>(L, 4))
			{
				int slot = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out MyFloat v);
				objectTranslator.Get(L, 4, out MyVector2 v2);
				skillProperty.SetNextCastSkill(slot, v, v2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<MyFloat>(L, 3))
			{
				int slot2 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out MyFloat v3);
				skillProperty.SetNextCastSkill(slot2, v3);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int slot3 = LuaRef.xlua_tointeger(L, 2);
				skillProperty.SetNextCastSkill(slot3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.SkillProperty.SetNextCastSkill!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DecNextSkillDelayTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			skillProperty.DecNextSkillDelayTime(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveSkillMapBySlot(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int slot = LuaRef.xlua_tointeger(L, 2);
			skillProperty.RemoveSkillMapBySlot(slot);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveSkillMapBySkillId(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int skillId = LuaRef.xlua_tointeger(L, 2);
			skillProperty.RemoveSkillMapBySkillId(skillId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveSkill(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = LuaRef.xlua_tointeger(L, 2);
			skillProperty.RemoveSkill(id);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyKnockBackConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			TKnockBack knockBackConfig = (TKnockBack)objectTranslator.GetObject(L, 2, typeof(TKnockBack));
			skillProperty.CopyKnockBackConfig(knockBackConfig);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBaseSkillBySlot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			int slotType = LuaRef.xlua_tointeger(L, 2);
			SkillProperty.Skill baseSkillBySlot = skillProperty.GetBaseSkillBySlot(slotType);
			objectTranslator.Push(L, baseSkillBySlot);
			return 1;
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
			((SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_translateSpeed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, skillProperty.translateSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_logicFrameStartPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, skillProperty.logicFrameStartPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasTranslate(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, skillProperty.hasTranslate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_accumulatedVelocity(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, skillProperty.accumulatedVelocity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastCastNormalAttackId(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skillProperty.lastCastNormalAttackId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastSkillDestination(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skillProperty.lastSkillDestination);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IndependentGroup(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skillProperty.IndependentGroup);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetFrame(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skillProperty.targetFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ultraSkillId(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skillProperty.ultraSkillId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attackSkillId(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skillProperty.attackSkillId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_evadeSkillId(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skillProperty.evadeSkillId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skills(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skillProperty.skills);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nextSkillSlot(IntPtr L)
	{
		try
		{
			SkillProperty skillProperty = (SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skillProperty.nextSkillSlot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nextSkillDelayedTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skillProperty.nextSkillDelayedTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nextSkillDir(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skillProperty.nextSkillDir);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillInitData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skillProperty.skillInitData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_knockBackConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skillProperty.knockBackConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_addSkillDynamicHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skillProperty.addSkillDynamicHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_translateSpeed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			skillProperty.translateSpeed = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_logicFrameStartPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty skillProperty = (SkillProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			skillProperty.logicFrameStartPosition = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hasTranslate(IntPtr L)
	{
		try
		{
			((SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasTranslate = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_accumulatedVelocity(IntPtr L)
	{
		try
		{
			((SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).accumulatedVelocity = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IndependentGroup(IntPtr L)
	{
		try
		{
			((SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IndependentGroup = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetFrame(IntPtr L)
	{
		try
		{
			((SkillProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).targetFrame = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_skills(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SkillProperty)objectTranslator.FastGetCSObj(L, 1)).skills = (List<SkillProperty.Skill>)objectTranslator.GetObject(L, 2, typeof(List<SkillProperty.Skill>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_addSkillDynamicHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SkillProperty)objectTranslator.FastGetCSObj(L, 1)).addSkillDynamicHandler = (EventListHandler<int>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
