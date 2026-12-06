using System.Collections.Generic;

public class SkillStatus472 : BaseSkillStatus
{
	private int _distance = 2;

	private SkillSearchUnitAroundPos _searchComponent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_searchComponent = new SkillSearchUnitAroundPos(_distance, isManhattan: true);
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
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId != Target.model.dynamicId)
		{
			return;
		}
		List<int> list = _searchComponent.OnSearch(Target.model.pos);
		int num = 0;
		foreach (int item in list)
		{
			if (Target.model.dynamicId != item)
			{
				BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(item, onlyAlive: true);
				if (!(unitCtrl == null) && Target.model.IsEnemyForce(unitCtrl.model.unitForce))
				{
					num++;
				}
			}
		}
		if (num >= 2 && (int)Target.model.Armor > 0)
		{
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, Target, _statusInfo.AppendStatus.get_Item(0));
		}
	}
}
