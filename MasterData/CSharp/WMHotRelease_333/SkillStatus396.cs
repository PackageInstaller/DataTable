using System.Collections.Generic;

public class SkillStatus396 : BaseSkillStatus, ITrigger
{
	private int _addViewValue;

	private int _changeViewPerLayer = 1;

	private List<int> _selfRecords = new List<int>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_changeViewPerLayer = int.Parse(_statusInfo.ParamArr[0]);
		_addViewValue = _changeViewPerLayer * _layer;
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
	}

	protected override void UpdateLayer(int oldLayer, int newLayer)
	{
		int num = newLayer - oldLayer;
		int num2 = _changeViewPerLayer * num;
		_addViewValue += num2;
		Target.model.FieldOfViewChange(num2);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 1, null, finishOnTrigger: false);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			Target.model.FieldOfViewChange(_addViewValue);
		}
		else
		{
			Target.model.FieldOfViewChange(_addViewValue * -1);
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			Target.model.FieldOfViewChange(_addViewValue * -1);
		}
		else
		{
			Target.model.FieldOfViewChange(_addViewValue);
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _selfRecords.Undo();
		if (num != -1)
		{
			_addViewValue = num;
		}
	}

	public override void Record()
	{
		base.Record();
		_selfRecords.Record(_addViewValue);
	}
}
