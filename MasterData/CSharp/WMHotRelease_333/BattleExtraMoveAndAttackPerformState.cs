using System;
using UnityEngine;

public class BattleExtraMoveAndAttackPerformState : BattleBaseState
{
	private BattleUnitSelectCtrl _unitSelect = new BattleUnitSelectCtrl();

	protected BaseUnitCtrl _attacker;

	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		try
		{
			EnterExtraActionParam enterExtraActionParam = param as EnterExtraActionParam;
			_attacker = enterExtraActionParam.Attacker;
			UnitHelper.RefreshEnemiesDangerSign(_attacker);
			if (_attacker.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
			{
				GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.SelectUnitState, null);
				End();
				return;
			}
			_unitSelect.RegistEvent();
			_unitSelect.RegistCallBack(SelectEvent);
			BaseBattleScene.inst.SkillShow.ShowEnd();
			GameCamera.inst.RevertLookAtAndZoomIn(OnSelectUnit);
		}
		catch (Exception ex)
		{
			Debug.LogError("进入BattleAppendSkillExtraPerformState表演阶段出错,直接跳出该状态" + ex.ToString());
			End();
		}
	}

	public override void End()
	{
		OnSelectEnd();
		_unitSelect.ClearEvent();
		_unitSelect.Clear();
		_attacker = null;
		UnitHelper.HideEnemiesDangerSign();
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
		if (eventType == BattleStateEventType.OptionEnd)
		{
			End();
		}
	}

	private void OnSelectUnit()
	{
		MapLightCtrl.inst.LightOnForRole(_attacker);
		_attacker.UnitAI.ShowSelectGrid();
		_attacker.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AIExtraMoveAndAttackTeleportState));
		PlayVoiceUtil.PlayVoiceOnSelectUnitInBattle(_attacker.model.cardId, _attacker.model.skinId);
		PathIndicator.inst.SetView(_attacker.view);
		_attacker.view.showPathIndicator = true;
		MapCtrl.inst.selectGrids.GetByPos(_attacker.model.OriginPos)?.SetGridStyle(MapGridType.VirtualMoveOrigin);
		UnitSignCtrl.inst.SetCanBeAttackUnitsHPBarState(show: true);
		BattleEventParam.OnlyUnitIdEvtParam.dynamicId = _attacker.model.dynamicId;
		BattleEventSystem.Inst.DispatchEvent(80, BattleEventParam.OnlyUnitIdEvtParam);
	}

	private void OnSelectEnd()
	{
		MapLightCtrl.inst.LightOffForRole();
		MapCtrl.inst.selectGrids.RecycleAll();
		_attacker.model.UpdateClickState(canClick: true);
		PathIndicator.inst.Hide();
		_attacker.view.showPathIndicator = false;
		BattleEventParam.BattleVirtualMoveStateEndParam.DynamicId = _attacker.model.dynamicId;
		BattleEventSystem.Inst.DispatchEvent(37, BattleEventParam.BattleVirtualMoveStateEndParam);
		UnitManager.Inst.SetAllUnitsHpBarState(show: true);
		GameCamera.inst.StopFollow();
	}

	private void SelectEvent(UnitSelectEventType type, object data, GridVector clickPos)
	{
		switch (type)
		{
		case UnitSelectEventType.Unit:
		{
			BaseUnitCtrl baseUnitCtrl = data as BaseUnitCtrl;
			if (baseUnitCtrl.model.dynamicId == _attacker.model.dynamicId)
			{
				PlayVoiceUtil.PlayVoiceOnSelectUnitInBattle(_attacker.model.cardId, _attacker.model.skinId);
				break;
			}
			SelectUnitEventParam selectUnitEventParam = new SelectUnitEventParam();
			selectUnitEventParam.SelectUnit = baseUnitCtrl;
			selectUnitEventParam.ClickGrid = clickPos;
			_attacker.UnitAI.SetAIStateEvent(AIStateEventType.SelectUnit, selectUnitEventParam);
			break;
		}
		case UnitSelectEventType.OptionGrid:
		{
			SelectOptionGridEventParam selectOptionGridEventParam = new SelectOptionGridEventParam();
			selectOptionGridEventParam.SelectGrid = data as BaseSelectGrid;
			_attacker.UnitAI.SetAIStateEvent(AIStateEventType.SelectOptionGrid, selectOptionGridEventParam);
			break;
		}
		case UnitSelectEventType.NormalGrid:
		case UnitSelectEventType.Blank:
			break;
		}
	}
}
