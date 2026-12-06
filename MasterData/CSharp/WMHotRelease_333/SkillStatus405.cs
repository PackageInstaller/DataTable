public class SkillStatus405 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(127, OnAfterTeamWork, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 127);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 127);
	}

	public void OnAfterTeamWork(int id, IParam param)
	{
		OnCheckTeamWorkParam onCheckTeamWorkParam = param as OnCheckTeamWorkParam;
		if (!onCheckTeamWorkParam.Target.model.IsDead)
		{
			return;
		}
		int dynamicId = Target.model.dynamicId;
		if (onCheckTeamWorkParam.Attacker.model.dynamicId == dynamicId)
		{
			return;
		}
		foreach (BaseUnitCtrl friend in onCheckTeamWorkParam.Friends)
		{
			if (friend.model.dynamicId == dynamicId)
			{
				RawAddBuffCommand.CreateAndExcute(onCheckTeamWorkParam.PerformData, Target, onCheckTeamWorkParam.Attacker, _statusInfo.AppendStatus.get_Item(0));
			}
		}
	}
}
