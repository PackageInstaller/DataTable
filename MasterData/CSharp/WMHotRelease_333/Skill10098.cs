using System.Collections.Generic;

public class Skill10098 : ActiveSkillCtrl
{
	private int _costStatusId;

	private int _costLayer = 3;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		_costStatusId = int.Parse(skill.skBase.SkillParameter[1]);
		_costLayer = int.Parse(skill.skBase.SkillParameter[2]);
		base.Init(skill, unit);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		base.GetSkillPerform(data, targets, dynamicParam, hitPos);
		BaseSkillStatus status = _unit.BuffContainer.GetStatus(_costStatusId);
		if (status != null)
		{
			int num = _costLayer;
			int layer = status.GetLayer();
			if (layer < num)
			{
				num = layer;
			}
			RawReduceBuffLayerCommand.CreateAndExcute(data, _unit, _costStatusId, num);
			StatusData statusData = SkillInfo.skBase.BuffData.get_Item(0);
			statusData.Layer = num;
			AddBuffCommand(data, _unit, targets.get_Item(0), statusData);
			StatusData statusData2 = SkillInfo.skBase.BuffData.get_Item(1);
			statusData2.Layer = num;
			AddBuffCommand(data, _unit, _unit, statusData2);
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	public override void Clear()
	{
		base.Clear();
	}
}
