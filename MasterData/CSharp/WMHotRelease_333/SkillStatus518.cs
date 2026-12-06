using UnityEngine;

public class SkillStatus518 : BaseSkillStatus
{
	private int _addMotorValue;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		int num = int.Parse(_statusInfo.ParamArr[0]);
		_addMotorValue = Mathf.FloorToInt((float)(Target.model.GetOrigin(AttributeType.MotorValue) * num) * 0.01f);
		InitEventListenerInfo(43, OnBeforeDamage, this);
		InitEventListenerInfo(10, OnBattleTurnBegin, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MotorValue, _addMotorValue * _layer);
		AddEventListener(performData, 43);
		AddEventListener(performData, 10);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MotorValue, _addMotorValue * _layer);
		RemoveEventListener(performData, 43);
		RemoveEventListener(performData, 10);
	}

	protected override void UpdateLayer(int oldLayer, int newLayer)
	{
		base.UpdateLayer(oldLayer, newLayer);
		if (oldLayer != newLayer)
		{
			SetUnitAttribute.RevertAttributeChange(Target, AttributeType.MotorValue, _addMotorValue * oldLayer, CasterId);
			SetUnitAttribute.ChangeAttribute(Target, AttributeType.MotorValue, _addMotorValue * newLayer, CasterId);
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId != Target.model.dynamicId || !DamageHelper.CheckIsAttackDamage(beforeDamageParam.Type))
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (!(unitCtrl == null) && Target.model.IsEnemyForce(unitCtrl.model))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			if (!DamageHelper.IsDodge(previewUnit))
			{
				previewUnit.IsDodge = true;
			}
		}
	}

	public void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn == Target.model.unitForce && RoundManager.inst.CurRound != 1)
		{
			RawReduceBuffLayerCommand.CreateAndExcute(battleTurnEvtParam.PerformData, Target, StatusId, 1);
		}
	}
}
