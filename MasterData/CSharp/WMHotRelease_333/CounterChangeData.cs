using System.Collections.Generic;
using UnityEngine;

public class CounterChangeData : BattlePerformData
{
	private int _skillId = -1;

	private int _changeCount = 1;

	private string _changeType = "0";

	private string _nodeId = "-1";

	private string _nodeFrom = "0";

	private BaseUnitCtrl _unit;

	private MapGridItemCtrl _grid;

	private int _oldTimes;

	public void Init(BaseUnitCtrl unit, int skillId, string counterId, string counterFrom, string changeType, int changeCount)
	{
		_unit = unit;
		_nodeId = counterId;
		_skillId = skillId;
		_nodeFrom = counterFrom;
		_changeCount = changeCount;
		_changeType = changeType;
	}

	public void Init(MapGridItemCtrl grid, int skillId, string counterId, string counterFrom, string changeType, int changeCount)
	{
		_grid = grid;
		_nodeId = counterId;
		_skillId = skillId;
		_nodeFrom = counterFrom;
		_changeCount = changeCount;
		_changeType = changeType;
	}

	public override void PreExcute()
	{
		CounterLogic counter = GetCounter();
		if (counter != null)
		{
			if (_changeType == "0")
			{
				counter?.ReduceTimes(_changeCount);
				return;
			}
			if (_changeType == "1")
			{
				counter?.AddTimes(_changeCount);
				return;
			}
			_oldTimes = counter.GetCounterTimes();
			counter?.SetTimes(_changeCount);
		}
	}

	public override void Undo()
	{
		CounterLogic counter = GetCounter();
		if (counter != null)
		{
			if (_changeType == "0")
			{
				counter?.AddTimes(_changeCount);
			}
			else if (_changeType == "1")
			{
				counter?.ReduceTimes(_changeCount);
			}
			else
			{
				counter?.SetTimes(_oldTimes);
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_nodeId = "-1";
		_nodeFrom = "0";
		_skillId = -1;
		_changeCount = 1;
		_changeType = "0";
		_oldTimes = 0;
	}

	public CounterLogic GetCounter()
	{
		if (_nodeFrom == "0")
		{
			BasePassiveSkillDriver basePassiveSkillDriver = _unit.skillCtrl.GetPassiveSkill(_skillId) as BasePassiveSkillDriver;
			Dictionary<string, BaseSkillLogic> skillLogicDic = basePassiveSkillDriver.GetSkillLogicDic();
			if (skillLogicDic.ContainsKey(_nodeId))
			{
				return skillLogicDic.get_Item(_nodeId) as CounterLogic;
			}
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("没有在技能" + _skillId + "里找到CounterLogic");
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
				return skillLogicDic2.get_Item(_nodeId) as CounterLogic;
			}
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("没有在Buff" + _skillId + "里找到CounterLogic");
			}
			return null;
		}
		if (HotApp.inst.IsEditor)
		{
			Debug.LogError("counterFrom类型配置错误");
		}
		return null;
	}
}
