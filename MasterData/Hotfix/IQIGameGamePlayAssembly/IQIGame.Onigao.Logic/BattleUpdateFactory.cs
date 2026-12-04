using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public static class BattleUpdateFactory
{
	private static Dictionary<Type, EBattleUpdateType> _commandTypes;

	private static BattleUpdatePOD Create(EBattleUpdateType updateType, int executorId, BaseBattleCommand command)
	{
		BattleUpdatePOD battleUpdatePOD = BattleUpdatePOD.DynamicFactory();
		battleUpdatePOD.type = (int)updateType;
		battleUpdatePOD.executerId = executorId;
		battleUpdatePOD.data = command;
		return battleUpdatePOD;
	}

	public static BattleUpdatePOD Create()
	{
		return BattleUpdatePOD.DynamicFactory();
	}

	public static void SerializeCommand(object rCmd, SOutputStream rOutput)
	{
		try
		{
			rOutput.Write_byte((sbyte)_commandTypes.get_Item(rCmd.GetType()));
			(rCmd as BaseBattleCommand)?.Serialize(rOutput);
		}
		catch (Exception e)
		{
			LogicLog.LogException(e);
		}
	}

	public static BattleUpdatePOD CreateRound(int roundNum, bool isRoundEnd, int realRound, List<int> turnQueue)
	{
		BattleCommand_Round battleCommand_Round = BaseBattleCommand.Get<BattleCommand_Round>();
		battleCommand_Round.roundNum = roundNum;
		battleCommand_Round.isEnd = isRoundEnd;
		battleCommand_Round.realRoundNum = realRound;
		battleCommand_Round.turnQueue = turnQueue;
		return Create(EBattleUpdateType.Round, 0, battleCommand_Round);
	}

	public static BattleUpdatePOD CreateTurn(bool isTurnEnd, int executorId, List<int> turnQueue)
	{
		BattleCommand_Turn battleCommand_Turn = BaseBattleCommand.Get<BattleCommand_Turn>();
		battleCommand_Turn.isEnd = isTurnEnd;
		battleCommand_Turn.turnQueue = turnQueue;
		return Create(EBattleUpdateType.Turn, executorId, battleCommand_Turn);
	}

	public static BattleUpdatePOD CreatePermitCast(int executorId, int skillID)
	{
		BattleCommand_PermitCast battleCommand_PermitCast = BaseBattleCommand.Get<BattleCommand_PermitCast>();
		battleCommand_PermitCast.skillID = skillID;
		return Create(EBattleUpdateType.PermitCast, executorId, battleCommand_PermitCast);
	}

	public static BattleUpdatePOD CreateCastSkill(int executorId, int skillID, LVector2 realPos, LVector2 targetPos)
	{
		BattleCommand_CastSkill battleCommand_CastSkill = BaseBattleCommand.Get<BattleCommand_CastSkill>();
		battleCommand_CastSkill.skillID = skillID;
		battleCommand_CastSkill.realPos = UpdateVector2.Create(realPos);
		battleCommand_CastSkill.targetPos = UpdateVector2.Create(targetPos);
		return Create(EBattleUpdateType.CastSkill, executorId, battleCommand_CastSkill);
	}

	public static BattleUpdatePOD CreateCastSkillComplete(int executorId, int skillID)
	{
		BattleCommand_CastSkillComplete battleCommand_CastSkillComplete = BaseBattleCommand.Get<BattleCommand_CastSkillComplete>();
		battleCommand_CastSkillComplete.skillID = skillID;
		return Create(EBattleUpdateType.CastSkillComplete, executorId, battleCommand_CastSkillComplete);
	}

	public static BattleUpdatePOD CreateSkillEffectiveStart(SkillPart part, int executorId, int index, int responseGuid)
	{
		BattleCommand_SkillEffectiveStart battleCommand_SkillEffectiveStart = BaseBattleCommand.Get<BattleCommand_SkillEffectiveStart>();
		battleCommand_SkillEffectiveStart.part = part.guid;
		battleCommand_SkillEffectiveStart.index = index;
		battleCommand_SkillEffectiveStart.responseGuid = responseGuid;
		battleCommand_SkillEffectiveStart.skillId = part.skill?.skillID ?? 0;
		return Create(EBattleUpdateType.SkillEffectiveStart, executorId, battleCommand_SkillEffectiveStart);
	}

	public static BattleUpdatePOD CreateSkillEffectiveEnd(int executorId, int responseGUID)
	{
		BattleCommand_SkillEffectiveEnd battleCommand_SkillEffectiveEnd = BaseBattleCommand.Get<BattleCommand_SkillEffectiveEnd>();
		battleCommand_SkillEffectiveEnd.responseGUID = responseGUID;
		return Create(EBattleUpdateType.SkillEffectiveEnd, executorId, battleCommand_SkillEffectiveEnd);
	}

	public static BattleUpdatePOD CreateSkillEffectiveResponseStart(int executorId, int targetID, int responseGUID, long partGUID)
	{
		BattleCommand_SkillEffectiveResponseStart battleCommand_SkillEffectiveResponseStart = BaseBattleCommand.Get<BattleCommand_SkillEffectiveResponseStart>();
		battleCommand_SkillEffectiveResponseStart.targetID = targetID;
		battleCommand_SkillEffectiveResponseStart.responseGuid = responseGUID;
		battleCommand_SkillEffectiveResponseStart.part = partGUID;
		return Create(EBattleUpdateType.SkillEffectiveResponseStart, executorId, battleCommand_SkillEffectiveResponseStart);
	}

	public static BattleUpdatePOD CreateSkillEffectiveResponseEnd(int executorId, SkillEffectiveResponse resp, int responseGUID)
	{
		BattleCommand_SkillEffectiveResponseEnd battleCommand_SkillEffectiveResponseEnd = BaseBattleCommand.Get<BattleCommand_SkillEffectiveResponseEnd>();
		battleCommand_SkillEffectiveResponseEnd.data = resp;
		battleCommand_SkillEffectiveResponseEnd.responseGuid = responseGUID;
		return Create(EBattleUpdateType.SkillEffectiveResponseEnd, executorId, battleCommand_SkillEffectiveResponseEnd);
	}

	public static void SetSkillPartData(int executorID, BattleCommand_StartPart data, BattleUpdatePOD pod)
	{
		pod.type = 1;
		pod.executerId = executorID;
		pod.data = data;
	}

	public static BattleUpdatePOD CreateBuffChange(BuffHandler rBuff, int nTriggerType, int nTargetID)
	{
		BattleCommand_BuffChange battleCommand_BuffChange = BaseBattleCommand.Get<BattleCommand_BuffChange>();
		BuffData buff = BuffData.Create(rBuff);
		battleCommand_BuffChange.buff = buff;
		battleCommand_BuffChange.triggerType = nTriggerType;
		return Create(EBattleUpdateType.BuffChange, nTargetID, battleCommand_BuffChange);
	}

	public static BattleUpdatePOD CreateAttrChange(EAttributeType rType, EAttributeAddType rAddType, int nValue, bool bAdd, int nTargetID)
	{
		BattleCommand_AttrChange battleCommand_AttrChange = BaseBattleCommand.Get<BattleCommand_AttrChange>();
		battleCommand_AttrChange.attrType = (int)rType;
		battleCommand_AttrChange.addType = (int)rAddType;
		battleCommand_AttrChange.value = nValue;
		battleCommand_AttrChange.add = bAdd;
		return Create(EBattleUpdateType.AttrChange, nTargetID, battleCommand_AttrChange);
	}

	public static BattleUpdatePOD CreateUnitPosChange(int targetID, LVector2 newPos, LVector2 forward, List<LVector2> path, int uniGuid)
	{
		BattleCommand_PosChange battleCommand_PosChange = BaseBattleCommand.Get<BattleCommand_PosChange>();
		battleCommand_PosChange.pos = UpdateVector2.Create(newPos);
		battleCommand_PosChange.forward = UpdateVector2.Create(forward);
		battleCommand_PosChange.uniGuid = uniGuid;
		if (path != null)
		{
			for (int i = 0; i < path.Count; i++)
			{
				battleCommand_PosChange.path.Add(UpdateVector2.Create(path.get_Item(i)));
			}
		}
		return Create(EBattleUpdateType.PosChange, targetID, battleCommand_PosChange);
	}

	public static BattleUpdatePOD CreateUnitWeaknessPoint(int nTargetID, int nPoint)
	{
		BattleCommand_WeaknessPoint battleCommand_WeaknessPoint = BaseBattleCommand.Get<BattleCommand_WeaknessPoint>();
		battleCommand_WeaknessPoint.point = nPoint;
		return Create(EBattleUpdateType.WeaknessPoint, nTargetID, battleCommand_WeaknessPoint);
	}

	public static BattleUpdatePOD CreateUnitDispel(int nTargetID)
	{
		BattleCommand_Dispel command = BaseBattleCommand.Get<BattleCommand_Dispel>();
		return Create(EBattleUpdateType.Dispel, nTargetID, command);
	}

	public static BattleUpdatePOD CreateUnitDead(int target, long attacker, int deadState)
	{
		BattleCommand_Dead battleCommand_Dead = BaseBattleCommand.Get<BattleCommand_Dead>();
		battleCommand_Dead.attacker = attacker;
		battleCommand_Dead.deadState = deadState;
		return Create(EBattleUpdateType.Dead, target, battleCommand_Dead);
	}

	public static BattleUpdatePOD CreateUnitBuffDamage(int nTarget, DamageResponse rDamage)
	{
		BattleCommand_BuffDamage battleCommand_BuffDamage = BaseBattleCommand.Get<BattleCommand_BuffDamage>();
		battleCommand_BuffDamage.damage = rDamage;
		return Create(EBattleUpdateType.BuffDamage, nTarget, battleCommand_BuffDamage);
	}

	public static BattleUpdatePOD CreateUnitBuffCure(int nTarget, CureResponse rCure)
	{
		BattleCommand_BuffCure battleCommand_BuffCure = BaseBattleCommand.Get<BattleCommand_BuffCure>();
		battleCommand_BuffCure.cure = rCure;
		return Create(EBattleUpdateType.BuffCure, nTarget, battleCommand_BuffCure);
	}

	public static BattleUpdatePOD CreateUnitShield(int nTarget, int nCurShield)
	{
		BattleCommand_Shield battleCommand_Shield = BaseBattleCommand.Get<BattleCommand_Shield>();
		battleCommand_Shield.shield = nCurShield;
		return Create(EBattleUpdateType.Shield, nTarget, battleCommand_Shield);
	}

	public static BattleUpdatePOD CreateUnitCustomProperty<T>(int nTarget, int nKey, ETAnyType rType, T rValue)
	{
		BattleCommand_CustomProperty battleCommand_CustomProperty = BaseBattleCommand.Get<BattleCommand_CustomProperty>();
		battleCommand_CustomProperty.key = nKey;
		battleCommand_CustomProperty.valueType = (int)rType;
		battleCommand_CustomProperty.value = TAnyHelper.NewAny(rType);
		TAnyHelper.SetAny(battleCommand_CustomProperty.value, rValue);
		return Create(EBattleUpdateType.CustomProperty, nTarget, battleCommand_CustomProperty);
	}

	public static BattleUpdatePOD CreateAddSkill(int target, bool add, int skillID, int lv, Skill baseSkill = null)
	{
		BattleCommand_AddSkill battleCommand_AddSkill = BaseBattleCommand.Get<BattleCommand_AddSkill>();
		battleCommand_AddSkill.add = add;
		battleCommand_AddSkill.skillID = skillID;
		battleCommand_AddSkill.lv = lv;
		battleCommand_AddSkill.baseSkill = baseSkill?.skillID ?? 0;
		return Create(EBattleUpdateType.AddSkill, target, battleCommand_AddSkill);
	}

	public static BattleUpdatePOD CreateCharge(Unit executor, int duration, int skillID, SelectParam select, SkillEffectiveData rEffectiveData, string chargePrefab)
	{
		BattleCommand_Charge battleCommand_Charge = BaseBattleCommand.Get<BattleCommand_Charge>();
		battleCommand_Charge.duration = duration;
		battleCommand_Charge.castSkillID = skillID;
		battleCommand_Charge.pos = UpdateVector2.Create(select.pos);
		battleCommand_Charge.aspect = UpdateVector2.Create(select.aspect);
		battleCommand_Charge.curSkill = rEffectiveData.skill.skillID;
		battleCommand_Charge.chargePrefab = chargePrefab;
		ByteBuf byteBuf = ThreadLocalTemporalByteBufPool.Alloc(64);
		byteBuf.SerializeObject(rEffectiveData.effectiveConfig.target);
		battleCommand_Charge.targetSelectConfig = byteBuf.CopyData();
		ThreadLocalTemporalByteBufPool.Free(byteBuf);
		return Create(EBattleUpdateType.Charge, executor.guid, battleCommand_Charge);
	}

	public static BattleUpdatePOD CreateChargeStop(Unit executer)
	{
		BattleCommand_ChargeStop command = BaseBattleCommand.Get<BattleCommand_ChargeStop>();
		return Create(EBattleUpdateType.ChargeStop, executer.guid, command);
	}

	public static BattleUpdatePOD CreateMorph(Unit executor, string resName, int entityType, bool active)
	{
		BattleCommand_Morph battleCommand_Morph = BaseBattleCommand.Get<BattleCommand_Morph>();
		battleCommand_Morph.resName = resName;
		battleCommand_Morph.entityType = entityType;
		battleCommand_Morph.active = active;
		return Create(EBattleUpdateType.Morph, executor.guid, battleCommand_Morph);
	}

	public static BattleUpdatePOD CreateNextWave(BattleTeamViewPOD nextTeam)
	{
		BattleCommand_NextWave battleCommand_NextWave = BaseBattleCommand.Get<BattleCommand_NextWave>();
		battleCommand_NextWave.team = nextTeam;
		return Create(EBattleUpdateType.NextWave, 0, battleCommand_NextWave);
	}

	public static BattleUpdatePOD CreateNextStage(BattleTeamViewPOD nextTeam, int transitionCid, bool reBornPoint)
	{
		BattleCommand_NextStage battleCommand_NextStage = BaseBattleCommand.Get<BattleCommand_NextStage>();
		battleCommand_NextStage.team = nextTeam;
		battleCommand_NextStage.transitionCid = transitionCid;
		battleCommand_NextStage.reBornPoint = reBornPoint;
		return Create(EBattleUpdateType.NextStage, 0, battleCommand_NextStage);
	}

	public static BattleUpdatePOD CreateRemoveUnit(Unit executor)
	{
		BattleCommand_RemoveUnit command = BaseBattleCommand.Get<BattleCommand_RemoveUnit>();
		return Create(EBattleUpdateType.RemoveUnit, executor.guid, command);
	}

	public static BattleUpdatePOD CreateSubstitute(int oldUnit, BattleUnitViewPOD subUnit, int nTeam)
	{
		BattleCommand_Substitute battleCommand_Substitute = BaseBattleCommand.Get<BattleCommand_Substitute>();
		battleCommand_Substitute.subUnit = subUnit;
		battleCommand_Substitute.teamIndex = nTeam;
		return Create(EBattleUpdateType.Substitute, oldUnit, battleCommand_Substitute);
	}

	public static BattleUpdatePOD CreateCatapult(Unit executor, int respGuid, int index, bool isStart, Unit target, SkillEffectivePackageResponse resp = null)
	{
		BattleCommand_Catapult battleCommand_Catapult = BaseBattleCommand.Get<BattleCommand_Catapult>();
		battleCommand_Catapult.index = index;
		battleCommand_Catapult.isStart = isStart;
		battleCommand_Catapult.target = target.guid;
		battleCommand_Catapult.respGuid = respGuid;
		battleCommand_Catapult.resp = resp;
		return Create(EBattleUpdateType.Catapult, executor.guid, battleCommand_Catapult);
	}

	public static BattleUpdatePOD CreateTriggerCombo(Unit executor, Unit trigger)
	{
		BattleCommand_TriggerCombo battleCommand_TriggerCombo = BaseBattleCommand.Get<BattleCommand_TriggerCombo>();
		battleCommand_TriggerCombo.trigger = trigger.guid;
		return Create(EBattleUpdateType.TriggerCombo, executor.guid, battleCommand_TriggerCombo);
	}

	public static BattleUpdatePOD CreateBubble(Unit executor, int bubbleCid)
	{
		BattleCommand_Bubble battleCommand_Bubble = BaseBattleCommand.Get<BattleCommand_Bubble>();
		battleCommand_Bubble.bubbleCid = bubbleCid;
		return Create(EBattleUpdateType.Bubble, executor.guid, battleCommand_Bubble);
	}

	public static BattleUpdatePOD CreateSkillOrder(Unit executor, IReadOnlyList<int> skillOrder)
	{
		BattleCommand_SkillOrder battleCommand_SkillOrder = BaseBattleCommand.Get<BattleCommand_SkillOrder>();
		battleCommand_SkillOrder.skillOrder = new List<int>(skillOrder);
		return Create(EBattleUpdateType.SkillOrder, executor.guid, battleCommand_SkillOrder);
	}

	public static BattleUpdatePOD CreateObstructEnable(Unit executor, bool enable)
	{
		BattleCommand_ObstructEnable battleCommand_ObstructEnable = BaseBattleCommand.Get<BattleCommand_ObstructEnable>();
		battleCommand_ObstructEnable.enable = enable;
		return Create(EBattleUpdateType.ObstructEnable, executor.guid, battleCommand_ObstructEnable);
	}

	public static BattleUpdatePOD CreateSkillExecute(Unit executor, int skillID, int executeCount, bool isTrigger)
	{
		BattleCommand_SkillExecute battleCommand_SkillExecute = BaseBattleCommand.Get<BattleCommand_SkillExecute>();
		battleCommand_SkillExecute.skillID = skillID;
		battleCommand_SkillExecute.isTrigger = isTrigger;
		battleCommand_SkillExecute.executeCount = executeCount;
		return Create(EBattleUpdateType.SkillExecute, executor.guid, battleCommand_SkillExecute);
	}

	public static BattleUpdatePOD CreateHalo(Unit holder, int parentHaloId, int haloId, ETargetRelation relation, int buffId, ECollisionType shapeType, LFloat param1, LFloat param2, LFloat param3, LFloat param4, int sourceBuffGuid)
	{
		BattleCommand_Halo battleCommand_Halo = BaseBattleCommand.Get<BattleCommand_Halo>();
		battleCommand_Halo.parentHaloId = parentHaloId;
		battleCommand_Halo.haloId = haloId;
		battleCommand_Halo.targetRelation = (int)relation;
		battleCommand_Halo.targetBuffId = buffId;
		battleCommand_Halo.sourceBuffGuid = sourceBuffGuid;
		battleCommand_Halo.shapeType = (int)shapeType;
		battleCommand_Halo.param1 = param1._val;
		battleCommand_Halo.param2 = param2._val;
		battleCommand_Halo.param3 = param3._val;
		battleCommand_Halo.param4 = param4._val;
		return Create(EBattleUpdateType.Halo, holder.guid, battleCommand_Halo);
	}

	public static BattleUpdatePOD CreateHaloRotate(Unit holder, int haloId, LFloat targetAngle)
	{
		BattleCommand_HaloRotate battleCommand_HaloRotate = BaseBattleCommand.Get<BattleCommand_HaloRotate>();
		battleCommand_HaloRotate.haloId = haloId;
		battleCommand_HaloRotate.targetAngle = targetAngle._val;
		return Create(EBattleUpdateType.HaloRotate, holder.guid, battleCommand_HaloRotate);
	}

	public static BattleUpdatePOD CreatePlayEffect(Unit executor, string effectPath, int dummyID, float delay)
	{
		BattleCommand_PlayEffect battleCommand_PlayEffect = BaseBattleCommand.Get<BattleCommand_PlayEffect>();
		battleCommand_PlayEffect.effectPath = effectPath;
		battleCommand_PlayEffect.dummyID = dummyID;
		battleCommand_PlayEffect.delay = delay;
		return Create(EBattleUpdateType.PlayEffect, executor.guid, battleCommand_PlayEffect);
	}

	public static BattleUpdatePOD CreateHaloStop(Unit holder, int parentHaloId, int haloId)
	{
		BattleCommand_HaloStop battleCommand_HaloStop = BaseBattleCommand.Get<BattleCommand_HaloStop>();
		battleCommand_HaloStop.parentHaloId = parentHaloId;
		battleCommand_HaloStop.haloId = haloId;
		return Create(EBattleUpdateType.HaloStop, holder.guid, battleCommand_HaloStop);
	}

	static BattleUpdateFactory()
	{
		_commandTypes = new Dictionary<Type, EBattleUpdateType>();
		_commandTypes.set_Item(typeof(BattleCommand_StartPart), EBattleUpdateType.StartPart);
		_commandTypes.set_Item(typeof(BattleCommand_SkillEffectiveStart), EBattleUpdateType.SkillEffectiveStart);
		_commandTypes.set_Item(typeof(BattleCommand_BuffChange), EBattleUpdateType.BuffChange);
		_commandTypes.set_Item(typeof(BattleCommand_AttrChange), EBattleUpdateType.AttrChange);
		_commandTypes.set_Item(typeof(BattleCommand_PosChange), EBattleUpdateType.PosChange);
		_commandTypes.set_Item(typeof(BattleCommand_Dead), EBattleUpdateType.Dead);
		_commandTypes.set_Item(typeof(BattleCommand_BuffDamage), EBattleUpdateType.BuffDamage);
		_commandTypes.set_Item(typeof(BattleCommand_Shield), EBattleUpdateType.Shield);
		_commandTypes.set_Item(typeof(BattleCommand_CustomProperty), EBattleUpdateType.CustomProperty);
		_commandTypes.set_Item(typeof(BattleCommand_BuffCure), EBattleUpdateType.BuffCure);
		_commandTypes.set_Item(typeof(BattleCommand_AddSkill), EBattleUpdateType.AddSkill);
		_commandTypes.set_Item(typeof(BattleCommand_WeaknessPoint), EBattleUpdateType.WeaknessPoint);
		_commandTypes.set_Item(typeof(BattleCommand_SkillEffectiveResponseStart), EBattleUpdateType.SkillEffectiveResponseStart);
		_commandTypes.set_Item(typeof(BattleCommand_SkillEffectiveResponseEnd), EBattleUpdateType.SkillEffectiveResponseEnd);
		_commandTypes.set_Item(typeof(BattleCommand_Charge), EBattleUpdateType.Charge);
		_commandTypes.set_Item(typeof(BattleCommand_ChargeStop), EBattleUpdateType.ChargeStop);
		_commandTypes.set_Item(typeof(BattleCommand_Morph), EBattleUpdateType.Morph);
		_commandTypes.set_Item(typeof(BattleCommand_Round), EBattleUpdateType.Round);
		_commandTypes.set_Item(typeof(BattleCommand_Turn), EBattleUpdateType.Turn);
		_commandTypes.set_Item(typeof(BattleCommand_PermitCast), EBattleUpdateType.PermitCast);
		_commandTypes.set_Item(typeof(BattleCommand_CastSkill), EBattleUpdateType.CastSkill);
		_commandTypes.set_Item(typeof(BattleCommand_CastSkillComplete), EBattleUpdateType.CastSkillComplete);
		_commandTypes.set_Item(typeof(BattleCommand_Substitute), EBattleUpdateType.Substitute);
		_commandTypes.set_Item(typeof(BattleCommand_NextWave), EBattleUpdateType.NextWave);
		_commandTypes.set_Item(typeof(BattleCommand_SkillEffectiveEnd), EBattleUpdateType.SkillEffectiveEnd);
		_commandTypes.set_Item(typeof(BattleCommand_RemoveUnit), EBattleUpdateType.RemoveUnit);
		_commandTypes.set_Item(typeof(BattleCommand_Catapult), EBattleUpdateType.Catapult);
		_commandTypes.set_Item(typeof(BattleCommand_TriggerCombo), EBattleUpdateType.TriggerCombo);
		_commandTypes.set_Item(typeof(BattleCommand_NextStage), EBattleUpdateType.NextStage);
		_commandTypes.set_Item(typeof(BattleCommand_Bubble), EBattleUpdateType.Bubble);
		_commandTypes.set_Item(typeof(BattleCommand_ObstructEnable), EBattleUpdateType.ObstructEnable);
		_commandTypes.set_Item(typeof(BattleCommand_SkillExecute), EBattleUpdateType.SkillExecute);
		_commandTypes.set_Item(typeof(BattleCommand_SkillOrder), EBattleUpdateType.SkillOrder);
		_commandTypes.set_Item(typeof(BattleCommand_Halo), EBattleUpdateType.Halo);
		_commandTypes.set_Item(typeof(BattleCommand_HaloStop), EBattleUpdateType.HaloStop);
		_commandTypes.set_Item(typeof(BattleCommand_HaloRotate), EBattleUpdateType.HaloRotate);
		_commandTypes.set_Item(typeof(BattleCommand_PlayEffect), EBattleUpdateType.PlayEffect);
		_commandTypes.set_Item(typeof(BattleCommand_Dispel), EBattleUpdateType.Dispel);
		if (_commandTypes.Count != 38)
		{
			LogicLog.LogFatal("BattleUpdateFactory commandTypes is not enough");
		}
	}

	public static object TryParseUpdate(SInputStream rInput)
	{
		ISerializeCustomPOD serializeCustomPOD = null;
		EBattleUpdateType eBattleUpdateType = (EBattleUpdateType)rInput.Read_byte();
		serializeCustomPOD = eBattleUpdateType switch
		{
			EBattleUpdateType.StartPart => (ISerializeCustomPOD)BaseBattleCommand.Get<BattleCommand_StartPart>(), 
			EBattleUpdateType.SkillEffectiveStart => BaseBattleCommand.Get<BattleCommand_SkillEffectiveStart>(), 
			EBattleUpdateType.BuffChange => BaseBattleCommand.Get<BattleCommand_BuffChange>(), 
			EBattleUpdateType.AttrChange => BaseBattleCommand.Get<BattleCommand_AttrChange>(), 
			EBattleUpdateType.PosChange => BaseBattleCommand.Get<BattleCommand_PosChange>(), 
			EBattleUpdateType.Dead => BaseBattleCommand.Get<BattleCommand_Dead>(), 
			EBattleUpdateType.BuffDamage => BaseBattleCommand.Get<BattleCommand_BuffDamage>(), 
			EBattleUpdateType.Shield => BaseBattleCommand.Get<BattleCommand_Shield>(), 
			EBattleUpdateType.CustomProperty => BaseBattleCommand.Get<BattleCommand_CustomProperty>(), 
			EBattleUpdateType.BuffCure => BaseBattleCommand.Get<BattleCommand_BuffCure>(), 
			EBattleUpdateType.AddSkill => BaseBattleCommand.Get<BattleCommand_AddSkill>(), 
			EBattleUpdateType.WeaknessPoint => BaseBattleCommand.Get<BattleCommand_WeaknessPoint>(), 
			EBattleUpdateType.SkillEffectiveResponseStart => BaseBattleCommand.Get<BattleCommand_SkillEffectiveResponseStart>(), 
			EBattleUpdateType.SkillEffectiveResponseEnd => BaseBattleCommand.Get<BattleCommand_SkillEffectiveResponseEnd>(), 
			EBattleUpdateType.Charge => BaseBattleCommand.Get<BattleCommand_Charge>(), 
			EBattleUpdateType.ChargeStop => BaseBattleCommand.Get<BattleCommand_ChargeStop>(), 
			EBattleUpdateType.Morph => BaseBattleCommand.Get<BattleCommand_Morph>(), 
			EBattleUpdateType.Round => BaseBattleCommand.Get<BattleCommand_Round>(), 
			EBattleUpdateType.Turn => BaseBattleCommand.Get<BattleCommand_Turn>(), 
			EBattleUpdateType.PermitCast => BaseBattleCommand.Get<BattleCommand_PermitCast>(), 
			EBattleUpdateType.CastSkill => BaseBattleCommand.Get<BattleCommand_CastSkill>(), 
			EBattleUpdateType.CastSkillComplete => BaseBattleCommand.Get<BattleCommand_CastSkillComplete>(), 
			EBattleUpdateType.Substitute => BaseBattleCommand.Get<BattleCommand_Substitute>(), 
			EBattleUpdateType.NextWave => BaseBattleCommand.Get<BattleCommand_NextWave>(), 
			EBattleUpdateType.SkillEffectiveEnd => BaseBattleCommand.Get<BattleCommand_SkillEffectiveEnd>(), 
			EBattleUpdateType.RemoveUnit => BaseBattleCommand.Get<BattleCommand_RemoveUnit>(), 
			EBattleUpdateType.Catapult => BaseBattleCommand.Get<BattleCommand_Catapult>(), 
			EBattleUpdateType.TriggerCombo => BaseBattleCommand.Get<BattleCommand_TriggerCombo>(), 
			EBattleUpdateType.NextStage => BaseBattleCommand.Get<BattleCommand_NextStage>(), 
			EBattleUpdateType.Bubble => BaseBattleCommand.Get<BattleCommand_Bubble>(), 
			EBattleUpdateType.ObstructEnable => BaseBattleCommand.Get<BattleCommand_ObstructEnable>(), 
			EBattleUpdateType.SkillExecute => BaseBattleCommand.Get<BattleCommand_SkillExecute>(), 
			EBattleUpdateType.SkillOrder => BaseBattleCommand.Get<BattleCommand_SkillOrder>(), 
			EBattleUpdateType.Halo => BaseBattleCommand.Get<BattleCommand_Halo>(), 
			EBattleUpdateType.HaloStop => BaseBattleCommand.Get<BattleCommand_HaloStop>(), 
			EBattleUpdateType.HaloRotate => BaseBattleCommand.Get<BattleCommand_HaloRotate>(), 
			EBattleUpdateType.PlayEffect => BaseBattleCommand.Get<BattleCommand_PlayEffect>(), 
			EBattleUpdateType.Dispel => BaseBattleCommand.Get<BattleCommand_Dispel>(), 
			_ => throw new Exception($"在尝试解析未指定的BattleCommand:{eBattleUpdateType}"), 
		};
		serializeCustomPOD.DeSerialize(rInput);
		return serializeCustomPOD;
	}
}
