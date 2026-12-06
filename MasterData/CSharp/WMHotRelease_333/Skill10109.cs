using System.Collections.Generic;
using UnityEngine;

public class Skill10109 : ActiveSkillCtrl
{
	private int _forcePercent;

	private int _splashRange;

	private int _splashCount;

	private int _splashForcePercent;

	private int _destroySubPercent = -50;

	private int _damageAddPercent = 50;

	private GridRangeType _splashRangeType = GridRangeType.Sudoku;

	private List<BaseUnitCtrl> _realTargets = new List<BaseUnitCtrl>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_splashRange = int.Parse(skill.skBase.SkillParameter[1]);
		_splashCount = int.Parse(skill.skBase.SkillParameter[2]);
		_splashForcePercent = int.Parse(skill.skBase.SkillParameter[3]);
		_splashRangeType = ((skill.Lv == 4) ? GridRangeType.Manhattan : GridRangeType.Sudoku);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, targets.get_Item(0), SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		int num = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.Destroy) * _destroySubPercent) * 0.01f);
		previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num;
		if (baseUnitCtrl.model.isBlock || (int)baseUnitCtrl.model.MoveValue == 0)
		{
			previewUnit.DamageChangePercent += _damageAddPercent;
		}
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, SkillInfo.skBase.DamageCount, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		bool needTimelineEvent = true;
		GetSplashRandomTarget(data, baseUnitCtrl, hitPos);
		for (int i = 0; i < _realTargets.Count; i++)
		{
			BaseUnitCtrl target = _realTargets.get_Item(i);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)_splashForcePercent);
			int num2 = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.Destroy) * _destroySubPercent) * 0.01f);
			previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num2;
			if (baseUnitCtrl.model.isBlock || (int)baseUnitCtrl.model.MoveValue == 0)
			{
				previewUnit.DamageChangePercent += _damageAddPercent;
			}
			RawSplashAttackCommand.CreateAndExcute(data, _unit, target, needTimelineEvent, "VFX_huopao_M_hurt.prefab");
			needTimelineEvent = false;
		}
		_realTargets.Clear();
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void GetSplashRandomTarget(PerformData data, BaseUnitCtrl target, GridVector hitPos)
	{
		List<BaseUnitCtrl> splashTargets = FindTargetHelper.GetSplashTargets(_unit, target, hitPos, _splashRange, ArmyType.Land, _splashRangeType);
		if (_splashCount >= splashTargets.Count)
		{
			_realTargets.AddRange(splashTargets);
			return;
		}
		for (int i = 0; i < _splashCount; i++)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
			int randomInt = probabilityTriggerData.GetRandomInt(0, splashTargets.Count);
			_realTargets.Add(splashTargets.get_Item(randomInt));
			splashTargets.RemoveAt(randomInt);
		}
	}

	public override void Clear()
	{
		base.Clear();
	}
}
