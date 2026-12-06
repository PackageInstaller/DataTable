using System.Collections.Generic;
using UnityEngine;

public class SkillStatus241 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		StatusData statusData2 = new StatusData(statusData);
		statusData2.Duration = 0;
		base.InitStatus(attacker, target, gridTarget, statusData2, statusInfo);
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
		InitEventListenerInfo(13, OnUnitBeforeShowWalkablePos, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 50);
		AddEventListener(performData, 13);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 50);
		RemoveEventListener(performData, 13);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (!(performCheckParam.ProcessAttacker != Target) && performCheckParam.Type == PerformProcessType.Move)
		{
			List<GridVector> path = GridPathHelper.inst.GetPath(Target.view.GetViewPos(), Target.model.dynamicId);
			int count = path.Count;
			if (_layer - count <= 0)
			{
				BattleEventParam.OnlyUnitIdEvtParam.dynamicId = Target.model.dynamicId;
				BattleEventParam.OnlyUnitIdEvtParam.PerformData = performCheckParam.PerformData;
				BattleEventSystem.Inst.DispatchEvent(96, BattleEventParam.OnlyUnitIdEvtParam);
			}
			else
			{
				RawReduceBuffLayerCommand.CreateAndExcute(performCheckParam.PerformData, Target, StatusId, count);
			}
		}
	}

	private void OnUnitBeforeShowWalkablePos(int id, IParam param)
	{
		BeforeUpdateWalkablePosParam beforeUpdateWalkablePosParam = param as BeforeUpdateWalkablePosParam;
		if (beforeUpdateWalkablePosParam.DynamicId == Target.model.dynamicId)
		{
			beforeUpdateWalkablePosParam.maxMoveValue = Mathf.Max(0, _layer);
		}
	}
}
