using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class BattleAutoCtrl
{
	private bool _isAuto;

	private bool _autoOnUI;

	private bool _canAuto;

	public static BattleAutoCtrl inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.battleAutoCtrl;
		}
	}

	public bool isAutoOnUI
	{
		[CompilerGenerated]
		get
		{
			return _autoOnUI;
		}
	}

	public BattleAutoCtrl()
	{
		_canAuto = MapCtrl.inst.mapData.autoBattleState == AutoBattleState.Open;
		if (_canAuto)
		{
			BattleEventSystem.Inst.AddEventListener(135, OnAutoBattleChange, this);
			BattleEventSystem.Inst.AddEventListener(136, OnCheckAutoBattleChange, this);
			_autoOnUI = false;
		}
	}

	public void Clear()
	{
		if (_canAuto)
		{
			BattleEventSystem.Inst.RemoveEventListener(135, OnAutoBattleChange, this);
			BattleEventSystem.Inst.RemoveEventListener(136, OnCheckAutoBattleChange, this);
		}
	}

	private void OnAutoBattleChange(int eventId, IParam param)
	{
		AutoBattleChangeEvtParam autoBattleChangeEvtParam = param as AutoBattleChangeEvtParam;
		_autoOnUI = autoBattleChangeEvtParam.isAuto;
		if (!_autoOnUI || _isAuto || !GameCtrl.inst.isInFighting)
		{
			return;
		}
		List<BaseUnitCtrl> allUnitByType = UnitManager.Inst.GetAllUnitByType(UnitForcesManager.Inst.playerUnitForces);
		bool flag = false;
		for (int i = 0; i < allUnitByType.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allUnitByType.get_Item(i);
			if (baseUnitCtrl.UnitAI.State != AIState.AIIdleState)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			GotoAutoBattle();
		}
	}

	private void OnCheckAutoBattleChange(int eventId, IParam param)
	{
		CheckAutoBattleChangeEvtParam checkAutoBattleChangeEvtParam = param as CheckAutoBattleChangeEvtParam;
		if (_autoOnUI == _isAuto)
		{
			checkAutoBattleChangeEvtParam.isTrigger = false;
			return;
		}
		checkAutoBattleChangeEvtParam.isTrigger = true;
		if (_autoOnUI)
		{
			GotoAutoBattle();
		}
		else
		{
			StopAutoBattle();
		}
	}

	private void GotoAutoBattle()
	{
		_isAuto = true;
		List<BaseUnitCtrl> allUnitByType = UnitManager.Inst.GetAllUnitByType(UnitForcesManager.Inst.playerUnitForces);
		bool flag = false;
		for (int i = 0; i < allUnitByType.Count; i++)
		{
			BaseUnitCtrl unit = allUnitByType.get_Item(i);
			if (!UnitForcesManager.Inst.IsPlayerCorps(unit.model.unitForcesData))
			{
				continue;
			}
			unit.ChangeAI(GetAutoAI(unit.model));
			if (!flag && !unit.UnitAI.AlreadyActed)
			{
				WMTimer.Delay(0.1f, () =>
				{
					unit.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AISearchState));
					unit.ChangeToAICtrl();
					BattleUI.inst.SelectUnitUIAnim.HideNoSelectUnitUI();
					BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
				});
				flag = true;
			}
			if (!flag && i == allUnitByType.Count - 1)
			{
				WMTimer.Delay(0.1f, () =>
				{
					unit.ChangeToAICtrl();
					BattleUI.inst.SelectUnitUIAnim.HideNoSelectUnitUI();
					BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
				});
				flag = true;
			}
		}
	}

	private void StopAutoBattle()
	{
		_isAuto = false;
		List<BaseUnitCtrl> allUnitByType = UnitManager.Inst.GetAllUnitByType(UnitForcesManager.Inst.playerUnitForces);
		for (int i = 0; i < allUnitByType.Count; i++)
		{
			allUnitByType.get_Item(i).RevertAI();
			allUnitByType.get_Item(i).RevertCtrlType();
		}
	}

	public static AIType GetAutoAI(BaseUnitModel model)
	{
		return model.aiType switch
		{
			AIType.SelfPropelledArtilleryAI => AIType.SPG_Auto, 
			AIType.AirBomberAI => AIType.EnemyAI_AirBomber, 
			AIType.RepairVehicleAI => AIType.Repair_Auto, 
			AIType.Gun88mmAI => AIType.Gun88mm_Auto, 
			AIType.B4AI => AIType.B4_Auto, 
			AIType.KV2AI => AIType.KV2_Auto, 
			AIType.BaseAI => AIType.AI_Auto, 
			AIType.CanNotMoveAI => AIType.CanNotMoveAI_Auto, 
			_ => model.aiType, 
		};
	}
}
