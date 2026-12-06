using System.Collections.Generic;
using UnityEngine;

public class Skill10158 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	private int _moveValue = 1;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_moveValue = int.Parse(skill.skBase.SkillParameter[1]);
		base.Init(skill, unit);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		string timelineName = GetTimelineName(SkillInfo);
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, timelineName, damageType, _phaseList);
		_phaseList.Clear();
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		int origin = _unit.model.GetOrigin(AttributeType.Destroy);
		int num = Mathf.FloorToInt((float)origin * 0.5f) * -1;
		previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num;
		if ((int)targets.get_Item(0).model.Armor == 0)
		{
			previewUnit.DamageChangePercent += 25;
		}
		DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(0), 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
		ExtraMoveEventParam extraMoveEventParam = new ExtraMoveEventParam();
		extraMoveEventParam.SkillId = SkillInfo.ID;
		extraMoveEventParam.Attacker = _unit;
		extraMoveEventParam.MoveValue = _moveValue;
		data.AddExtraAction(BattleStateType.ExtraMovePerformState, extraMoveEventParam);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
