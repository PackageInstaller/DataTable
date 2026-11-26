using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldSkillUtilityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(SkillUtility);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 30, 0, 0);
		Utils.RegisterFunc(L, -4, "CastJointStrikeSkill", _m_CastJointStrikeSkill_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSummonPosition", _m_GetSummonPosition_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckSkillCondition", _m_CheckSkillCondition_xlua_st_);
		Utils.RegisterFunc(L, -4, "InvokeTriggerElementHandle", _m_InvokeTriggerElementHandle_xlua_st_);
		Utils.RegisterFunc(L, -4, "InvokeTriggerElement_ElementHandle", _m_InvokeTriggerElement_ElementHandle_xlua_st_);
		Utils.RegisterFunc(L, -4, "InvokeTriggerElement_DamageHandle", _m_InvokeTriggerElement_DamageHandle_xlua_st_);
		Utils.RegisterFunc(L, -4, "InvokeTriggerElement_SkillHandle", _m_InvokeTriggerElement_SkillHandle_xlua_st_);
		Utils.RegisterFunc(L, -4, "InvokeTriggerElement_MountMoveType", _m_InvokeTriggerElement_MountMoveType_xlua_st_);
		Utils.RegisterFunc(L, -4, "DodgeEnterWitchTime", _m_DodgeEnterWitchTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "PetBreakReadyFx", _m_PetBreakReadyFx_xlua_st_);
		Utils.RegisterFunc(L, -4, "EvadeAttackFx", _m_EvadeAttackFx_xlua_st_);
		Utils.RegisterFunc(L, -4, "SwitchEnterWitchTime", _m_SwitchEnterWitchTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "ResetCoolDownBySkillId", _m_ResetCoolDownBySkillId_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadSkill", _m_LoadSkill_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshSkillCoolDown", _m_RefreshSkillCoolDown_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMicCdPer", _m_GetMicCdPer_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetKnockBackConfigById", _m_GetKnockBackConfigById_xlua_st_);
		Utils.RegisterFunc(L, -4, "UpdateSkillFrame", _m_UpdateSkillFrame_xlua_st_);
		Utils.RegisterFunc(L, -4, "UpdateBullet", _m_UpdateBullet_xlua_st_);
		Utils.RegisterFunc(L, -4, "EnterFreezeFrame", _m_EnterFreezeFrame_xlua_st_);
		Utils.RegisterFunc(L, -4, "CastSkill", _m_CastSkill_xlua_st_);
		Utils.RegisterFunc(L, -4, "StopSkill", _m_StopSkill_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetForceReceiveInput", _m_SetForceReceiveInput_xlua_st_);
		Utils.RegisterFunc(L, -4, "CastNextSkill", _m_CastNextSkill_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsElementReleaseOnSkillStop", _m_IsElementReleaseOnSkillStop_xlua_st_);
		Utils.RegisterFunc(L, -4, "CanInterruptSkill", _m_CanInterruptSkill_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckSkillAnimationClipLoaded", _m_CheckSkillAnimationClipLoaded_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsKiboNestCoopScaleChange", _m_IsKiboNestCoopScaleChange_xlua_st_);
		Utils.RegisterFunc(L, -4, "CalcSkillIndex", _m_CalcSkillIndex_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.Modules.BigWorld.SkillUtility does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CastJointStrikeSkill_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EntityHandle>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3) && objectTranslator.Assignable<EntityHandle>(L, 4))
			{
				EntityHandle hero = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				EntityHandle pet = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				EntityHandle lockTarget = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				EntityHandle playerEntity = (EntityHandle)objectTranslator.GetObject(L, 4, typeof(EntityHandle));
				SkillUtility.CastJointStrikeSkill(hero, pet, lockTarget, playerEntity);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 1) && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<EntityHandle>(L, 3))
			{
				EntityHandle hero2 = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				EntityHandle pet2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				EntityHandle lockTarget2 = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				SkillUtility.CastJointStrikeSkill(hero2, pet2, lockTarget2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.SkillUtility.CastJointStrikeSkill!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSummonPosition_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 8 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<EColliderDefinitionType>(L, 6) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 7) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 8))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				objectTranslator.Get(L, 2, out Vector3 val2);
				objectTranslator.Get(L, 3, out Vector3 val3);
				float capsuleHeight = (float)LuaRef.lua_tonumber(L, 4);
				float capsuleRadius = (float)LuaRef.lua_tonumber(L, 5);
				objectTranslator.Get(L, 6, out EColliderDefinitionType v);
				float iterationRatio = (float)LuaRef.lua_tonumber(L, 7);
				int iterationMaxCount = LuaRef.xlua_tointeger(L, 8);
				FindPointCheckParam summonPosition = SkillUtility.GetSummonPosition(val, val2, val3, capsuleHeight, capsuleRadius, v, iterationRatio, iterationMaxCount);
				objectTranslator.Push(L, summonPosition);
				return 1;
			}
			if (num == 7 && objectTranslator.Assignable<Quaternion>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<ESummonPositionType>(L, 3) && objectTranslator.Assignable<List<Vector3>>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<List<Vector3>>(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				objectTranslator.Get(L, 1, out Quaternion val4);
				objectTranslator.Get(L, 2, out Vector3 val5);
				objectTranslator.Get(L, 3, out ESummonPositionType v2);
				List<Vector3> pointList = (List<Vector3>)objectTranslator.GetObject(L, 4, typeof(List<Vector3>));
				int count = LuaRef.xlua_tointeger(L, 5);
				List<Vector3> calPoint = (List<Vector3>)objectTranslator.GetObject(L, 6, typeof(List<Vector3>));
				bool isGround = LuaRef.lua_toboolean(L, 7);
				SkillUtility.GetSummonPosition(val4, val5, v2, pointList, count, ref calPoint, isGround);
				objectTranslator.Push(L, calPoint);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<Quaternion>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<ESummonPositionType>(L, 3) && objectTranslator.Assignable<List<Vector3>>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<List<Vector3>>(L, 6))
			{
				objectTranslator.Get(L, 1, out Quaternion val6);
				objectTranslator.Get(L, 2, out Vector3 val7);
				objectTranslator.Get(L, 3, out ESummonPositionType v3);
				List<Vector3> pointList2 = (List<Vector3>)objectTranslator.GetObject(L, 4, typeof(List<Vector3>));
				int count2 = LuaRef.xlua_tointeger(L, 5);
				List<Vector3> calPoint2 = (List<Vector3>)objectTranslator.GetObject(L, 6, typeof(List<Vector3>));
				SkillUtility.GetSummonPosition(val6, val7, v3, pointList2, count2, ref calPoint2);
				objectTranslator.Push(L, calPoint2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.SkillUtility.GetSummonPosition!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSkillCondition_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out ESkillConditionType v);
			List<int> conditionValue = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			objectTranslator.Get(L, 3, out MyFloat v2);
			AliveData executor = (AliveData)objectTranslator.GetObject(L, 4, typeof(AliveData));
			bool value = SkillUtility.CheckSkillCondition(v, conditionValue, v2, executor);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeTriggerElementHandle_xlua_st_(IntPtr L)
	{
		throw new NotImplementedException();
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeTriggerElement_ElementHandle_xlua_st_(IntPtr L)
	{
		throw new NotImplementedException();
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeTriggerElement_DamageHandle_xlua_st_(IntPtr L)
	{
		throw new NotImplementedException();
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeTriggerElement_SkillHandle_xlua_st_(IntPtr L)
	{
		throw new NotImplementedException();
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeTriggerElement_MountMoveType_xlua_st_(IntPtr L)
	{
		throw new NotImplementedException();
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DodgeEnterWitchTime_xlua_st_(IntPtr L)
	{
		try
		{
			EntityHandle heroEntity = (EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle));
			ulong evadeRelatedSkillIndex = LuaRef.lua_touint64(L, 2);
			SkillUtility.DodgeEnterWitchTime(heroEntity, evadeRelatedSkillIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PetBreakReadyFx_xlua_st_(IntPtr L)
	{
		try
		{
			SkillUtility.PetBreakReadyFx((EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EvadeAttackFx_xlua_st_(IntPtr L)
	{
		try
		{
			SkillUtility.EvadeAttackFx((EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SwitchEnterWitchTime_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle heroEntity = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
			EntityHandle exitEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			SkillUtility.SwitchEnterWitchTime(heroEntity, exitEntity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetCoolDownBySkillId_xlua_st_(IntPtr L)
	{
		try
		{
			_ = (EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle));
			LuaRef.xlua_tointeger(L, 2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadSkill_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<EntityHandle>(L, 1) && objectTranslator.Assignable<Dictionary<int, SkillPlayer>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<ESkillSlotType>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				Dictionary<int, SkillPlayer> skills = (Dictionary<int, SkillPlayer>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, SkillPlayer>));
				int skillId = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out ESkillSlotType v);
				SkillProperty.Skill o = SkillUtility.LoadSkill(level: LuaRef.xlua_tointeger(L, 5), entity: entity, m_skills: skills, skillId: skillId, slot: v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<EntityHandle>(L, 1) && objectTranslator.Assignable<Dictionary<int, SkillPlayer>>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<ESkillSlotType>(L, 4))
			{
				EntityHandle entity2 = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				Dictionary<int, SkillPlayer> skills2 = (Dictionary<int, SkillPlayer>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, SkillPlayer>));
				int skillId2 = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out ESkillSlotType v2);
				SkillProperty.Skill o2 = SkillUtility.LoadSkill(entity2, skills2, skillId2, v2);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.SkillUtility.LoadSkill!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshSkillCoolDown_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			_ = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
			_ = (SkillProperty.Skill)objectTranslator.GetObject(L, 2, typeof(SkillProperty.Skill));
			LuaRef.xlua_tointeger(L, 3);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMicCdPer_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EEntityType v);
			int micCdPer = SkillUtility.GetMicCdPer(v);
			LuaRef.xlua_pushinteger(L, micCdPer);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKnockBackConfigById_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int id = LuaRef.xlua_tointeger(L, 1);
			int force = LuaRef.xlua_tointeger(L, 2);
			TKnockBackSubGroup knockBackConfigById = SkillUtility.GetKnockBackConfigById(id, force);
			objectTranslator.Push(L, knockBackConfigById);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateSkillFrame_xlua_st_(IntPtr L)
	{
		try
		{
			float deltaTime = (float)LuaRef.lua_tonumber(L, 1);
			float remainderTime = (float)LuaRef.lua_tonumber(L, 2);
			SkillUtility.UpdateSkillFrame(deltaTime, ref remainderTime, out var _updateCount);
			LuaRef.lua_pushnumber(L, remainderTime);
			LuaRef.xlua_pushinteger(L, _updateCount);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateBullet_xlua_st_(IntPtr L)
	{
		try
		{
			float deltaTime = (float)LuaRef.lua_tonumber(L, 1);
			float fixedDeltaTime = (float)LuaRef.lua_tonumber(L, 2);
			float remainderTime = (float)LuaRef.lua_tonumber(L, 3);
			SkillUtility.UpdateBullet(deltaTime, fixedDeltaTime, ref remainderTime, out var _updateCount);
			LuaRef.lua_pushnumber(L, remainderTime);
			LuaRef.xlua_pushinteger(L, _updateCount);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterFreezeFrame_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 7 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<BaseData>(L, 4) && objectTranslator.Assignable<MyCurve>(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 7))
			{
				int frame = LuaRef.xlua_tointeger(L, 1);
				bool stopEffect = LuaRef.lua_toboolean(L, 2);
				bool stopHitEffect = LuaRef.lua_toboolean(L, 3);
				BaseData data = (BaseData)objectTranslator.GetObject(L, 4, typeof(BaseData));
				MyCurve timescaleCurve = (MyCurve)objectTranslator.GetObject(L, 5, typeof(MyCurve));
				int iFrame = LuaRef.xlua_tointeger(L, 6);
				bool ignoreGlobalTimeScale = LuaRef.lua_toboolean(L, 7);
				SkillUtility.EnterFreezeFrame(frame, stopEffect, stopHitEffect, data, timescaleCurve, iFrame, ignoreGlobalTimeScale);
				return 0;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<BaseData>(L, 4) && objectTranslator.Assignable<MyCurve>(L, 5) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 6))
			{
				int frame2 = LuaRef.xlua_tointeger(L, 1);
				bool stopEffect2 = LuaRef.lua_toboolean(L, 2);
				bool stopHitEffect2 = LuaRef.lua_toboolean(L, 3);
				BaseData data2 = (BaseData)objectTranslator.GetObject(L, 4, typeof(BaseData));
				MyCurve timescaleCurve2 = (MyCurve)objectTranslator.GetObject(L, 5, typeof(MyCurve));
				int iFrame2 = LuaRef.xlua_tointeger(L, 6);
				SkillUtility.EnterFreezeFrame(frame2, stopEffect2, stopHitEffect2, data2, timescaleCurve2, iFrame2);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<BaseData>(L, 4) && objectTranslator.Assignable<MyCurve>(L, 5))
			{
				int frame3 = LuaRef.xlua_tointeger(L, 1);
				bool stopEffect3 = LuaRef.lua_toboolean(L, 2);
				bool stopHitEffect3 = LuaRef.lua_toboolean(L, 3);
				BaseData data3 = (BaseData)objectTranslator.GetObject(L, 4, typeof(BaseData));
				MyCurve timescaleCurve3 = (MyCurve)objectTranslator.GetObject(L, 5, typeof(MyCurve));
				SkillUtility.EnterFreezeFrame(frame3, stopEffect3, stopHitEffect3, data3, timescaleCurve3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.SkillUtility.EnterFreezeFrame!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CastSkill_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				int skillId = LuaRef.xlua_tointeger(L, 2);
				SkillUtility.CastSkill(entity, skillId);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				EntityHandle entity2 = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				int skillId2 = LuaRef.xlua_tointeger(L, 2);
				bool isForce = LuaRef.lua_toboolean(L, 3);
				SkillUtility.CastSkill(entity2, skillId2, isForce);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.SkillUtility.CastSkill!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopSkill_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				bool stopNormalAttack = LuaRef.lua_toboolean(L, 2);
				SkillUtility.StopSkill(entity, stopNormalAttack);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<EntityHandle>(L, 1))
			{
				SkillUtility.StopSkill((EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.SkillUtility.StopSkill!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetForceReceiveInput_xlua_st_(IntPtr L)
	{
		try
		{
			EntityHandle entity = (EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle));
			int type = LuaRef.xlua_tointeger(L, 2);
			bool isEnable = LuaRef.lua_toboolean(L, 3);
			SkillUtility.SetForceReceiveInput(entity, type, isEnable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CastNextSkill_xlua_st_(IntPtr L)
	{
		try
		{
			EntityHandle entity = (EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle));
			int skillId = LuaRef.xlua_tointeger(L, 2);
			int skillIndex = LuaRef.xlua_tointeger(L, 3);
			SkillUtility.CastNextSkill(entity, skillId, skillIndex);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsElementReleaseOnSkillStop_xlua_st_(IntPtr L)
	{
		try
		{
			int skillId = LuaRef.xlua_tointeger(L, 1);
			int elementId = LuaRef.xlua_tointeger(L, 2);
			bool value = SkillUtility.IsElementReleaseOnSkillStop(skillId, elementId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanInterruptSkill_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle hero = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
			objectTranslator.Get(L, 2, out EInputEventType v);
			objectTranslator.Get(L, 3, out Vector2 val);
			bool value = SkillUtility.CanInterruptSkill(hero, v, val);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSkillAnimationClipLoaded_xlua_st_(IntPtr L)
	{
		try
		{
			EntityHandle entity = (EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle));
			int skillId = LuaRef.xlua_tointeger(L, 2);
			bool value = SkillUtility.CheckSkillAnimationClipLoaded(entity, skillId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsKiboNestCoopScaleChange_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int skillId = LuaRef.xlua_tointeger(L, 1);
			EntityHandle sourceEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			bool value = SkillUtility.IsKiboNestCoopScaleChange(skillId, out var scale, sourceEntity);
			LuaRef.lua_pushboolean(L, value);
			LuaRef.lua_pushnumber(L, scale);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CalcSkillIndex_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData data = (AliveData)objectTranslator.GetObject(L, 1, typeof(AliveData));
			int index = LuaRef.xlua_tointeger(L, 2);
			SkillPlayer skillPlayer = (SkillPlayer)objectTranslator.GetObject(L, 3, typeof(SkillPlayer));
			int value = SkillUtility.CalcSkillIndex(data, index, skillPlayer);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
