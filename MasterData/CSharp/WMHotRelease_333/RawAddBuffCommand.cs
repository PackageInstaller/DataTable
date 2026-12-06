public class RawAddBuffCommand : RawPerformCommand
{
	private StatusData _addStatus;

	private BaseUnitCtrl _statusTarget;

	private BaseUnitCtrl _statusAttacker;

	private MapGridItemCtrl _statusGridTarget;

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, BaseUnitCtrl target, StatusData status)
	{
		RawAddBuffCommand battleData = BattleDataPool.Inst.GetBattleData<RawAddBuffCommand>();
		battleData.Init(attacker, target, null, status);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	public static void CreateAndExcute(PerformData performData, BaseUnitCtrl attacker, MapGridItemCtrl target, StatusData status)
	{
		RawAddBuffCommand battleData = BattleDataPool.Inst.GetBattleData<RawAddBuffCommand>();
		battleData.Init(attacker, null, target, status);
		battleData.PreExcute(performData);
		BattleDataPool.Inst.ClearBattleData(battleData);
	}

	private void Init(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData status)
	{
		if (!(target != null) || !target.model.isBlock)
		{
			_addStatus = status;
			_statusTarget = target;
			_statusAttacker = attacker;
			_statusGridTarget = gridTarget;
		}
	}

	public override void Clear()
	{
		base.Clear();
		_addStatus = null;
		_statusTarget = null;
		_statusAttacker = null;
		_statusGridTarget = null;
	}

	public override void PreExcute(PerformData performData)
	{
		if ((_statusTarget != null && _statusTarget.model.isBlock) || (_statusTarget != null && (_statusTarget.model.IsDead || !CheckTargetValid(_addStatus.TargetIncParam, _addStatus.TargetExcParam, _statusTarget))) || _addStatus == null)
		{
			return;
		}
		OnStatusAddParam onStatusAddParam = new OnStatusAddParam();
		onStatusAddParam.Attacker = _statusAttacker;
		onStatusAddParam.Target = _statusTarget;
		onStatusAddParam.GridTarget = _statusGridTarget;
		onStatusAddParam.StatusId = _addStatus.Id;
		onStatusAddParam.Duration = _addStatus.Duration;
		onStatusAddParam.PerformData = performData;
		if (_statusGridTarget != null)
		{
			BattleEventSystem.Inst.DispatchEvent(129, onStatusAddParam);
		}
		else
		{
			BattleEventSystem.Inst.DispatchEvent(81, onStatusAddParam);
		}
		SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(_addStatus.Id);
		if (!skillStatusInfo.CannotBeImmunized && onStatusAddParam.IsImmune)
		{
			return;
		}
		BaseBuffContainer baseBuffContainer = ((!(_statusTarget == null)) ? _statusTarget.BuffContainer : _statusGridTarget.BuffContainer);
		if (!skillStatusInfo.CannotBeImmunized && baseBuffContainer.CheckImmuneBuff(skillStatusInfo.Tags))
		{
			return;
		}
		if (onStatusAddParam.Duration != 0 && _addStatus.Duration != onStatusAddParam.Duration)
		{
			_addStatus = new StatusData(_addStatus);
			_addStatus.Duration = onStatusAddParam.Duration;
		}
		BaseSkillStatus status = baseBuffContainer.GetStatus(_addStatus.Id);
		if (status != null && status.statusData.MaxLayer == 1)
		{
			ChangeBuffDuration(performData, _addStatus.Id, _addStatus.Duration);
			return;
		}
		if (status != null)
		{
			int remainLayer = status.GetRemainLayer();
			if (remainLayer == 0)
			{
				if (_addStatus.Duration > 0)
				{
					ChangeBuffDuration(performData, _addStatus.Id, _addStatus.Duration);
				}
				return;
			}
			int num = ((remainLayer > _addStatus.Layer) ? _addStatus.Layer : remainLayer);
			if (status.BeforeAddLayer(performData, num))
			{
				RawAddBuffLayerCommand.CreateAndExcute(performData, _statusAttacker, _statusTarget, _statusGridTarget, _addStatus.Id, num);
				ChangeBuffDuration(performData, _addStatus.Id, _addStatus.Duration);
			}
			return;
		}
		if (_statusGridTarget != null && baseBuffContainer.GetBuffCount() > 0)
		{
			baseBuffContainer.ClearBuffCanBeCovered(performData, null, _statusGridTarget);
		}
		AddBuffData battleData = BattleDataPool.Inst.GetBattleData<AddBuffData>();
		battleData.AddStatus = _addStatus;
		battleData.StatusAttacker = _statusAttacker;
		battleData.StatusTarget = _statusTarget;
		battleData.StatusGridTarget = _statusGridTarget;
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		BaseSkillStatus status2 = baseBuffContainer.GetStatus(_addStatus.Id);
		status2.Execute(performData);
		baseBuffContainer.CheckDisperseBuff(performData, _statusTarget, _statusGridTarget, status2.Tags);
		if (_statusGridTarget != null)
		{
			BattleEventSystem.Inst.DispatchEvent(130, onStatusAddParam);
		}
		else
		{
			BattleEventSystem.Inst.DispatchEvent(67, onStatusAddParam);
		}
	}

	private static bool CheckTargetValid(int[][] incParam, int[][] excParam, BaseUnitCtrl target)
	{
		if (incParam != null)
		{
			return CheckTargetParam(incParam, target);
		}
		if (excParam != null)
		{
			return !CheckTargetParam(excParam, target);
		}
		return true;
	}

	private static bool CheckTargetParam(int[][] param, BaseUnitCtrl target)
	{
		if (param == null)
		{
			return true;
		}
		bool flag = param[0][0] == -1 || target.model.ArmyTypes.Contains((ArmyType)param[0][0]);
		for (int i = 1; i < param[0].Length; i++)
		{
			flag = flag || target.model.ArmyTypes.Contains((ArmyType)param[0][i]);
		}
		bool flag2 = param[1][0] == -1 || target.model.ArmySoldier == (ArmySoldier)param[1][0];
		for (int j = 1; j < param[1].Length; j++)
		{
			flag2 = flag2 || target.model.ArmySoldier == (ArmySoldier)param[1][j];
		}
		bool flag3 = param[2][0] == -1 || target.model.ArmySpecify == (ArmySpecify)param[2][0];
		for (int k = 1; k < param[2].Length; k++)
		{
			flag3 = flag3 || target.model.ArmySpecify == (ArmySpecify)param[2][k];
		}
		return flag && flag2 && flag3;
	}

	private void ChangeBuffDuration(PerformData performData, int statusId, int duration)
	{
		ChangeBuffDurationData battleData = BattleDataPool.Inst.GetBattleData<ChangeBuffDurationData>();
		battleData.Unit = _statusTarget;
		battleData.GridTarget = _statusGridTarget;
		battleData.StatusId = statusId;
		battleData.NewDuration = duration;
		battleData.PreExcute();
		performData.AppendPerform(battleData);
	}
}
