using System.Collections.Generic;
using UnityEngine;

public class BaseSkillLogic : IBattleDataClear
{
	public SkillPerformData PerformData;

	protected BaseUnitCtrl _unit;

	protected MapGridItemCtrl _grid;

	protected SkillFlag _onPause;

	public virtual void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		_unit = unit;
		_grid = grid;
		PerformData = data;
		_onPause = SkillComponentManager.Inst.GetComponent<SkillFlag>();
	}

	public virtual string Excute(PerformData data, NodeInputData inputData)
	{
		return "-1";
	}

	public virtual void Pause(PerformData performData)
	{
		_onPause.RawSetFlag(performData, value: true);
	}

	public virtual void Continue(PerformData performData)
	{
		_onPause.RawSetFlag(performData, value: false);
	}

	public virtual void Clear()
	{
	}

	public virtual void Disable(PerformData performData)
	{
	}

	protected bool CheckNextPerformId(Dictionary<string, BaseSkillLogic> skillLogicDic, string performId)
	{
		if (!skillLogicDic.ContainsKey(performId))
		{
			return false;
		}
		string[] nextPerform = skillLogicDic.get_Item(performId).PerformData.NextPerform;
		for (int i = 0; i < nextPerform.Length; i++)
		{
			if (nextPerform[i] == performId)
			{
				Debug.LogError("严重错误：技能" + PerformData.SkillId + "配置错误，next_node id不能配置和当前一样");
				return false;
			}
		}
		return true;
	}
}
