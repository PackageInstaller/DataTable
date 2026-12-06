using UnityEngine;

public class SkillStatus188 : BaseSkillStatus
{
	private int _hpPercent;

	private int _armorPercent;

	private GameObject _boxEffect;

	private const string BOX_PATH = "UIPrefabsInMap/Scene/Grid/Addition/Common/A_common_box_06.prefab";

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_hpPercent = int.Parse(_statusInfo.ParamArr[0]);
		_armorPercent = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(3, OnUnitReachGrid, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 3);
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.isChangePos && !(battleReachGridEvtParam.toPos != GridTarget.gridPos))
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
			if (UnitForcesManager.Inst.IsFriend(unitCtrl.model.unitForce, _attacker.model.unitForce))
			{
				int value = Mathf.FloorToInt((float)((int)unitCtrl.model.MaxHp * _hpPercent) * 0.01f) + Mathf.FloorToInt((float)((int)unitCtrl.model.MaxArmor * _armorPercent) * 0.01f);
				RawPassiveRepairCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, null, unitCtrl, value, onlyArmor: false);
				RawRemoveBuffCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, Target, GridTarget, StatusId);
			}
		}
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
