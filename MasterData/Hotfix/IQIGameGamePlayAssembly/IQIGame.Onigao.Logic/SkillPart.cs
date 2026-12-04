using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class SkillPart : IReusableClass
{
	public long guid;

	public string name;

	public string timeline;

	public ESkillPartType partType;

	public int aiMoveType;

	public bool triggerCombo;

	public List<SkillEffectiveData> effectives;

	public SkillCondition condition;

	public SkillPart next;

	public TargetSelect tempSelect;

	public bool enabled;

	public Skill skill { get; set; }

	public uint MaxStore => 10u;

	public void OnEnable()
	{
		enabled = true;
		for (int i = 0; i < effectives.Count; i++)
		{
			SkillEffectiveData skillEffectiveData = effectives.get_Item(i);
			skillEffectiveData.effective.OnEnable(skillEffectiveData, skill.executor);
		}
	}

	public void OnDisable()
	{
		enabled = false;
		ResetTempData();
		for (int i = 0; i < effectives.Count; i++)
		{
			SkillEffectiveData skillEffectiveData = effectives.get_Item(i);
			skillEffectiveData.effective.OnDisable(skillEffectiveData, skill.executor);
		}
	}

	public void Execute(ref SkillResponse rSkillResp, SelectParam rSelectParam, object param, bool callByAi)
	{
		BattleUpdateResultContrller resultCtrl = skill.executor.battle.playCtrl.resultCtrl;
		BattleUpdatePOD battleUpdatePOD = BattleUpdateFactory.Create();
		resultCtrl.Add(battleUpdatePOD);
		BattleCommand_StartPart battleCommand_StartPart = BaseBattleCommand.Get<BattleCommand_StartPart>();
		battleCommand_StartPart.partGuid = guid;
		battleCommand_StartPart.skillID = skill.skillID;
		battleCommand_StartPart.targetGuid = new List<int>[effectives.Count];
		battleCommand_StartPart.aiMoveType = aiMoveType;
		battleCommand_StartPart.callByAi = callByAi;
		SkillEffectiveContext skillEffectiveContext = rSkillResp.CreateContext();
		skillEffectiveContext.skill = skill;
		skillEffectiveContext.part = this;
		skillEffectiveContext.param = param;
		skillEffectiveContext.selectParam = rSelectParam;
		skillEffectiveContext.triggeredExecution = rSkillResp.triggeredExecution;
		if (triggerCombo)
		{
			Unit executor = skill.executor;
			IEnumerable<IFormulaObject> units = executor.GetUnits(executor.teamIndex);
			if (BattleUtil.GetComboTarget(executor, units) is Unit arg)
			{
				skill.executor.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_TriggerCombo, executor, arg, skillEffectiveContext);
			}
		}
		for (int i = 0; i < effectives.Count; i++)
		{
			SkillEffectiveData skillEffectiveData = effectives.get_Item(i);
			List<int> list = new List<int>();
			skillEffectiveContext.notifyFirstEffectiveTargetSelected = i == 0;
			skillEffectiveContext.correct.attacker = skill.executor;
			TargetSelect targetSelect;
			if (tempSelect != null)
			{
				targetSelect = tempSelect;
				targetSelect.guid = skillEffectiveData.select.guid;
			}
			else
			{
				targetSelect = skillEffectiveData.select;
			}
			skill.executor.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_SkillEffectTempModify, skillEffectiveContext);
			skillEffectiveData.effective.Execute(skillEffectiveData, targetSelect, rSelectParam, skillEffectiveContext, list, i);
			battleCommand_StartPart.targetGuid[i] = list;
		}
		BattleUpdateFactory.SetSkillPartData(skill.executor.guid, battleCommand_StartPart, battleUpdatePOD);
		skill.executor.battle.playCtrl.ProcessPendingDeaths();
		if (!enabled)
		{
			ResetTempData();
			return;
		}
		if (next != null)
		{
			rSkillResp.nextPart = next;
		}
		else if (condition != null)
		{
			rSkillResp.nextPart = condition.GetExecute(rSelectParam);
		}
		else
		{
			rSkillResp.nextPart = null;
		}
		ResetTempData();
	}

	private void ResetTempData()
	{
		skill.tempType = ESkillType.None;
		tempSelect = null;
	}

	public void OnReset()
	{
		enabled = false;
		tempSelect = null;
		if (effectives != null)
		{
			for (int i = 0; i < effectives.Count; i++)
			{
				SkillEffectiveData skillEffectiveData = effectives.get_Item(i);
				skillEffectiveData?.select?.Free();
				if (skillEffectiveData != null)
				{
					skillEffectiveData.select = null;
					skillEffectiveData.skill = null;
					skillEffectiveData.effective = null;
					skillEffectiveData.effectiveConfig = null;
					skillEffectiveData.runtimeData = null;
				}
			}
			effectives.Clear();
			ListPool<SkillEffectiveData>.Put(effectives);
			effectives = null;
		}
		if (condition != null)
		{
			ClassPool.Put(condition);
			condition = null;
		}
		next = null;
		skill = null;
		name = null;
		guid = 0L;
		timeline = null;
		partType = ESkillPartType.Nor;
		triggerCombo = false;
		aiMoveType = 0;
	}
}
