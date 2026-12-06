public class RawAttackCommand : RawPerformCommand
{
	private BaseUnitCtrl _attacker;

	private BaseUnitCtrl _target;

	private int _forcePercent;

	private DamageType _damageType;

	private string _timelineName = string.Empty;

	private bool _needCheckTargetDead = true;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, int forcePercent, DamageType damageType, string timelineName, bool needCheckTargetDead)
	{
		RawAttackCommand battleData = BattleDataPool.Inst.GetBattleData<RawAttackCommand>();
		battleData.Init(attacker, target, forcePercent, damageType, timelineName, needCheckTargetDead);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, int forcePercent, DamageType damageType, string timelineName, bool needCheckTargetDead)
	{
		_attacker = attacker;
		_target = target;
		_forcePercent = forcePercent;
		_damageType = damageType;
		_timelineName = timelineName;
		_needCheckTargetDead = needCheckTargetDead;
	}

	public override void Clear()
	{
		base.Clear();
		_attacker = null;
		_target = null;
		_forcePercent = 100;
		_damageType = DamageType.None;
		_timelineName = string.Empty;
	}

	public override void PreExcute(PerformData performData)
	{
		if (string.IsNullOrEmpty(_timelineName))
		{
			bool attackBack = _damageType == DamageType.AttackBackDamage;
			_timelineName = _attacker.attackTimelineSelect.GetAttackTimelineNameByTarget(_target, attackBack);
		}
		RawPlayTimeLineCommand.CreateAndExcute(performData, _attacker, _target, _timelineName, _damageType);
		if (_needCheckTargetDead)
		{
			DamageCheck.DamageDataWithoutTimeline(performData, _attacker, _target, _damageType, _forcePercent, "damage");
		}
		else
		{
			DamageCheck.GetDamageDataWithoutCheckDead(performData, _attacker, _target, _damageType, _forcePercent, "damage");
		}
		RawTimeLineFinishCommand.CreateAndExcute(performData, _attacker.model.dynamicId, needWaitFinish: true);
	}
}
