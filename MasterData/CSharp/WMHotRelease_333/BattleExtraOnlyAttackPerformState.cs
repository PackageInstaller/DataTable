using System;
using UnityEngine;

public class BattleExtraOnlyAttackPerformState : BattleBaseState
{
	private BattleUnitSelectCtrl _unitSelect = new BattleUnitSelectCtrl();

	protected BaseUnitCtrl _selectedUnit;

	public override void Begin(BattleStateEventParam param)
	{
		RunType = StateRunType.Running;
		try
		{
			EventParamOnlyUnit eventParam = param as EventParamOnlyUnit;
			_selectedUnit = eventParam.Actor;
			UnitHelper.RefreshEnemiesDangerSign(_selectedUnit);
			if (_selectedUnit.BuffContainer.CheckHadBuffTag(BuffTag.Stun))
			{
				GameCtrl.inst.ClearAndAddStateToQueue(BattleStateType.SelectUnitState, null);
				End();
				return;
			}
			_unitSelect.RegistEvent();
			_unitSelect.RegistCallBack(SelectEvent);
			BaseBattleScene.inst.SkillShow.ShowEnd();
			GameCamera.inst.RevertLookAtAndZoomIn(() =>
			{
				OnSelectUnit(eventParam);
			});
		}
		catch (Exception ex)
		{
			Debug.LogError("进入BattleSkill30029PerformState表演阶段出错,直接跳出该状态" + ex.ToString());
			End();
		}
	}

	private void OnSelectUnit(EventParamOnlyUnit eventParam)
	{
		MapLightCtrl.inst.LightOnForRole(_selectedUnit);
		_selectedUnit.ShowMainAttackRange();
		_selectedUnit.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AIExtraOnlyAttackTeleportState));
		PlayVoiceUtil.PlayVoiceOnSelectUnitInBattle(_selectedUnit.model.cardId, _selectedUnit.model.skinId);
		PathIndicator.inst.SetView(_selectedUnit.view);
		_selectedUnit.view.showPathIndicator = true;
		MapCtrl.inst.selectGrids.GetByPos(_selectedUnit.model.OriginPos)?.SetGridStyle(MapGridType.VirtualMoveOrigin);
		UnitSignCtrl.inst.SetCanBeAttackUnitsHPBarState(show: true);
		BattleEventParam.OnlyUnitIdEvtParam.dynamicId = _selectedUnit.model.dynamicId;
		BattleEventSystem.Inst.DispatchEvent(80, BattleEventParam.OnlyUnitIdEvtParam);
	}

	private void SelectEvent(UnitSelectEventType type, object data, GridVector clickPos)
	{
		switch (type)
		{
		case UnitSelectEventType.Unit:
		{
			BaseUnitCtrl baseUnitCtrl = data as BaseUnitCtrl;
			if (baseUnitCtrl.model.dynamicId == _selectedUnit.model.dynamicId)
			{
				PlayVoiceUtil.PlayVoiceOnSelectUnitInBattle(_selectedUnit.model.cardId, _selectedUnit.model.skinId);
				break;
			}
			SelectUnitEventParam selectUnitEventParam = new SelectUnitEventParam();
			selectUnitEventParam.SelectUnit = baseUnitCtrl;
			selectUnitEventParam.ClickGrid = clickPos;
			_selectedUnit.UnitAI.SetAIStateEvent(AIStateEventType.SelectUnit, selectUnitEventParam);
			break;
		}
		case UnitSelectEventType.OptionGrid:
		case UnitSelectEventType.NormalGrid:
		case UnitSelectEventType.Blank:
			break;
		}
	}

	public override void End()
	{
		BattleEventParam.BattleVirtualMoveStateEndParam.DynamicId = _selectedUnit.model.dynamicId;
		BattleEventSystem.Inst.DispatchEvent(37, BattleEventParam.BattleVirtualMoveStateEndParam);
		_unitSelect.ClearEvent();
		_unitSelect.Clear();
		_selectedUnit = null;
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
}
