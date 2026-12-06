using System.Collections.Generic;
using UnityEngine;

public class Skill10115 : ActiveSkillCtrl
{
	private int _firstPercent = 75;

	private int _secondPercent = 25;

	private int _addPercent = 25;

	private int _addDestroyPercent = 30;

	private int _splashPercent = 25;

	private int[] _forcePercentArr;

	private SkillSearchUnitAroundPos _searchComponent;

	private List<BaseUnitCtrl> _tempTargets = new List<BaseUnitCtrl>();

	private Dictionary<int, int> _needCheckAddAttack = new Dictionary<int, int>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_firstPercent = int.Parse(skill.skBase.SkillParameter[0]);
		_secondPercent = int.Parse(skill.skBase.SkillParameter[1]);
		_forcePercentArr = new int[5] { _firstPercent, _firstPercent, _firstPercent, _secondPercent, _secondPercent };
		_addPercent = int.Parse(skill.skBase.SkillParameter[2]);
		_addDestroyPercent = int.Parse(skill.skBase.SkillParameter[3]);
		_splashPercent = int.Parse(skill.skBase.SkillParameter[4]);
		_searchComponent = new SkillSearchUnitAroundPos(1, isManhattan: true);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl target = targets.get_Item(0);
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, skillPerform, damageType);
		_phaseList.Clear();
		if (SkillInfo.skBase.NeedGridBombPerform)
		{
			GridVector pos = _unit.model.pos;
			List<GridVector> redPos = SkillIndicator.GetSkillRange(_unit.model, SkillInfo.skBase, pos).GetRedPos(pos);
			GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData.TimelineEvent = "bombOnGrids";
			battleData.CreateRandomBomb(_unit, redPos, string.Empty);
			data.AppendPerform(battleData);
		}
		if (targets.Count != 0)
		{
			_tempTargets.Clear();
			_needCheckAddAttack.Clear();
			GetTargets(data, targets);
			PreviewUnit previewAttacker = data.TryAddPreviewUnit(_unit);
			for (int i = 0; i < _tempTargets.Count; i++)
			{
				bool needCheckAddAttack = _needCheckAddAttack.get_Item(_tempTargets.get_Item(i).model.dynamicId) == i;
				AddAttack(data, previewAttacker, _tempTargets.get_Item(i), _forcePercentArr[i], needCheckAddAttack);
			}
			_tempTargets.Clear();
			RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
		}
	}

	private void AddAttack(PerformData data, PreviewUnit previewAttacker, BaseUnitCtrl target, int forcePercent, bool needCheckAddAttack)
	{
		previewAttacker.RefreshAttribute(_unit);
		int num = forcePercent;
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
		int randomInt = probabilityTriggerData.GetRandomInt(1, 100);
		if (randomInt >= 1 && randomInt <= 33)
		{
			num += _addPercent;
		}
		else
		{
			if (randomInt < 34 || randomInt > 66)
			{
				previewAttacker.SetAttribute(AttributeType.ForcePercent, num);
				DamageCheck.GetSkillDamageData(data, _unit, target, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack, GridVector.INVALID);
				SplashTargets(data, target);
				return;
			}
			int num2 = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.Destroy) * _addDestroyPercent) * 0.01f);
			previewAttacker.AttributeDic.get_Item(AttributeType.Destroy) += num2;
		}
		previewAttacker.SetAttribute(AttributeType.ForcePercent, num);
		DamageCheck.GetSkillDamageData(data, _unit, target, 1, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack, GridVector.INVALID);
	}

	private void GetTargets(PerformData data, List<BaseUnitCtrl> targets)
	{
		int num = _forcePercentArr.Length / targets.Count;
		int num2 = _forcePercentArr.Length % targets.Count;
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < targets.Count; j++)
			{
				_tempTargets.Add(targets.get_Item(j));
			}
		}
		if (num2 > 0)
		{
			for (int k = 0; k < num2; k++)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
				int randomInt = probabilityTriggerData.GetRandomInt(0, targets.Count);
				_tempTargets.Add(targets.get_Item(randomInt));
			}
		}
		for (int num3 = _tempTargets.Count - 1; num3 >= 0; num3--)
		{
			BaseUnitCtrl baseUnitCtrl = _tempTargets.get_Item(num3);
			if (!_needCheckAddAttack.ContainsKey(baseUnitCtrl.model.dynamicId))
			{
				_needCheckAddAttack.Add(baseUnitCtrl.model.dynamicId, num3);
			}
		}
	}

	private void SplashTargets(PerformData data, BaseUnitCtrl orTarget)
	{
		List<int> list = _searchComponent.OnSearch(orTarget.model.pos);
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(list.get_Item(i));
			if (unitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && !orTarget.model.IsEnemyForce(unitCtrl.model))
			{
				RawSplashAttackCommand.CreateAndExcute(data, _unit, unitCtrl, _splashPercent, needTimelineEvent: false, string.Empty);
			}
		}
	}
}
