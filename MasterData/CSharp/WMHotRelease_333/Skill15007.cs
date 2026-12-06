using System.Collections.Generic;

public class Skill15007 : ActiveSkillCtrl
{
	private int _randomCount = 3;

	private int _forcePercent = 100;

	private int _heavyForcePercent = 150;

	private List<BaseUnitCtrl> _randomTargets = new List<BaseUnitCtrl>();

	private Dictionary<int, string[]> _effctArr = new Dictionary<int, string[]>
	{
		{
			1,
			new string[1] { "VFX_BL002_S1_Hit03" }
		},
		{
			2,
			new string[2] { "VFX_BL002_S1_Hit01", "VFX_BL002_S1_Hit02" }
		},
		{
			3,
			new string[3] { "VFX_BL002_S1_Hit01", "VFX_BL002_S1_Hit01", "VFX_BL002_S1_Hit01" }
		}
	};

	private List<int> _indexList = new List<int>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_randomCount = int.Parse(skill.skBase.SkillParameter[0]);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[1]);
		_heavyForcePercent = int.Parse(skill.skBase.SkillParameter[2]);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		if (targets.Count == 0)
		{
			RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
			return;
		}
		_randomTargets.Clear();
		if (targets.Count <= _randomCount)
		{
			_randomTargets.AddRange(targets);
		}
		else
		{
			GetRandomTarget(data, targets);
		}
		AddBallisticCurveEffect(data);
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData.Init(_unit, _randomTargets, "hit", isRepair: false);
		data.AppendPerform(battleData);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		for (int i = 0; i < _randomTargets.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = _randomTargets.get_Item(i);
			int num = ((baseUnitCtrl.model.ArmySpecify != ArmySpecify.Heavy) ? _forcePercent : _heavyForcePercent);
			previewUnit.RefreshAttribute(_unit);
			previewUnit.SetAttribute(AttributeType.ForcePercent, num);
			previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
			string timelineEvent = string.Empty;
			if (i == 0)
			{
				timelineEvent = "damage";
			}
			DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: true, SkillInfo.ID, timelineEvent, needCheckAddAttack: true, hitPos);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	private void GetRandomTarget(PerformData data, List<BaseUnitCtrl> targets)
	{
		for (int i = 0; i < targets.Count; i++)
		{
			_indexList.Add(i);
		}
		for (int j = 0; j < _randomCount; j++)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
			int randomInt = probabilityTriggerData.GetRandomInt(0, _indexList.Count);
			int index = _indexList.get_Item(randomInt);
			_indexList.RemoveAt(randomInt);
			_randomTargets.Add(targets.get_Item(index));
		}
		_indexList.Clear();
	}

	private void AddBallisticCurveEffect(PerformData data)
	{
		BallisticCurveData battleData = BattleDataPool.Inst.GetBattleData<BallisticCurveData>();
		battleData.DataType = PerformDataType.Perform;
		battleData.TimelineEvent = "ballisticCurve";
		data.AppendPerform(battleData);
		string[] array = _effctArr.get_Item(_randomTargets.Count);
		for (int i = 0; i < array.Length; i++)
		{
			BaseUnitCtrl target = ((i < _randomTargets.Count) ? _randomTargets.get_Item(i) : _randomTargets.get_Item(_randomTargets.Count - 1));
			battleData.AddEffect(target, array[i]);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_randomTargets.Clear();
	}
}
