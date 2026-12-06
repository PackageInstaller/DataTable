using System;
using System.Collections.Generic;

public class PlayTimeLineLogic : BaseSkillLogic
{
	protected Dictionary<string, BaseSkillLogic> _phaseLogicDic = new Dictionary<string, BaseSkillLogic>();

	private string _timelineName = string.Empty;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_timelineName = data.SkillParamDic.get_Item("timeline_name").ToString();
		if (!PerformData.SkillParamDic.ContainsKey("phase_node_arr"))
		{
			return;
		}
		Dictionary<string, object> dictionary = PerformData.SkillParamDic.get_Item("phase_node_arr") as Dictionary<string, object>;
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			SkillPerformData skillPerformData = new SkillPerformData(item.Value, data.SkillId, data.SkillLv, data.SkillType);
			BaseSkillLogic baseSkillLogic = Activator.CreateInstance(Type.GetType(skillPerformData.SkillPerformName)) as BaseSkillLogic;
			baseSkillLogic.Init(skillPerformData, unit, grid);
			_phaseLogicDic.Add(skillPerformData.Id, baseSkillLogic);
		}
	}

	private void GetTimelinePhaseList(PerformData data, NodeInputData inputData)
	{
		if (_phaseLogicDic.Count != 0)
		{
			string text = "0";
			do
			{
				text = _phaseLogicDic.get_Item(text).Excute(data, inputData);
			}
			while (!(text == "-1") && CheckNextPerformId(_phaseLogicDic, text));
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		GetTimelinePhaseList(data, inputData);
		List<string> phaseList = ((inputData.TimelinePhases.Count <= 0) ? null : inputData.TimelinePhases);
		if (inputData.Target != null || inputData.Targets.Count > 0)
		{
			BaseUnitCtrl target = ((!(inputData.Target == null)) ? inputData.Target : inputData.Targets.get_Item(0));
			RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, _timelineName, DamageType.SkillDamage, phaseList);
		}
		else if (inputData.GridTarget != null || inputData.GridTargets.Count > 0)
		{
			MapGridItemCtrl performGrid = ((inputData.GridTarget != null) ? inputData.GridTarget : inputData.GridTargets.get_Item(0));
			RawPlayTimeLineCommand.CreateAndExcute(data, performGrid, _unit.model.ModelName, _timelineName);
		}
		else
		{
			RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, _timelineName, DamageType.SkillDamage, phaseList);
		}
		return PerformData.NextPerform[0];
	}
}
