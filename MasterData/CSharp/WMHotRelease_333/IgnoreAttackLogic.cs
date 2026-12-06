public class IgnoreAttackLogic : BaseSkillLogic
{
	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BattleEventSystem.Inst.AddEventListener(57, OnBeforeSearchTarget, this);
		return PerformData.NextPerform[0];
	}

	private void OnBeforeSearchTarget(int id, IParam param)
	{
		BeforeSearchPararm beforeSearchPararm = param as BeforeSearchPararm;
		if (_unit.model.IsEnemyForce(beforeSearchPararm.Attacker))
		{
			beforeSearchPararm.IgnoreTarget.Add(_unit.model.dynamicId, _unit.model.dynamicId);
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(57, OnBeforeSearchTarget, this);
	}
}
