using System.Collections.Generic;

public class BattleFieldSkill_Climate : BaseSkillCtrl
{
	public virtual void Start(SkillInfo skillInfo)
	{
		_skillInfo = skillInfo;
		BattleEventSystem.Inst.AddEventListener(8, OnUnitEntry, this);
		BattleEventSystem.Inst.AddEventListener(0, OnNextRound, this);
	}

	public override void End(PerformData performData)
	{
		BattleEventSystem.Inst.RemoveEventListener(8, OnUnitEntry, this);
		BattleEventSystem.Inst.RemoveEventListener(0, OnNextRound, this);
	}

	private void SetStatus(PerformData performData, BaseUnitCtrl target)
	{
		int count = _skillInfo.skBase.BuffData.Count;
		for (int i = 0; i < count; i++)
		{
			StatusData status = _skillInfo.skBase.BuffData.get_Item(i);
			RawAddBuffCommand.CreateAndExcute(performData, null, target, status);
		}
	}

	private void OnNextRound(int eventId, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		int currentRound = battleRoundEvtParam.currentRound;
		if (currentRound == 1)
		{
			List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls();
			for (int i = 0; i < allAliveUnitCtrls.Count; i++)
			{
				SetStatus(battleRoundEvtParam.PerformData, allAliveUnitCtrls.get_Item(i));
			}
		}
	}

	private void OnUnitEntry(int eventId, IParam param)
	{
		if (RoundManager.inst.CurRound != 0)
		{
			BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
			int dynamicId = battleRoleEnterEvtParam.DynamicId;
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(dynamicId);
			SetStatus(battleRoleEnterEvtParam.PerformData, unitCtrl);
		}
	}
}
