using System.Collections.Generic;

public class WeatherBuff_5 : BaseSkillStatus, ITrigger
{
	private int _moveStep;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(15, OnUnitActEnd, this);
		InitEventListenerInfo(21, OnRoundEnd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 15);
		AddEventListener(performData, 21);
		ChangeToSnowStormAI();
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 15);
		RemoveEventListener(performData, 21);
		RevertAI();
	}

	private void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId == Target.model.dynamicId)
		{
			RawTriggerCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		GridVector pos = Target.model.pos;
		GridVector lastPos = Target.model.lastPos;
		try
		{
			List<GridVector> list = GridPathHelper.FindPathInWalkableGrids(Target.model.curWalkablePos, Target, lastPos, pos);
			_moveStep = list.Count;
		}
		catch
		{
			_moveStep = 0;
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		_moveStep = 0;
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	private void OnRoundEnd(int id, IParam param)
	{
		if (_moveStep != 0)
		{
			RoundEndParam roundEndParam = param as RoundEndParam;
			StatusData statusData = _statusInfo.AppendStatus.get_Item(0);
			statusData.Layer = _moveStep;
			RawAddBuffCommand.CreateAndExcute(roundEndParam.PerformData, null, Target, statusData);
			_moveStep = 0;
		}
	}

	private void ChangeToSnowStormAI()
	{
		if (Target.model.ArmySoldier != ArmySoldier.RepairVehicle)
		{
			Target.model.DisableAttack();
			ActiveSkillCtrl.ChangeAttackActiveSkillState(Target, active: false);
		}
	}

	private void RevertAI()
	{
		if (Target.model.ArmySoldier != ArmySoldier.RepairVehicle)
		{
			Target.model.EnableAttack();
			ActiveSkillCtrl.ChangeAttackActiveSkillState(Target, active: true);
		}
	}
}
