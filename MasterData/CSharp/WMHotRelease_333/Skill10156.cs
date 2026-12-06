using System.Collections.Generic;

public class Skill10156 : ActiveSkillCtrl
{
	private int _forcePercent = 180;

	private int _subDamageDis = 2;

	private int _subPercentPerGridInterval = 6;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_subDamageDis = int.Parse(skill.skBase.SkillParameter[1]);
		_subPercentPerGridInterval = int.Parse(skill.skBase.SkillParameter[2]);
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, GetTimelineName(SkillInfo), DamageType.SkillDamage);
		int num = _forcePercent;
		int num2 = _unit.model.pos.ManhattanDistanceTo(hitPos);
		if (num2 > _subDamageDis)
		{
			num -= (num2 - 1) * _subPercentPerGridInterval;
		}
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, num);
		DamageCheck.GetSkillDamageData(data, _unit, target, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId == _unit.model.dynamicId && battleUnitDeadEvtParam.skillId == SkillInfo.ID)
		{
			ChangeActiveSkillCDData.RawChangeActiveSkillCD(battleUnitDeadEvtParam.PerformData, _unit, battleUnitDeadEvtParam.skillId, -1);
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(4, OnUnitDead, this);
	}
}
