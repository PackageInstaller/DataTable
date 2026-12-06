public class Skill10099 : ActiveSkillCtrl
{
	private int _costStatusId;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		_costStatusId = int.Parse(skill.skBase.SkillParameter[1]);
		base.Init(skill, unit);
		BattleEventSystem.Inst.AddEventListener(43, OnBeforeDamage, this);
		BattleEventSystem.Inst.AddEventListener(15, OnUnitActEnd, this);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && beforeDamageParam.Type == DamageType.SkillDamage && beforeDamageParam.SkillId == SkillInfo.skBase.ID)
		{
			BaseSkillStatus status = _unit.BuffContainer.GetStatus(_costStatusId);
			if (status != null && status.GetLayer() >= 1)
			{
				int num = status.GetLayer() * 10;
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.DamageChangePercent += num;
			}
		}
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == _unit.model.dynamicId && battleUnitActEndEvtParam.skillId == SkillInfo.skBase.ID && _unit.BuffContainer.CheckHadBuff(_costStatusId))
		{
			RawRemoveBuffCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, null, _costStatusId);
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(43, OnBeforeDamage, this);
		BattleEventSystem.Inst.RemoveEventListener(15, OnUnitActEnd, this);
	}
}
