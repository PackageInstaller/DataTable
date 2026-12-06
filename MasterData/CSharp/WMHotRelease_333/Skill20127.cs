using System.Collections.Generic;

public class Skill20127 : ActiveSkillCtrl
{
	private int _originCount;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_originCount = int.Parse(skill.skBase.SkillParameterValue[1]);
		BattleEventSystem.Inst.AddEventListener(0, OnBattleRound, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (RoundManager.inst.CurRound == 1)
		{
			StatusData statusData = new StatusData(SkillInfo.skBase.BuffData.get_Item(0));
			statusData.Layer = _originCount;
			RawAddBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, _unit, statusData);
		}
	}
}
