using System;
using System.Collections.Generic;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameLogicGameModulesCombatModuleDCombaterWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DCombater);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 143, 66, 12);
		Utils.RegisterFunc(L, -3, "GetAttributeValue", _m_GetAttributeValue);
		Utils.RegisterFunc(L, -3, "CalcValueAfterBuff", _m_CalcValueAfterBuff);
		Utils.RegisterFunc(L, -3, "GetSpecialValue", _m_GetSpecialValue);
		Utils.RegisterFunc(L, -3, "AddHate", _m_AddHate);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "SetGoodVisualShow", _m_SetGoodVisualShow);
		Utils.RegisterFunc(L, -3, "AddSkill", _m_AddSkill);
		Utils.RegisterFunc(L, -3, "RemoveSkill", _m_RemoveSkill);
		Utils.RegisterFunc(L, -3, "BindCaptainSkill", _m_BindCaptainSkill);
		Utils.RegisterFunc(L, -3, "CheckTeamBonus", _m_CheckTeamBonus);
		Utils.RegisterFunc(L, -3, "StartCombat", _m_StartCombat);
		Utils.RegisterFunc(L, -3, "ShutdownCombat", _m_ShutdownCombat);
		Utils.RegisterFunc(L, -3, "SnapshotCombatContext", _m_SnapshotCombatContext);
		Utils.RegisterFunc(L, -3, "CreateCmd", _m_CreateCmd);
		Utils.RegisterFunc(L, -3, "SetSkillActionTransition", _m_SetSkillActionTransition);
		Utils.RegisterFunc(L, -3, "ChangeSkillCdMax", _m_ChangeSkillCdMax);
		Utils.RegisterFunc(L, -3, "ChangeSkillCdSpeedUp", _m_ChangeSkillCdSpeedUp);
		Utils.RegisterFunc(L, -3, "ChangeSkillCd", _m_ChangeSkillCd);
		Utils.RegisterFunc(L, -3, "ScaleTime", _m_ScaleTime);
		Utils.RegisterFunc(L, -3, "BulletScaleTime", _m_BulletScaleTime);
		Utils.RegisterFunc(L, -3, "SetCombatScaleTime", _m_SetCombatScaleTime);
		Utils.RegisterFunc(L, -3, "ScaleActionTime", _m_ScaleActionTime);
		Utils.RegisterFunc(L, -3, "SetManual", _m_SetManual);
		Utils.RegisterFunc(L, -3, "SetCamp", _m_SetCamp);
		Utils.RegisterFunc(L, -3, "SetSearchTarget", _m_SetSearchTarget);
		Utils.RegisterFunc(L, -3, "ResetThreat", _m_ResetThreat);
		Utils.RegisterFunc(L, -3, "GetCombatSkill", _m_GetCombatSkill);
		Utils.RegisterFunc(L, -3, "GetSkillStateByType", _m_GetSkillStateByType);
		Utils.RegisterFunc(L, -3, "GetSkillStateByAlias", _m_GetSkillStateByAlias);
		Utils.RegisterFunc(L, -3, "CheckSkillState", _m_CheckSkillState);
		Utils.RegisterFunc(L, -3, "ResetSkillState", _m_ResetSkillState);
		Utils.RegisterFunc(L, -3, "UpdateBuffEnhance", _m_UpdateBuffEnhance);
		Utils.RegisterFunc(L, -3, "GetBuffEnhance", _m_GetBuffEnhance);
		Utils.RegisterFunc(L, -3, "SetStamina", _m_SetStamina);
		Utils.RegisterFunc(L, -3, "AddStamina", _m_AddStamina);
		Utils.RegisterFunc(L, -3, "LockSkillPoint", _m_LockSkillPoint);
		Utils.RegisterFunc(L, -3, "UnlockSkillPoint", _m_UnlockSkillPoint);
		Utils.RegisterFunc(L, -3, "RequestMove", _m_RequestMove);
		Utils.RegisterFunc(L, -3, "RequestTurn", _m_RequestTurn);
		Utils.RegisterFunc(L, -3, "RequestStop", _m_RequestStop);
		Utils.RegisterFunc(L, -3, "RequestWatchOn", _m_RequestWatchOn);
		Utils.RegisterFunc(L, -3, "RequestAttack", _m_RequestAttack);
		Utils.RegisterFunc(L, -3, "RequestFail", _m_RequestFail);
		Utils.RegisterFunc(L, -3, "CanSwitch", _m_CanSwitch);
		Utils.RegisterFunc(L, -3, "RequestSwitch", _m_RequestSwitch);
		Utils.RegisterFunc(L, -3, "AddRpGainRatioToTeam", _m_AddRpGainRatioToTeam);
		Utils.RegisterFunc(L, -3, "GetAuxParam", _m_GetAuxParam);
		Utils.RegisterFunc(L, -3, "SetAuxParam", _m_SetAuxParam);
		Utils.RegisterFunc(L, -3, "CheckSkillAux", _m_CheckSkillAux);
		Utils.RegisterFunc(L, -3, "InvokeSkillAux", _m_InvokeSkillAux);
		Utils.RegisterFunc(L, -3, "CanUseExecuteStageSkill_skillState", _m_CanUseExecuteStageSkill_skillState);
		Utils.RegisterFunc(L, -3, "CanUseExecuteStageSkill_skillRange", _m_CanUseExecuteStageSkill_skillRange);
		Utils.RegisterFunc(L, -3, "TryExecuteStageSkill", _m_TryExecuteStageSkill);
		Utils.RegisterFunc(L, -3, "FindSkillAction", _m_FindSkillAction);
		Utils.RegisterFunc(L, -3, "ConfirmAttack", _m_ConfirmAttack);
		Utils.RegisterFunc(L, -3, "ConfirmHit", _m_ConfirmHit);
		Utils.RegisterFunc(L, -3, "ConfirmSpecialHarm", _m_ConfirmSpecialHarm);
		Utils.RegisterFunc(L, -3, "ConfirmSpecialHarm2", _m_ConfirmSpecialHarm2);
		Utils.RegisterFunc(L, -3, "CheckFail", _m_CheckFail);
		Utils.RegisterFunc(L, -3, "SetState", _m_SetState);
		Utils.RegisterFunc(L, -3, "CreateBuffGroup", _m_CreateBuffGroup);
		Utils.RegisterFunc(L, -3, "CreateBuff", _m_CreateBuff);
		Utils.RegisterFunc(L, -3, "DoCreateBuff", _m_DoCreateBuff);
		Utils.RegisterFunc(L, -3, "DestroyBuffByBuffId", _m_DestroyBuffByBuffId);
		Utils.RegisterFunc(L, -3, "DestroyBuffByDataId", _m_DestroyBuffByDataId);
		Utils.RegisterFunc(L, -3, "DestroyBuffsByBuffGroupId", _m_DestroyBuffsByBuffGroupId);
		Utils.RegisterFunc(L, -3, "DestroyBuffsByAlias", _m_DestroyBuffsByAlias);
		Utils.RegisterFunc(L, -3, "RemoveBuff", _m_RemoveBuff);
		Utils.RegisterFunc(L, -3, "DoRemoveBuff", _m_DoRemoveBuff);
		Utils.RegisterFunc(L, -3, "ClearAllBuff", _m_ClearAllBuff);
		Utils.RegisterFunc(L, -3, "ClearBuffOfType", _m_ClearBuffOfType);
		Utils.RegisterFunc(L, -3, "ClearBuffOfAlias", _m_ClearBuffOfAlias);
		Utils.RegisterFunc(L, -3, "HasBuff", _m_HasBuff);
		Utils.RegisterFunc(L, -3, "GetBuff", _m_GetBuff);
		Utils.RegisterFunc(L, -3, "GetAllBuffs", _m_GetAllBuffs);
		Utils.RegisterFunc(L, -3, "GetOwnBuffOfAlias", _m_GetOwnBuffOfAlias);
		Utils.RegisterFunc(L, -3, "SetBuffLifeOfAlias", _m_SetBuffLifeOfAlias);
		Utils.RegisterFunc(L, -3, "AddBuffCountOfAlias", _m_AddBuffCountOfAlias);
		Utils.RegisterFunc(L, -3, "HasBuffOfAlias", _m_HasBuffOfAlias);
		Utils.RegisterFunc(L, -3, "HasBuffOfAliasList", _m_HasBuffOfAliasList);
		Utils.RegisterFunc(L, -3, "ExpandBuffTime", _m_ExpandBuffTime);
		Utils.RegisterFunc(L, -3, "GetBuffTransfer", _m_GetBuffTransfer);
		Utils.RegisterFunc(L, -3, "GetBuffOfType", _m_GetBuffOfType);
		Utils.RegisterFunc(L, -3, "GetOneBuffOfAlias", _m_GetOneBuffOfAlias);
		Utils.RegisterFunc(L, -3, "GetBuffOfAlias", _m_GetBuffOfAlias);
		Utils.RegisterFunc(L, -3, "GetBuffOfShow", _m_GetBuffOfShow);
		Utils.RegisterFunc(L, -3, "GetBuffMaxCount", _m_GetBuffMaxCount);
		Utils.RegisterFunc(L, -3, "GetBuffCycle", _m_GetBuffCycle);
		Utils.RegisterFunc(L, -3, "GetElementEndureAfterBuff", _m_GetElementEndureAfterBuff);
		Utils.RegisterFunc(L, -3, "GetShocking", _m_GetShocking);
		Utils.RegisterFunc(L, -3, "GetTutorialBuff", _m_GetTutorialBuff);
		Utils.RegisterFunc(L, -3, "GetStunningBuff", _m_GetStunningBuff);
		Utils.RegisterFunc(L, -3, "HasBuffType", _m_HasBuffType);
		Utils.RegisterFunc(L, -3, "HasElementBuffType", _m_HasElementBuffType);
		Utils.RegisterFunc(L, -3, "HasWeakElementBuff", _m_HasWeakElementBuff);
		Utils.RegisterFunc(L, -3, "CreateBullet", _m_CreateBullet);
		Utils.RegisterFunc(L, -3, "ReboundBullet", _m_ReboundBullet);
		Utils.RegisterFunc(L, -3, "CreateBuffEffect", _m_CreateBuffEffect);
		Utils.RegisterFunc(L, -3, "CreateCameraBuffEffect", _m_CreateCameraBuffEffect);
		Utils.RegisterFunc(L, -3, "RemoveBuffEffect", _m_RemoveBuffEffect);
		Utils.RegisterFunc(L, -3, "SetBuffEffectShow", _m_SetBuffEffectShow);
		Utils.RegisterFunc(L, -3, "CreateBuffMatModifier", _m_CreateBuffMatModifier);
		Utils.RegisterFunc(L, -3, "RemoveBuffMatModifier", _m_RemoveBuffMatModifier);
		Utils.RegisterFunc(L, -3, "SetAvatar", _m_SetAvatar);
		Utils.RegisterFunc(L, -3, "AddMatModifierByStr", _m_AddMatModifierByStr);
		Utils.RegisterFunc(L, -3, "CreateEffect", _m_CreateEffect);
		Utils.RegisterFunc(L, -3, "CreateSfxEffect", _m_CreateSfxEffect);
		Utils.RegisterFunc(L, -3, "GetEffectOfAliasOnMe", _m_GetEffectOfAliasOnMe);
		Utils.RegisterFunc(L, -3, "SetToIdle", _m_SetToIdle);
		Utils.RegisterFunc(L, -3, "SetEffectShow", _m_SetEffectShow);
		Utils.RegisterFunc(L, -3, "SetFollowEffectShow", _m_SetFollowEffectShow);
		Utils.RegisterFunc(L, -3, "DestroyEffect", _m_DestroyEffect);
		Utils.RegisterFunc(L, -3, "StopFollowEffect", _m_StopFollowEffect);
		Utils.RegisterFunc(L, -3, "DestroyEffectByAlias", _m_DestroyEffectByAlias);
		Utils.RegisterFunc(L, -3, "DestroyAllEffect", _m_DestroyAllEffect);
		Utils.RegisterFunc(L, -3, "DestroyEffectByName", _m_DestroyEffectByName);
		Utils.RegisterFunc(L, -3, "CanMove", _m_CanMove);
		Utils.RegisterFunc(L, -3, "CanAttack", _m_CanAttack);
		Utils.RegisterFunc(L, -3, "EarnRp", _m_EarnRp);
		Utils.RegisterFunc(L, -3, "EarnShieldPoint", _m_EarnShieldPoint);
		Utils.RegisterFunc(L, -3, "EarnSlp", _m_EarnSlp);
		Utils.RegisterFunc(L, -3, "AddWeight", _m_AddWeight);
		Utils.RegisterFunc(L, -3, "FindManualSkillTarget", _m_FindManualSkillTarget);
		Utils.RegisterFunc(L, -3, "FindManualSkillTargets", _m_FindManualSkillTargets);
		Utils.RegisterFunc(L, -3, "FindLongPressSkillTarget", _m_FindLongPressSkillTarget);
		Utils.RegisterFunc(L, -3, "GetNowActiveSkillType", _m_GetNowActiveSkillType);
		Utils.RegisterFunc(L, -3, "TurnToLastHitDir", _m_TurnToLastHitDir);
		Utils.RegisterFunc(L, -3, "CheckRpBall", _m_CheckRpBall);
		Utils.RegisterFunc(L, -3, "AddReactionDamageBonus", _m_AddReactionDamageBonus);
		Utils.RegisterFunc(L, -3, "GetReactionDamageBonus", _m_GetReactionDamageBonus);
		Utils.RegisterFunc(L, -3, "AddTempAttribute", _m_AddTempAttribute);
		Utils.RegisterFunc(L, -3, "GetTempAttribute", _m_GetTempAttribute);
		Utils.RegisterFunc(L, -3, "AddWeakElementBonus", _m_AddWeakElementBonus);
		Utils.RegisterFunc(L, -3, "GetWeakElementBonus", _m_GetWeakElementBonus);
		Utils.RegisterFunc(L, -3, "ConsumeSlp", _m_ConsumeSlp);
		Utils.RegisterFunc(L, -3, "CheckSlp", _m_CheckSlp);
		Utils.RegisterFunc(L, -3, "SetSkillUsageCountBonus", _m_SetSkillUsageCountBonus);
		Utils.RegisterFunc(L, -3, "GetSkillUsageCountBonus", _m_GetSkillUsageCountBonus);
		Utils.RegisterFunc(L, -3, "ResetSpeedRatio", _m_ResetSpeedRatio);
		Utils.RegisterFunc(L, -3, "PushOut", _m_PushOut);
		Utils.RegisterFunc(L, -3, "SkillAuxAttackInvincibleCheck", _m_SkillAuxAttackInvincibleCheck);
		Utils.RegisterFunc(L, -3, "CreateRageBullet", _m_CreateRageBullet);
		Utils.RegisterFunc(L, -2, "Core", _g_get_Core);
		Utils.RegisterFunc(L, -2, "BaseAttributes", _g_get_BaseAttributes);
		Utils.RegisterFunc(L, -2, "Analysis", _g_get_Analysis);
		Utils.RegisterFunc(L, -2, "elementType", _g_get_elementType);
		Utils.RegisterFunc(L, -2, "Slp", _g_get_Slp);
		Utils.RegisterFunc(L, -2, "weight", _g_get_weight);
		Utils.RegisterFunc(L, -2, "BindChar", _g_get_BindChar);
		Utils.RegisterFunc(L, -2, "Valid", _g_get_Valid);
		Utils.RegisterFunc(L, -2, "Alive", _g_get_Alive);
		Utils.RegisterFunc(L, -2, "InvalidOrFail", _g_get_InvalidOrFail);
		Utils.RegisterFunc(L, -2, "Cloaking", _g_get_Cloaking);
		Utils.RegisterFunc(L, -2, "InManual", _g_get_InManual);
		Utils.RegisterFunc(L, -2, "IsPlayer", _g_get_IsPlayer);
		Utils.RegisterFunc(L, -2, "IsSupporter", _g_get_IsSupporter);
		Utils.RegisterFunc(L, -2, "Stamina", _g_get_Stamina);
		Utils.RegisterFunc(L, -2, "StaminaMax", _g_get_StaminaMax);
		Utils.RegisterFunc(L, -2, "Tough", _g_get_Tough);
		Utils.RegisterFunc(L, -2, "MaxTough", _g_get_MaxTough);
		Utils.RegisterFunc(L, -2, "ToughRatio", _g_get_ToughRatio);
		Utils.RegisterFunc(L, -2, "ToughRecover", _g_get_ToughRecover);
		Utils.RegisterFunc(L, -2, "ToughWeakTime", _g_get_ToughWeakTime);
		Utils.RegisterFunc(L, -2, "ToughAttack", _g_get_ToughAttack);
		Utils.RegisterFunc(L, -2, "ToughDefence", _g_get_ToughDefence);
		Utils.RegisterFunc(L, -2, "ToughBuffId", _g_get_ToughBuffId);
		Utils.RegisterFunc(L, -2, "SkillState", _g_get_SkillState);
		Utils.RegisterFunc(L, -2, "BuffPool", _g_get_BuffPool);
		Utils.RegisterFunc(L, -2, "StateNum", _g_get_StateNum);
		Utils.RegisterFunc(L, -2, "Data", _g_get_Data);
		Utils.RegisterFunc(L, -2, "SkillTarget", _g_get_SkillTarget);
		Utils.RegisterFunc(L, -2, "TargetHitBody", _g_get_TargetHitBody);
		Utils.RegisterFunc(L, -2, "SearchTarget", _g_get_SearchTarget);
		Utils.RegisterFunc(L, -2, "Owner", _g_get_Owner);
		Utils.RegisterFunc(L, -2, "Team", _g_get_Team);
		Utils.RegisterFunc(L, -2, "CurState", _g_get_CurState);
		Utils.RegisterFunc(L, -2, "Started", _g_get_Started);
		Utils.RegisterFunc(L, -2, "InChasing", _g_get_InChasing);
		Utils.RegisterFunc(L, -2, "InFighting", _g_get_InFighting);
		Utils.RegisterFunc(L, -2, "Camp", _g_get_Camp);
		Utils.RegisterFunc(L, -2, "Hp", _g_get_Hp);
		Utils.RegisterFunc(L, -2, "MaxSwitchCD", _g_get_MaxSwitchCD);
		Utils.RegisterFunc(L, -2, "HpRatio", _g_get_HpRatio);
		Utils.RegisterFunc(L, -2, "HpRatio10000", _g_get_HpRatio10000);
		Utils.RegisterFunc(L, -2, "Rp", _g_get_Rp);
		Utils.RegisterFunc(L, -2, "SoulLinkPoint", _g_get_SoulLinkPoint);
		Utils.RegisterFunc(L, -2, "ShieldPoint", _g_get_ShieldPoint);
		Utils.RegisterFunc(L, -2, "MaxHp", _g_get_MaxHp);
		Utils.RegisterFunc(L, -2, "MaxRp", _g_get_MaxRp);
		Utils.RegisterFunc(L, -2, "MaxSlp", _g_get_MaxSlp);
		Utils.RegisterFunc(L, -2, "MaxShieldPoint", _g_get_MaxShieldPoint);
		Utils.RegisterFunc(L, -2, "Hate", _g_get_Hate);
		Utils.RegisterFunc(L, -2, "GhostInvincible", _g_get_GhostInvincible);
		Utils.RegisterFunc(L, -2, "TimeScale", _g_get_TimeScale);
		Utils.RegisterFunc(L, -2, "CombatTimeScale", _g_get_CombatTimeScale);
		Utils.RegisterFunc(L, -2, "TimeScaleTimeLeft", _g_get_TimeScaleTimeLeft);
		Utils.RegisterFunc(L, -2, "ActionTimeScale", _g_get_ActionTimeScale);
		Utils.RegisterFunc(L, -2, "ActionTimeScaleTimeLeft", _g_get_ActionTimeScaleTimeLeft);
		Utils.RegisterFunc(L, -2, "State", _g_get_State);
		Utils.RegisterFunc(L, -2, "Priority", _g_get_Priority);
		Utils.RegisterFunc(L, -2, "CanFinish", _g_get_CanFinish);
		Utils.RegisterFunc(L, -2, "ElementEndureValue", _g_get_ElementEndureValue);
		Utils.RegisterFunc(L, -2, "IsInShieldPoint", _g_get_IsInShieldPoint);
		Utils.RegisterFunc(L, -2, "IsHoldUpCharacter", _g_get_IsHoldUpCharacter);
		Utils.RegisterFunc(L, -2, "SwitchCD", _g_get_SwitchCD);
		Utils.RegisterFunc(L, -2, "CounterAttackID", _g_get_CounterAttackID);
		Utils.RegisterFunc(L, -2, "lockRpBuffs", _g_get_lockRpBuffs);
		Utils.RegisterFunc(L, -2, "ShieldBreakCounter", _g_get_ShieldBreakCounter);
		Utils.RegisterFunc(L, -1, "IsPlayer", _s_set_IsPlayer);
		Utils.RegisterFunc(L, -1, "Tough", _s_set_Tough);
		Utils.RegisterFunc(L, -1, "Owner", _s_set_Owner);
		Utils.RegisterFunc(L, -1, "Team", _s_set_Team);
		Utils.RegisterFunc(L, -1, "Started", _s_set_Started);
		Utils.RegisterFunc(L, -1, "InChasing", _s_set_InChasing);
		Utils.RegisterFunc(L, -1, "InFighting", _s_set_InFighting);
		Utils.RegisterFunc(L, -1, "MaxHp", _s_set_MaxHp);
		Utils.RegisterFunc(L, -1, "SwitchCD", _s_set_SwitchCD);
		Utils.RegisterFunc(L, -1, "CounterAttackID", _s_set_CounterAttackID);
		Utils.RegisterFunc(L, -1, "lockRpBuffs", _s_set_lockRpBuffs);
		Utils.RegisterFunc(L, -1, "ShieldBreakCounter", _s_set_ShieldBreakCounter);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterObject(L, translator, -4, "NAME_ALIAS_RAGE_BALL", DCombater.NAME_ALIAS_RAGE_BALL);
		Utils.RegisterObject(L, translator, -4, "NAME_ALIAS_HEAL_BALL", DCombater.NAME_ALIAS_HEAL_BALL);
		Utils.RegisterObject(L, translator, -4, "NAME_ALIAS_SLP_BALL", DCombater.NAME_ALIAS_SLP_BALL);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (Lua.lua_gettop(L) == 3 && objectTranslator.Assignable<Character>(L, 2) && objectTranslator.Assignable<Camp>(L, 3))
			{
				Character bindChar = (Character)objectTranslator.GetObject(L, 2, typeof(Character));
				objectTranslator.Get(L, 3, out Camp v);
				DCombater o = new DCombater(bindChar, v);
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAttributeValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CharacterAttribKey v);
			int attributeValue = dCombater.GetAttributeValue(v);
			Lua.xlua_pushinteger(L, attributeValue);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CalcValueAfterBuff(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int val = Lua.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out CharacterAttribKey v);
			int value = dCombater.CalcValueAfterBuff(val, v);
			Lua.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSpecialValue(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string key = Lua.lua_tostring(L, 2);
			int specialValue = dCombater.GetSpecialValue(key);
			Lua.xlua_pushinteger(L, specialValue);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddHate(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int change = Lua.xlua_tointeger(L, 2);
			dCombater.AddHate(change);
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
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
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
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			DCombatDefine.FrameWatch time = (DCombatDefine.FrameWatch)objectTranslator.GetObject(L, 2, typeof(DCombatDefine.FrameWatch));
			dCombater.Update(time);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGoodVisualShow(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool goodVisualShow = Lua.lua_toboolean(L, 2);
			dCombater.SetGoodVisualShow(goodVisualShow);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			Skill skill = (Skill)objectTranslator.GetObject(L, 2, typeof(Skill));
			dCombater.AddSkill(skill);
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
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			Skill skill = (Skill)objectTranslator.GetObject(L, 2, typeof(Skill));
			dCombater.RemoveSkill(skill);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BindCaptainSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			Skill skill = (Skill)objectTranslator.GetObject(L, 2, typeof(Skill));
			dCombater.BindCaptainSkill(skill);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckTeamBonus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			Team in_team = (Team)objectTranslator.GetObject(L, 2, typeof(Team));
			dCombater.CheckTeamBonus(in_team);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartCombat(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StartCombat();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShutdownCombat(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShutdownCombat();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SnapshotCombatContext(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatDefine.CombatContext o = ((DCombater)objectTranslator.FastGetCSObj(L, 1)).SnapshotCombatContext();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateCmd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<DCombatDefine.Cmd>(L, 2))
			{
				objectTranslator.Get(L, 2, out DCombatDefine.Cmd v);
				DCombatCmd o = dCombater.CreateCmd(v);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string type = Lua.lua_tostring(L, 2);
				DCombatCmd o2 = dCombater.CreateCmd(type);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.CreateCmd!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSkillActionTransition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			Dictionary<int, int> skillActionTransition = (Dictionary<int, int>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, int>));
			dCombater.SetSkillActionTransition(skillActionTransition);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeSkillCdMax(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 4))
			{
				int in_skillId = Lua.xlua_tointeger(L, 2);
				int in_secChange = Lua.xlua_tointeger(L, 3);
				float in_percentChange = (float)Lua.lua_tonumber(L, 4);
				dCombater.ChangeSkillCdMax(in_skillId, in_secChange, in_percentChange);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<DCombatSkill>(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 4))
			{
				DCombatSkill state = (DCombatSkill)objectTranslator.GetObject(L, 2, typeof(DCombatSkill));
				int in_secChange2 = Lua.xlua_tointeger(L, 3);
				float in_percentChange2 = (float)Lua.lua_tonumber(L, 4);
				dCombater.ChangeSkillCdMax(state, in_secChange2, in_percentChange2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.ChangeSkillCdMax!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeSkillCdSpeedUp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3))
			{
				int in_skillId = Lua.xlua_tointeger(L, 2);
				float in_speedUp = (float)Lua.lua_tonumber(L, 3);
				dCombater.ChangeSkillCdSpeedUp(in_skillId, in_speedUp);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<DCombatSkill>(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3))
			{
				DCombatSkill state = (DCombatSkill)objectTranslator.GetObject(L, 2, typeof(DCombatSkill));
				float in_speedUp2 = (float)Lua.lua_tonumber(L, 3);
				dCombater.ChangeSkillCdSpeedUp(state, in_speedUp2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.ChangeSkillCdSpeedUp!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeSkillCd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 5))
			{
				int in_skillId = Lua.xlua_tointeger(L, 2);
				float in_changeSecond = (float)Lua.lua_tonumber(L, 3);
				float in_changePercent = (float)Lua.lua_tonumber(L, 4);
				float in_bonus = (float)Lua.lua_tonumber(L, 5);
				dCombater.ChangeSkillCd(in_skillId, in_changeSecond, in_changePercent, in_bonus);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<DCombatSkill>(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 5))
			{
				DCombatSkill state = (DCombatSkill)objectTranslator.GetObject(L, 2, typeof(DCombatSkill));
				float in_changeSecond2 = (float)Lua.lua_tonumber(L, 3);
				float in_changePercent2 = (float)Lua.lua_tonumber(L, 4);
				float in_bonus2 = (float)Lua.lua_tonumber(L, 5);
				dCombater.ChangeSkillCd(state, in_changeSecond2, in_changePercent2, in_bonus2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.ChangeSkillCd!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScaleTime(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2))
			{
				float scale = (float)Lua.lua_tonumber(L, 2);
				dCombater.ScaleTime(scale);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3))
			{
				float scale2 = (float)Lua.lua_tonumber(L, 2);
				float time = (float)Lua.lua_tonumber(L, 3);
				dCombater.ScaleTime(scale2, time);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.ScaleTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BulletScaleTime(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float scale = (float)Lua.lua_tonumber(L, 2);
			float time = (float)Lua.lua_tonumber(L, 3);
			dCombater.BulletScaleTime(scale, time);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCombatScaleTime(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float combatScaleTime = (float)Lua.lua_tonumber(L, 2);
			dCombater.SetCombatScaleTime(combatScaleTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScaleActionTime(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float scale = (float)Lua.lua_tonumber(L, 2);
			float time = (float)Lua.lua_tonumber(L, 3);
			dCombater.ScaleActionTime(scale, time);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetManual(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool manual = Lua.lua_toboolean(L, 2);
			dCombater.SetManual(manual);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCamp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Camp v);
			dCombater.SetCamp(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSearchTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			DCombater searchTarget = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			dCombater.SetSearchTarget(searchTarget);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetThreat(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint remoteSerial = Lua.xlua_touint(L, 2);
			dCombater.ResetThreat(remoteSerial);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCombatSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			Skill skill = (Skill)objectTranslator.GetObject(L, 2, typeof(Skill));
			DCombatSkill combatSkill = dCombater.GetCombatSkill(skill);
			objectTranslator.Push(L, combatSkill);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSkillStateByType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int in_skillType = Lua.xlua_tointeger(L, 2);
			List<DCombatSkill> skillStateByType = dCombater.GetSkillStateByType(in_skillType);
			objectTranslator.Push(L, skillStateByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSkillStateByAlias(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			string in_alias = Lua.lua_tostring(L, 2);
			List<DCombatSkill> skillStateByAlias = dCombater.GetSkillStateByAlias(in_alias);
			objectTranslator.Push(L, skillStateByAlias);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSkillState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			SkillAction skillAction = (SkillAction)objectTranslator.GetObject(L, 2, typeof(SkillAction));
			bool value = dCombater.CheckSkillState(skillAction);
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetSkillState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			SkillAction skillAction = (SkillAction)objectTranslator.GetObject(L, 2, typeof(SkillAction));
			dCombater.ResetSkillState(skillAction);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateBuffEnhance(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string in_alias = Lua.lua_tostring(L, 2);
			float in_enhance = (float)Lua.lua_tonumber(L, 3);
			bool in_add = Lua.lua_toboolean(L, 4);
			dCombater.UpdateBuffEnhance(in_alias, in_enhance, in_add);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuffEnhance(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string in_buffAlias = Lua.lua_tostring(L, 2);
			float buffEnhance = dCombater.GetBuffEnhance(in_buffAlias);
			Lua.lua_pushnumber(L, buffEnhance);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStamina(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 3))
			{
				float in_value = (float)Lua.lua_tonumber(L, 2);
				bool in_notifyUI = Lua.lua_toboolean(L, 3);
				dCombater.SetStamina(in_value, in_notifyUI);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2))
			{
				float in_value2 = (float)Lua.lua_tonumber(L, 2);
				dCombater.SetStamina(in_value2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.SetStamina!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddStamina(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float add = (float)Lua.lua_tonumber(L, 2);
			dCombater.AddStamina(add);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LockSkillPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			SkillAction skillAction = (SkillAction)objectTranslator.GetObject(L, 2, typeof(SkillAction));
			dCombater.LockSkillPoint(skillAction);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnlockSkillPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			SkillAction skillAction = (SkillAction)objectTranslator.GetObject(L, 2, typeof(SkillAction));
			dCombater.UnlockSkillPoint(skillAction);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestMove(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				bool withRunAction = Lua.lua_toboolean(L, 3);
				int smooth = Lua.xlua_tointeger(L, 4);
				bool manual = Lua.lua_toboolean(L, 5);
				bool value = dCombater.RequestMove(val, withRunAction, smooth, manual);
				Lua.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<Vector3[]>(L, 2) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5))
			{
				Vector3[] corners = (Vector3[])objectTranslator.GetObject(L, 2, typeof(Vector3[]));
				bool withRunAction2 = Lua.lua_toboolean(L, 3);
				int smooth2 = Lua.xlua_tointeger(L, 4);
				bool manual2 = Lua.lua_toboolean(L, 5);
				bool value2 = dCombater.RequestMove(corners, withRunAction2, smooth2, manual2);
				Lua.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 3) && objectTranslator.Assignable<SmoothType>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				bool withRunAction3 = Lua.lua_toboolean(L, 3);
				objectTranslator.Get(L, 4, out SmoothType v);
				bool manual3 = Lua.lua_toboolean(L, 5);
				bool value3 = dCombater.RequestMove(val2, withRunAction3, v, manual3);
				Lua.lua_pushboolean(L, value3);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<Vector3[]>(L, 2) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 3) && objectTranslator.Assignable<SmoothType>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5))
			{
				Vector3[] corners2 = (Vector3[])objectTranslator.GetObject(L, 2, typeof(Vector3[]));
				bool withRunAction4 = Lua.lua_toboolean(L, 3);
				objectTranslator.Get(L, 4, out SmoothType v2);
				bool manual4 = Lua.lua_toboolean(L, 5);
				bool value4 = dCombater.RequestMove(corners2, withRunAction4, v2, manual4);
				Lua.lua_pushboolean(L, value4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.RequestMove!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestTurn(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val);
				int smooth = Lua.xlua_tointeger(L, 3);
				bool value = dCombater.RequestTurn(val, smooth);
				Lua.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 2) && objectTranslator.Assignable<SmoothType>(L, 3))
			{
				objectTranslator.Get(L, 2, out Vector3 val2);
				objectTranslator.Get(L, 3, out SmoothType v);
				bool value2 = dCombater.RequestTurn(val2, v);
				Lua.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.RequestTurn!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestStop(IntPtr L)
	{
		try
		{
			bool value = ((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RequestStop();
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestWatchOn(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string scriptName = Lua.lua_tostring(L, 2);
			string funcName = Lua.lua_tostring(L, 3);
			float timeInterval = (float)Lua.lua_tonumber(L, 4);
			bool value = dCombater.RequestWatchOn(scriptName, funcName, timeInterval);
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestAttack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<SkillAction>(L, 2) && objectTranslator.Assignable<DCombatDefine.SkillInvoke>(L, 3) && objectTranslator.Assignable<DCombater>(L, 4))
			{
				SkillAction skillAction = (SkillAction)objectTranslator.GetObject(L, 2, typeof(SkillAction));
				objectTranslator.Get(L, 3, out DCombatDefine.SkillInvoke v);
				DCombater target = (DCombater)objectTranslator.GetObject(L, 4, typeof(DCombater));
				bool value = dCombater.RequestAttack(skillAction, v, target);
				Lua.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<SkillAction>(L, 2) && objectTranslator.Assignable<DCombatDefine.SkillInvoke>(L, 3))
			{
				SkillAction skillAction2 = (SkillAction)objectTranslator.GetObject(L, 2, typeof(SkillAction));
				objectTranslator.Get(L, 3, out DCombatDefine.SkillInvoke v2);
				bool value2 = dCombater.RequestAttack(skillAction2, v2);
				Lua.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.RequestAttack!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestFail(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RequestFail();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanSwitch(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = Lua.xlua_tointeger(L, 2);
			int value = dCombater.CanSwitch(index);
			Lua.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestSwitch(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 4))
			{
				int teamID = Lua.xlua_tointeger(L, 2);
				int index = Lua.xlua_tointeger(L, 3);
				bool fromManual = Lua.lua_toboolean(L, 4);
				dCombater.RequestSwitch(teamID, index, fromManual);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3))
			{
				int teamID2 = Lua.xlua_tointeger(L, 2);
				int index2 = Lua.xlua_tointeger(L, 3);
				dCombater.RequestSwitch(teamID2, index2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.RequestSwitch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddRpGainRatioToTeam(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int in_actionId = Lua.xlua_tointeger(L, 2);
			float in_ratio = (float)Lua.lua_tonumber(L, 3);
			dCombater.AddRpGainRatioToTeam(in_actionId, in_ratio);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAuxParam(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int key = Lua.xlua_tointeger(L, 2);
			string auxParam = dCombater.GetAuxParam(key);
			Lua.lua_pushstring(L, auxParam);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAuxParam(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int key = Lua.xlua_tointeger(L, 2);
			string value = Lua.lua_tostring(L, 3);
			dCombater.SetAuxParam(key, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSkillAux(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 7 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && objectTranslator.Assignable<DCombater>(L, 3) && objectTranslator.Assignable<DCombater>(L, 4) && objectTranslator.Assignable<long[]>(L, 5) && objectTranslator.Assignable<Vector3?>(L, 6) && (Lua.lua_isnil(L, 7) || Lua.lua_type(L, 7) == LuaTypes.LUA_TSTRING))
			{
				byte cond = (byte)Lua.xlua_tointeger(L, 2);
				DCombater invoker = (DCombater)objectTranslator.GetObject(L, 3, typeof(DCombater));
				DCombater suffer = (DCombater)objectTranslator.GetObject(L, 4, typeof(DCombater));
				long[] in_extraParamLong = (long[])objectTranslator.GetObject(L, 5, typeof(long[]));
				objectTranslator.Get(L, 6, out Vector3? v);
				string in_extraParamString = Lua.lua_tostring(L, 7);
				dCombater.CheckSkillAux(cond, invoker, suffer, in_extraParamLong, v, in_extraParamString);
				return 0;
			}
			if (num == 6 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && objectTranslator.Assignable<DCombater>(L, 3) && objectTranslator.Assignable<DCombater>(L, 4) && objectTranslator.Assignable<long[]>(L, 5) && objectTranslator.Assignable<Vector3?>(L, 6))
			{
				byte cond2 = (byte)Lua.xlua_tointeger(L, 2);
				DCombater invoker2 = (DCombater)objectTranslator.GetObject(L, 3, typeof(DCombater));
				DCombater suffer2 = (DCombater)objectTranslator.GetObject(L, 4, typeof(DCombater));
				long[] in_extraParamLong2 = (long[])objectTranslator.GetObject(L, 5, typeof(long[]));
				objectTranslator.Get(L, 6, out Vector3? v2);
				dCombater.CheckSkillAux(cond2, invoker2, suffer2, in_extraParamLong2, v2);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && objectTranslator.Assignable<DCombater>(L, 3) && objectTranslator.Assignable<DCombater>(L, 4) && objectTranslator.Assignable<long[]>(L, 5))
			{
				byte cond3 = (byte)Lua.xlua_tointeger(L, 2);
				DCombater invoker3 = (DCombater)objectTranslator.GetObject(L, 3, typeof(DCombater));
				DCombater suffer3 = (DCombater)objectTranslator.GetObject(L, 4, typeof(DCombater));
				long[] in_extraParamLong3 = (long[])objectTranslator.GetObject(L, 5, typeof(long[]));
				dCombater.CheckSkillAux(cond3, invoker3, suffer3, in_extraParamLong3);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && objectTranslator.Assignable<DCombater>(L, 3) && objectTranslator.Assignable<DCombater>(L, 4))
			{
				byte cond4 = (byte)Lua.xlua_tointeger(L, 2);
				DCombater invoker4 = (DCombater)objectTranslator.GetObject(L, 3, typeof(DCombater));
				DCombater suffer4 = (DCombater)objectTranslator.GetObject(L, 4, typeof(DCombater));
				dCombater.CheckSkillAux(cond4, invoker4, suffer4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.CheckSkillAux!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeSkillAux(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			List<DCombater> listTarget = (List<DCombater>)objectTranslator.GetObject(L, 2, typeof(List<DCombater>));
			SkillAction skillAction = (SkillAction)objectTranslator.GetObject(L, 3, typeof(SkillAction));
			dCombater.InvokeSkillAux(listTarget, skillAction);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanUseExecuteStageSkill_skillState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			Skill in_skill = (Skill)objectTranslator.GetObject(L, 2, typeof(Skill));
			bool value = dCombater.CanUseExecuteStageSkill_skillState(in_skill);
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanUseExecuteStageSkill_skillRange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			Skill in_skill = (Skill)objectTranslator.GetObject(L, 2, typeof(Skill));
			bool value = dCombater.CanUseExecuteStageSkill_skillRange(in_skill);
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryExecuteStageSkill(IntPtr L)
	{
		try
		{
			bool value = ((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TryExecuteStageSkill();
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindSkillAction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int id = Lua.xlua_tointeger(L, 2);
			SkillAction o = dCombater.FindSkillAction(id);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConfirmAttack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			GameData_Bullet bulletData = (GameData_Bullet)objectTranslator.GetObject(L, 2, typeof(GameData_Bullet));
			DCombater sufferer = (DCombater)objectTranslator.GetObject(L, 3, typeof(DCombater));
			objectTranslator.Get(L, 4, out Vector3 val);
			dCombater.ConfirmAttack(bulletData, sufferer, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConfirmHit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			DCombatBulletSkill bullet = (DCombatBulletSkill)objectTranslator.GetObject(L, 2, typeof(DCombatBulletSkill));
			GameData_Bullet bulletData = (GameData_Bullet)objectTranslator.GetObject(L, 3, typeof(GameData_Bullet));
			objectTranslator.Get(L, 4, out Vector3 val);
			objectTranslator.Get(L, 5, out Vector3 val2);
			DCombatDefine.CombatContext instigator = (DCombatDefine.CombatContext)objectTranslator.GetObject(L, 6, typeof(DCombatDefine.CombatContext));
			dCombater.ConfirmHit(bullet, bulletData, val, val2, instigator);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConfirmSpecialHarm(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 7 && (LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) || Lua.lua_isint64(L, 2)) && objectTranslator.Assignable<DCombatBuff>(L, 3) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 7))
			{
				long harmValue = Lua.lua_toint64(L, 2);
				DCombatBuff source = (DCombatBuff)objectTranslator.GetObject(L, 3, typeof(DCombatBuff));
				bool fromBuff = Lua.lua_toboolean(L, 4);
				bool continueBuff = Lua.lua_toboolean(L, 5);
				bool in_showDamageText = Lua.lua_toboolean(L, 6);
				bool ignoreShell = Lua.lua_toboolean(L, 7);
				dCombater.ConfirmSpecialHarm(harmValue, source, fromBuff, continueBuff, in_showDamageText, ignoreShell);
				return 0;
			}
			if (num == 6 && (LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) || Lua.lua_isint64(L, 2)) && objectTranslator.Assignable<DCombatBuff>(L, 3) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6))
			{
				long harmValue2 = Lua.lua_toint64(L, 2);
				DCombatBuff source2 = (DCombatBuff)objectTranslator.GetObject(L, 3, typeof(DCombatBuff));
				bool fromBuff2 = Lua.lua_toboolean(L, 4);
				bool continueBuff2 = Lua.lua_toboolean(L, 5);
				bool in_showDamageText2 = Lua.lua_toboolean(L, 6);
				dCombater.ConfirmSpecialHarm(harmValue2, source2, fromBuff2, continueBuff2, in_showDamageText2);
				return 0;
			}
			if (num == 5 && (LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) || Lua.lua_isint64(L, 2)) && objectTranslator.Assignable<DCombatBuff>(L, 3) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5))
			{
				long harmValue3 = Lua.lua_toint64(L, 2);
				DCombatBuff source3 = (DCombatBuff)objectTranslator.GetObject(L, 3, typeof(DCombatBuff));
				bool fromBuff3 = Lua.lua_toboolean(L, 4);
				bool continueBuff3 = Lua.lua_toboolean(L, 5);
				dCombater.ConfirmSpecialHarm(harmValue3, source3, fromBuff3, continueBuff3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.ConfirmSpecialHarm!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConfirmSpecialHarm2(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HarmValue v);
			DCombatBuff source = (DCombatBuff)objectTranslator.GetObject(L, 3, typeof(DCombatBuff));
			bool fromBuff = Lua.lua_toboolean(L, 4);
			bool continueBuff = Lua.lua_toboolean(L, 5);
			dCombater.ConfirmSpecialHarm2(v, source, fromBuff, continueBuff);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckFail(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<DCombatDefine.HitType>(L, 2))
			{
				objectTranslator.Get(L, 2, out DCombatDefine.HitType v);
				dCombater.CheckFail(v);
				return 0;
			}
			if (num == 1)
			{
				dCombater.CheckFail();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.CheckFail!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out DCombatDefine.State v);
			dCombater.SetState(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateBuffGroup(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) && objectTranslator.Assignable<DCombatDefine.CombatContext>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6))
			{
				int in_buffGroupID = Lua.xlua_tointeger(L, 2);
				float in_lifeTime = (float)Lua.lua_tonumber(L, 3);
				DCombatDefine.CombatContext in_instigator = (DCombatDefine.CombatContext)objectTranslator.GetObject(L, 4, typeof(DCombatDefine.CombatContext));
				bool in_allowNegativeGroup = Lua.lua_toboolean(L, 5);
				bool in_allowNegativeBuff = Lua.lua_toboolean(L, 6);
				List<int> o = dCombater.CreateBuffGroup(in_buffGroupID, in_lifeTime, in_instigator, in_allowNegativeGroup, in_allowNegativeBuff);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) && objectTranslator.Assignable<DCombatDefine.CombatContext>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5))
			{
				int in_buffGroupID2 = Lua.xlua_tointeger(L, 2);
				float in_lifeTime2 = (float)Lua.lua_tonumber(L, 3);
				DCombatDefine.CombatContext in_instigator2 = (DCombatDefine.CombatContext)objectTranslator.GetObject(L, 4, typeof(DCombatDefine.CombatContext));
				bool in_allowNegativeGroup2 = Lua.lua_toboolean(L, 5);
				List<int> o2 = dCombater.CreateBuffGroup(in_buffGroupID2, in_lifeTime2, in_instigator2, in_allowNegativeGroup2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) && objectTranslator.Assignable<DCombatDefine.CombatContext>(L, 4))
			{
				int in_buffGroupID3 = Lua.xlua_tointeger(L, 2);
				float in_lifeTime3 = (float)Lua.lua_tonumber(L, 3);
				DCombatDefine.CombatContext in_instigator3 = (DCombatDefine.CombatContext)objectTranslator.GetObject(L, 4, typeof(DCombatDefine.CombatContext));
				List<int> o3 = dCombater.CreateBuffGroup(in_buffGroupID3, in_lifeTime3, in_instigator3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3))
			{
				int in_buffGroupID4 = Lua.xlua_tointeger(L, 2);
				float in_lifeTime4 = (float)Lua.lua_tonumber(L, 3);
				List<int> o4 = dCombater.CreateBuffGroup(in_buffGroupID4, in_lifeTime4);
				objectTranslator.Push(L, o4);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2))
			{
				int in_buffGroupID5 = Lua.xlua_tointeger(L, 2);
				List<int> o5 = dCombater.CreateBuffGroup(in_buffGroupID5);
				objectTranslator.Push(L, o5);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.CreateBuffGroup!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateBuff(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int id = Lua.xlua_tointeger(L, 2);
			float life = (float)Lua.lua_tonumber(L, 3);
			DCombatDefine.CombatContext instigator = (DCombatDefine.CombatContext)objectTranslator.GetObject(L, 4, typeof(DCombatDefine.CombatContext));
			DCombatBuff o = dCombater.CreateBuff(id, life, instigator);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoCreateBuff(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int id = Lua.xlua_tointeger(L, 2);
			float life = (float)Lua.lua_tonumber(L, 3);
			DCombatDefine.CombatContext instigator = (DCombatDefine.CombatContext)objectTranslator.GetObject(L, 4, typeof(DCombatDefine.CombatContext));
			DCombatBuff o = dCombater.DoCreateBuff(id, life, instigator);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyBuffByBuffId(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int buffId = Lua.xlua_tointeger(L, 2);
			dCombater.DestroyBuffByBuffId(buffId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyBuffByDataId(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int dataId = Lua.xlua_tointeger(L, 2);
			dCombater.DestroyBuffByDataId(dataId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyBuffsByBuffGroupId(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int groupId = Lua.xlua_tointeger(L, 2);
			dCombater.DestroyBuffsByBuffGroupId(groupId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyBuffsByAlias(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string alias = Lua.lua_tostring(L, 2);
			dCombater.DestroyBuffsByAlias(alias);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveBuff(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			DCombatBuff buff = (DCombatBuff)objectTranslator.GetObject(L, 2, typeof(DCombatBuff));
			dCombater.RemoveBuff(buff);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoRemoveBuff(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<DCombatBuff>(L, 2) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 3))
			{
				DCombatBuff buff = (DCombatBuff)objectTranslator.GetObject(L, 2, typeof(DCombatBuff));
				bool removeAllSameIdBuff = Lua.lua_toboolean(L, 3);
				dCombater.DoRemoveBuff(buff, removeAllSameIdBuff);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<DCombatBuff>(L, 2))
			{
				DCombatBuff buff2 = (DCombatBuff)objectTranslator.GetObject(L, 2, typeof(DCombatBuff));
				dCombater.DoRemoveBuff(buff2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.DoRemoveBuff!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAllBuff(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAllBuff();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearBuffOfType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out DCombatDefine.BuffType v);
			dCombater.ClearBuffOfType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearBuffOfAlias(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string in_alias = Lua.lua_tostring(L, 2);
			dCombater.ClearBuffOfAlias(in_alias);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasBuff(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int id = Lua.xlua_tointeger(L, 2);
			bool value = dCombater.HasBuff(id);
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuff(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int id = Lua.xlua_tointeger(L, 2);
			DCombatBuff buff = dCombater.GetBuff(id);
			objectTranslator.Push(L, buff);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllBuffs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			List<DCombatBuff> list = (List<DCombatBuff>)objectTranslator.GetObject(L, 2, typeof(List<DCombatBuff>));
			List<DCombatBuff> allBuffs = dCombater.GetAllBuffs(list);
			objectTranslator.Push(L, allBuffs);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOwnBuffOfAlias(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string in_alias = Lua.lua_tostring(L, 2);
			int ownBuffOfAlias = dCombater.GetOwnBuffOfAlias(in_alias);
			Lua.xlua_pushinteger(L, ownBuffOfAlias);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBuffLifeOfAlias(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 4))
			{
				string in_alias = Lua.lua_tostring(L, 2);
				float in_life = (float)Lua.lua_tonumber(L, 3);
				float in_percent = (float)Lua.lua_tonumber(L, 4);
				dCombater.SetBuffLifeOfAlias(in_alias, in_life, in_percent);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3))
			{
				string in_alias2 = Lua.lua_tostring(L, 2);
				float in_life2 = (float)Lua.lua_tonumber(L, 3);
				dCombater.SetBuffLifeOfAlias(in_alias2, in_life2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.SetBuffLifeOfAlias!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddBuffCountOfAlias(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string in_alias = Lua.lua_tostring(L, 2);
			int in_add = Lua.xlua_tointeger(L, 3);
			dCombater.AddBuffCountOfAlias(in_alias, in_add);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasBuffOfAlias(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<DCombater>(L, 3))
			{
				string in_alias = Lua.lua_tostring(L, 2);
				DCombater instigator = (DCombater)objectTranslator.GetObject(L, 3, typeof(DCombater));
				bool value = dCombater.HasBuffOfAlias(in_alias, instigator);
				Lua.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string in_alias2 = Lua.lua_tostring(L, 2);
				bool value2 = dCombater.HasBuffOfAlias(in_alias2);
				Lua.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.HasBuffOfAlias!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasBuffOfAliasList(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string in_aliasList = Lua.lua_tostring(L, 2);
			bool value = dCombater.HasBuffOfAliasList(in_aliasList);
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExpandBuffTime(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string in_alias = Lua.lua_tostring(L, 2);
			float in_sec = (float)Lua.lua_tonumber(L, 3);
			float in_percent = (float)Lua.lua_tonumber(L, 4);
			dCombater.ExpandBuffTime(in_alias, in_sec, in_percent);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuffTransfer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int in_incomeX = Lua.xlua_tointeger(L, 2);
			int buffTransfer = dCombater.GetBuffTransfer(in_incomeX, out var out_nowBuff);
			Lua.xlua_pushinteger(L, buffTransfer);
			objectTranslator.Push(L, out_nowBuff);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuffOfType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int in_buffType = Lua.xlua_tointeger(L, 2);
			List<DCombatBuff> out_list = (List<DCombatBuff>)objectTranslator.GetObject(L, 3, typeof(List<DCombatBuff>));
			dCombater.GetBuffOfType(in_buffType, out_list);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOneBuffOfAlias(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			string in_buffAlias = Lua.lua_tostring(L, 2);
			DCombatBuff oneBuffOfAlias = dCombater.GetOneBuffOfAlias(in_buffAlias);
			objectTranslator.Push(L, oneBuffOfAlias);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuffOfAlias(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			string in_buffAlias = Lua.lua_tostring(L, 2);
			List<DCombatBuff> buffOfAlias = dCombater.GetBuffOfAlias(in_buffAlias);
			objectTranslator.Push(L, buffOfAlias);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuffOfShow(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int show = Lua.xlua_tointeger(L, 2);
			List<DCombatBuff> buffOfShow = dCombater.GetBuffOfShow(show);
			objectTranslator.Push(L, buffOfShow);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuffMaxCount(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int buffId = Lua.xlua_tointeger(L, 2);
			int buffMaxCount = dCombater.GetBuffMaxCount(buffId);
			Lua.xlua_pushinteger(L, buffMaxCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBuffCycle(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int buffId = Lua.xlua_tointeger(L, 2);
			float buffCycle = dCombater.GetBuffCycle(buffId);
			Lua.lua_pushnumber(L, buffCycle);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetElementEndureAfterBuff(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int type = Lua.xlua_tointeger(L, 2);
			int value = Lua.xlua_tointeger(L, 3);
			int elementEndureAfterBuff = dCombater.GetElementEndureAfterBuff(type, value);
			Lua.xlua_pushinteger(L, elementEndureAfterBuff);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShocking(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatBuff shocking = ((DCombater)objectTranslator.FastGetCSObj(L, 1)).GetShocking();
			objectTranslator.Push(L, shocking);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTutorialBuff(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatBuff tutorialBuff = ((DCombater)objectTranslator.FastGetCSObj(L, 1)).GetTutorialBuff();
			objectTranslator.Push(L, tutorialBuff);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetStunningBuff(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			DCombatBuffStunning in_exceptMe = (DCombatBuffStunning)objectTranslator.GetObject(L, 2, typeof(DCombatBuffStunning));
			DCombatBuffStunning stunningBuff = dCombater.GetStunningBuff(in_exceptMe);
			objectTranslator.Push(L, stunningBuff);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasBuffType(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int in_buffType = Lua.xlua_tointeger(L, 2);
			bool value = dCombater.HasBuffType(in_buffType);
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasElementBuffType(IntPtr L)
	{
		try
		{
			bool value = ((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasElementBuffType();
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasWeakElementBuff(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int elemType = Lua.xlua_tointeger(L, 2);
			bool value = dCombater.HasWeakElementBuff(elemType);
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateBullet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 12 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombatDefine.EffectSource>(L, 7) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 8) && objectTranslator.Assignable<Skill>(L, 9) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 10) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 11) && objectTranslator.Assignable<DCombater>(L, 12))
			{
				string bulletName = Lua.lua_tostring(L, 2);
				string alias = Lua.lua_tostring(L, 3);
				Transform bindPoint = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				bool followPos = Lua.lua_toboolean(L, 5);
				bool followRot = Lua.lua_toboolean(L, 6);
				objectTranslator.Get(L, 7, out DCombatDefine.EffectSource v);
				int bulletID = Lua.xlua_tointeger(L, 8);
				Skill skill = (Skill)objectTranslator.GetObject(L, 9, typeof(Skill));
				float speed = (float)Lua.lua_tonumber(L, 10);
				int skillActionId = Lua.xlua_tointeger(L, 11);
				DCombater in_combaterSource = (DCombater)objectTranslator.GetObject(L, 12, typeof(DCombater));
				DCombatBulletSkill o = dCombater.CreateBullet(bulletName, alias, bindPoint, followPos, followRot, v, bulletID, skill, speed, skillActionId, in_combaterSource);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 11 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombatDefine.EffectSource>(L, 7) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 8) && objectTranslator.Assignable<Skill>(L, 9) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 10) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 11))
			{
				string bulletName2 = Lua.lua_tostring(L, 2);
				string alias2 = Lua.lua_tostring(L, 3);
				Transform bindPoint2 = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				bool followPos2 = Lua.lua_toboolean(L, 5);
				bool followRot2 = Lua.lua_toboolean(L, 6);
				objectTranslator.Get(L, 7, out DCombatDefine.EffectSource v2);
				int bulletID2 = Lua.xlua_tointeger(L, 8);
				Skill skill2 = (Skill)objectTranslator.GetObject(L, 9, typeof(Skill));
				float speed2 = (float)Lua.lua_tonumber(L, 10);
				int skillActionId2 = Lua.xlua_tointeger(L, 11);
				DCombatBulletSkill o2 = dCombater.CreateBullet(bulletName2, alias2, bindPoint2, followPos2, followRot2, v2, bulletID2, skill2, speed2, skillActionId2);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.CreateBullet!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReboundBullet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int bulletID = Lua.xlua_tointeger(L, 2);
			DCombatBulletSkill bullet = (DCombatBulletSkill)objectTranslator.GetObject(L, 3, typeof(DCombatBulletSkill));
			float delay = (float)Lua.lua_tonumber(L, 4);
			DCombatBulletSkill o = dCombater.ReboundBullet(bulletID, bullet, delay);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateBuffEffect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 11 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombatDefine.EffectSource>(L, 7) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 8) && objectTranslator.Assignable<DCombatBuff>(L, 9) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 10) && (Lua.lua_isnil(L, 11) || Lua.lua_type(L, 11) == LuaTypes.LUA_TSTRING))
			{
				string effName = Lua.lua_tostring(L, 2);
				string alias = Lua.lua_tostring(L, 3);
				Transform bindPoint = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				bool followPos = Lua.lua_toboolean(L, 5);
				bool followRot = Lua.lua_toboolean(L, 6);
				objectTranslator.Get(L, 7, out DCombatDefine.EffectSource v);
				float lifeTime = (float)Lua.lua_tonumber(L, 8);
				DCombatBuff buff = (DCombatBuff)objectTranslator.GetObject(L, 9, typeof(DCombatBuff));
				int buffGroupId = Lua.xlua_tointeger(L, 10);
				string param = Lua.lua_tostring(L, 11);
				dCombater.CreateBuffEffect(effName, alias, bindPoint, followPos, followRot, v, lifeTime, buff, buffGroupId, param);
				return 0;
			}
			if (num == 10 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombatDefine.EffectSource>(L, 7) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 8) && objectTranslator.Assignable<DCombatBuff>(L, 9) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 10))
			{
				string effName2 = Lua.lua_tostring(L, 2);
				string alias2 = Lua.lua_tostring(L, 3);
				Transform bindPoint2 = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				bool followPos2 = Lua.lua_toboolean(L, 5);
				bool followRot2 = Lua.lua_toboolean(L, 6);
				objectTranslator.Get(L, 7, out DCombatDefine.EffectSource v2);
				float lifeTime2 = (float)Lua.lua_tonumber(L, 8);
				DCombatBuff buff2 = (DCombatBuff)objectTranslator.GetObject(L, 9, typeof(DCombatBuff));
				int buffGroupId2 = Lua.xlua_tointeger(L, 10);
				dCombater.CreateBuffEffect(effName2, alias2, bindPoint2, followPos2, followRot2, v2, lifeTime2, buff2, buffGroupId2);
				return 0;
			}
			if (num == 9 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombatDefine.EffectSource>(L, 7) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 8) && objectTranslator.Assignable<DCombatBuff>(L, 9))
			{
				string effName3 = Lua.lua_tostring(L, 2);
				string alias3 = Lua.lua_tostring(L, 3);
				Transform bindPoint3 = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				bool followPos3 = Lua.lua_toboolean(L, 5);
				bool followRot3 = Lua.lua_toboolean(L, 6);
				objectTranslator.Get(L, 7, out DCombatDefine.EffectSource v3);
				float lifeTime3 = (float)Lua.lua_tonumber(L, 8);
				DCombatBuff buff3 = (DCombatBuff)objectTranslator.GetObject(L, 9, typeof(DCombatBuff));
				dCombater.CreateBuffEffect(effName3, alias3, bindPoint3, followPos3, followRot3, v3, lifeTime3, buff3);
				return 0;
			}
			if (num == 8 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombatDefine.EffectSource>(L, 7) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 8))
			{
				string effName4 = Lua.lua_tostring(L, 2);
				string alias4 = Lua.lua_tostring(L, 3);
				Transform bindPoint4 = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				bool followPos4 = Lua.lua_toboolean(L, 5);
				bool followRot4 = Lua.lua_toboolean(L, 6);
				objectTranslator.Get(L, 7, out DCombatDefine.EffectSource v4);
				float lifeTime4 = (float)Lua.lua_tonumber(L, 8);
				dCombater.CreateBuffEffect(effName4, alias4, bindPoint4, followPos4, followRot4, v4, lifeTime4);
				return 0;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombatDefine.EffectSource>(L, 7))
			{
				string effName5 = Lua.lua_tostring(L, 2);
				string alias5 = Lua.lua_tostring(L, 3);
				Transform bindPoint5 = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				bool followPos5 = Lua.lua_toboolean(L, 5);
				bool followRot5 = Lua.lua_toboolean(L, 6);
				objectTranslator.Get(L, 7, out DCombatDefine.EffectSource v5);
				dCombater.CreateBuffEffect(effName5, alias5, bindPoint5, followPos5, followRot5, v5);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.CreateBuffEffect!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateCameraBuffEffect(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 5 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 4) && (Lua.lua_isnil(L, 5) || Lua.lua_type(L, 5) == LuaTypes.LUA_TSTRING))
			{
				string effName = Lua.lua_tostring(L, 2);
				string alias = Lua.lua_tostring(L, 3);
				float lifeTime = (float)Lua.lua_tonumber(L, 4);
				string param = Lua.lua_tostring(L, 5);
				dCombater.CreateCameraBuffEffect(effName, alias, lifeTime, param);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 4))
			{
				string effName2 = Lua.lua_tostring(L, 2);
				string alias2 = Lua.lua_tostring(L, 3);
				float lifeTime2 = (float)Lua.lua_tonumber(L, 4);
				dCombater.CreateCameraBuffEffect(effName2, alias2, lifeTime2);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string effName3 = Lua.lua_tostring(L, 2);
				string alias3 = Lua.lua_tostring(L, 3);
				dCombater.CreateCameraBuffEffect(effName3, alias3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.CreateCameraBuffEffect!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveBuffEffect(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string effName = Lua.lua_tostring(L, 2);
			dCombater.RemoveBuffEffect(effName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBuffEffectShow(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string effName = Lua.lua_tostring(L, 2);
			bool show = Lua.lua_toboolean(L, 3);
			dCombater.SetBuffEffectShow(effName, show);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateBuffMatModifier(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3))
			{
				string mmPath = Lua.lua_tostring(L, 2);
				float life = (float)Lua.lua_tonumber(L, 3);
				dCombater.CreateBuffMatModifier(mmPath, life);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string mmPath2 = Lua.lua_tostring(L, 2);
				dCombater.CreateBuffMatModifier(mmPath2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.CreateBuffMatModifier!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveBuffMatModifier(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string mmPath = Lua.lua_tostring(L, 2);
			dCombater.RemoveBuffMatModifier(mmPath);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAvatar(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int avatar = Lua.xlua_tointeger(L, 2);
			dCombater.SetAvatar(avatar);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddMatModifierByStr(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string str = Lua.lua_tostring(L, 2);
			dCombater.AddMatModifierByStr(str);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateEffect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 10 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombatDefine.EffectSource>(L, 7) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 8) && objectTranslator.Assignable<DCombatBuff>(L, 9) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 10))
			{
				string effName = Lua.lua_tostring(L, 2);
				string alias = Lua.lua_tostring(L, 3);
				Transform bindPoint = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				bool followPos = Lua.lua_toboolean(L, 5);
				bool followRot = Lua.lua_toboolean(L, 6);
				objectTranslator.Get(L, 7, out DCombatDefine.EffectSource v);
				float lifeTime = (float)Lua.lua_tonumber(L, 8);
				DCombatBuff buff = (DCombatBuff)objectTranslator.GetObject(L, 9, typeof(DCombatBuff));
				int buffGroupId = Lua.xlua_tointeger(L, 10);
				CommonEffect o = dCombater.CreateEffect(effName, alias, bindPoint, followPos, followRot, v, lifeTime, buff, buffGroupId);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 9 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombatDefine.EffectSource>(L, 7) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 8) && objectTranslator.Assignable<DCombatBuff>(L, 9))
			{
				string effName2 = Lua.lua_tostring(L, 2);
				string alias2 = Lua.lua_tostring(L, 3);
				Transform bindPoint2 = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				bool followPos2 = Lua.lua_toboolean(L, 5);
				bool followRot2 = Lua.lua_toboolean(L, 6);
				objectTranslator.Get(L, 7, out DCombatDefine.EffectSource v2);
				float lifeTime2 = (float)Lua.lua_tonumber(L, 8);
				DCombatBuff buff2 = (DCombatBuff)objectTranslator.GetObject(L, 9, typeof(DCombatBuff));
				CommonEffect o2 = dCombater.CreateEffect(effName2, alias2, bindPoint2, followPos2, followRot2, v2, lifeTime2, buff2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 8 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombatDefine.EffectSource>(L, 7) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 8))
			{
				string effName3 = Lua.lua_tostring(L, 2);
				string alias3 = Lua.lua_tostring(L, 3);
				Transform bindPoint3 = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				bool followPos3 = Lua.lua_toboolean(L, 5);
				bool followRot3 = Lua.lua_toboolean(L, 6);
				objectTranslator.Get(L, 7, out DCombatDefine.EffectSource v3);
				float lifeTime3 = (float)Lua.lua_tonumber(L, 8);
				CommonEffect o3 = dCombater.CreateEffect(effName3, alias3, bindPoint3, followPos3, followRot3, v3, lifeTime3);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || Lua.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombatDefine.EffectSource>(L, 7))
			{
				string effName4 = Lua.lua_tostring(L, 2);
				string alias4 = Lua.lua_tostring(L, 3);
				Transform bindPoint4 = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				bool followPos4 = Lua.lua_toboolean(L, 5);
				bool followRot4 = Lua.lua_toboolean(L, 6);
				objectTranslator.Get(L, 7, out DCombatDefine.EffectSource v4);
				CommonEffect o4 = dCombater.CreateEffect(effName4, alias4, bindPoint4, followPos4, followRot4, v4);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.CreateEffect!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateSfxEffect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			string effName = Lua.lua_tostring(L, 2);
			string sfxGroup = Lua.lua_tostring(L, 3);
			objectTranslator.Get(L, 4, out DCombatDefine.EffectSource v);
			CommonEffect o = dCombater.CreateSfxEffect(effName, sfxGroup, v);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEffectOfAliasOnMe(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			string in_effectAlias = Lua.lua_tostring(L, 2);
			CommonEffect effectOfAliasOnMe = dCombater.GetEffectOfAliasOnMe(in_effectAlias);
			objectTranslator.Push(L, effectOfAliasOnMe);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetToIdle(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetToIdle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEffectShow(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool effectShow = Lua.lua_toboolean(L, 2);
			dCombater.SetEffectShow(effectShow);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFollowEffectShow(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool followEffectShow = Lua.lua_toboolean(L, 2);
			dCombater.SetFollowEffectShow(followEffectShow);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyEffect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			CommonEffect effect = (CommonEffect)objectTranslator.GetObject(L, 2, typeof(CommonEffect));
			dCombater.DestroyEffect(effect);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopFollowEffect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			CommonEffect effect = (CommonEffect)objectTranslator.GetObject(L, 2, typeof(CommonEffect));
			dCombater.StopFollowEffect(effect);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyEffectByAlias(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string alias = Lua.lua_tostring(L, 2);
			dCombater.DestroyEffectByAlias(alias);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyAllEffect(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DestroyAllEffect();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyEffectByName(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			dCombater.DestroyEffectByName(name);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanMove(IntPtr L)
	{
		try
		{
			bool value = ((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CanMove();
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanAttack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			SkillAction skillAction = (SkillAction)objectTranslator.GetObject(L, 2, typeof(SkillAction));
			bool value = dCombater.CanAttack(skillAction);
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EarnRp(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5))
			{
				int value = Lua.xlua_tointeger(L, 2);
				int in_fromSkillActionId = Lua.xlua_tointeger(L, 3);
				bool isFromRageBall = Lua.lua_toboolean(L, 4);
				bool inBattle = Lua.lua_toboolean(L, 5);
				dCombater.EarnRp(value, in_fromSkillActionId, isFromRageBall, inBattle);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 4))
			{
				int value2 = Lua.xlua_tointeger(L, 2);
				int in_fromSkillActionId2 = Lua.xlua_tointeger(L, 3);
				bool isFromRageBall2 = Lua.lua_toboolean(L, 4);
				dCombater.EarnRp(value2, in_fromSkillActionId2, isFromRageBall2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.EarnRp!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EarnShieldPoint(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int value = Lua.xlua_tointeger(L, 2);
			dCombater.EarnShieldPoint(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EarnSlp(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int value = Lua.xlua_tointeger(L, 2);
			dCombater.EarnSlp(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddWeight(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int value = Lua.xlua_tointeger(L, 2);
			dCombater.AddWeight(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindManualSkillTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6))
			{
				float range = (float)Lua.lua_tonumber(L, 2);
				float angle = (float)Lua.lua_tonumber(L, 3);
				float priorRange = (float)Lua.lua_tonumber(L, 4);
				float priorAngle = (float)Lua.lua_tonumber(L, 5);
				bool considerObject = Lua.lua_toboolean(L, 6);
				DCombater o = dCombater.FindManualSkillTarget(range, angle, priorRange, priorAngle, out var hitBody, considerObject);
				objectTranslator.Push(L, o);
				objectTranslator.Push(L, hitBody);
				return 2;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 5))
			{
				float range2 = (float)Lua.lua_tonumber(L, 2);
				float angle2 = (float)Lua.lua_tonumber(L, 3);
				float priorRange2 = (float)Lua.lua_tonumber(L, 4);
				float priorAngle2 = (float)Lua.lua_tonumber(L, 5);
				DCombater o2 = dCombater.FindManualSkillTarget(range2, angle2, priorRange2, priorAngle2, out var hitBody2);
				objectTranslator.Push(L, o2);
				objectTranslator.Push(L, hitBody2);
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.FindManualSkillTarget!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindManualSkillTargets(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			float range = (float)Lua.lua_tonumber(L, 2);
			float angle = (float)Lua.lua_tonumber(L, 3);
			float priorRange = (float)Lua.lua_tonumber(L, 4);
			float priorAngle = (float)Lua.lua_tonumber(L, 5);
			(List<DCombater>, List<Collider>) tuple = dCombater.FindManualSkillTargets(range, angle, priorRange, priorAngle);
			objectTranslator.Push(L, tuple);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindLongPressSkillTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			float range = (float)Lua.lua_tonumber(L, 2);
			float angle = (float)Lua.lua_tonumber(L, 3);
			DCombater o = dCombater.FindLongPressSkillTarget(range, angle, out var hitBody);
			objectTranslator.Push(L, o);
			objectTranslator.Push(L, hitBody);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNowActiveSkillType(IntPtr L)
	{
		try
		{
			int nowActiveSkillType = ((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetNowActiveSkillType();
			Lua.xlua_pushinteger(L, nowActiveSkillType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TurnToLastHitDir(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TurnToLastHitDir();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckRpBall(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 4 && (LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) || Lua.lua_isint64(L, 2)) && (LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) || Lua.lua_isint64(L, 3)) && objectTranslator.Assignable<DCombater>(L, 4))
			{
				long lastHp = Lua.lua_toint64(L, 2);
				long nowHp = Lua.lua_toint64(L, 3);
				DCombater owner = (DCombater)objectTranslator.GetObject(L, 4, typeof(DCombater));
				dCombater.CheckRpBall(lastHp, nowHp, owner);
				return 0;
			}
			if (num == 3 && (LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) || Lua.lua_isint64(L, 2)) && (LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3) || Lua.lua_isint64(L, 3)))
			{
				long lastHp2 = Lua.lua_toint64(L, 2);
				long nowHp2 = Lua.lua_toint64(L, 3);
				dCombater.CheckRpBall(lastHp2, nowHp2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.CheckRpBall!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddReactionDamageBonus(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int type = Lua.xlua_tointeger(L, 2);
			int value = Lua.xlua_tointeger(L, 3);
			dCombater.AddReactionDamageBonus(type, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetReactionDamageBonus(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int type = Lua.xlua_tointeger(L, 2);
			int reactionDamageBonus = dCombater.GetReactionDamageBonus(type);
			Lua.xlua_pushinteger(L, reactionDamageBonus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddTempAttribute(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int key = Lua.xlua_tointeger(L, 2);
			int value = Lua.xlua_tointeger(L, 3);
			dCombater.AddTempAttribute(key, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTempAttribute(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int key = Lua.xlua_tointeger(L, 2);
			int tempAttribute = dCombater.GetTempAttribute(key);
			Lua.xlua_pushinteger(L, tempAttribute);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddWeakElementBonus(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int type = Lua.xlua_tointeger(L, 2);
			int value = Lua.xlua_tointeger(L, 3);
			dCombater.AddWeakElementBonus(type, value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWeakElementBonus(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int type = Lua.xlua_tointeger(L, 2);
			int weakElementBonus = dCombater.GetWeakElementBonus(type);
			Lua.xlua_pushinteger(L, weakElementBonus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConsumeSlp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			DCombatSkill state = (DCombatSkill)objectTranslator.GetObject(L, 2, typeof(DCombatSkill));
			dCombater.ConsumeSlp(state);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckSlp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<DCombatSkill>(L, 2))
			{
				DCombatSkill state = (DCombatSkill)objectTranslator.GetObject(L, 2, typeof(DCombatSkill));
				bool value = dCombater.CheckSlp(state);
				Lua.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<DCombatSkill>(L, 2) && objectTranslator.Assignable<DCombater>(L, 3))
			{
				DCombatSkill state2 = (DCombatSkill)objectTranslator.GetObject(L, 2, typeof(DCombatSkill));
				DCombater combater = (DCombater)objectTranslator.GetObject(L, 3, typeof(DCombater));
				bool value2 = dCombater.CheckSlp(state2, combater);
				Lua.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.CheckSlp!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSkillUsageCountBonus(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string in_alias = Lua.lua_tostring(L, 2);
			int bonus = Lua.xlua_tointeger(L, 3);
			dCombater.SetSkillUsageCountBonus(in_alias, bonus);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSkillUsageCountBonus(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string in_skillAlias = Lua.lua_tostring(L, 2);
			int skillUsageCountBonus = dCombater.GetSkillUsageCountBonus(in_skillAlias);
			Lua.xlua_pushinteger(L, skillUsageCountBonus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetSpeedRatio(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetSpeedRatio();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PushOut(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2))
			{
				float pushTime = (float)Lua.lua_tonumber(L, 2);
				dCombater.PushOut(pushTime);
				return 0;
			}
			if (num == 1)
			{
				dCombater.PushOut();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.PushOut!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SkillAuxAttackInvincibleCheck(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			DCombater in_combater = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			long in_invincible = Lua.lua_toint64(L, 3);
			objectTranslator.Get(L, 4, out Vector3? v);
			bool value = dCombater.SkillAuxAttackInvincibleCheck(in_combater, in_invincible, v);
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateRageBullet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 10 && objectTranslator.Assignable<GameData_Bullet>(L, 2) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombatDefine.EffectSource>(L, 7) && objectTranslator.Assignable<Skill>(L, 8) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 9) && objectTranslator.Assignable<DCombater>(L, 10))
			{
				GameData_Bullet bulletData = (GameData_Bullet)objectTranslator.GetObject(L, 2, typeof(GameData_Bullet));
				string alias = Lua.lua_tostring(L, 3);
				Transform bindPoint = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				bool followPos = Lua.lua_toboolean(L, 5);
				bool followRot = Lua.lua_toboolean(L, 6);
				objectTranslator.Get(L, 7, out DCombatDefine.EffectSource v);
				Skill skill = (Skill)objectTranslator.GetObject(L, 8, typeof(Skill));
				float speed = (float)Lua.lua_tonumber(L, 9);
				DCombater owner = (DCombater)objectTranslator.GetObject(L, 10, typeof(DCombater));
				dCombater.CreateRageBullet(bulletData, alias, bindPoint, followPos, followRot, v, skill, speed, owner);
				return 0;
			}
			if (num == 9 && objectTranslator.Assignable<GameData_Bullet>(L, 2) && (Lua.lua_isnil(L, 3) || Lua.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Transform>(L, 4) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombatDefine.EffectSource>(L, 7) && objectTranslator.Assignable<Skill>(L, 8) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 9))
			{
				GameData_Bullet bulletData2 = (GameData_Bullet)objectTranslator.GetObject(L, 2, typeof(GameData_Bullet));
				string alias2 = Lua.lua_tostring(L, 3);
				Transform bindPoint2 = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
				bool followPos2 = Lua.lua_toboolean(L, 5);
				bool followRot2 = Lua.lua_toboolean(L, 6);
				objectTranslator.Get(L, 7, out DCombatDefine.EffectSource v2);
				Skill skill2 = (Skill)objectTranslator.GetObject(L, 8, typeof(Skill));
				float speed2 = (float)Lua.lua_tonumber(L, 9);
				dCombater.CreateRageBullet(bulletData2, alias2, bindPoint2, followPos2, followRot2, v2, skill2, speed2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombater.CreateRageBullet!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Core(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.Core);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BaseAttributes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.BaseAttributes);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Analysis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.Analysis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementType(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.elementType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Slp(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.Slp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_weight(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.weight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BindChar(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.BindChar);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Valid(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombater.Valid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Alive(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombater.Alive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InvalidOrFail(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombater.InvalidOrFail);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Cloaking(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombater.Cloaking);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InManual(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombater.InManual);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsPlayer(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombater.IsPlayer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsSupporter(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombater.IsSupporter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Stamina(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, dCombater.Stamina);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StaminaMax(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, dCombater.StaminaMax);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Tough(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.Tough);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MaxTough(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.MaxTough);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ToughRatio(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, dCombater.ToughRatio);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ToughRecover(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.ToughRecover);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ToughWeakTime(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, dCombater.ToughWeakTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ToughAttack(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, dCombater.ToughAttack);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ToughDefence(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, dCombater.ToughDefence);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ToughBuffId(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.ToughBuffId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SkillState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.SkillState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BuffPool(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.BuffPool);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StateNum(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.StateNum);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Data(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.Data);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SkillTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.SkillTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TargetHitBody(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.TargetHitBody);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SearchTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.SearchTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Owner(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.Owner);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Team(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.Team);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.CurState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Started(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombater.Started);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InChasing(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombater.InChasing);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InFighting(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombater.InFighting);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Camp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.Camp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Hp(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushint64(L, dCombater.Hp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MaxSwitchCD(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, dCombater.MaxSwitchCD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HpRatio(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, dCombater.HpRatio);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HpRatio10000(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.HpRatio10000);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Rp(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.Rp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SoulLinkPoint(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.SoulLinkPoint);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ShieldPoint(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.ShieldPoint);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MaxHp(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushint64(L, dCombater.MaxHp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MaxRp(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.MaxRp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MaxSlp(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.MaxSlp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MaxShieldPoint(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.MaxShieldPoint);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Hate(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.Hate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GhostInvincible(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.GhostInvincible);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TimeScale(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, dCombater.TimeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CombatTimeScale(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, dCombater.CombatTimeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TimeScaleTimeLeft(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, dCombater.TimeScaleTimeLeft);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ActionTimeScale(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, dCombater.ActionTimeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ActionTimeScaleTimeLeft(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, dCombater.ActionTimeScaleTimeLeft);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_State(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.State);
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
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.Priority);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CanFinish(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombater.CanFinish);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ElementEndureValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.ElementEndureValue);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsInShieldPoint(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombater.IsInShieldPoint);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsHoldUpCharacter(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombater.IsHoldUpCharacter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SwitchCD(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushnumber(L, dCombater.SwitchCD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CounterAttackID(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.CounterAttackID);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockRpBuffs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater dCombater = (DCombater)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dCombater.lockRpBuffs);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ShieldBreakCounter(IntPtr L)
	{
		try
		{
			DCombater dCombater = (DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombater.ShieldBreakCounter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsPlayer(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsPlayer = Lua.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Tough(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Tough = Lua.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Owner(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((DCombater)objectTranslator.FastGetCSObj(L, 1)).Owner = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Team(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((DCombater)objectTranslator.FastGetCSObj(L, 1)).Team = (DCombatTeam)objectTranslator.GetObject(L, 2, typeof(DCombatTeam));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Started(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Started = Lua.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_InChasing(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InChasing = Lua.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_InFighting(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InFighting = Lua.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_MaxHp(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MaxHp = Lua.lua_toint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_SwitchCD(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SwitchCD = (float)Lua.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CounterAttackID(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CounterAttackID = Lua.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lockRpBuffs(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((DCombater)objectTranslator.FastGetCSObj(L, 1)).lockRpBuffs = (List<DCombatBuffLockRp>)objectTranslator.GetObject(L, 2, typeof(List<DCombatBuffLockRp>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ShieldBreakCounter(IntPtr L)
	{
		try
		{
			((DCombater)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShieldBreakCounter = Lua.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
