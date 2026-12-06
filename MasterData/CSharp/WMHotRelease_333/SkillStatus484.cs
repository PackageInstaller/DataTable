using System.Collections.Generic;

public class SkillStatus484 : BaseSkillStatus
{
	private SkillSearchUnitAroundPos _searchComponent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		int range = int.Parse(_statusInfo.ParamArr[0]);
		_searchComponent = new SkillSearchUnitAroundPos(range, isManhattan: true);
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 85);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 85);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != Target.model.dynamicId)
		{
			return;
		}
		List<int> list = _searchComponent.OnSearch(Target.model.pos);
		foreach (int item in list)
		{
			if (Target.model.dynamicId != item)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(item, onlyAlive: true);
				if (!(unitCtrl == null) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Air))
				{
					RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, unitCtrl, _statusInfo.AppendStatus.get_Item(0));
				}
			}
		}
	}
}
