using System.Collections.Generic;

public class AfterUnitRemoveBuffTrigger : BaseTrigger
{
	private List<int> _buffId = new List<int>();

	private bool _needSelf;

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		string[] array = data.SkillParamDic.get_Item("buff_id").ToString().Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			_buffId.Add(int.Parse(array[i]));
		}
		if (data.SkillParamDic.ContainsKey("need_self"))
		{
			_needSelf = data.SkillParamDic.get_Item("need_self").ToString() == "1";
		}
		InitEventListenerInfo(68, OnStatusEnd, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 68);
		return PerformData.NextPerform[0];
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (_buffId.Contains(onStatusEndParam.StatusId) && !(onStatusEndParam.Target == null) && (!_needSelf || onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId) && _skillDriver != null)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = _unit;
			battleData.Target = onStatusEndParam.Target;
			_skillDriver.DriverExcute(onStatusEndParam.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 68);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
