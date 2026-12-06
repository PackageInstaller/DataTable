using System.Collections.Generic;
using UnityEngine;

public class CheckCDLogic : BaseSkillLogic
{
	private int _skillId = -1;

	private string _nodeId = "-1";

	private string _nodeFrom = "0";

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_skillId = int.Parse(data.SkillParamDic.get_Item("skill_id").ToString());
		_nodeId = data.SkillParamDic.get_Item("node_id").ToString();
		_nodeFrom = data.SkillParamDic.get_Item("node_from").ToString();
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		CDLogic node = GetNode();
		if (node == null)
		{
			return PerformData.NextPerform[0];
		}
		if (node.GetCurrentCD() > 0)
		{
			return PerformData.NextPerform[1];
		}
		return PerformData.NextPerform[0];
	}

	public override void Clear()
	{
		base.Clear();
		_nodeId = "-1";
		_nodeFrom = "0";
		_skillId = -1;
	}

	public CDLogic GetNode()
	{
		if (_nodeFrom == "0")
		{
			BasePassiveSkillDriver basePassiveSkillDriver = _unit.skillCtrl.GetPassiveSkill(_skillId) as BasePassiveSkillDriver;
			Dictionary<string, BaseSkillLogic> skillLogicDic = basePassiveSkillDriver.GetSkillLogicDic();
			if (skillLogicDic.ContainsKey(_nodeId))
			{
				return skillLogicDic.get_Item(_nodeId) as CDLogic;
			}
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("没有在技能" + _skillId + "里找到RecordUnitActionInRoundLogic");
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
