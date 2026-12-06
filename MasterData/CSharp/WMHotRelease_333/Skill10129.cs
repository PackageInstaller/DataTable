using System.Collections.Generic;

public class Skill10129 : ActiveSkillCtrl
{
	private int _damagePercent = 1;

	private int _splashPercent;

	private SkillSearchUnitAroundPos _searchComponent;

	private const int LIUDAN_ID = 314;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_damagePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_splashPercent = int.Parse(skill.skBase.SkillParameter[1]);
		_searchComponent = new SkillSearchUnitAroundPos(1, isManhattan: true);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		if (_unit.BuffContainer.CheckHadBuff(314))
		{
			_phaseList.Clear();
			_phaseList.Add("Phase_ready");
			_phaseList.Add("Phase_2");
		}
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, baseUnitCtrl, skillPerform, damageType, _phaseList);
		_phaseList.Clear();
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _damagePercent);
		if ((int)baseUnitCtrl.model.Armor <= 0)
		{
			previewUnit.DamageChangePercent += 25;
		}
		if (baseUnitCtrl.model.ArmySoldier == ArmySoldier.Barbette)
		{
			previewUnit.DamageChangePercent += 50;
		}
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, 1, isAoe: true, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		GridVector pos = _unit.model.pos;
		List<BaseUnitModel> list = _searchComponent.OnSearchUnitModel(pos);
		if (SkillInfo.skBase.NeedGridBombPerform)
		{
			List<GridVector> grids = _searchComponent.OnSearchGridPos(pos);
			GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData.TimelineEvent = "bombOnGrids";
			battleData.CreateRandomBomb(_unit, grids, string.Empty);
			data.AppendPerform(battleData);
		}
		bool needTimelineEvent = true;
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitModel baseUnitModel = list.get_Item(i);
			if (baseUnitModel != _unit.model && UnitForcesManager.Inst.IsEnemy(baseUnitModel.unitForce, _unit.model.unitForce) && baseUnitModel.ArmyTypes.Contains(ArmyType.Land) && baseUnitModel.ArmySpecify != ArmySpecify.Heavy)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(baseUnitModel.dynamicId);
				RawSplashAttackCommand.CreateAndExcute(data, _unit, unitCtrl, _splashPercent, needTimelineEvent, string.Empty);
				needTimelineEvent = false;
				RawAddBuffCommand.CreateAndExcute(data, _unit, unitCtrl, SkillInfo.skBase.BuffData.get_Item(0));
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
