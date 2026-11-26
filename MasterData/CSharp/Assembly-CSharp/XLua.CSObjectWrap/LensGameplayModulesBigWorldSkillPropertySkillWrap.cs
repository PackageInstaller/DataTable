using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldSkillPropertySkillWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(SkillProperty.Skill);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 8, 28, 24);
		Utils.RegisterFunc(L, -3, "SetSkillPlayer", _m_SetSkillPlayer);
		Utils.RegisterFunc(L, -3, "ResetCDToDefault", _m_ResetCDToDefault);
		Utils.RegisterFunc(L, -3, "Ready", _m_Ready);
		Utils.RegisterFunc(L, -3, "SetLevel", _m_SetLevel);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "SetOwner", _m_SetOwner);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "CanReleaseSkill", _m_CanReleaseSkill);
		Utils.RegisterFunc(L, -2, "id", _g_get_id);
		Utils.RegisterFunc(L, -2, "coolDown", _g_get_coolDown);
		Utils.RegisterFunc(L, -2, "conditionType", _g_get_conditionType);
		Utils.RegisterFunc(L, -2, "conditionValue", _g_get_conditionValue);
		Utils.RegisterFunc(L, -2, "priority", _g_get_priority);
		Utils.RegisterFunc(L, -2, "skillDistance", _g_get_skillDistance);
		Utils.RegisterFunc(L, -2, "isPassive", _g_get_isPassive);
		Utils.RegisterFunc(L, -2, "skillConfig", _g_get_skillConfig);
		Utils.RegisterFunc(L, -2, "config", _g_get_config);
		Utils.RegisterFunc(L, -2, "selfCDGroup", _g_get_selfCDGroup);
		Utils.RegisterFunc(L, -2, "selfCD", _g_get_selfCD);
		Utils.RegisterFunc(L, -2, "publicCDGroup", _g_get_publicCDGroup);
		Utils.RegisterFunc(L, -2, "publicCD", _g_get_publicCD);
		Utils.RegisterFunc(L, -2, "GCD", _g_get_GCD);
		Utils.RegisterFunc(L, -2, "aiCastPriority", _g_get_aiCastPriority);
		Utils.RegisterFunc(L, -2, "aiCastWeight", _g_get_aiCastWeight);
		Utils.RegisterFunc(L, -2, "attackTokenNeeded", _g_get_attackTokenNeeded);
		Utils.RegisterFunc(L, -2, "lockTargetPosition", _g_get_lockTargetPosition);
		Utils.RegisterFunc(L, -2, "lockTargetForward", _g_get_lockTargetForward);
		Utils.RegisterFunc(L, -2, "petResponseSp", _g_get_petResponseSp);
		Utils.RegisterFunc(L, -2, "skillLevel", _g_get_skillLevel);
		Utils.RegisterFunc(L, -2, "emotionIndex", _g_get_emotionIndex);
		Utils.RegisterFunc(L, -2, "owner", _g_get_owner);
		Utils.RegisterFunc(L, -2, "CanReleaseState", _g_get_CanReleaseState);
		Utils.RegisterFunc(L, -2, "skillPlayer", _g_get_skillPlayer);
		Utils.RegisterFunc(L, -2, "objIndex", _g_get_objIndex);
		Utils.RegisterFunc(L, -2, "version", _g_get_version);
		Utils.RegisterFunc(L, -2, "hasLockTarget", _g_get_hasLockTarget);
		Utils.RegisterFunc(L, -1, "id", _s_set_id);
		Utils.RegisterFunc(L, -1, "coolDown", _s_set_coolDown);
		Utils.RegisterFunc(L, -1, "conditionType", _s_set_conditionType);
		Utils.RegisterFunc(L, -1, "conditionValue", _s_set_conditionValue);
		Utils.RegisterFunc(L, -1, "priority", _s_set_priority);
		Utils.RegisterFunc(L, -1, "skillDistance", _s_set_skillDistance);
		Utils.RegisterFunc(L, -1, "isPassive", _s_set_isPassive);
		Utils.RegisterFunc(L, -1, "skillConfig", _s_set_skillConfig);
		Utils.RegisterFunc(L, -1, "config", _s_set_config);
		Utils.RegisterFunc(L, -1, "selfCDGroup", _s_set_selfCDGroup);
		Utils.RegisterFunc(L, -1, "selfCD", _s_set_selfCD);
		Utils.RegisterFunc(L, -1, "publicCDGroup", _s_set_publicCDGroup);
		Utils.RegisterFunc(L, -1, "publicCD", _s_set_publicCD);
		Utils.RegisterFunc(L, -1, "GCD", _s_set_GCD);
		Utils.RegisterFunc(L, -1, "aiCastPriority", _s_set_aiCastPriority);
		Utils.RegisterFunc(L, -1, "aiCastWeight", _s_set_aiCastWeight);
		Utils.RegisterFunc(L, -1, "attackTokenNeeded", _s_set_attackTokenNeeded);
		Utils.RegisterFunc(L, -1, "lockTargetPosition", _s_set_lockTargetPosition);
		Utils.RegisterFunc(L, -1, "lockTargetForward", _s_set_lockTargetForward);
		Utils.RegisterFunc(L, -1, "petResponseSp", _s_set_petResponseSp);
		Utils.RegisterFunc(L, -1, "emotionIndex", _s_set_emotionIndex);
		Utils.RegisterFunc(L, -1, "objIndex", _s_set_objIndex);
		Utils.RegisterFunc(L, -1, "version", _s_set_version);
		Utils.RegisterFunc(L, -1, "hasLockTarget", _s_set_hasLockTarget);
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
				SkillProperty.Skill o = new SkillProperty.Skill();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.SkillProperty.Skill constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSkillPlayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			SkillPlayer skillPlayer = (SkillPlayer)objectTranslator.GetObject(L, 2, typeof(SkillPlayer));
			skill.SetSkillPlayer(skillPlayer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetCDToDefault(IntPtr L)
	{
		try
		{
			((SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetCDToDefault();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ready(IntPtr L)
	{
		try
		{
			bool value = ((SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Ready();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLevel(IntPtr L)
	{
		try
		{
			SkillProperty.Skill skill = (SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int level = LuaRef.xlua_tointeger(L, 2);
			skill.SetLevel(level);
			return 0;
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
			((SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOwner(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle owner = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			skill.SetOwner(owner);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			skill.Update(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanReleaseSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			AliveData data = (AliveData)objectTranslator.GetObject(L, 2, typeof(AliveData));
			bool value = skill.CanReleaseSkill(data);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_id(IntPtr L)
	{
		try
		{
			SkillProperty.Skill skill = (SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skill.id);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_coolDown(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.coolDown);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_conditionType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.conditionType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_conditionValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.conditionValue);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_priority(IntPtr L)
	{
		try
		{
			SkillProperty.Skill skill = (SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skill.priority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillDistance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.skillDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPassive(IntPtr L)
	{
		try
		{
			SkillProperty.Skill skill = (SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, skill.isPassive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.skillConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_config(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.config);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_selfCDGroup(IntPtr L)
	{
		try
		{
			SkillProperty.Skill skill = (SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skill.selfCDGroup);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_selfCD(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.selfCD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_publicCDGroup(IntPtr L)
	{
		try
		{
			SkillProperty.Skill skill = (SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skill.publicCDGroup);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_publicCD(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.publicCD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GCD(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.GCD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_aiCastPriority(IntPtr L)
	{
		try
		{
			SkillProperty.Skill skill = (SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skill.aiCastPriority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_aiCastWeight(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.aiCastWeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attackTokenNeeded(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.attackTokenNeeded);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockTargetPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.lockTargetPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockTargetForward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.lockTargetForward);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petResponseSp(IntPtr L)
	{
		try
		{
			SkillProperty.Skill skill = (SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, skill.petResponseSp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillLevel(IntPtr L)
	{
		try
		{
			SkillProperty.Skill skill = (SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skill.skillLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_emotionIndex(IntPtr L)
	{
		try
		{
			SkillProperty.Skill skill = (SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skill.emotionIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_owner(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.owner);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CanReleaseState(IntPtr L)
	{
		try
		{
			SkillProperty.Skill skill = (SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, skill.CanReleaseState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillPlayer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, skill.skillPlayer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_objIndex(IntPtr L)
	{
		try
		{
			SkillProperty.Skill skill = (SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, skill.objIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_version(IntPtr L)
	{
		try
		{
			SkillProperty.Skill skill = (SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, skill.version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasLockTarget(IntPtr L)
	{
		try
		{
			SkillProperty.Skill skill = (SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, skill.hasLockTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_id(IntPtr L)
	{
		try
		{
			((SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).id = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_coolDown(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1)).coolDown = (CoolDown)objectTranslator.GetObject(L, 2, typeof(CoolDown));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_conditionType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ESkillConditionType v);
			skill.conditionType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_conditionValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1)).conditionValue = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_priority(IntPtr L)
	{
		try
		{
			((SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).priority = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_skillDistance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			skill.skillDistance = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isPassive(IntPtr L)
	{
		try
		{
			((SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isPassive = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_skillConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TDSkill v);
			skill.skillConfig = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_config(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TDSkillsubLogic v);
			skill.config = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_selfCDGroup(IntPtr L)
	{
		try
		{
			((SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).selfCDGroup = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_selfCD(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			skill.selfCD = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_publicCDGroup(IntPtr L)
	{
		try
		{
			((SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).publicCDGroup = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_publicCD(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			skill.publicCD = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_GCD(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			skill.GCD = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_aiCastPriority(IntPtr L)
	{
		try
		{
			((SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).aiCastPriority = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_aiCastWeight(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			skill.aiCastWeight = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_attackTokenNeeded(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			skill.attackTokenNeeded = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lockTargetPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyVector3 v);
			skill.lockTargetPosition = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lockTargetForward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SkillProperty.Skill skill = (SkillProperty.Skill)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyVector3 v);
			skill.lockTargetForward = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petResponseSp(IntPtr L)
	{
		try
		{
			((SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).petResponseSp = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_emotionIndex(IntPtr L)
	{
		try
		{
			((SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).emotionIndex = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_objIndex(IntPtr L)
	{
		try
		{
			((SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).objIndex = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_version(IntPtr L)
	{
		try
		{
			((SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).version = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hasLockTarget(IntPtr L)
	{
		try
		{
			((SkillProperty.Skill)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasLockTarget = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
