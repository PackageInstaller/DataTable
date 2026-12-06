using System.Collections.Generic;
using UnityEngine;

public class SkillStatus262 : BaseSkillStatus
{
	private int _forcePercent;

	private GameObject _landmineEffect;

	private const string LANDMINE_PATH = "UIPrefabsInMap/Scene/Grid/Addition/Common/A_common_box_06.prefab";

	private UnitForces _attackerForce;

	private Dictionary<AttributeType, float> _attributeRecord = new Dictionary<AttributeType, float>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_forcePercent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(3, OnUnitReachGrid, this);
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.isChangePos && !(battleReachGridEvtParam.toPos != GridTarget.gridPos))
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
			if (unitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && UnitForcesManager.Inst.IsEnemy(_attackerForce, unitCtrl.model.unitForce))
			{
				RawPassiveDamageCommand.CreateAndExcuteWithoutAttacker(battleReachGridEvtParam.PerformData, unitCtrl, DamageType.None, _attributeRecord);
				RawRemoveBuffCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, Target, GridTarget, StatusId);
			}
		}
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		_attackerForce = _attacker.model.unitForce;
		BaseUnitModel model = _attacker.model;
		_attributeRecord.Clear();
		_attributeRecord.Add(AttributeType.ForcePercent, _forcePercent);
		_attributeRecord.Add(AttributeType.SecondWeaponForce, (int)model.SecondWeaponForce);
		_attributeRecord.Add(AttributeType.WeaponForce, (int)model.WeaponForce);
		_attributeRecord.Add(AttributeType.Destroy, (int)model.Destroy);
		_attributeRecord.Add(AttributeType.SecondDestroy, (int)model.SecondDestroy);
		_attributeRecord.Add(AttributeType.Crit, model.Crit);
		_attributeRecord.Add(AttributeType.Causal, (int)model.Causal);
		_attributeRecord.Add(AttributeType.FireCtrl, (int)model.FireCtrl);
		_attributeRecord.Add(AttributeType.SecondFireCtrl, (int)model.SecondFireCtrl);
		_attributeRecord.Add(AttributeType.MotorValue, (int)model.MotorValue);
		AddEventListener(performData, 3);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 3);
	}

	public override void ShowGridBuffEffect()
	{
		GridTarget.CreateGridEffect("VFX_box_appear", 5f);
		WMTimer.Delay(0.2f, () =>
		{
			_landmineEffect = GridTarget.CreatePrefabOnGrid("UIPrefabsInMap/Scene/Grid/Addition/Common/A_common_box_06.prefab");
			_landmineEffect.RequireHotComponent<Process2DBlockEffect>();
		});
	}

	public override void HideBuffEffect()
	{
		GridTarget.CreateGridEffect("VFX_box_disappear", 5f);
		WMTimer.Delay(0.2f, () =>
		{
			Object.Destroy(_landmineEffect);
			_landmineEffect = null;
		});
	}
}
