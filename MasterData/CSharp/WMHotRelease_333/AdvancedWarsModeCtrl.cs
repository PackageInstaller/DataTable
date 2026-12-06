using System.Collections.Generic;
using UnityEngine;

public class AdvancedWarsModeCtrl : NormalModeCtrl
{
	public AdvancedWarsModeCtrl()
	{
		BattleEventSystem.Inst.AddEventListener(8, OnRoleEnter, this);
		BattleEventSystem.Inst.AddEventListener(0, OnRoundBegin, this);
		UIRootCtrl.inst.defaultCamera.clearFlags = CameraClearFlags.Skybox;
	}

	private void OnRoundBegin(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (battleRoundEvtParam.currentRound != 1)
		{
			return;
		}
		List<BaseUnitCtrl> allAliveUnitCtrls = UnitManager.Inst.GetAllAliveUnitCtrls(-1, exceptBlock: true, exceptTemp: true);
		foreach (BaseUnitCtrl item in allAliveUnitCtrls)
		{
			UnitChange(item);
		}
		BattleUI.inst.AdvanceWarsPauseBtn.SetActive(value: true);
		GameCamera.inst.automateCameraCtrl.DoAdvancedWarsShot();
		GameCamera.inst.automateCameraCtrl.SetForbidDoShot(forbid: true);
		GameCamera.inst.automateCameraCtrl.SetForbidFocus(forbid: true);
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
		UnitChange(unitCtrl);
	}

	public override void OnDestroy()
	{
		BattleEventSystem.Inst.RemoveEventListener(8, OnRoleEnter, this);
		BattleEventSystem.Inst.RemoveEventListener(0, OnRoundBegin, this);
		base.OnDestroy();
	}

	private void UnitChange(BaseUnitCtrl unit)
	{
		unit.ChangeAI(AIType.AdvancedWarsUnitAI);
		unit.ChangeToAICtrl();
		if (unit.model.ArmySoldier == ArmySoldier.LandSelfGun)
		{
			unit.view.SwitchAnimCtrl(AnimCtrollerType.SFG_Attack);
		}
	}
}
