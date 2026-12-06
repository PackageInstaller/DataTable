using System;
using UnityEngine;

public class BattleExtraActionPerformState : BattleBaseState
{
	private BattleUnitSelectCtrl _unitSelect = new BattleUnitSelectCtrl();

	private AIState _teleportState = AIState.AIExtraActionTeleportState;

	protected BaseUnitCtrl _attacker;

	private int _haveMovedValue;

	private int _changeMoveValue;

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
			_teleportState = enterExtraActionParam.TeleportState;
			_haveMovedValue = enterExtraActionParam.MovedValue;
			if (!_attacker.model.unitForcesData.CanOperate)
			{
				_attacker.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(AIState.AISearchState));
				return;
			}
			_unitSelect.RegistEvent();
			_unitSelect.RegistCallBack(SelectEvent);
			BaseBattleScene.inst.SkillShow.ShowEnd();
			GameCamera.inst.RevertLookAtAndZoomIn(OnSelectUnit);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.ToString());
			Debug.LogError("进入BattleAppendSkillExtraPerformState表演阶段出错,直接跳出该状态" + ex.ToString());
			End();
		}
	}

	public override void End()
	{
		_attacker.model.SetDynamic(AttributeType.MoveValue, _attacker.model.GetDynamic(AttributeType.MoveValue) + _changeMoveValue);
		if (UnitForcesManager.Inst.IsPlayerFriend(_attacker.model.unitForce))
		{
			OnSelectEnd();
			_unitSelect.ClearEvent();
			_unitSelect.Clear();
			_changeMoveValue = 0;
			_haveMovedValue = 0;
		}
		_attacker = null;
		UnitHelper.HideEnemiesDangerSign();
		RunType = StateRunType.End;
	}

	public override void OnStateEvent(BattleStateEventType eventType, BattleStateEventParam param)
	{
		switch (eventType)
		{
		case BattleStateEventType.OptionEnd:
			End();
			break;
		case BattleStateEventType.CurrentUnitDeselect:
			OnSelectUnit();
			break;
		}
	}

	private void OnSelectUnit()
	{
		int num = _attacker.model.GetDynamic(AttributeType.MoveValue) - _haveMovedValue;
		_changeMoveValue = _attacker.model.GetDynamic(AttributeType.MoveValue) - num;
		_attacker.model.SetDynamic(AttributeType.MoveValue, num);
		MapLightCtrl.inst.LightOnForRole(_attacker);
		_attacker.UnitAI.ShowSelectGrid();
		_attacker.UnitAI.SetNextState(AIEventParam.GetSetAIStateParam(_teleportState));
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
		{
			SelectNormalGridEventParam selectNormalGridEventParam = new SelectNormalGridEventParam();
			selectNormalGridEventParam.SelectGrid = data as MapGridItemCtrl;
			SelectNormalGridEventParam param = selectNormalGridEventParam;
			_attacker.UnitAI.SetAIStateEvent(AIStateEventType.ClickNormalGrid, param);
			break;
		}
		case UnitSelectEventType.Blank:
			_attacker.UnitAI.SetAIStateEvent(AIStateEventType.ClickBlank, null);
			break;
		}
	}
}
