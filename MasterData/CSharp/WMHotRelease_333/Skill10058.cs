using System.Collections.Generic;

public class Skill10058 : ActiveSkillCtrl
{
	private GridVector _buffPos = GridVector.zero;

	private List<ArmyType> _armtTypes = new List<ArmyType>(3)
	{
		ArmyType.Land,
		ArmyType.Air,
		ArmyType.Sea
	};

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		FaceTo virtualFaceTo = _unit.view.GetVirtualFaceTo();
		GridVector pos = _unit.model.pos;
		_buffPos.y = pos.y;
		if (virtualFaceTo == FaceTo.Left)
		{
			_buffPos.x = pos.x - 1;
		}
		else
		{
			_buffPos.x = pos.x + 1;
		}
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_buffPos);
		if (byPos != null && !byPos.data.IsCannotStay(_armtTypes, _unit.model.unitForce, canWalkOnTheSea: false))
		{
			RawAddBuffCommand.CreateAndExcute(data, _unit, byPos, SkillInfo.skBase.BuffData.get_Item(0));
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	protected override void CheckAddGridBuff(PerformData data, List<MapGridItemCtrl> targets)
	{
	}

	public override void Clear()
	{
		base.Clear();
	}
}
