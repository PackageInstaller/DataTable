public class SkillDX59_OnBuildDestroyBuff : BaseSkillStatus
{
	private string _param = string.Empty;

	public SkillDX59_OnBuildDestroyBuff(string param, MapGridItemCtrl gridTarget)
	{
		UndoCtrl.inst.Add(this);
		GridTarget = gridTarget;
		StatusId = 10059;
		_param = param;
		InitEventListenerInfo(4, OnUnitDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 4);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 4);
	}

	private void OnUnitDead(int eventId, IParam param)
	{
		if (_param == "0;0" || _param == "0")
		{
			return;
		}
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		int victimDynamicId = battleUnitDeadEvtParam.victimDynamicId;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(victimDynamicId);
		if (!(unitCtrl == null) && unitCtrl.model.isBlock && !(unitCtrl.model.pos != GridTarget.gridPos))
		{
			WaitPerformData battleData = BattleDataPool.Inst.GetBattleData<WaitPerformData>();
			battleData.wait = 0.2f;
			battleUnitDeadEvtParam.PerformData.AppendPerform(battleData);
			string[] array = _param.Split(';');
			if (array[0] != "0")
			{
				RawSummonByGridParamCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, array[0], GridTarget.gridPos);
			}
			else if (array.Length > 1)
			{
				UnitFactory.CreateBlockOfWZD(battleUnitDeadEvtParam.PerformData, unitCtrl.model.pos, array[1]);
			}
			RawRemoveBuffCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, GridTarget, StatusId);
		}
	}
}
