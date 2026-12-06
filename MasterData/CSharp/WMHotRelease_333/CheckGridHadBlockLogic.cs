public class CheckGridHadBlockLogic : BaseSkillLogic
{
	private int _blockId = -1;

	private bool _checkCurrentUnitGrid;

	private bool _checkCurrentGrid;

	private bool _checkTargetGrid;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("block_id"))
		{
			_blockId = int.Parse(data.SkillParamDic.get_Item("block_id").ToString());
		}
		if (data.SkillParamDic.ContainsKey("check_current_unit_grid"))
		{
			_checkCurrentUnitGrid = data.SkillParamDic.get_Item("check_current_unit_grid").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("check_current_grid"))
		{
			_checkCurrentGrid = data.SkillParamDic.get_Item("check_current_grid").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("check_target_grid"))
		{
			_checkTargetGrid = data.SkillParamDic.get_Item("check_target_grid").ToString() == "1";
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		MapGridItemCtrl mapGridItemCtrl = null;
		if (_checkCurrentUnitGrid && _unit != null)
		{
			GridVector pos = _unit.model.pos;
			mapGridItemCtrl = MapCtrl.inst.gridCtrl.GetByPos(pos);
		}
		if (_checkCurrentGrid && _grid != null)
		{
			GridVector pos2 = _unit.model.pos;
			mapGridItemCtrl = MapCtrl.inst.gridCtrl.GetByPos(pos2);
		}
		if (_checkTargetGrid && inputData.Target != null)
		{
			GridVector pos3 = inputData.Target.model.pos;
			mapGridItemCtrl = MapCtrl.inst.gridCtrl.GetByPos(pos3);
		}
		if (mapGridItemCtrl == null)
		{
			return PerformData.NextPerform[0];
		}
		if (mapGridItemCtrl.block == null)
		{
			return PerformData.NextPerform[0];
		}
		if (_blockId != -1)
		{
			return PerformData.NextPerform[1];
		}
		if (mapGridItemCtrl.block.model.cardId == _blockId)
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
