using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldCoolDownWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CoolDown);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 11, 7);
		Utils.RegisterFunc(L, -3, "Ready", _m_Ready);
		Utils.RegisterFunc(L, -3, "SetCoolDown", _m_SetCoolDown);
		Utils.RegisterFunc(L, -3, "SetCoolTime", _m_SetCoolTime);
		Utils.RegisterFunc(L, -3, "SetAliveProperty", _m_SetAliveProperty);
		Utils.RegisterFunc(L, -3, "SetOwner", _m_SetOwner);
		Utils.RegisterFunc(L, -3, "InCD", _m_InCD);
		Utils.RegisterFunc(L, -3, "RefreshCoolTime", _m_RefreshCoolTime);
		Utils.RegisterFunc(L, -3, "Cast", _m_Cast);
		Utils.RegisterFunc(L, -3, "SetCurrentCoolTime", _m_SetCurrentCoolTime);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "currentChargeCount", _g_get_currentChargeCount);
		Utils.RegisterFunc(L, -2, "coolDown", _g_get_coolDown);
		Utils.RegisterFunc(L, -2, "minCd", _g_get_minCd);
		Utils.RegisterFunc(L, -2, "skillMinCdPer", _g_get_skillMinCdPer);
		Utils.RegisterFunc(L, -2, "coolDownType", _g_get_coolDownType);
		Utils.RegisterFunc(L, -2, "chargeMaxCount", _g_get_chargeMaxCount);
		Utils.RegisterFunc(L, -2, "isInfiniteCooldown", _g_get_isInfiniteCooldown);
		Utils.RegisterFunc(L, -2, "coolTime", _g_get_coolTime);
		Utils.RegisterFunc(L, -2, "lastCastTime", _g_get_lastCastTime);
		Utils.RegisterFunc(L, -2, "coolDownHintTime", _g_get_coolDownHintTime);
		Utils.RegisterFunc(L, -2, "coolDownCDSlotType", _g_get_coolDownCDSlotType);
		Utils.RegisterFunc(L, -1, "currentChargeCount", _s_set_currentChargeCount);
		Utils.RegisterFunc(L, -1, "coolDownType", _s_set_coolDownType);
		Utils.RegisterFunc(L, -1, "chargeMaxCount", _s_set_chargeMaxCount);
		Utils.RegisterFunc(L, -1, "isInfiniteCooldown", _s_set_isInfiniteCooldown);
		Utils.RegisterFunc(L, -1, "lastCastTime", _s_set_lastCastTime);
		Utils.RegisterFunc(L, -1, "coolDownHintTime", _s_set_coolDownHintTime);
		Utils.RegisterFunc(L, -1, "coolDownCDSlotType", _s_set_coolDownCDSlotType);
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
				CoolDown o = new CoolDown();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.CoolDown constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ready(IntPtr L)
	{
		try
		{
			bool value = ((CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Ready();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCoolDown(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CoolDown coolDown = (CoolDown)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			coolDown.SetCoolDown(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCoolTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CoolDown coolDown = (CoolDown)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			coolDown.SetCoolTime(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAliveProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CoolDown coolDown = (CoolDown)objectTranslator.FastGetCSObj(L, 1);
			AliveProperty aliveProperty = (AliveProperty)objectTranslator.GetObject(L, 2, typeof(AliveProperty));
			coolDown.SetAliveProperty(aliveProperty);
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
			CoolDown coolDown = (CoolDown)objectTranslator.FastGetCSObj(L, 1);
			SkillProperty.Skill owner = (SkillProperty.Skill)objectTranslator.GetObject(L, 2, typeof(SkillProperty.Skill));
			coolDown.SetOwner(owner);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InCD(IntPtr L)
	{
		try
		{
			bool value = ((CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InCD();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshCoolTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CoolDown coolDown = (CoolDown)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			coolDown.RefreshCoolTime(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Cast(IntPtr L)
	{
		try
		{
			((CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Cast();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCurrentCoolTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CoolDown coolDown = (CoolDown)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			coolDown.SetCurrentCoolTime(v);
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
			((CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentChargeCount(IntPtr L)
	{
		try
		{
			CoolDown coolDown = (CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, coolDown.currentChargeCount);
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
			CoolDown coolDown = (CoolDown)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, coolDown.coolDown);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_minCd(IntPtr L)
	{
		try
		{
			CoolDown coolDown = (CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, coolDown.minCd);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillMinCdPer(IntPtr L)
	{
		try
		{
			CoolDown coolDown = (CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, coolDown.skillMinCdPer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_coolDownType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CoolDown coolDown = (CoolDown)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, coolDown.coolDownType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_chargeMaxCount(IntPtr L)
	{
		try
		{
			CoolDown coolDown = (CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, coolDown.chargeMaxCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isInfiniteCooldown(IntPtr L)
	{
		try
		{
			CoolDown coolDown = (CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, coolDown.isInfiniteCooldown);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_coolTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CoolDown coolDown = (CoolDown)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, coolDown.coolTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastCastTime(IntPtr L)
	{
		try
		{
			CoolDown coolDown = (CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, coolDown.lastCastTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_coolDownHintTime(IntPtr L)
	{
		try
		{
			CoolDown coolDown = (CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, coolDown.coolDownHintTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_coolDownCDSlotType(IntPtr L)
	{
		try
		{
			CoolDown coolDown = (CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, coolDown.coolDownCDSlotType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_currentChargeCount(IntPtr L)
	{
		try
		{
			((CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).currentChargeCount = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_coolDownType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CoolDown coolDown = (CoolDown)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECoolDownType v);
			coolDown.coolDownType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_chargeMaxCount(IntPtr L)
	{
		try
		{
			((CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).chargeMaxCount = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isInfiniteCooldown(IntPtr L)
	{
		try
		{
			((CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isInfiniteCooldown = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lastCastTime(IntPtr L)
	{
		try
		{
			((CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lastCastTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_coolDownHintTime(IntPtr L)
	{
		try
		{
			((CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).coolDownHintTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_coolDownCDSlotType(IntPtr L)
	{
		try
		{
			((CoolDown)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).coolDownCDSlotType = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
