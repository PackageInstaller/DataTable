public class SkillStatus439 : BaseSkillStatus
{
	private int _targetStatus1Id = 222;

	private int _changeCDSkillId = 10094;

	private int _changeCDRound = -1;

	private int _targetStatus2Id = 223;

	private int _chargePowerSkillId = 10095;

	private int _changePowerCount = 2;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_targetStatus1Id = int.Parse(_statusInfo.ParamArr[0]);
		_changeCDSkillId = int.Parse(_statusInfo.ParamArr[1]);
		_changeCDRound = int.Parse(_statusInfo.ParamArr[2]);
		_targetStatus2Id = int.Parse(_statusInfo.ParamArr[3]);
		_chargePowerSkillId = int.Parse(_statusInfo.ParamArr[4]);
		_changePowerCount = int.Parse(_statusInfo.ParamArr[5]);
		InitEventListenerInfo(67, OnStatusAdd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 67);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 67);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if ((onStatusAddParam.StatusId == _targetStatus1Id || onStatusAddParam.StatusId == _targetStatus2Id) && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			if (onStatusAddParam.StatusId == _targetStatus1Id)
			{
				ChangeActiveSkillCDData.RawChangeActiveSkillCD(onStatusAddParam.PerformData, Target, _changeCDSkillId, _changeCDRound);
			}
			else
			{
				ChargePowerData.RawChargePower(onStatusAddParam.PerformData, Target, _chargePowerSkillId, _changePowerCount);
			}
		}
	}
}
