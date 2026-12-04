using System.Collections.Generic;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using LFloatMath.Math;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class BattlePermitCastingState : BattleBaseSkillState
{
	public override EBattleSkillState stateId => EBattleSkillState.PermitCast;

	public BattlePermitCastingState(BattleTurnController turnController)
		: base(turnController)
	{
	}

	public override void OnInit()
	{
	}

	public override void OnEnter(EBattleSkillState prevStateId)
	{
		BattleTurnQueueController.TurnPart current = turnCtrl.current;
		if (current == null)
		{
			turnCtrl.SetResult(EBattleTurnFlowResult.TurnComplete);
			return;
		}
		BattlePlayController playCtrl = turnCtrl.playCtrl;
		Skill curSkill = current.curSkill;
		Unit unit = ((curSkill == null) ? current.unit : curSkill.executor);
		if (curSkill != null)
		{
			SkillComponent component = unit.GetComponent<SkillComponent>(ETComponentType.SkillComponent);
			if (component != null && !component.TryGetSkill(curSkill.skillID, out var _))
			{
				current.ClearDesignativeSkill();
				ChangeState(EBattleSkillState.SkillExecute);
				return;
			}
		}
		if (unit.IsDead(waitDead: true))
		{
			turnCtrl.ResolveNextSkill();
			return;
		}
		CustomPropertyComponent component2 = unit.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent);
		if (component2 != null && component2.GetProperty<int>(ECustomProperty.Disorder) > 0)
		{
			LFloat max = unit.GetComponent<AttributeComponent>(ETComponentType.AttributeComponent).Get(EAttributeType.MoveRange) / LFloat.thousand;
			LFloat lFloat = playCtrl.battle.random.Range(LFloat.zero, max);
			LFloat radians = playCtrl.battle.random.Range(LFloat.zero, LFloat.one) * LMath.PI2;
			LVector2 target = unit.pos + lFloat * new LVector2(LMath.Cos(radians), LMath.Sin(radians));
			List<LVector2Int> list = ListPool<LVector2Int>.Get();
			unit.GetComponent<AIComponent>(ETComponentType.AIComponet).TryAIMove(target, out var moveTarget, list);
			turnCtrl.PathMove(unit, moveTarget, list);
			current.ClearDesignativeSkill();
			ChangeState(EBattleSkillState.SkillExecute);
		}
		else if (curSkill != null && !curSkill.forceInput)
		{
			SelectParam selectParam = current.selectParam;
			if (selectParam.unit != null && selectParam.unit.IsDead())
			{
				current.ClearDesignativeSkill();
				ChangeState(EBattleSkillState.SkillExecute);
				return;
			}
			if (current.skipWithoutTarget)
			{
				List<IUnit> list2 = ListPool<IUnit>.Get();
				curSkill.mainPart.effectives.get_Item(0)?.select.TrySelect(selectParam, unit.pos, list2);
				bool flag = list2.Count > 0;
				ListPool<IUnit>.Put(list2);
				if (!flag)
				{
					current.ClearDesignativeSkill();
					ChangeState(EBattleSkillState.SkillExecute);
					return;
				}
			}
			if (selectParam.unit != null)
			{
				unit.SetPosWithoutCheck(unit.pos, selectParam.unit.pos - unit.pos);
			}
			else if (selectParam.pos != LVector2.zero)
			{
				unit.SetPosWithoutCheck(unit.pos, selectParam.pos - unit.pos);
			}
			else
			{
				unit.SetPosWithoutCheck(unit.pos, selectParam.aspect);
			}
			current.skillCastByClient = false;
			ChangeState(EBattleSkillState.SkillExecute);
		}
		else
		{
			AIComponent component3 = unit.GetComponent<AIComponent>(ETComponentType.AIComponet);
			if (playCtrl.skiping || (component3 != null && component3.active))
			{
				List<LVector2Int> list3 = ListPool<LVector2Int>.Get();
				BattleSkillPOD aIInput = component3.GetAIInput(list3, curSkill?.skillID ?? 0);
				turnCtrl.CastSkill(aIInput, list3);
				ListPool<LVector2Int>.Put(list3);
			}
			else
			{
				turnCtrl.NotifyClientPermitCastSkill(curSkill?.executor.guid ?? current.unit.guid, curSkill?.skillID ?? 0);
			}
		}
	}

	public override void OnExit()
	{
	}

	public override void Dispose()
	{
	}
}
