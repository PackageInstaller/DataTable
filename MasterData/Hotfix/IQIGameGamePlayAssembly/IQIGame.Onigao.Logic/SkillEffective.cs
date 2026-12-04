using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class SkillEffective
{
	private static int _responseGuid;

	protected virtual bool attackDead => false;

	protected virtual bool effectiveOne => false;

	public virtual void OnInitialize(SkillEffectiveData rData)
	{
	}

	public virtual void OnEnable(SkillEffectiveData data, Unit executor)
	{
	}

	public virtual void OnDisable(SkillEffectiveData data, Unit executor)
	{
	}

	public void Execute(SkillEffectiveData data, TargetSelect targetSelect, SelectParam selectParam, SkillEffectiveContext context, List<int> targetsGuid, int effectiveIndex)
	{
		Unit executor = context.skill.executor;
		BattleUpdateResultContrller resultCtrl = executor.battle.playCtrl.resultCtrl;
		context.curEffectiveRespGuid = GenerateRespGuid();
		BattleUpdatePOD rPOD = BattleUpdateFactory.CreateSkillEffectiveStart(context.part, executor.guid, effectiveIndex, context.curEffectiveRespGuid);
		resultCtrl.Add(rPOD);
		bool flag = data.skill.lv >= data.effectiveConfig.lv || data.effectiveConfig.lv <= 0;
		if ((targetSelect != null) & flag)
		{
			context.correct.select = targetSelect;
			targetSelect.Select(selectParam, attackDead);
			context.AddRuntimeData(null, targetSelect.guid, 4, targetSelect.targets.Count.ToLFloat());
			for (int i = 0; i < targetSelect.targets.Count; i++)
			{
				targetsGuid.Add(targetSelect.targets.get_Item(i).guid);
			}
			if (context.notifyFirstEffectiveTargetSelected)
			{
				executor.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_SkillFirstEffectiveTargetSelected, context.part, selectParam, (IReadOnlyList<IUnit>)targetSelect.targets, context.triggeredExecution);
			}
			if (effectiveOne)
			{
				int responseGUID = GenerateRespGuid();
				BattleUpdatePOD battleUpdatePOD = BattleUpdateFactory.CreateSkillEffectiveResponseStart(executor.guid, executor.guid, responseGUID, context.part.guid);
				resultCtrl.Add(battleUpdatePOD);
				ISerializeCustomPOD serializeCustomPOD = OnExecute(data, executor, context, effectiveIndex, out var startResp);
				if (startResp != null && battleUpdatePOD.data is BattleCommand_SkillEffectiveResponseStart battleCommand_SkillEffectiveResponseStart)
				{
					battleCommand_SkillEffectiveResponseStart.data = startResp;
				}
				SkillEffectiveResponse skillEffectiveResponse = null;
				if (serializeCustomPOD != null)
				{
					skillEffectiveResponse = ClassPool.Get<SkillEffectiveResponse>();
					skillEffectiveResponse.effectiveType = data.effectiveConfig.type;
					skillEffectiveResponse.pod = serializeCustomPOD;
				}
				resultCtrl.Add(BattleUpdateFactory.CreateSkillEffectiveResponseEnd(executor.guid, skillEffectiveResponse, responseGUID));
			}
			else if (data.effectiveConfig.type != 35)
			{
				List<IUnit> targets = targetSelect.targets;
				for (int j = 0; j < targets.Count; j++)
				{
					Unit unit = (Unit)targets.get_Item(j);
					int responseGUID2 = GenerateRespGuid();
					BattleUpdatePOD battleUpdatePOD2 = BattleUpdateFactory.CreateSkillEffectiveResponseStart(executor.guid, unit.guid, responseGUID2, context.part.guid);
					resultCtrl.Add(battleUpdatePOD2);
					ISerializeCustomPOD serializeCustomPOD2 = OnExecute(data, unit, context, effectiveIndex, out var startResp2);
					if (startResp2 != null && battleUpdatePOD2.data is BattleCommand_SkillEffectiveResponseStart battleCommand_SkillEffectiveResponseStart2)
					{
						battleCommand_SkillEffectiveResponseStart2.data = startResp2;
					}
					SkillEffectiveResponse skillEffectiveResponse2 = null;
					if (serializeCustomPOD2 != null)
					{
						skillEffectiveResponse2 = ClassPool.Get<SkillEffectiveResponse>();
						skillEffectiveResponse2.effectiveType = data.effectiveConfig.type;
						skillEffectiveResponse2.pod = serializeCustomPOD2;
					}
					resultCtrl.Add(BattleUpdateFactory.CreateSkillEffectiveResponseEnd(executor.guid, skillEffectiveResponse2, responseGUID2));
					context.correct.ResetTempValue();
				}
			}
		}
		BattleUpdatePOD rPOD2 = BattleUpdateFactory.CreateSkillEffectiveEnd(executor.guid, context.curEffectiveRespGuid);
		resultCtrl.Add(rPOD2);
		context.correct.Reset();
	}

	protected virtual ISerializeCustomPOD OnExecute(SkillEffectiveData data, Unit target, SkillEffectiveContext context, int effectiveIndex, out SkillEffectiveResponse startResp)
	{
		throw new Exception($"{(ESkillEffectiveType)data.effectiveConfig.type}效果未实现");
	}

	public SkillEffectiveResponse ActionExecute(SkillEffectiveData data, SkillActionNode rAction, Unit rTarget, ref SkillEffectiveContext rContext, int effectiveIndex)
	{
		SkillEffectiveResponse skillEffectiveResponse = ClassPool.Get<SkillEffectiveResponse>();
		skillEffectiveResponse.effectiveType = rAction.actionType;
		skillEffectiveResponse.pod = OnActionExecute(data, rAction, rTarget, ref rContext, effectiveIndex);
		if (skillEffectiveResponse.pod == null)
		{
			return null;
		}
		return skillEffectiveResponse;
	}

	protected virtual ISerializeCustomPOD OnActionExecute(SkillEffectiveData data, SkillActionNode action, Unit target, ref SkillEffectiveContext context, int effectiveIndex)
	{
		throw new Exception($"{(ESkillEffectiveType)action.actionType}节点效果未实现");
	}

	protected static int GenerateRespGuid()
	{
		return _responseGuid++;
	}

	protected static int GetRespGuid()
	{
		return _responseGuid;
	}
}
