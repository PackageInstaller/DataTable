using System.Collections.Generic;
using UnityEngine;

public class SkillStatus101 : BaseSkillStatus
{
	private int _moveValue;

	private int _addDestroyPercent = 100;

	private List<int> _selfRecords = new List<int>();

	public void AddMoveValue(int num)
	{
		_moveValue += num;
	}

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_moveValue = int.Parse(_statusInfo.ParamArr[0]);
		_addDestroyPercent = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			previewUnit.IsTraverse = false;
			int num = Mathf.FloorToInt((float)(Target.model.GetOrigin(AttributeType.Destroy) * _addDestroyPercent) * 0.01f);
			previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num;
			ExtraMoveEventParam extraMoveEventParam = new ExtraMoveEventParam();
			extraMoveEventParam.StatusId = StatusId;
			extraMoveEventParam.Attacker = Target;
			extraMoveEventParam.MoveValue = _moveValue;
			beforeDamageParam.PerformData.AddExtraAction(BattleStateType.ExtraMovePerformState, extraMoveEventParam);
		}
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _selfRecords.Undo();
		if (num != -1)
		{
			_moveValue = num;
		}
	}

	public override void Record()
	{
		base.Record();
		_selfRecords.Record(_moveValue);
	}
}
