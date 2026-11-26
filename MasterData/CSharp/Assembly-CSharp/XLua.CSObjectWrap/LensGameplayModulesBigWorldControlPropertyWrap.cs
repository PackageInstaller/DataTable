using System;
using Lens.Gameplay.Modules.BigWorld;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldControlPropertyWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ControlProperty);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 49, 50, 9);
		Utils.RegisterFunc(L, -3, "cannotSearch", _m_cannotSearch);
		Utils.RegisterFunc(L, -3, "SetAllowMoveType", _m_SetAllowMoveType);
		Utils.RegisterFunc(L, -3, "SetIsRoadFirst", _m_SetIsRoadFirst);
		Utils.RegisterFunc(L, -3, "SetDefaultMoveType", _m_SetDefaultMoveType);
		Utils.RegisterFunc(L, -3, "SetStealthCounter", _m_SetStealthCounter);
		Utils.RegisterFunc(L, -3, "SetEntityId", _m_SetEntityId);
		Utils.RegisterFunc(L, -3, "SetLogicActive", _m_SetLogicActive);
		Utils.RegisterFunc(L, -3, "ClearLogicSourceType", _m_ClearLogicSourceType);
		Utils.RegisterFunc(L, -3, "CheckLogicSourceType", _m_CheckLogicSourceType);
		Utils.RegisterFunc(L, -3, "SetShow", _m_SetShow);
		Utils.RegisterFunc(L, -3, "ClearShowSourceType", _m_ClearShowSourceType);
		Utils.RegisterFunc(L, -3, "CheckShowSourceType", _m_CheckShowSourceType);
		Utils.RegisterFunc(L, -3, "SetColliderActive", _m_SetColliderActive);
		Utils.RegisterFunc(L, -3, "ClearColliderSourceType", _m_ClearColliderSourceType);
		Utils.RegisterFunc(L, -3, "CheckColliderSourceType", _m_CheckColliderSourceType);
		Utils.RegisterFunc(L, -3, "SetBackground", _m_SetBackground);
		Utils.RegisterFunc(L, -3, "SetIgnoreSkillReleaseCheck", _m_SetIgnoreSkillReleaseCheck);
		Utils.RegisterFunc(L, -3, "SetTimelineTarget", _m_SetTimelineTarget);
		Utils.RegisterFunc(L, -3, "SetDodgeRecoverTime", _m_SetDodgeRecoverTime);
		Utils.RegisterFunc(L, -3, "SetFallFreezeFrame", _m_SetFallFreezeFrame);
		Utils.RegisterFunc(L, -3, "SetInAir", _m_SetInAir);
		Utils.RegisterFunc(L, -3, "SetKnockUpStartHeight", _m_SetKnockUpStartHeight);
		Utils.RegisterFunc(L, -3, "SetCanRotate", _m_SetCanRotate);
		Utils.RegisterFunc(L, -3, "SetFreezeSkillSlot", _m_SetFreezeSkillSlot);
		Utils.RegisterFunc(L, -3, "SetRelieveWaterAreaRestrictions", _m_SetRelieveWaterAreaRestrictions);
		Utils.RegisterFunc(L, -3, "CanForceReceiveInputType", _m_CanForceReceiveInputType);
		Utils.RegisterFunc(L, -3, "AddStealthCounter", _m_AddStealthCounter);
		Utils.RegisterFunc(L, -3, "RemoveStealthCounter", _m_RemoveStealthCounter);
		Utils.RegisterFunc(L, -3, "GetFreezeSkillSlotCounter", _m_GetFreezeSkillSlotCounter);
		Utils.RegisterFunc(L, -3, "SetCanBeInterrupted", _m_SetCanBeInterrupted);
		Utils.RegisterFunc(L, -3, "SetForceReceiveInput", _m_SetForceReceiveInput);
		Utils.RegisterFunc(L, -3, "SetInterruptSkill", _m_SetInterruptSkill);
		Utils.RegisterFunc(L, -3, "SetCanMove", _m_SetCanMove);
		Utils.RegisterFunc(L, -3, "SetCanSkillMove", _m_SetCanSkillMove);
		Utils.RegisterFunc(L, -3, "SetCanMoveInSkilling", _m_SetCanMoveInSkilling);
		Utils.RegisterFunc(L, -3, "SetWeakState", _m_SetWeakState);
		Utils.RegisterFunc(L, -3, "GetWeakState", _m_GetWeakState);
		Utils.RegisterFunc(L, -3, "SetCanAttack", _m_SetCanAttack);
		Utils.RegisterFunc(L, -3, "SetCanSkill", _m_SetCanSkill);
		Utils.RegisterFunc(L, -3, "SetCanPopperPartySkill", _m_SetCanPopperPartySkill);
		Utils.RegisterFunc(L, -3, "SetCanUseGravity", _m_SetCanUseGravity);
		Utils.RegisterFunc(L, -3, "SetMovementDirectionType", _m_SetMovementDirectionType);
		Utils.RegisterFunc(L, -3, "SetMoveSpeed", _m_SetMoveSpeed);
		Utils.RegisterFunc(L, -3, "AddControlElementMask", _m_AddControlElementMask);
		Utils.RegisterFunc(L, -3, "RemoveControlElementMask", _m_RemoveControlElementMask);
		Utils.RegisterFunc(L, -3, "HasControlElement", _m_HasControlElement);
		Utils.RegisterFunc(L, -3, "UnderControl", _m_UnderControl);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "OnReborn", _m_OnReborn);
		Utils.RegisterFunc(L, -2, "m_entityLogicActiveData", _g_get_m_entityLogicActiveData);
		Utils.RegisterFunc(L, -2, "m_entityShowActiveData", _g_get_m_entityShowActiveData);
		Utils.RegisterFunc(L, -2, "m_entityColldierActiveData", _g_get_m_entityColldierActiveData);
		Utils.RegisterFunc(L, -2, "dodgeRecoverTime", _g_get_dodgeRecoverTime);
		Utils.RegisterFunc(L, -2, "waterAreaRestrictions", _g_get_waterAreaRestrictions);
		Utils.RegisterFunc(L, -2, "stealthCounter", _g_get_stealthCounter);
		Utils.RegisterFunc(L, -2, "stealthElementTempData", _g_get_stealthElementTempData);
		Utils.RegisterFunc(L, -2, "stealthFade", _g_get_stealthFade);
		Utils.RegisterFunc(L, -2, "rageCounter", _g_get_rageCounter);
		Utils.RegisterFunc(L, -2, "timelineTarget", _g_get_timelineTarget);
		Utils.RegisterFunc(L, -2, "logicActive", _g_get_logicActive);
		Utils.RegisterFunc(L, -2, "show", _g_get_show);
		Utils.RegisterFunc(L, -2, "colliderActive", _g_get_colliderActive);
		Utils.RegisterFunc(L, -2, "inWeakState", _g_get_inWeakState);
		Utils.RegisterFunc(L, -2, "canBeInterrupted", _g_get_canBeInterrupted);
		Utils.RegisterFunc(L, -2, "interruptSkill", _g_get_interruptSkill);
		Utils.RegisterFunc(L, -2, "ignoreSkillReleaseCheck", _g_get_ignoreSkillReleaseCheck);
		Utils.RegisterFunc(L, -2, "canMove", _g_get_canMove);
		Utils.RegisterFunc(L, -2, "canSkillMove", _g_get_canSkillMove);
		Utils.RegisterFunc(L, -2, "canMoveInSkilling", _g_get_canMoveInSkilling);
		Utils.RegisterFunc(L, -2, "canSkill", _g_get_canSkill);
		Utils.RegisterFunc(L, -2, "canPopperPartySkill", _g_get_canPopperPartySkill);
		Utils.RegisterFunc(L, -2, "isStealth", _g_get_isStealth);
		Utils.RegisterFunc(L, -2, "isRage", _g_get_isRage);
		Utils.RegisterFunc(L, -2, "canRotate", _g_get_canRotate);
		Utils.RegisterFunc(L, -2, "useGravity", _g_get_useGravity);
		Utils.RegisterFunc(L, -2, "canJump", _g_get_canJump);
		Utils.RegisterFunc(L, -2, "canDodge", _g_get_canDodge);
		Utils.RegisterFunc(L, -2, "canSkillSlot2", _g_get_canSkillSlot2);
		Utils.RegisterFunc(L, -2, "canSkillSlot3", _g_get_canSkillSlot3);
		Utils.RegisterFunc(L, -2, "canSkillSlot4", _g_get_canSkillSlot4);
		Utils.RegisterFunc(L, -2, "fallFreezeFrame", _g_get_fallFreezeFrame);
		Utils.RegisterFunc(L, -2, "moveSpeed", _g_get_moveSpeed);
		Utils.RegisterFunc(L, -2, "controlElementsMask", _g_get_controlElementsMask);
		Utils.RegisterFunc(L, -2, "knockUpStartHeight", _g_get_knockUpStartHeight);
		Utils.RegisterFunc(L, -2, "inAir", _g_get_inAir);
		Utils.RegisterFunc(L, -2, "background", _g_get_background);
		Utils.RegisterFunc(L, -2, "movementDirectionType", _g_get_movementDirectionType);
		Utils.RegisterFunc(L, -2, "CanAir", _g_get_CanAir);
		Utils.RegisterFunc(L, -2, "CanGround", _g_get_CanGround);
		Utils.RegisterFunc(L, -2, "CanWaterSurface", _g_get_CanWaterSurface);
		Utils.RegisterFunc(L, -2, "CanGlide", _g_get_CanGlide);
		Utils.RegisterFunc(L, -2, "IsRoadFirst", _g_get_IsRoadFirst);
		Utils.RegisterFunc(L, -2, "defaultMoveType", _g_get_defaultMoveType);
		Utils.RegisterFunc(L, -2, "currentMoveType", _g_get_currentMoveType);
		Utils.RegisterFunc(L, -2, "EffectHideData", _g_get_EffectHideData);
		Utils.RegisterFunc(L, -2, "useRootmotion", _g_get_useRootmotion);
		Utils.RegisterFunc(L, -2, "currentAltitudeLimit", _g_get_currentAltitudeLimit);
		Utils.RegisterFunc(L, -2, "underFrozen", _g_get_underFrozen);
		Utils.RegisterFunc(L, -2, "isEvadeKeyPressOverTime", _g_get_isEvadeKeyPressOverTime);
		Utils.RegisterFunc(L, -1, "stealthElementTempData", _s_set_stealthElementTempData);
		Utils.RegisterFunc(L, -1, "stealthFade", _s_set_stealthFade);
		Utils.RegisterFunc(L, -1, "rageCounter", _s_set_rageCounter);
		Utils.RegisterFunc(L, -1, "currentMoveType", _s_set_currentMoveType);
		Utils.RegisterFunc(L, -1, "useRootmotion", _s_set_useRootmotion);
		Utils.RegisterFunc(L, -1, "currentAltitudeLimit", _s_set_currentAltitudeLimit);
		Utils.RegisterFunc(L, -1, "underFrozen", _s_set_underFrozen);
		Utils.RegisterFunc(L, -1, "isEvadeKeyPressOverTime", _s_set_isEvadeKeyPressOverTime);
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
				ControlProperty o = new ControlProperty();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ControlProperty constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_cannotSearch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			AliveData data = (AliveData)objectTranslator.GetObject(L, 2, typeof(AliveData));
			bool value = controlProperty.cannotSearch(data);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAllowMoveType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ControlProperty.EMoveType v);
			controlProperty.SetAllowMoveType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsRoadFirst(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isRoadFirst = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetIsRoadFirst(isRoadFirst);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDefaultMoveType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ControlProperty.EMoveType v);
			controlProperty.SetDefaultMoveType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStealthCounter(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int stealthCounter = LuaRef.xlua_tointeger(L, 2);
			controlProperty.SetStealthCounter(stealthCounter);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityId(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			controlProperty.SetEntityId(entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLogicActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				bool b = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v);
				int priority = LuaRef.xlua_tointeger(L, 4);
				controlProperty.SetLogicActive(b, v, priority);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3))
			{
				bool b2 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v2);
				controlProperty.SetLogicActive(b2, v2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool b3 = LuaRef.lua_toboolean(L, 2);
				controlProperty.SetLogicActive(b3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ControlProperty.SetLogicActive!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearLogicSourceType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v);
				int priority = LuaRef.xlua_tointeger(L, 3);
				controlProperty.ClearLogicSourceType(v, priority);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v2);
				controlProperty.ClearLogicSourceType(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ControlProperty.ClearLogicSourceType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckLogicSourceType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v);
				int priority = LuaRef.xlua_tointeger(L, 3);
				bool value = controlProperty.CheckLogicSourceType(v, priority);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v2);
				bool value2 = controlProperty.CheckLogicSourceType(v2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ControlProperty.CheckLogicSourceType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetShow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				bool b = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v);
				int priority = LuaRef.xlua_tointeger(L, 4);
				controlProperty.SetShow(b, v, priority);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3))
			{
				bool b2 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v2);
				controlProperty.SetShow(b2, v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ControlProperty.SetShow!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearShowSourceType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v);
				int priority = LuaRef.xlua_tointeger(L, 3);
				controlProperty.ClearShowSourceType(v, priority);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v2);
				controlProperty.ClearShowSourceType(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ControlProperty.ClearShowSourceType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShowSourceType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v);
				int priority = LuaRef.xlua_tointeger(L, 3);
				bool value = controlProperty.CheckShowSourceType(v, priority);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v2);
				bool value2 = controlProperty.CheckShowSourceType(v2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ControlProperty.CheckShowSourceType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetColliderActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				bool b = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v);
				int priority = LuaRef.xlua_tointeger(L, 4);
				controlProperty.SetColliderActive(b, v, priority);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 3))
			{
				bool b2 = LuaRef.lua_toboolean(L, 2);
				objectTranslator.Get(L, 3, out EntityVisibleData.EEntityVisibleSourceType v2);
				controlProperty.SetColliderActive(b2, v2);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool b3 = LuaRef.lua_toboolean(L, 2);
				controlProperty.SetColliderActive(b3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ControlProperty.SetColliderActive!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearColliderSourceType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v);
				int priority = LuaRef.xlua_tointeger(L, 3);
				controlProperty.ClearColliderSourceType(v, priority);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v2);
				controlProperty.ClearColliderSourceType(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ControlProperty.ClearColliderSourceType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckColliderSourceType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v);
				int priority = LuaRef.xlua_tointeger(L, 3);
				bool value = controlProperty.CheckColliderSourceType(v, priority);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityVisibleData.EEntityVisibleSourceType>(L, 2))
			{
				objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v2);
				bool value2 = controlProperty.CheckColliderSourceType(v2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.ControlProperty.CheckColliderSourceType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBackground(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EntityVisibleData.EEntityVisibleSourceType v);
			bool background = LuaRef.lua_toboolean(L, 3);
			controlProperty.SetBackground(v, background);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIgnoreSkillReleaseCheck(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool ignoreSkillReleaseCheck = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetIgnoreSkillReleaseCheck(ignoreSkillReleaseCheck);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTimelineTarget(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool timelineTarget = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetTimelineTarget(timelineTarget);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDodgeRecoverTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			controlProperty.SetDodgeRecoverTime(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFallFreezeFrame(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int fallFreezeFrame = LuaRef.xlua_tointeger(L, 2);
			controlProperty.SetFallFreezeFrame(fallFreezeFrame);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetInAir(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool inAir = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetInAir(inAir);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetKnockUpStartHeight(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float knockUpStartHeight = (float)LuaRef.lua_tonumber(L, 2);
			controlProperty.SetKnockUpStartHeight(knockUpStartHeight);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCanRotate(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool canRotate = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetCanRotate(canRotate);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFreezeSkillSlot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ESkillSlotType v);
			bool canUse = LuaRef.lua_toboolean(L, 3);
			controlProperty.SetFreezeSkillSlot(v, canUse);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRelieveWaterAreaRestrictions(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool relieveWaterAreaRestrictions = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetRelieveWaterAreaRestrictions(relieveWaterAreaRestrictions);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanForceReceiveInputType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EInputEventType v);
			bool value = controlProperty.CanForceReceiveInputType(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddStealthCounter(IntPtr L)
	{
		try
		{
			((ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AddStealthCounter();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveStealthCounter(IntPtr L)
	{
		try
		{
			((ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveStealthCounter();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFreezeSkillSlotCounter(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int slotType = LuaRef.xlua_tointeger(L, 2);
			int freezeSkillSlotCounter = controlProperty.GetFreezeSkillSlotCounter(slotType);
			LuaRef.xlua_pushinteger(L, freezeSkillSlotCounter);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCanBeInterrupted(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool canBeInterrupted = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetCanBeInterrupted(canBeInterrupted);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetForceReceiveInput(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EInputEventType v);
			bool b = LuaRef.lua_toboolean(L, 3);
			controlProperty.SetForceReceiveInput(v, b);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetInterruptSkill(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool interruptSkill = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetInterruptSkill(interruptSkill);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCanMove(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool canMove = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetCanMove(canMove);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCanSkillMove(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool canSkillMove = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetCanSkillMove(canSkillMove);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCanMoveInSkilling(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool canMoveInSkilling = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetCanMoveInSkilling(canMoveInSkilling);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWeakState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EWeakBreakState v);
			controlProperty.SetWeakState(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWeakState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EWeakBreakState weakState = ((ControlProperty)objectTranslator.FastGetCSObj(L, 1)).GetWeakState();
			objectTranslator.Push(L, weakState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCanAttack(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool canAttack = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetCanAttack(canAttack);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCanSkill(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool canSkill = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetCanSkill(canSkill);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCanPopperPartySkill(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool canPopperPartySkill = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetCanPopperPartySkill(canPopperPartySkill);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCanUseGravity(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool canUseGravity = LuaRef.lua_toboolean(L, 2);
			controlProperty.SetCanUseGravity(canUseGravity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMovementDirectionType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMovementDirectionType v);
			controlProperty.SetMovementDirectionType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMoveSpeed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			controlProperty.SetMoveSpeed(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddControlElementMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EControlElementType v);
			controlProperty.AddControlElementMask(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveControlElementMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EControlElementType v);
			controlProperty.RemoveControlElementMask(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasControlElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EControlElementType v);
			bool value = controlProperty.HasControlElement(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnderControl(IntPtr L)
	{
		try
		{
			bool value = ((ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnderControl();
			LuaRef.lua_pushboolean(L, value);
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
			((ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReborn(IntPtr L)
	{
		try
		{
			((ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReborn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_entityLogicActiveData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, controlProperty.m_entityLogicActiveData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_entityShowActiveData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, controlProperty.m_entityShowActiveData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_entityColldierActiveData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, controlProperty.m_entityColldierActiveData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dodgeRecoverTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, controlProperty.dodgeRecoverTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_waterAreaRestrictions(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.waterAreaRestrictions);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stealthCounter(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, controlProperty.stealthCounter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stealthElementTempData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, controlProperty.stealthElementTempData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stealthFade(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, controlProperty.stealthFade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rageCounter(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, controlProperty.rageCounter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timelineTarget(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.timelineTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_logicActive(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.logicActive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_show(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.show);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_colliderActive(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.colliderActive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inWeakState(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.inWeakState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canBeInterrupted(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.canBeInterrupted);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_interruptSkill(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.interruptSkill);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ignoreSkillReleaseCheck(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.ignoreSkillReleaseCheck);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canMove(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.canMove);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canSkillMove(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.canSkillMove);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canMoveInSkilling(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.canMoveInSkilling);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canSkill(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.canSkill);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canPopperPartySkill(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.canPopperPartySkill);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isStealth(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.isStealth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isRage(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.isRage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canRotate(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.canRotate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useGravity(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.useGravity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canJump(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.canJump);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canDodge(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.canDodge);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canSkillSlot2(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.canSkillSlot2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canSkillSlot3(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.canSkillSlot3);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canSkillSlot4(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.canSkillSlot4);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fallFreezeFrame(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, controlProperty.fallFreezeFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moveSpeed(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, controlProperty.moveSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_controlElementsMask(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, controlProperty.controlElementsMask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_knockUpStartHeight(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, controlProperty.knockUpStartHeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inAir(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.inAir);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_background(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.background);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_movementDirectionType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, controlProperty.movementDirectionType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CanAir(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.CanAir);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CanGround(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.CanGround);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CanWaterSurface(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.CanWaterSurface);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CanGlide(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.CanGlide);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsRoadFirst(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.IsRoadFirst);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultMoveType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, controlProperty.defaultMoveType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentMoveType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, controlProperty.currentMoveType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EffectHideData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, controlProperty.EffectHideData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useRootmotion(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.useRootmotion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentAltitudeLimit(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, controlProperty.currentAltitudeLimit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_underFrozen(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.underFrozen);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isEvadeKeyPressOverTime(IntPtr L)
	{
		try
		{
			ControlProperty controlProperty = (ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, controlProperty.isEvadeKeyPressOverTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stealthElementTempData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out StealthElementTempData v);
			controlProperty.stealthElementTempData = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stealthFade(IntPtr L)
	{
		try
		{
			((ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).stealthFade = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rageCounter(IntPtr L)
	{
		try
		{
			((ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rageCounter = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_currentMoveType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ControlProperty controlProperty = (ControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ControlProperty.EMoveType v);
			controlProperty.currentMoveType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useRootmotion(IntPtr L)
	{
		try
		{
			((ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useRootmotion = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_currentAltitudeLimit(IntPtr L)
	{
		try
		{
			((ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).currentAltitudeLimit = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_underFrozen(IntPtr L)
	{
		try
		{
			((ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).underFrozen = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isEvadeKeyPressOverTime(IntPtr L)
	{
		try
		{
			((ControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isEvadeKeyPressOverTime = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
