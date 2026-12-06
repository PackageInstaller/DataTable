using System.Collections.Generic;
using UnityEngine;

public class CheckUnitActionInRoundLogic : BaseSkillLogic
{
	private int _skillId = -1;

	private string _nodeId = "-1";

	private string _nodeFrom = "0";

	private PerformProcessType _actionType;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_skillId = int.Parse(data.SkillParamDic.get_Item("skill_id").ToString());
		_nodeId = data.SkillParamDic.get_Item("node_id").ToString();
		_nodeFrom = data.SkillParamDic.get_Item("node_from").ToString();
		_actionType = (PerformProcessType)int.Parse(data.SkillParamDic.get_Item("action_type").ToString());
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		RecordUnitActionInRoundLogic node = GetNode();
		if (node == null)
		{
			return PerformData.NextPerform[0];
		}
		if (!node.CheckHadAction(_actionType))
		{
			return PerformData.NextPerform[0];
		}
		return PerformData.NextPerform[1];
	}

	public override void Clear()
	{
		base.Clear();
		_nodeId = "-1";
		_nodeFrom = "0";
		_skillId = -1;
	}

	public RecordUnitActionInRoundLogic GetNode()
	{
		if (_nodeFrom == "0")
		{
			BasePassiveSkillDriver basePassiveSkillDriver = _unit.skillCtrl.GetPassiveSkill(_skillId) as BasePassiveSkillDriver;
			Dictionary<string, BaseSkillLogic> skillLogicDic = basePassiveSkillDriver.GetSkillLogicDic();
			if (skillLogicDic.ContainsKey(_nodeId))
			{
				return skillLogicDic.get_Item(_nodeId) as RecordUnitActionInRoundLogic;
			}
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("没有在技能" + _skillId + "里找到RecordUnitActionInRoundLogic");
			}
			return null;
		}
		if (_nodeFrom == "1")
		{
			BaseBuffDriver baseBuffDriver = _unit.BuffContainer.GetStatus(_skillId) as BaseBuffDriver;
			Dictionary<string, BaseSkillLogic> skillLogicDic2 = baseBuffDriver.GetSkillLogicDic();
			if (skillLogicDic2.ContainsKey(_nodeId))
			{
				return skillLogicDic2.get_Item(_nodeId) as RecordUnitActionInRoundLogic;
			}
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("没有在Buff" + _skillId + "里找到RecordUnitActionInRoundLogic");
			}
			return null;
		}
		if (HotApp.inst.IsEditor)
		{
			Debug.LogError("nodeFrom类型配置错误");
		}
		return null;
	}
}
