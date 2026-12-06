using System.Collections.Generic;

public class TowerDefenseModeCtrl : NormalModeCtrl
{
	public TowerDefenseModeCtrl()
	{
		BattleEventSystem.Inst.AddEventListener(0, OnRoundBegin, this);
	}

	private void OnRoundBegin(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (battleRoundEvtParam.currentRound != 1)
		{
			return;
		}
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces, exceptBlock: true);
		foreach (BaseUnitCtrl item in allAliveUnitByType)
		{
			ForbidMoveSkill(item);
		}
		List<BaseUnitCtrl> allAliveUnitByType2 = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.enemyUnitForces, exceptBlock: true);
		foreach (BaseUnitCtrl item2 in allAliveUnitByType2)
		{
			ForbidMoveSkill(item2);
		}
	}

	private void ForbidMoveSkill(BaseUnitCtrl unit)
	{
		Dictionary<int, ActiveSkillCtrl> allActiveSkill = unit.skillCtrl.GetAllActiveSkill();
		foreach (KeyValuePair<int, ActiveSkillCtrl> item in allActiveSkill)
		{
			if (item.Value.SkillInfo.skBase.SkillTagList.Contains(SkillTag.TowerDefenseForbidSkill))
			{
				item.Value.InActive();
			}
		}
	}

	public override void OnDestroy()
	{
		BattleEventSystem.Inst.RemoveEventListener(0, OnRoundBegin, this);
		base.OnDestroy();
	}
}
