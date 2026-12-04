using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GamePlay;

namespace IQIGame.Onigao.Logic;

public class ChargeComponent : TComponent
{
	private Unit _unit;

	private ChargeItem _charge;

	private bool ready
	{
		get
		{
			if (_charge != null)
			{
				return _charge.chargeStartRound + _charge.chargeDuration <= _unit.battle.playCtrl.roundNum;
			}
			return false;
		}
	}

	protected override void OnDispose()
	{
		if (_charge != null)
		{
			_charge.Free();
			_charge = null;
		}
	}

	public override void OnCreate(TEntity entity)
	{
		_unit = entity as Unit;
	}

	public void StartCharge(int duration, int skillID, SelectParam select, SkillEffectiveData rData, string chargePrefab)
	{
		CustomPropertyComponent component = _unit.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent);
		if (!component.GetProperty<bool>(ECustomProperty.Charge))
		{
			ChargeItem chargeItem = ClassPool.Get<ChargeItem>();
			chargeItem.chargeDuration = duration;
			chargeItem.castSkill = skillID;
			chargeItem.chargeStartRound = _unit.battle.playCtrl.roundNum;
			chargeItem.pos = select.unit?.pos ?? select.pos;
			chargeItem.aspect = select.aspect;
			_charge = chargeItem;
			_unit.battle.playCtrl.resultCtrl.Add(BattleUpdateFactory.CreateCharge(_unit, duration, skillID, select, rData, chargePrefab));
			component.SetProperty(ECustomProperty.Charge, rValue: true, ETAnyType.Bool);
		}
	}

	public bool ChargeReady(BattleTurnQueueController.TurnPart curTurn)
	{
		if (ready)
		{
			ChargeItem charge = _charge;
			int castSkill = charge.castSkill;
			if (_unit.GetComponent<SkillComponent>(ETComponentType.SkillComponent).TryGetSkill(castSkill, out var skill))
			{
				curTurn.SetDesignativeSkill(skill, skipWithoutTarget: false);
				curTurn.Input(charge.pos, charge.aspect);
			}
			ChargeStop();
			return true;
		}
		return false;
	}

	public void ChargeStop()
	{
		if (_charge != null)
		{
			_charge.Free();
			_charge = null;
			_unit.GetComponent<CustomPropertyComponent>(ETComponentType.CustomPropertyComponent).SetProperty(ECustomProperty.Charge, rValue: false, ETAnyType.Bool);
			_unit.battle.playCtrl.resultCtrl.Add(BattleUpdateFactory.CreateChargeStop(_unit));
		}
	}
}
