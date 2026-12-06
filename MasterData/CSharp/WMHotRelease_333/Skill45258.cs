public class Skill45258 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	private int _moveValue;

	private int _arroundDis;

	private SkillFlag _needInterruptAttackBackFlag;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_moveValue = int.Parse(_skill.skBase.SkillParameter[0]);
		_arroundDis = int.Parse(_skill.skBase.SkillParameter[1]);
		_needInterruptAttackBackFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(94, OnBeforeActedTriggerAttack, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_skillEventListener.AddEventInfo(52, OnProcessInterruptCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 94);
		_skillEventListener.RawAddListener(performData, 85);
		_skillEventListener.RawAddListener(performData, 52);
	}

	private void OnBeforeActedTriggerAttack(int id, IParam param)
	{
		ActedTriggerAttackCheckParam actedTriggerAttackCheckParam = param as ActedTriggerAttackCheckParam;
		BaseUnitCtrl baseUnitCtrl = actedTriggerAttackCheckParam.Targets.get_Item(0);
		if (!UnitForcesManager.Inst.IsFriend(baseUnitCtrl.model.unitForce, _unit.model.unitForce) || _unit.model.pos.ManhattanDistanceTo(baseUnitCtrl.model.pos) > _arroundDis)
		{
			return;
		}
		AttackWeaponType attackWeaponType = WeaponSelectAndAttackHelper.WeaponSelect(baseUnitCtrl, actedTriggerAttackCheckParam.ProcessAttacker, attackBack: true);
		if (attackWeaponType != AttackWeaponType.None)
		{
			bool useMainWeapon = attackWeaponType == AttackWeaponType.MainWeapon;
			if (!FindTargetHelper.IsAttackBlock(baseUnitCtrl.model, baseUnitCtrl.model.pos, actedTriggerAttackCheckParam.ProcessAttacker.model.pos, useMainWeapon) && (!(baseUnitCtrl.UnitAI is ISPGMode) || (baseUnitCtrl.UnitAI as ISPGMode).GetSPGMode() == SelfPropelledArtilleryMode.SetUp))
			{
				RawImgTipCommand.CreateAndExcute(actedTriggerAttackCheckParam.PerformData, baseUnitCtrl, ImgTipType.Xiangong);
				actedTriggerAttackCheckParam.PerformData.TryAddPreviewUnit(baseUnitCtrl);
				RawAttackCommand.CreateAndExcute(actedTriggerAttackCheckParam.PerformData, baseUnitCtrl, actedTriggerAttackCheckParam.ProcessAttacker, 100, DamageType.AttackBackDamage, string.Empty, needCheckTargetDead: true);
				_needInterruptAttackBackFlag.RawSetFlag(actedTriggerAttackCheckParam.PerformData, value: true);
			}
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && (battleUnitActEndAddBuff.Type == PerformProcessType.Attack || battleUnitActEndAddBuff.Type == PerformProcessType.Skill))
		{
			ExtraMoveEventParam extraMoveEventParam = new ExtraMoveEventParam();
			extraMoveEventParam.SkillId = _skill.ID;
			extraMoveEventParam.Attacker = _unit;
			extraMoveEventParam.MoveValue = _moveValue;
			battleUnitActEndAddBuff.PerformData.AddExtraAction(BattleStateType.ExtraMovePerformState, extraMoveEventParam);
		}
	}

	private void OnProcessInterruptCheck(int id, IParam param)
	{
		ProcessInterruptCheckParam processInterruptCheckParam = param as ProcessInterruptCheckParam;
		if ((processInterruptCheckParam.Type == PerformProcessType.AttackBack || processInterruptCheckParam.Type == PerformProcessType.SkillBack) && _needInterruptAttackBackFlag.GetFlag())
		{
			processInterruptCheckParam.IsInterrupt = true;
			_needInterruptAttackBackFlag.RawSetFlag(processInterruptCheckParam.PerformData, value: false);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 94);
		_skillEventListener.RawRemoveListener(performData, 85);
		_skillEventListener.RawRemoveListener(performData, 52);
	}

	public override void Clear()
	{
		base.Clear();
		_needInterruptAttackBackFlag.Clear();
		_skillEventListener.Clear();
	}
}
