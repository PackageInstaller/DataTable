using System.Collections.Generic;
using UnityEngine;

public class SkillStatus525 : BaseSkillStatus
{
	private int _addMoveValue = 1;

	private int _addAttackRange = 1;

	private List<int> _immuneStatusIdList = new List<int>();

	private List<int> _targetSkillIdList = new List<int>();

	private List<int> _changeAttrValueList = new List<int>();

	private AttributeType[] _addAttributeTypeList = new AttributeType[8]
	{
		AttributeType.MotorValue,
		AttributeType.FireCtrl,
		AttributeType.Destroy,
		AttributeType.WeaponForce,
		AttributeType.SecondWeaponForce,
		AttributeType.SecondDestroy,
		AttributeType.SecondFireCtrl,
		AttributeType.Defense
	};

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_addMoveValue = int.Parse(_statusInfo.ParamArr[0]);
		_addAttackRange = int.Parse(_statusInfo.ParamArr[1]);
		int num = int.Parse(_statusInfo.ParamArr[2]);
		AttributeType[] addAttributeTypeList = _addAttributeTypeList;
		foreach (AttributeType type in addAttributeTypeList)
		{
			int item = Mathf.FloorToInt((float)(Target.model.GetOrigin(type) * num) * 0.01f);
			_changeAttrValueList.Add(item);
		}
		string[] array = _statusInfo.ParamArr[3].Split(',');
		string[] array2 = array;
		foreach (string s in array2)
		{
			_immuneStatusIdList.Add(int.Parse(s));
		}
		string[] array3 = _statusInfo.ParamArr[4].Split(',');
		string[] array4 = array3;
		foreach (string s2 in array4)
		{
			_targetSkillIdList.Add(int.Parse(s2));
		}
		InitEventListenerInfo(43, OnBeforeDamage, this);
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
		InitEventListenerInfo(81, OnBeforeAddStatus, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _addMoveValue);
		RawChangeAllShootRange(performData, Target, _addAttackRange);
		ChangeAttributes(performData);
		AddEventListener(performData, 43);
		AddEventListener(performData, 85);
		AddEventListener(performData, 81);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _addMoveValue);
		RawChangeAllShootRange(performData, Target, -_addAttackRange);
		RevertAttributes(performData);
		RemoveEventListener(performData, 43);
		RemoveEventListener(performData, 85);
		RemoveEventListener(performData, 81);
	}

	private void OnBeforeAddStatus(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.Target.model.dynamicId == Target.model.dynamicId && _immuneStatusIdList.Contains(onStatusAddParam.StatusId))
		{
			onStatusAddParam.IsImmune = true;
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			previewUnit.IsTraverse = false;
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
			}
		}
	}

	private void RawChangeAllShootRange(PerformData performData, BaseUnitCtrl unit, int changeValue)
	{
		ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, -1);
		List<SkillInfo> activeSkill = unit.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			if (activeSkill.get_Item(i).skBase.CanChangeRange)
			{
				ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, activeSkill.get_Item(i).ID);
			}
		}
		SkillInfo commandSkill = unit.model.CommandSkill;
		if (commandSkill != null && commandSkill.skBase.CanChangeRange)
		{
			ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, commandSkill.ID);
		}
	}

	private void ChangeAttributes(PerformData performData)
	{
		for (int i = 0; i < _addAttributeTypeList.Length; i++)
		{
			RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, _addAttributeTypeList[i], _changeAttrValueList.get_Item(i));
		}
	}

	private void RevertAttributes(PerformData performData)
	{
		for (int i = 0; i < _addAttributeTypeList.Length; i++)
		{
			RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, _addAttributeTypeList[i], _changeAttrValueList.get_Item(i));
		}
	}
}
