using System.Collections.Generic;
using UnityEngine;

public class SkillStatus317 : BaseSkillStatus
{
	private int _repairPercent1;

	private int _repairPercent2;

	private GameObject _boxEffect;

	private UnitForces _attackerForce;

	private const string BOX_PATH = "UIPrefabsInMap/Scene/Grid/Addition/Common/A_common_present_01.prefab";

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_attackerForce = _attacker.model.unitForce;
		_repairPercent1 = int.Parse(_statusInfo.ParamArr[0]);
		_repairPercent2 = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(3, OnUnitReachGrid, this);
		InitEventListenerInfo(8, OnRoleEnter, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
		AddEventListener(performData, 8);
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.isChangePos && !(battleReachGridEvtParam.toPos != GridTarget.gridPos))
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
			if (UnitForcesManager.Inst.IsFriend(unitCtrl.model.unitForce, _attackerForce))
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(battleReachGridEvtParam.PerformData);
				int randomInt = probabilityTriggerData.GetRandomInt(0, 3);
				TriggerEffect(randomInt, unitCtrl, battleReachGridEvtParam.PerformData);
				RawRemoveBuffCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, Target, GridTarget, StatusId);
			}
		}
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		if (UnitForcesManager.Inst.IsFriend(battleRoleEnterEvtParam.Force, _attackerForce))
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
			if (!(unitCtrl.model.pos != GridTarget.gridPos))
			{
				PerformData performData = battleRoleEnterEvtParam.PerformData;
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(performData);
				int randomInt = probabilityTriggerData.GetRandomInt(0, 3);
				TriggerEffect(randomInt, unitCtrl, performData);
				RawRemoveBuffCommand.CreateAndExcute(performData, Target, null, 317);
			}
		}
	}

	private void TriggerEffect(int index, BaseUnitCtrl target, PerformData performData)
	{
		switch (index)
		{
		case 0:
		{
			int num = ((target.model.DefenceArea != DefenceArea.YaPingLing) ? _repairPercent1 : _repairPercent2);
			int value = Mathf.FloorToInt((float)((int)target.model.MaxArmor * num) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(performData, null, target, value, onlyArmor: true);
			return;
		}
		case 1:
			RawAddBuffCommand.CreateAndExcute(performData, null, target, _statusInfo.AppendStatus.get_Item(0));
			return;
		}
		List<BaseSkillStatus> byTag = target.BuffContainer.GetByTag(BuffTag.Climate_2_BuffTag);
		if (byTag.Count > 0)
		{
			for (int i = 0; i < byTag.Count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(performData, target, null, byTag.get_Item(i).StatusId);
			}
		}
		List<BaseSkillStatus> byTag2 = target.BuffContainer.GetByTag(BuffTag.Cold_BuffTag);
		if (byTag2.Count > 0)
		{
			for (int j = 0; j < byTag2.Count; j++)
			{
				RawRemoveBuffCommand.CreateAndExcute(performData, target, null, byTag2.get_Item(j).StatusId);
			}
		}
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
		RemoveEventListener(performData, 8);
	}

	public override void ShowGridBuffEffect()
	{
		GridTarget.CreateGridEffect("VFX_box_appear", 5f);
		WMTimer.Delay(0.2f, () =>
		{
			_boxEffect = GridTarget.CreatePrefabOnGrid("UIPrefabsInMap/Scene/Grid/Addition/Common/A_common_present_01.prefab");
			_boxEffect.RequireHotComponent<Process2DBlockEffect>();
		});
	}

	public override void HideBuffEffect()
	{
		GridTarget.CreateGridEffect("VFX_box_disappear", 5f);
		WMTimer.Delay(0.2f, () =>
		{
			Object.Destroy(_boxEffect);
			_boxEffect = null;
		});
	}
}
