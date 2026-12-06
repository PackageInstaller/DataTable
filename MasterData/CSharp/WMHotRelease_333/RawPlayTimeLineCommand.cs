using System.Collections.Generic;

public class RawPlayTimeLineCommand : RawPerformCommand
{
	private BaseUnitCtrl _attacker;

	private BaseUnitCtrl _target;

	private MapGridItemCtrl _performGrid;

	private string _modelName;

	private string _timelineName;

	private DamageType _damageType;

	private List<string> _phaseList = new List<string>();

	private PlayTimeLineData _tempData;

	public static PlayTimeLineData CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, string timelineName, DamageType damageType, List<string> phaseList = null)
	{
		RawPlayTimeLineCommand battleData = BattleDataPool.Inst.GetBattleData<RawPlayTimeLineCommand>();
		battleData.Init(attacker, target, timelineName, damageType);
		if (phaseList != null && phaseList.Count > 0)
		{
			battleData._phaseList.AddRange(phaseList);
		}
		battleData.PreExcute(performData);
		PlayTimeLineData tempData = battleData._tempData;
		BattleDataPool.Inst.ClearBattleData(battleData);
		return tempData;
	}

	public static PlayTimeLineData CreateAndExcute(PerformData performData, MapGridItemCtrl performGrid, string modelName, string timelineName)
	{
		RawPlayTimeLineCommand battleData = BattleDataPool.Inst.GetBattleData<RawPlayTimeLineCommand>();
		battleData.Init(performGrid, modelName, timelineName);
		battleData.PreExcute(performData);
		PlayTimeLineData tempData = battleData._tempData;
		BattleDataPool.Inst.ClearBattleData(battleData);
		return tempData;
	}

	private void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, string timelineName, DamageType damageType)
	{
		_attacker = attacker;
		_timelineName = timelineName;
		_target = target;
		_damageType = damageType;
	}

	public void Init(MapGridItemCtrl performGrid, string modelName, string timelineName)
	{
		_performGrid = performGrid;
		_modelName = modelName;
		_timelineName = timelineName;
	}

	public override void PreExcute(PerformData performData)
	{
		CheckReplaceTimelineParam eventParamData = BattleDataPool.Inst.GetEventParamData<CheckReplaceTimelineParam>();
		eventParamData.Attacker = _attacker;
		eventParamData.Target = _target;
		eventParamData.PerformGrid = _performGrid;
		eventParamData.DamageType = _damageType;
		eventParamData.OldTimelineName = _timelineName;
		if (_phaseList.Count > 0)
		{
			eventParamData.PhaseList.AddRange(_phaseList);
		}
		eventParamData.PerformData = performData;
		BattleEventSystem.Inst.DispatchEvent(107, eventParamData);
		string timelineName = _timelineName;
		if (!string.IsNullOrEmpty(eventParamData.NewTimelineName))
		{
			timelineName = eventParamData.NewTimelineName;
		}
		if (eventParamData.PhaseList.Count > 0)
		{
			_phaseList.Clear();
			_phaseList.AddRange(eventParamData.PhaseList);
		}
		BattleDataPool.Inst.ClearEventParamData(eventParamData);
		PlayTimeLineData battleData = BattleDataPool.Inst.GetBattleData<PlayTimeLineData>();
		battleData.DataType = PerformDataType.Timeline;
		if (_performGrid == null)
		{
			battleData.Init(_attacker, _target, timelineName, _damageType);
			if (_damageType == DamageType.TargetCombo || _damageType == DamageType.AttackDamage || _damageType == DamageType.AttackBackDamage)
			{
				battleData.NeedFaceToTarget = true;
			}
		}
		else
		{
			battleData.Init(_performGrid, _modelName, timelineName);
		}
		if (_phaseList.Count > 0)
		{
			battleData.AddPhase(_phaseList);
		}
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		_tempData = battleData;
	}

	public override void Clear()
	{
		base.Clear();
		_attacker = null;
		_target = null;
		_performGrid = null;
		_modelName = string.Empty;
		_timelineName = string.Empty;
		_damageType = DamageType.None;
		_phaseList.Clear();
		_tempData = null;
	}
}
