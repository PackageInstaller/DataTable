using System.Collections.Generic;

public class SkillStatus214 : BaseSkillStatus
{
	private int _distance;

	private int _percent;

	private List<BaseUnitCtrl> targets = new List<BaseUnitCtrl>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_distance = int.Parse(_statusInfo.ParamArr[0]);
		_percent = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(88, OnBeforeChangeRound, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 88);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 88);
	}

	private void OnBeforeChangeRound(int id, IParam param)
	{
		BeforeChangeRoundParam beforeChangeRoundParam = param as BeforeChangeRoundParam;
		AddDamageInfo(beforeChangeRoundParam.PerformData);
		RawRemoveBuffCommand.CreateAndExcute(beforeChangeRoundParam.PerformData, Target, null, StatusId);
	}

	private void AddDamageInfo(PerformData performData)
	{
		List<GridVector> rangeGrids = GridVectorHelper.GetRangeGrids(_distance, Target.model.pos);
		targets.Clear();
		if (Target.model.ArmyTypes.Contains(ArmyType.Air))
		{
			targets.Add(Target);
		}
		for (int i = 0; i < rangeGrids.Count; i++)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(rangeGrids.get_Item(i));
			if (byPos != null && byPos.hasUnit && byPos.curUnit.ArmyTypes.Contains(ArmyType.Air))
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
				targets.Add(unitCtrl);
			}
		}
		for (int j = 0; j < targets.Count; j++)
		{
			DamageCheck.DamageDataWithoutTimeline(performData, _attacker, targets.get_Item(j), DamageType.Splash, _percent, string.Empty);
		}
		for (int k = 0; k < targets.Count; k++)
		{
			DamageCheck.CheckTargetDefeat(performData, targets.get_Item(k), -1, addCheckPoint: false);
		}
	}
}
