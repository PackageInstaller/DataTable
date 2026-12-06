using System.Collections.Generic;
using UnityEngine;

public class SkillPerformMove : SkillPerformLogic
{
	private SetMoveEventParam _type;

	private GridVector _targetPos = new GridVector(0, 0);

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_type = (SetMoveEventParam)int.Parse(performData.StaticParam[0]);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		BaseUnitCtrl baseUnitCtrl = targets.get_Item(0);
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		switch (_type)
		{
		case SetMoveEventParam.BackToOrigin:
			battleData.SetMovePos(_unit.model.pos, _unit.model.pos);
			battleData.FaceTo = _unit.view.GetVirtualFaceTo();
			break;
		case SetMoveEventParam.TargetFront:
			battleData.SetMovePos(_unit.model.pos, GetTargetFrontPos(battleData, baseUnitCtrl));
			break;
		case SetMoveEventParam.TargetBack:
			battleData.SetMovePos(_unit.model.pos, GetTargetBackPos(battleData, baseUnitCtrl));
			break;
		case SetMoveEventParam.OnTarget:
			battleData.SetMovePos(_unit.model.pos, baseUnitCtrl.model.pos);
			break;
		default:
			Debug.LogError("传入了不存在的移动类型");
			BattleDataPool.Inst.ClearBattleData(battleData);
			return PerformData.NextPerform[0];
		}
		data.AppendPerform(battleData);
		return PerformData.NextPerform[0];
	}

	private GridVector GetTargetFrontPos(PerformMoveData data, BaseUnitCtrl target)
	{
		FaceTo virtualFaceTo = target.view.GetVirtualFaceTo();
		_targetPos.x = target.model.pos.x;
		_targetPos.y = target.model.pos.y;
		if (virtualFaceTo == FaceTo.Right)
		{
			_targetPos.x++;
			data.FaceTo = FaceTo.Left;
		}
		else
		{
			_targetPos.x--;
			data.FaceTo = FaceTo.Right;
		}
		return _targetPos;
	}

	private GridVector GetTargetBackPos(PerformMoveData data, BaseUnitCtrl target)
	{
		FaceTo faceTo = (data.FaceTo = target.view.GetVirtualFaceTo());
		_targetPos.x = target.model.pos.x;
		_targetPos.y = target.model.pos.y;
		if (faceTo == FaceTo.Right)
		{
			_targetPos.x--;
		}
		else
		{
			_targetPos.x++;
		}
		return _targetPos;
	}
}
