using System.Collections.Generic;
using UnityEngine;

public class RecordUnitActionData : BattlePerformData
{
	private int _skillId = -1;

	private string _nodeId = "-1";

	private string _nodeFrom = "0";

	private PerformProcessType _actionType;

	private BaseUnitCtrl _unit;

	public void Init(BaseUnitCtrl unit, int skillId, string counterId, string counterFrom, PerformProcessType actionType)
	{
		_unit = unit;
		_nodeId = counterId;
		_skillId = skillId;
		_nodeFrom = counterFrom;
		_actionType = actionType;
	}

	public override void PreExcute()
	{
		GetRecordNode()?.AddAction(_actionType);
	}

	public override void Undo()
	{
		GetRecordNode()?.RemoveAction(_actionType);
	}

	public override void Clear()
	{
		base.Clear();
		_unit = null;
		_nodeId = "-1";
		_nodeFrom = "0";
		_skillId = -1;
		_actionType = PerformProcessType.None;
	}

	private RecordUnitActionInRoundLogic GetRecordNode()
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
		if (HotApp.inst.IsEditor)
		{
			Debug.LogError("nodeFrom类型配置错误");
		}
		return null;
	}
}
