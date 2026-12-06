using System.Collections.Generic;
using UnityEngine;

public class SkillStatus98 : BaseSkillStatus
{
	private int _distance;

	private int _percent;

	private int _casterMaxHp;

	private int _repairValue;

	private SkillSearchUnitAroundPos _searchComponent;

	private GameObject _boxEffect;

	private UnitForces _attackerForce;

	private const string BOX_PATH = "UIPrefabsInMap/Scene/Grid/Addition/Common/A_common_box_06.prefab";

	private const float WAIT = 1.5f;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_distance = int.Parse(_statusInfo.ParamArr[0]);
		_percent = int.Parse(_statusInfo.ParamArr[1]);
		_casterMaxHp = UnitManager.Inst.GetUnitCtrl(CasterId).model.MaxHp;
		_repairValue = Mathf.RoundToInt((float)(_casterMaxHp * _percent) * 0.01f);
		_searchComponent = new SkillSearchUnitAroundPos(_distance, isManhattan: true);
		_attackerForce = _attacker.model.unitForce;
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
				HideSelectUnitUIData.Create(battleReachGridEvtParam.PerformData);
				CameraFocusData battleData = BattleDataPool.Inst.GetBattleData<CameraFocusData>();
				battleData.focusPos = GridTarget.gridPos;
				battleReachGridEvtParam.PerformData.AppendPerform(battleData);
				OnTriggerRepair(battleReachGridEvtParam.PerformData, unitCtrl);
				RawRemoveBuffCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, Target, GridTarget, StatusId);
				WaitPerformData.Create(battleReachGridEvtParam.PerformData, 1.5f);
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
				HideSelectUnitUIData.Create(battleRoleEnterEvtParam.PerformData);
				CameraFocusData battleData = BattleDataPool.Inst.GetBattleData<CameraFocusData>();
				battleData.focusPos = GridTarget.gridPos;
				battleRoleEnterEvtParam.PerformData.AppendPerform(battleData);
				OnTriggerRepair(battleRoleEnterEvtParam.PerformData, unitCtrl);
				RawRemoveBuffCommand.CreateAndExcute(battleRoleEnterEvtParam.PerformData, null, GridTarget, StatusId);
				WaitPerformData.Create(battleRoleEnterEvtParam.PerformData, 1.5f);
			}
		}
	}

	private void OnTriggerRepair(PerformData performData, BaseUnitCtrl unitCtrl)
	{
		RawPassiveRepairCommand.CreateAndExcute(performData, null, unitCtrl, _repairValue, onlyArmor: false);
		List<int> list = _searchComponent.OnSearch(GridTarget.gridPos);
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(list.get_Item(i), onlyAlive: true);
			if (!(unitCtrl2 == null) && UnitForcesManager.Inst.IsFriend(unitCtrl2.model.unitForce, _attackerForce) && RepairCheck.CanBeRepairByBuff(unitCtrl2.model))
			{
				RawPassiveRepairCommand.CreateAndExcute(performData, null, unitCtrl2, _repairValue, onlyArmor: false);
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
			_boxEffect = GridTarget.CreatePrefabOnGrid("UIPrefabsInMap/Scene/Grid/Addition/Common/A_common_box_06.prefab");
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
