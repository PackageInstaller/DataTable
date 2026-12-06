using System.Collections.Generic;
using UnityEngine;

public class CDRefreshData : BattlePerformData
{
	private int _skillId = -1;

	private string _nodeId = "-1";

	private string _nodeFrom = "0";

	private string _refreshType = "0";

	private BaseUnitCtrl _unit;

	private MapGridItemCtrl _grid;

	public void Init(BaseUnitCtrl unit, int skillId, string nodeId, string counterFrom, string refreshType)
	{
		_unit = unit;
		_nodeId = nodeId;
		_skillId = skillId;
		_nodeFrom = counterFrom;
		_refreshType = refreshType;
	}

	public void Init(MapGridItemCtrl grid, int skillId, string nodeId, string counterFrom, string refreshType)
	{
		_grid = grid;
		_nodeId = nodeId;
		_skillId = skillId;
		_nodeFrom = counterFrom;
		_refreshType = refreshType;
	}

	public override void PreExcute()
	{
		CDLogic cDNode = GetCDNode();
		if (_refreshType == "0")
		{
			cDNode?.CDTrigger();
		}
		else
		{
			cDNode?.ReduceCD();
		}
	}

	public override void Undo()
	{
		CDLogic cDNode = GetCDNode();
		if (_refreshType == "0")
		{
			cDNode?.CDReady();
		}
		else
		{
			cDNode?.AddCD();
		}
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_nodeId = "-1";
		_nodeFrom = "0";
		_skillId = -1;
		_refreshType = "0";
	}

	public CDLogic GetCDNode()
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
