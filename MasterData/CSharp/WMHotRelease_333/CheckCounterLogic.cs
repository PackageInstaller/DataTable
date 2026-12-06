using System.Collections.Generic;
using UnityEngine;

public class CheckCounterLogic : BaseSkillLogic
{
	private int _skillId = -1;

	private string _counterId = "-1";

	private string _counterFrom = "0";

	private int _checkCount;

	private string _compareType = "-10";

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_skillId = int.Parse(data.SkillParamDic.get_Item("skill_id").ToString());
		_counterId = data.SkillParamDic.get_Item("counter_id").ToString();
		_counterFrom = data.SkillParamDic.get_Item("counter_from").ToString();
		if (data.SkillParamDic.ContainsKey("check_count"))
		{
			_checkCount = int.Parse(data.SkillParamDic.get_Item("check_count").ToString());
		}
		if (data.SkillParamDic.ContainsKey("compare_type"))
		{
			_compareType = data.SkillParamDic.get_Item("compare_type").ToString();
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		CounterLogic counter = GetCounter();
		if (counter == null)
		{
			return PerformData.NextPerform[0];
		}
		int counterTimes = counter.GetCounterTimes();
		if (Compare(counterTimes))
		{
			return PerformData.NextPerform[0];
		}
		return PerformData.NextPerform[1];
	}

	private bool Compare(WMInt baseValue)
	{
		if (_compareType == "-1")
		{
			return (int)baseValue < _checkCount;
		}
		if (_compareType == "-10")
		{
			return (int)baseValue <= _checkCount;
		}
		if (_compareType == "1")
		{
			return (int)baseValue > _checkCount;
		}
		if (_compareType == "10")
		{
			return (int)baseValue >= _checkCount;
		}
		return (int)baseValue == _checkCount;
	}

	public override void Clear()
	{
		base.Clear();
		_counterId = "-1";
		_counterFrom = "0";
		_skillId = -1;
	}

	public CounterLogic GetCounter()
	{
		if (_counterFrom == "0")
		{
			BasePassiveSkillDriver basePassiveSkillDriver = _unit.skillCtrl.GetPassiveSkill(_skillId) as BasePassiveSkillDriver;
			Dictionary<string, BaseSkillLogic> skillLogicDic = basePassiveSkillDriver.GetSkillLogicDic();
			if (skillLogicDic.ContainsKey(_counterId))
			{
				return skillLogicDic.get_Item(_counterId) as CounterLogic;
			}
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("没有在技能" + _skillId + "里找到CounterLogic");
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
