using System.Collections.Generic;

public class Skill10102 : ActiveSkillCtrl
{
	private int _forcePercent = 100;

	private int _searchDis = 1;

	private SkillSearchUnitAroundPos _searchComponent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_searchDis = int.Parse(skill.skBase.SkillParameter[1]);
		_searchComponent = new SkillSearchUnitAroundPos(_searchDis, isManhattan: false);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, targets.get_Item(0), SkillInfo.skBase.skillPerform, DamageType.SkillDamage);
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		previewUnit.IgnoreIntervene = true;
		previewUnit.DamageAppendBuff.Add(SkillInfo.skBase.BuffData.get_Item(0));
		DamageCheck.GetSkillDamageData(data, _unit, baseUnitCtrl, SkillInfo.skBase.DamageCount, isAoe: false, SkillInfo.ID, "damage", needCheckAddAttack: true, hitPos);
		if (!DamageHelper.IsDodge(previewUnit) && !previewUnit.IsImmune)
		{
			List<int> list = _searchComponent.OnSearch(baseUnitCtrl.model.pos);
			for (int i = 0; i < list.Count; i++)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(list.get_Item(i), onlyAlive: true);
				if (unitCtrl != null && _unit.model.IsEnemyForce(unitCtrl.model) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Land))
				{
					AddBuffCommand(data, _unit, unitCtrl, SkillInfo.skBase.BuffData.get_Item(0));
				}
			}
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}
}
