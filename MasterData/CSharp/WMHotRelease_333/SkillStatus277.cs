using UnityEngine;

public class SkillStatus277 : BaseSkillStatus, ITrigger
{
	private int _moveChangePerLayer = 1;

	private float _motorChangePerLayer = 0.2f;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_moveChangePerLayer = int.Parse(_statusInfo.ParamArr[0]);
		_motorChangePerLayer = float.Parse(_statusInfo.ParamArr[1]) * 0.01f;
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		ModifyAttribute(performData);
	}

	public override bool BeforeAddLayer(PerformData performData, int add)
	{
		if (_layer + add == _statusData.MaxLayer)
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, Target, GridTarget, StatusId);
			StatusData statusData = new StatusData();
			statusData.Id = 278;
			statusData.Duration = 2;
			statusData.TargetIsSelf = true;
			RawAddBuffCommand.CreateAndExcute(performData, Target, Target, statusData);
			return false;
		}
		return true;
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RevertAttribute(performData);
	}

	private void ModifyAttribute(PerformData performData)
	{
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
		RawChangeAttributeCommand.CreateAndExcute(performData, CasterId, Target, AttributeType.MoveValue, -_moveChangePerLayer);
		int changeValue = Mathf.FloorToInt((float)(-Target.model.GetOrigin(AttributeType.MotorValue)) * _motorChangePerLayer);
		RawChangeAttributeCommand.CreateAndExcute(performData, CasterId, Target, AttributeType.MotorValue, changeValue);
	}

	private void RevertAttribute(PerformData performData)
	{
		RawRevertAttributeCommand.CreateAndExcute(performData, CasterId, Target, AttributeType.MoveValue, -_moveChangePerLayer);
		int changeValue = Mathf.FloorToInt((float)(-Target.model.GetOrigin(AttributeType.MotorValue)) * _motorChangePerLayer);
		RawRevertAttributeCommand.CreateAndExcute(performData, CasterId, Target, AttributeType.MotorValue, changeValue);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		ShowUnitTriggerBuffEffect();
	}
}
