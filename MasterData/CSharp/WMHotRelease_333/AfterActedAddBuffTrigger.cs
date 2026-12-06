using System.Collections.Generic;
using UnityEngine;

public class AfterActedAddBuffTrigger : BaseTrigger
{
	private int _needSkillId = -1;

	private List<PerformProcessType> _needPerformType = new List<PerformProcessType>();

	private List<PerformProcessType> _exceptPerformType = new List<PerformProcessType>();

	public override void Init(SkillPerformData data, BaseUnitCtrl unit, MapGridItemCtrl grid)
	{
		base.Init(data, unit, grid);
		if (data.SkillParamDic.ContainsKey("need_skill_id"))
		{
			_needSkillId = int.Parse(data.SkillParamDic.get_Item("need_skill_id").ToString());
		}
		if (data.SkillParamDic.ContainsKey("need_perform_type") && data.SkillParamDic.get_Item("need_perform_type").ToString() != "-1" && data.SkillParamDic.ContainsKey("except_perform_type") && data.SkillParamDic.get_Item("except_perform_type").ToString() != "-1")
		{
			Debug.LogError("AfterActedAddBuffTrigger既配置了有效的包含表演类型，又配置了有效的排除表演类型，只读取包含表演类型！");
			string[] array = data.SkillParamDic.get_Item("need_perform_type").ToString().Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				PerformProcessType item = (PerformProcessType)int.Parse(array[i]);
				_needPerformType.Add(item);
			}
		}
		else if (data.SkillParamDic.ContainsKey("need_perform_type") && data.SkillParamDic.get_Item("need_perform_type").ToString() != "-1")
		{
			string[] array2 = data.SkillParamDic.get_Item("need_perform_type").ToString().Split(';');
			for (int j = 0; j < array2.Length; j++)
			{
				PerformProcessType item2 = (PerformProcessType)int.Parse(array2[j]);
				_needPerformType.Add(item2);
			}
		}
		else if (data.SkillParamDic.ContainsKey("except_perform_type") && data.SkillParamDic.get_Item("except_perform_type").ToString() != "-1")
		{
			string[] array3 = data.SkillParamDic.get_Item("except_perform_type").ToString().Split(';');
			for (int k = 0; k < array3.Length; k++)
			{
				PerformProcessType item3 = (PerformProcessType)int.Parse(array3[k]);
				_exceptPerformType.Add(item3);
			}
		}
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
	}

	public override string Excute(PerformData data, NodeInputData inputData)
	{
		base.Excute(data, inputData);
		AddEventListener(data, 85);
		return PerformData.NextPerform[0];
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		if (_needSkillId != -1)
		{
			if (battleUnitActEndAddBuff.Type != PerformProcessType.Skill)
			{
				return;
			}
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.ID != _needSkillId)
			{
				return;
			}
		}
		if ((_needPerformType.Count <= 0 || _needPerformType.Contains(battleUnitActEndAddBuff.Type)) && (_exceptPerformType.Count <= 0 || !_exceptPerformType.Contains(battleUnitActEndAddBuff.Type)) && _skillDriver != null)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = _unit;
			battleData.Target = battleUnitActEndAddBuff.ProcessAttacker;
			_skillDriver.DriverExcute(battleUnitActEndAddBuff.PerformData, battleData);
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		RemoveEventListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
	}
}
