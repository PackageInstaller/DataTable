using System.Collections.Generic;

public class ActiveSkillEnterCDTrigger : BaseTrigger
{
	private bool _isSelf;

	private List<int> _skillId = new List<int>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("is_self"))
		{
			_isSelf = data.SkillParamDic.get_Item("is_self").ToString() == "1";
		}
		if (data.SkillParamDic.ContainsKey("skill_id"))
		{
			string[] array = data.SkillParamDic.get_Item("skill_id").ToString().Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				_skillId.Add(int.Parse(array[i]));
			}
		}
		InitEventListenerInfo(111, OnActiveSkillEnterCDCheck, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 111);
		return PerformData.NextPerform[0];
	}

	private void OnActiveSkillEnterCDCheck(int id, IParam param)
	{
		ActiveSkillEnterCDCheckParam activeSkillEnterCDCheckParam = param as ActiveSkillEnterCDCheckParam;
		if ((!_isSelf || activeSkillEnterCDCheckParam.Unit.model.dynamicId == _unit.model.dynamicId) && (_skillId.Count <= 0 || _skillId.Contains(activeSkillEnterCDCheckParam.SkillId)) && _skillDriver != null)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Target = activeSkillEnterCDCheckParam.Unit;
			battleData.EventParam = activeSkillEnterCDCheckParam;
			_skillDriver.DriverExcute(activeSkillEnterCDCheckParam.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 111);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
