public class RawShowEffectCommand : RawPerformCommand
{
	private BaseUnitCtrl _attacker;

	private BaseUnitCtrl _target;

	private string _effectName = string.Empty;

	private string _timelineEvent = string.Empty;

	private bool _isHit;

	private bool _isRepair;

	private bool _coverEffect;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, string effectName, string timelineEvent)
	{
		RawShowEffectCommand battleData = BattleDataPool.Inst.GetBattleData<RawShowEffectCommand>();
		battleData.Init(attacker, target, effectName, timelineEvent);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, string effectName, bool isRepair)
	{
		RawShowEffectCommand battleData = BattleDataPool.Inst.GetBattleData<RawShowEffectCommand>();
		battleData.Init(attacker, target, effectName, isRepair);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl target)
	{
		RawShowEffectCommand battleData = BattleDataPool.Inst.GetBattleData<RawShowEffectCommand>();
		battleData.Init(target);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, string effecctName, string timelineEvent)
	{
		_attacker = attacker;
		_target = target;
		_effectName = effecctName;
		_timelineEvent = timelineEvent;
		_isHit = true;
	}

	private void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, string effecctName, bool isRepair)
	{
		_attacker = attacker;
		_target = target;
		_effectName = effecctName;
		_isRepair = isRepair;
	}

	private void Init(BaseUnitCtrl target)
	{
		_target = target;
		_coverEffect = true;
	}

	public override void Clear()
	{
		base.Clear();
		_attacker = null;
		_target = null;
		_effectName = string.Empty;
		_timelineEvent = string.Empty;
		_isHit = false;
		_isRepair = false;
		_coverEffect = false;
	}

	public override void PreExcute(PerformData performData)
	{
		ShowEffectData battleData = BattleDataPool.Inst.GetBattleData<ShowEffectData>();
		if (_coverEffect)
		{
			battleData.Init(_target);
		}
		else
		{
			battleData.Init(_attacker, _target, _effectName, _timelineEvent, _isRepair, _isHit);
		}
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
