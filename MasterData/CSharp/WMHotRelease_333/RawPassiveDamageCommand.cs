using System.Collections.Generic;

public class RawPassiveDamageCommand : RawPerformCommand
{
	private BaseUnitCtrl _attacker;

	private BaseUnitCtrl _target;

	private DamageType _damageType;

	private int _damageValue;

	private int _forcePercent;

	private Dictionary<AttributeType, float> _attriDic = new Dictionary<AttributeType, float>();

	public static void CreateAndExcute(PerformData data, BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType damageType, int damageValue)
	{
		RawPassiveDamageCommand battleData = BattleDataPool.Inst.GetBattleData<RawPassiveDamageCommand>();
		battleData.Init(attacker, target, damageType, damageValue, 0, null);
		battleData.PreExcute(data);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	public static void CreateAndExcuteNeedCalc(PerformData data, BaseUnitCtrl attacker, DamageType damageType, BaseUnitCtrl target, int forcePercent)
	{
		RawPassiveDamageCommand battleData = BattleDataPool.Inst.GetBattleData<RawPassiveDamageCommand>();
		battleData.Init(attacker, target, damageType, 0, forcePercent, null);
		battleData.PreExcute(data);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	public static void CreateAndExcuteWithoutAttacker(PerformData data, BaseUnitCtrl target, DamageType damageType, Dictionary<AttributeType, float> attriDic)
	{
		RawPassiveDamageCommand battleData = BattleDataPool.Inst.GetBattleData<RawPassiveDamageCommand>();
		battleData.Init(null, target, damageType, 0, 0, attriDic);
		battleData.PreExcute(data);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, DamageType damageType, int damageValue, int forcePercent, Dictionary<AttributeType, float> attriDic)
	{
		_attacker = attacker;
		_target = target;
		_damageType = damageType;
		_damageValue = damageValue;
		_forcePercent = forcePercent;
		if (attriDic == null)
		{
			return;
		}
		foreach (KeyValuePair<AttributeType, float> item in attriDic)
		{
			_attriDic.Add(item.Key, item.Value);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_attacker = null;
		_target = null;
		_damageType = DamageType.None;
		_damageValue = 0;
		_forcePercent = 0;
		_attriDic.Clear();
	}

	public override void PreExcute(PerformData performData)
	{
		int dynamicId = _target.model.dynamicId;
		if (!performData.PreviewUnits.ContainsKey(dynamicId) || !_target.model.IsDead)
		{
			if (_damageValue > 0)
			{
				OnHadDamageValue(performData);
			}
			else if (_attacker != null && _forcePercent > 0)
			{
				DamageCheck.DamageDataWithoutTimeline(performData, _attacker, _target, _damageType, _forcePercent, string.Empty);
			}
			else if (_attriDic.Count > 0)
			{
				performData.TryAddPreviewUnit(_target);
				performData.TryAddPreviewUnit(_attriDic);
				DamageCheck.DamageDataWithoutAttacker(performData, _target, _damageType);
			}
		}
	}

	private void OnHadDamageValue(PerformData performData)
	{
		performData.TryAddPreviewUnit(_target);
		DamagePerformData battleData = BattleDataPool.Inst.GetBattleData<DamagePerformData>();
		battleData.DataType = PerformDataType.Damage;
		battleData.damageType = _damageType;
		performData.AppendPerform(battleData);
		performData.TryAddPreviewUnit(_target);
		battleData.Target = _target;
		battleData.AttackerId = ((!(_attacker != null)) ? (-1) : _attacker.model.dynamicId);
		battleData.SetDamage(performData, _damageValue, onlyHp: false, onlyArmor: false);
		battleData.PreExcute();
		DamageCheck.CheckTargetDefeat(performData, _target);
		OnAfterDamageEventParam eventParamData = BattleDataPool.Inst.GetEventParamData<OnAfterDamageEventParam>();
		eventParamData.attacker = _attacker;
		eventParamData.target = _target;
		eventParamData.damageType = battleData.damageType;
		eventParamData.PerformData = performData;
		eventParamData.hitPos = _target.model.pos;
		BattleEventSystem.Inst.DispatchEvent(59, eventParamData);
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
	}
}
