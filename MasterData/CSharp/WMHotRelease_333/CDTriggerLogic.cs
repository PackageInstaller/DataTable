using System.Collections.Generic;
using UnityEngine;

public class CDTriggerLogic : BaseSkillLogic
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
		CDRefreshData battleData = BattleDataPool.Inst.GetBattleData<CDRefreshData>();
		if (_grid != null)
		{
			battleData.Init(_grid, PerformData.SkillId, _nodeId, _nodeFrom, "0");
		}
		else
		{
			battleData.Init(_unit, PerformData.SkillId, _nodeId, _nodeFrom, "0");
		}
		battleData.PreExcute();
		data.AppendPerform(battleData);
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
				Debug.LogError("没有在技能" + _skillId + "里找到CDLogic");
			}
			return null;
		}
		if (_nodeFrom == "1")
		{
			BaseBuffContainer baseBuffContainer = ((!(_unit == null)) ? _unit.BuffContainer : _grid.BuffContainer);
			BaseBuffDriver baseBuffDriver = baseBuffContainer.GetStatus(_skillId) as BaseBuffDriver;
			Dictionary<string, BaseSkillLogic> skillLogicDic2 = baseBuffDriver.GetSkillLogicDic();
			if (skillLogicDic2.ContainsKey(_nodeId))
			{
				return skillLogicDic2.get_Item(_nodeId) as CDLogic;
			}
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("没有在Buff" + _skillId + "里找到CDLogic");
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
