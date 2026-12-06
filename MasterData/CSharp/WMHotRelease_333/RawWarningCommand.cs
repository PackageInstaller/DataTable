using System.Collections.Generic;

public class RawWarningCommand : RawPerformCommand
{
	private BaseUnitCtrl _attacker;

	private BaseUnitCtrl _target;

	private List<StatusData> _statusDataList = new List<StatusData>();

	private int _attackCount = 1;

	private int _forcePercent = 100;

	private int _statusId = 1;

	private string _attackTimelineName;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, int attackCount, int forcePercent, int statusId, string attackTimelineName, List<StatusData> statusDataList)
	{
		RawWarningCommand battleData = BattleDataPool.Inst.GetBattleData<RawWarningCommand>();
		battleData.Init(attacker, target, attackCount, forcePercent, statusId, attackTimelineName, statusDataList);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, int attackCount, int forcePercent, int statusId, string attackTimelineName, List<StatusData> statusDataList)
	{
		_attacker = attacker;
		_target = target;
		if (statusDataList != null && statusDataList.Count > 0)
		{
			_statusDataList.AddRange(statusDataList);
		}
		_attackCount = attackCount;
		_forcePercent = forcePercent;
		_statusId = statusId;
		_attackTimelineName = attackTimelineName;
	}

	public override void Clear()
	{
		base.Clear();
		_attacker = null;
		_target = null;
		_statusDataList.Clear();
		_attackCount = 1;
		_forcePercent = 100;
		_statusId = -1;
		_attackTimelineName = string.Empty;
	}

	public override void PreExcute(PerformData performData)
	{
		if (_target.model.IsDead)
		{
			return;
		}
		performData.AddWarinigPerformRecord();
		WarningAttackRecordData battleData = BattleDataPool.Inst.GetBattleData<WarningAttackRecordData>();
		battleData.Init(_attacker, _target, _statusId);
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		ICounter counter = _attacker.BuffContainer.GetStatus(_statusId) as ICounter;
		CounterData battleData2 = BattleDataPool.Inst.GetBattleData<CounterData>();
		battleData2.Init(_attacker, -1, TriggerFrom.Buff, _statusId);
		battleData2.PreExcute();
		performData.AppendPerform(battleData2);
		if (_target != null)
		{
			PlayAnimData.RawPlayUnitAnim(performData, _target, AnimState.idle, setDefultAnim: false);
		}
		for (int i = 0; i < _attackCount; i++)
		{
			if (string.IsNullOrEmpty(_attackTimelineName))
			{
				_attackTimelineName = _attacker.attackTimelineSelect.GetAttackTimelineNameByTarget(_target, attackBack: false);
			}
			PreviewUnit previewUnit = performData.TryAddPreviewUnit(_attacker);
			RawPlayTimeLineCommand.CreateAndExcute(performData, _attacker, _target, _attackTimelineName, DamageType.Warning);
			DamageCheck.DamageDataWithoutTimeline(performData, _attacker, _target, DamageType.Warning, _forcePercent, "damage");
			RawTimeLineFinishCommand.CreateAndExcute(performData, _attacker.model.dynamicId, needWaitFinish: true);
		}
		for (int j = 0; j < _statusDataList.Count; j++)
		{
			RawAddBuffCommand.CreateAndExcute(performData, _attacker, _target, _statusDataList.get_Item(j));
		}
		if (counter.CurrentCount() == 0)
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, _attacker, null, _statusId);
		}
	}

	public BaseUnitCtrl GetAttacker()
	{
		return _attacker;
	}

	public void SetForcePercent(int percent)
	{
		_forcePercent = percent;
	}
}
