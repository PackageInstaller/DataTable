using System.Collections.Generic;

public class SkillStatus334 : BaseSkillStatus
{
	private List<GridVector> _DX58Range;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
		InitEventListenerInfo(3, OnUnitReachGrid, this);
		if (_DX58Range == null)
		{
			_DX58Range = MapGridLayout.inst.dx58Range;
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

	private void OnUnitReachGrid(int eventId, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (_DX58Range.ContainsGridVector(Target.model.pos))
		{
			List<BaseSkillStatus> hadTagBuff = Target.BuffContainer.GetHadTagBuff(BuffTag.Climate_2_BuffTag);
			for (int i = 0; i < hadTagBuff.Count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, Target, null, hadTagBuff.get_Item(i).StatusId);
				TwoIntNumberEvtParam twoIntNumberEvtParam = new TwoIntNumberEvtParam();
				twoIntNumberEvtParam.param1 = Target.model.dynamicId;
				twoIntNumberEvtParam.param2 = 0;
				BattleEventSystem.Inst.DispatchEvent(89, twoIntNumberEvtParam);
			}
		}
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type == PerformProcessType.AttackBack || battleUnitActEndAddBuff.Type == PerformProcessType.SkillBack)
		{
			return;
		}
		BaseUnitCtrl processAttacker = battleUnitActEndAddBuff.ProcessAttacker;
		if (processAttacker.model.dynamicId == Target.model.dynamicId && !_DX58Range.ContainsGridVector(processAttacker.model.pos) && !processAttacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
		{
			StatusData statusData = statusInfo.AppendStatus.get_Item(0);
			StatusData statusData2 = new StatusData();
			statusData2.Id = statusData.Id;
			statusData2.Duration = statusData.Duration;
			int num = processAttacker.BuffContainer.GetStatus(statusData.Id)?.GetLayer() ?? 0;
			if (num < 4)
			{
				float num2 = BattleProbabilityNumManager.Inst.GetNum();
				num = ((num2 < 0.5f) ? 1 : 2);
			}
			else
			{
				num = 1;
			}
			statusData2.Layer = num;
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, null, processAttacker, statusData2);
		}
	}
}
