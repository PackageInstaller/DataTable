public class ReduceBuffLayerLogic : BaseSkillLogic
{
	private int _buffId = -1;

	private int _reduceLayer = 1;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_buffId = int.Parse(data.SkillParamDic.get_Item("buff_id").ToString());
		if (data.SkillParamDic.ContainsKey("layer"))
		{
			_reduceLayer = int.Parse(data.SkillParamDic.get_Item("layer").ToString());
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		BaseUnitCtrl target = inputData.Target;
		if (!target.model.IsDead)
		{
			RawReduceBuffLayerCommand.CreateAndExcute(data, target, _buffId, _reduceLayer);
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_buffId = -1;
		_reduceLayer = 1;
	}
}
