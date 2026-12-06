public class CheckBattleClimateLogic : BaseSkillLogic
{
	private Climate _climate;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_climate = (Climate)int.Parse(data.SkillParamDic.get_Item("climate").ToString());
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		if (MapCtrl.inst.mapData.climate == _climate)
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
	}
}
