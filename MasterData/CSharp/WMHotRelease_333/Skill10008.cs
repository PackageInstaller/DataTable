using System.Collections.Generic;

public class Skill10008 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	private int _buffCount = 1;

	private int[] _debuffArr;

	private List<int> _debuffPool = new List<int>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_buffCount = int.Parse(skill.skBase.SkillParameter[1]);
		string key = skill.skBase.SkillParameter[2];
		string[] array = LogicCache.DicDebuffPool.get_Item(key).get_Item("debuff_id").Split(';');
		_debuffArr = new int[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			_debuffArr[i] = int.Parse(array[i]);
		}
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		string timelineName = GetTimelineName(SkillInfo);
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl baseUnitCtrl = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, timelineName, damageType, _phaseList);
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		battleData.SetMovePos(_unit.model.pos, baseUnitCtrl.model.pos);
		data.AppendPerform(battleData);
		BloodBarData.RawMoveUnitBloodBar(data, _unit, isOffset: true);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(0), 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		PerformMoveData battleData2 = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData2.DataType = PerformDataType.None;
		battleData2.TimelineEvent = "setMove";
		battleData2.BeMovedUnit = _unit;
		battleData2.SetMovePos(_unit.model.pos, _unit.model.pos);
		battleData2.FaceTo = _unit.view.GetVirtualFaceTo();
		data.AppendPerform(battleData2);
		BloodBarData.RawMoveUnitBloodBar(data, _unit, isOffset: false);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
		if (!baseUnitCtrl.model.IsDead && (int)baseUnitCtrl.model.Hp > 0 && !DamageHelper.IsDodge(previewUnit) && !previewUnit.IsImmune)
		{
			ChangeBuff(data, baseUnitCtrl);
		}
	}

	private void ChangeBuff(PerformData data, BaseUnitCtrl target)
	{
		_debuffPool.AddRange(_debuffArr);
		List<BaseSkillStatus> canDisperseStatus = target.BuffContainer.GetCanDisperseStatus(isPositive: true);
		if (canDisperseStatus.Count == 0)
		{
			return;
		}
		int num = _buffCount;
		if (canDisperseStatus.Count <= _buffCount)
		{
			num = canDisperseStatus.Count;
			for (int i = 0; i < canDisperseStatus.Count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(data, target, null, canDisperseStatus.get_Item(i).StatusId);
			}
		}
		else
		{
			for (int j = 0; j < num; j++)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
				int randomInt = probabilityTriggerData.GetRandomInt(0, canDisperseStatus.Count);
				RawRemoveBuffCommand.CreateAndExcute(data, target, null, canDisperseStatus.get_Item(randomInt).StatusId);
				canDisperseStatus.RemoveAt(randomInt);
			}
		}
		for (int k = 0; k < num; k++)
		{
			ProbabilityTriggerData probabilityTriggerData2 = ProbabilityTriggerData.CreateAndExcute(data);
			int randomInt2 = probabilityTriggerData2.GetRandomInt(0, _debuffPool.Count);
			int id = _debuffPool.get_Item(randomInt2);
			_debuffPool.RemoveAt(randomInt2);
			StatusData statusData = new StatusData();
			statusData.Id = id;
			statusData.TargetIsSelf = false;
			statusData.Duration = 1;
			RawAddBuffCommand.CreateAndExcute(data, _unit, target, statusData);
		}
		_debuffPool.Clear();
	}
}
