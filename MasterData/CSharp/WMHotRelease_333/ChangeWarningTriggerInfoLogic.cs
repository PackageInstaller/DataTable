using System.Collections.Generic;
using UnityEngine;

public class ChangeWarningTriggerInfoLogic : BaseSkillLogic
{
	private int _skillId = -1;

	private int _changeRange = 1;

	private string _nodeId = "-1";

	private string _nodeFrom = "0";

	private List<int> _buffId = new List<int>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		_changeRange = int.Parse(data.SkillParamDic.get_Item("change_range").ToString());
		_nodeId = data.SkillParamDic.get_Item("node_id").ToString();
		_nodeFrom = data.SkillParamDic.get_Item("node_from").ToString();
		if (data.SkillParamDic.ContainsKey("buff_id"))
		{
			string[] array = data.SkillParamDic.get_Item("buff_id").ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				_buffId.Add(int.Parse(array[i]));
			}
		}
		if (data.SkillParamDic.ContainsKey("skill_id"))
		{
			_skillId = int.Parse(data.SkillParamDic.get_Item("skill_id").ToString());
		}
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		WarningCheckTrigger trigger = GetTrigger(inputData.Target);
		trigger.ChangeRange(_changeRange);
		return PerformData.NextPerform[0];
	}

	private WarningCheckTrigger GetTrigger(BaseUnitCtrl unit)
	{
		if (_nodeFrom == "0")
		{
			BasePassiveSkillDriver basePassiveSkillDriver = unit.skillCtrl.GetPassiveSkill(_skillId) as BasePassiveSkillDriver;
			Dictionary<string, BaseSkillLogic> skillLogicDic = basePassiveSkillDriver.GetSkillLogicDic();
			if (skillLogicDic.ContainsKey(_nodeId))
			{
				return skillLogicDic.get_Item(_nodeId) as WarningCheckTrigger;
			}
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("没有在技能" + _skillId + "里找到CounterLogic");
			}
			return null;
		}
		if (_nodeFrom == "1")
		{
			BaseBuffContainer buffContainer = unit.BuffContainer;
			for (int i = 0; i < _buffId.Count; i++)
			{
				BaseSkillStatus status = buffContainer.GetStatus(_buffId.get_Item(i));
				if (status != null)
				{
					Dictionary<string, BaseSkillLogic> skillLogicDic2 = (status as BaseBuffDriver).GetSkillLogicDic();
					if (skillLogicDic2.ContainsKey(_nodeId))
					{
						return skillLogicDic2.get_Item(_nodeId) as WarningCheckTrigger;
					}
				}
			}
			if (HotApp.inst.IsEditor)
			{
				Debug.LogError("没有在Buff" + WMJson.Serialize(_buffId) + "里找到CounterLogic");
			}
			return null;
		}
		if (HotApp.inst.IsEditor)
		{
			Debug.LogError("counterFrom类型配置错误");
		}
		return null;
	}

	public override void Clear()
	{
		base.Clear();
		_skillId = -1;
		_changeRange = 1;
		_nodeId = "-1";
		_nodeFrom = "0";
		_buffId.Clear();
	}
}
