using System.Collections.Generic;
using UnityEngine;

public class SkillStatus523 : BaseSkillStatus
{
	private int _addDestroyValue;

	private List<int> _targetSkillIdList = new List<int>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		int num = int.Parse(_statusInfo.ParamArr[0]);
		_addDestroyValue = Mathf.FloorToInt((float)(Target.model.GetOrigin(AttributeType.Destroy) * num) * 0.01f);
		string[] array = _statusInfo.ParamArr[1].Split(',');
		string[] array2 = array;
		foreach (string s in array2)
		{
			_targetSkillIdList.Add(int.Parse(s));
		}
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Destroy, _addDestroyValue * _layer);
		AddEventListener(performData, 85);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Destroy, _addDestroyValue * _layer);
		RemoveEventListener(performData, 85);
	}

	protected override void UpdateLayer(int oldLayer, int newLayer)
	{
		base.UpdateLayer(oldLayer, newLayer);
		if (oldLayer != newLayer)
		{
			SetUnitAttribute.RevertAttributeChange(Target, AttributeType.Destroy, _addDestroyValue * oldLayer, CasterId);
			SetUnitAttribute.ChangeAttribute(Target, AttributeType.Destroy, _addDestroyValue * newLayer, CasterId);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId == Target.model.dynamicId && battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (_targetSkillIdList.Contains(skillCheckParam.SkillInfo.ID) && !battleUnitActEndAddBuff.PerformData.setNotActed)
			{
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, Target, _statusInfo.AppendStatus.get_Item(0));
				RawReduceBuffLayerCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, StatusId, 1);
			}
		}
	}
}
