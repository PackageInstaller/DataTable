using System.Collections.Generic;

public class ShowGridBombLogic : BaseSkillLogic
{
	private bool _isTargetField;

	private bool _needTimeLineEvent = true;

	private GridRangeType _gridRangeType;

	private Dictionary<GridFilterType, List<string>> _rangeGridsFilter = new Dictionary<GridFilterType, List<string>>();

	private List<GridVector> _ranges;

	private string _effectName = string.Empty;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("is_target_field"))
		{
			_isTargetField = data.SkillParamDic.get_Item("is_target_field").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("need_timeline_event"))
		{
			_needTimeLineEvent = data.SkillParamDic.get_Item("need_timeline_event").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("effect_name"))
		{
			_effectName = data.SkillParamDic.get_Item("effect_name").ToString();
		}
		string text = data.SkillParamDic.get_Item("range_grids").ToString();
		string[] array = text.Split(';');
		try
		{
			_gridRangeType = (GridRangeType)int.Parse(array[0]);
		}
		catch
		{
			_gridRangeType = GridRangeType.Manhattan;
		}
		_ranges = MapGridRange.CalcRange(text);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		GridVector centerPos;
		if (_isTargetField)
		{
			if (inputData.HitPos != null && !inputData.HitPos.IsInvalid)
			{
				centerPos = inputData.HitPos;
			}
			else
			{
				BaseUnitCtrl baseUnitCtrl = ((inputData.Targets.Count <= 0) ? inputData.Target : inputData.Targets.get_Item(0));
				BaseUnitCtrl baseUnitCtrl2 = baseUnitCtrl;
				centerPos = baseUnitCtrl2.model.pos;
			}
		}
		else
		{
			centerPos = _unit.model.pos;
		}
		SkillIndicatorData skillRange = SkillIndicator.GetSkillRange(_unit.model, centerPos, SkillType.Attack, MapGridType.Bomb, _gridRangeType, _rangeGridsFilter, _ranges);
		List<GridVector> redPos = skillRange.GetRedPos(centerPos);
		GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
		battleData.TimelineEvent = ((!_needTimeLineEvent) ? string.Empty : "bombOnGrids");
		battleData.CreateRandomBomb(_unit, redPos, _effectName);
		data.AppendPerform(battleData);
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_isTargetField = false;
	}
}
