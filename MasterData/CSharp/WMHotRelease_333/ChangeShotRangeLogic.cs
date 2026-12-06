using UnityEngine;

public class ChangeShotRangeLogic : BaseSkillLogic
{
	private int _skillId = -1;

	private int _changeRange;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_skillId = int.Parse(data.SkillParamDic.get_Item("skill_id").ToString());
		_changeRange = int.Parse(data.SkillParamDic.get_Item("change_range").ToString());
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl target = inputData.Target;
		if (_skillId == -1)
		{
			ChangeShotRangeData.RawChangeShootRange(data, target, _changeRange, -1);
		}
		else
		{
			ActiveSkillCtrl activeSkill = target.skillCtrl.GetActiveSkill(_skillId);
			if (activeSkill == null)
			{
				if (HotApp.inst.IsEditor)
				{
					Debug.LogError("技能不存在，ID：" + _skillId);
				}
			}
			else
			{
				ChangeShotRangeData.RawChangeShootRange(data, target, _changeRange, _skillId);
			}
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_skillId = -1;
		_changeRange = 0;
	}
}
