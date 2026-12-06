public class RawUnitDeadCommand : RawPerformCommand
{
	private BaseUnitCtrl _unit;

	private DamageType _damageType;

	private bool _forceDead;

	private bool _forceStopTimeline;

	private int _casterId = -1;

	private int _skillId = -1;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl unit, int casterId, DamageType damageType, bool forceDead, int skillId = -1, bool deadActionInTimeline = false)
	{
		RawUnitDeadCommand battleData = BattleDataPool.Inst.GetBattleData<RawUnitDeadCommand>();
		battleData.Init(unit, casterId, damageType, forceDead, skillId, deadActionInTimeline);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl victim, int casterId, DamageType damageType, bool forceDead, int skillId, bool forceStopTimeline)
	{
		_unit = victim;
		_casterId = casterId;
		_damageType = damageType;
		_forceDead = forceDead;
		_skillId = skillId;
		_forceStopTimeline = forceStopTimeline;
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_casterId = -1;
		_damageType = DamageType.None;
		_forceDead = false;
		_skillId = -1;
		_forceStopTimeline = false;
	}

	public override void PreExcute(PerformData performData)
	{
		if (!_forceDead)
		{
			BeforeUnitDeadEvtParam beforeUnitDeadEvtParam = new BeforeUnitDeadEvtParam();
			beforeUnitDeadEvtParam.dynamicId = _unit.model.dynamicId;
			beforeUnitDeadEvtParam.PerformData = performData;
			BattleEventSystem.Inst.DispatchEvent(39, beforeUnitDeadEvtParam);
			if ((int)_unit.model.Hp > 0)
			{
				PreviewUnit previewTarget = performData.PreviewUnits.get_Item(_unit.model.dynamicId);
				ArmorAndHpChange(performData, previewTarget, _unit.model.Armor, _unit.model.Hp);
				return;
			}
		}
		else if (_unit.model.IsPerDamageOne)
		{
			_unit.model.blockForceDead = true;
		}
		else
		{
			_unit.view.DeadDontWaitTimeline();
		}
		RawChangeAttributeCommand.CreateAndExcute(performData, _casterId, _unit, AttributeType.IsDead, 1);
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = new BattleUnitDeadEvtParam();
		battleUnitDeadEvtParam.victimDynamicId = _unit.model.dynamicId;
		battleUnitDeadEvtParam.casterDynamicId = _casterId;
		battleUnitDeadEvtParam.damageType = _damageType;
		battleUnitDeadEvtParam.PerformData = performData;
		battleUnitDeadEvtParam.skillId = _skillId;
		BattleEventSystem.Inst.DispatchEvent(119, battleUnitDeadEvtParam);
		_unit.BuffContainer.OnDead(performData, _unit, null);
		_unit.skillCtrl?.OnDead(performData);
		UnitDeadData battleData = BattleDataPool.Inst.GetBattleData<UnitDeadData>();
		battleData.Init(_unit, _forceStopTimeline);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		performData.AddDeadTargets(_unit);
		BattleEventSystem.Inst.DispatchEvent(4, battleUnitDeadEvtParam);
		if (_unit.model.isBlock)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_unit.model.pos);
			byPos.GridSkillStart(performData);
		}
	}

	private void ArmorAndHpChange(PerformData performData, PreviewUnit previewTarget, int newArmor, int newHp)
	{
		if (previewTarget.CurrentArmor != newArmor || previewTarget.CurrentHp != newHp)
		{
			UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = new UnitHpAndArmorChangeEvtParam();
			unitHpAndArmorChangeEvtParam.DynamicId = previewTarget.DynamicId;
			unitHpAndArmorChangeEvtParam.OldHp = previewTarget.CurrentHp;
			unitHpAndArmorChangeEvtParam.NewHp = newHp;
			unitHpAndArmorChangeEvtParam.OldArmor = previewTarget.CurrentArmor;
			unitHpAndArmorChangeEvtParam.NewArmor = newArmor;
			unitHpAndArmorChangeEvtParam.PerformData = performData;
			unitHpAndArmorChangeEvtParam.DamageType = DamageType.None;
			previewTarget.UpdateCurrentArmorAndHp(newArmor, newHp);
			BattleEventSystem.Inst.DispatchEvent(1, unitHpAndArmorChangeEvtParam);
		}
	}
}
