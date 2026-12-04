using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public class DeadComponent : TComponent
{
	private Unit _unit;

	private Unit _attacker;

	private DamageResponse _deadDamage;

	public bool fakeDead;

	public bool realDead;

	protected override void OnDispose()
	{
		if (_deadDamage != null)
		{
			_deadDamage.Free();
			_deadDamage = null;
		}
	}

	public void Initialize(Unit attacker, bool deadNow, DamageResponse damageResp)
	{
		_attacker = attacker;
		realDead = false;
		_deadDamage = damageResp?.Clone();
		if (deadNow)
		{
			Dead();
		}
	}

	public void Dead()
	{
		if (realDead)
		{
			return;
		}
		realDead = true;
		if (_deadDamage != null)
		{
			_unit.battle.playCtrl.triggerCtrl.Broadcast(EBattleTriggerType.Battle_UnitDie, _unit, _attacker, _deadDamage);
		}
		if (_unit.battle == null)
		{
			return;
		}
		BattleUpdateResultContrller resultCtrl = _unit.battle.playCtrl.resultCtrl;
		BattleUpdatePOD rPOD = BattleUpdateFactory.CreateUnitDead(_unit.guid, _attacker?.guid ?? 0, fakeDead ? 2 : 0);
		resultCtrl.Add(rPOD);
		_unit.ClearHoldMap();
		_unit.GetComponent<BuffComponent>(ETComponentType.BuffComponent)?.OnDead();
		_unit.GetComponent<SkillComponent>(ETComponentType.SkillComponent)?.OnDead();
		_unit.GetComponent<ChargeComponent>(ETComponentType.ChargeComponent)?.ChargeStop();
		_unit.GetComponent<CollisionComponent>(ETComponentType.CollisionComponent)?.OnDead();
		if (!fakeDead)
		{
			_unit.DeleteComponent(ETComponentType.HaloComponent);
		}
		if (_unit.summoner == null && _unit.teamIndex == 1)
		{
			_unit.battle.playCtrl.killMonsters.Add(_unit.configID);
		}
		if (_unit.summoner != null)
		{
			_unit.summoner.summon.Remove(_unit);
		}
		int num = 0;
		while (num < _unit.summon.Count)
		{
			Unit unit = _unit.summon.get_Item(num);
			if (unit.deadWithSummoner && !unit.removed)
			{
				unit.AddComponent<DeadComponent>(ETComponentType.DeadComponent).Initialize(_unit, deadNow: true, null);
			}
			else
			{
				num++;
			}
		}
		_unit.battle.playCtrl.haloCtrl.SetDirty();
		_unit.battle.playCtrl.condCtrl.TryCheckGlobalCondition(EBattleCheckType.UnitDead);
	}

	public void Relive()
	{
		if (!fakeDead || _unit.removed)
		{
			return;
		}
		_attacker = null;
		if (_unit.battle != null)
		{
			BattleUpdateResultContrller resultCtrl = _unit.battle.playCtrl.resultCtrl;
			BattleUpdatePOD rPOD = BattleUpdateFactory.CreateUnitDead(_unit.guid, 0L, 1);
			resultCtrl.Add(rPOD);
			_unit.GetComponent<BuffComponent>(ETComponentType.BuffComponent).Relive();
			_unit.GetComponent<SkillComponent>(ETComponentType.SkillComponent).Relive();
			_unit.GetComponent<CollisionComponent>(ETComponentType.CollisionComponent)?.Relive();
			if (_unit.summoner == null && _unit.teamIndex == 1)
			{
				_unit.battle.playCtrl.killMonsters.Remove(_unit.configID);
			}
			Unit summoner = _unit.summoner;
			if (summoner != null && !summoner.summon.Contains(_unit))
			{
				summoner.summon.Add(_unit);
			}
		}
	}

	public override void OnCreate(TEntity entity)
	{
		_unit = entity as Unit;
	}
}
