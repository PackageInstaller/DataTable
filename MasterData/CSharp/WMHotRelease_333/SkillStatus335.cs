using System.Collections.Generic;

public class SkillStatus335 : BaseSkillStatus
{
	private List<GridVector> _DX83Range;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
		InitEventListenerInfo(3, OnUnitReachGrid, this);
		if (_DX83Range == null)
		{
			_DX83Range = MapGridLayout.inst.dx83Range;
		}
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 85);
		AddEventListener(performData, 3);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 85);
		RemoveEventListener(performData, 3);
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Type != PerformProcessType.SkillBack)
		{
			BaseUnitCtrl processAttacker = battleUnitActEndAddBuff.ProcessAttacker;
			if (processAttacker.model.dynamicId == Target.model.dynamicId && !_DX83Range.ContainsGridVector(processAttacker.model.pos) && !processAttacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
			{
				StatusData status = statusInfo.AppendStatus.get_Item(0);
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, processAttacker, status);
			}
		}
	}

	private void OnUnitReachGrid(int eventId, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (_DX83Range.ContainsGridVector(Target.model.pos))
		{
			List<BaseSkillStatus> hadTagBuff = Target.BuffContainer.GetHadTagBuff(BuffTag.Cold_BuffTag);
			for (int i = 0; i < hadTagBuff.Count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, Target, null, hadTagBuff.get_Item(i).StatusId);
			}
		}
	}
}
